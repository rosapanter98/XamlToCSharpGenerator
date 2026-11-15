using System;
using System.Text;

namespace XamlToCSharpGenerator.MiniLanguageParsing.Text;

/// <summary>Normalizes single-quoted expression strings using separate literal and interpolation-code frames.</summary>
public static class CSharpQuotedStringNormalizer
{
    /// <summary>Converts string shorthand to C# and optionally rewrites code ranges, never literal text or format clauses.</summary>
    /// <remarks>Single-character literals remain characters. Existing raw string literals are copied unchanged.</remarks>
    public static string Normalize(string code, Func<string, string>? rewriteCode = null)
    {
        if (string.IsNullOrEmpty(code)) return code;
        var reader = new MiniLanguageCharacterReader(code.AsSpan());
        var result = new StringBuilder(code.Length);
        AppendCode(code, ref reader, result, rewriteCode, interpolation: false);
        return result.ToString();
    }

    private static void AppendCode(string source, ref MiniLanguageCharacterReader reader,
        StringBuilder result, Func<string, string>? rewriteCode, bool interpolation)
    {
        var start = reader.Position;
        var braces = 0;
        var parentheses = 0;
        var brackets = 0;
        while (!reader.End)
        {
            var ch = reader.Peek;
            if (interpolation && ch == '}' && braces == 0)
            {
                AppendCodeRange(source, start, reader.Position, result, rewriteCode);
                return;
            }
            if (interpolation && ch == ':' && braces == 0 && parentheses == 0 && brackets == 0 &&
                !(reader.Remaining.Length > 1 && reader.Remaining[1] == ':') &&
                !(reader.Position > 0 && source[reader.Position - 1] == ':'))
            {
                AppendCodeRange(source, start, reader.Position, result, rewriteCode);
                AppendFormat(ref reader, result);
                return;
            }
            if (IsStringStart(reader.Remaining))
            {
                AppendCodeRange(source, start, reader.Position, result, rewriteCode);
                AppendString(source, ref reader, result, rewriteCode);
                start = reader.Position;
                continue;
            }
            switch (ch)
            {
                case '{': braces++; break;
                case '}': if (braces > 0) braces--; break;
                case '(': parentheses++; break;
                case ')': if (parentheses > 0) parentheses--; break;
                case '[': brackets++; break;
                case ']': if (brackets > 0) brackets--; break;
            }
            reader.Advance(1);
        }
        AppendCodeRange(source, start, reader.Position, result, rewriteCode);
    }

    private static bool IsStringStart(ReadOnlySpan<char> text)
        => text[0] is '\'' or '"' || text.Length > 1 &&
            (text[0] == '$' && text[1] is '\'' or '"' || text[0] == '@' && text[1] == '"') ||
            text.Length > 2 && (text[0] == '$' && text[1] == '@' || text[0] == '@' && text[1] == '$') && text[2] == '"';

    private static void AppendString(string source, ref MiniLanguageCharacterReader reader,
        StringBuilder result, Func<string, string>? rewriteCode)
    {
        var start = reader.Position;
        var resultStart = result.Length;
        var interpolated = reader.Peek == '$';
        var verbatim = reader.Peek == '@';
        if (reader.Peek is '$' or '@')
        {
            reader.Advance(1);
            if (reader.Peek is '$' or '@')
            {
                interpolated = true;
                verbatim = true;
                reader.Advance(1);
            }
        }
        var quote = reader.Peek;
        var quotes = 0;
        while (quotes < reader.Remaining.Length && reader.Remaining[quotes] == '"') quotes++;
        if (quotes >= 3)
        {
            AppendRawString(source, start, ref reader, result, quotes);
            return;
        }
        reader.Advance(1);
        if (!interpolated)
        {
            var contentStart = reader.Position;
            while (!reader.End)
            {
                if (!verbatim && reader.Peek == '\\')
                {
                    reader.Advance(Math.Min(2, reader.Remaining.Length));
                    continue;
                }
                if (reader.Peek == quote)
                {
                    if (verbatim && reader.Remaining.Length > 1 && reader.Remaining[1] == quote)
                    {
                        reader.Advance(2);
                        continue;
                    }
                    var content = source.Substring(contentStart, reader.Position - contentStart);
                    reader.Advance(1);
                    if (quote == '"' || LooksLikeCharLiteralContent(content))
                        result.Append(source, start, reader.Position - start);
                    else
                    {
                        result.Append('"');
                        AppendConvertedText(content, result);
                        result.Append('"');
                    }
                    return;
                }
                reader.Advance(1);
            }
            result.Append(source, start, reader.Position - start);
            return;
        }

        result.Append(verbatim ? "$@\"" : "$\"");
        while (!reader.End)
        {
            var ch = reader.Peek;
            if (ch == quote)
            {
                if (verbatim && reader.Remaining.Length > 1 && reader.Remaining[1] == quote)
                {
                    result.Append("\"\"");
                    reader.Advance(2);
                    continue;
                }
                result.Append('"');
                reader.Advance(1);
                return;
            }
            if (!verbatim && ch == '\\')
            {
                AppendEscape(ref reader, result, quote == '\'');
                continue;
            }
            // ${...} is the existing interpolation-marker shorthand, only in text frames.
            if (ch == '$' && reader.Remaining.Length > 1 && reader.Remaining[1] == '{')
            {
                reader.Advance(1);
                continue;
            }
            if ((ch is '{' or '}') && reader.Remaining.Length > 1 && reader.Remaining[1] == ch)
            {
                result.Append(ch).Append(ch);
                reader.Advance(2);
                continue;
            }
            if (ch == '{')
            {
                result.Append(ch);
                reader.Advance(1);
                AppendCode(source, ref reader, result, rewriteCode, interpolation: true);
                if (reader.TryTake('}')) result.Append('}');
                continue;
            }
            if (quote == '\'' && ch == '"') result.Append('\\');
            result.Append(ch);
            reader.Advance(1);
        }
        // Do not manufacture a closing quote for invalid input; Roslyn diagnoses it.
        result.Length = resultStart;
        result.Append(source, start, reader.Position - start);
    }

    private static void AppendCodeRange(string source, int start, int end, StringBuilder result,
        Func<string, string>? rewriteCode)
    {
        if (end <= start) return;
        var code = source.Substring(start, end - start);
        result.Append(rewriteCode is null ? code : rewriteCode(code));
    }

    private static void AppendRawString(string source, int start, ref MiniLanguageCharacterReader reader,
        StringBuilder result, int delimiterLength)
    {
        reader.Advance(delimiterLength);
        while (!reader.End)
        {
            var count = 0;
            while (count < reader.Remaining.Length && reader.Remaining[count] == '"') count++;
            if (count >= delimiterLength)
            {
                reader.Advance(delimiterLength);
                break;
            }
            reader.Advance(Math.Max(1, count));
        }
        result.Append(source, start, reader.Position - start);
    }

    private static void AppendFormat(ref MiniLanguageCharacterReader reader, StringBuilder result)
    {
        while (!reader.End)
        {
            var ch = reader.Peek;
            if (ch == '}') return;
            result.Append(ch);
            reader.Advance(1);
        }
    }

    private static void AppendEscape(ref MiniLanguageCharacterReader reader, StringBuilder result, bool singleQuoted)
    {
        reader.Advance(1);
        if (reader.End) { result.Append('\\'); return; }
        var escaped = reader.Peek;
        if (!singleQuoted || escaped != '\'') result.Append('\\');
        result.Append(escaped);
        reader.Advance(1);
    }

    private static void AppendConvertedText(string text, StringBuilder result)
    {
        var reader = new MiniLanguageCharacterReader(text.AsSpan());
        while (!reader.End)
        {
            if (reader.Peek == '\\') { AppendEscape(ref reader, result, singleQuoted: true); continue; }
            if (reader.Peek == '"') result.Append('\\');
            result.Append(reader.Peek);
            reader.Advance(1);
        }
    }

    private static bool LooksLikeCharLiteralContent(string content)
    {
        if (content.Length == 1) return true;
        if (!content.StartsWith("\\", StringComparison.Ordinal)) return false;
        return content.Length == 2 ||
            content.StartsWith("\\u", StringComparison.OrdinalIgnoreCase) && content.Length == 6 ||
            content.StartsWith("\\x", StringComparison.OrdinalIgnoreCase) && content.Length >= 3 && content.Length <= 5;
    }
}
