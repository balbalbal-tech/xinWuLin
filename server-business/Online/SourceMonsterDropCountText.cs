namespace Jianxia2.BusinessHost;

/// <summary>Bounded ASCII subset of original GS text-to-packed-count conversion.
/// No table admission, actor mutation, RNG consumption or item issuance.</summary>
public static class SourceMonsterDropCountText
{
    // NEW safety fence: do not emulate native unbounded strcpy or undefined atoi overflow.
    public static bool TryParse(ReadOnlySpan<char> text, out int packed)
    {
        packed = 0;
        if (text.Length > 63) return false;
        foreach (char c in text) if (c == '\0' || c > 127) return false;
        int separator = text.IndexOf(';');
        if (separator < 0)
            return text.Length > 7 || TryAtoi(text, out packed);
        int start = text.Length > 0 && text[0] == '"' ? 1 : 0;
        if (start >= separator) return true;
        if (!TryAtoi(text[start..separator], out int lower)) return false;
        var suffix = text[(separator + 1)..];
        if (suffix.Length > 7) return true;
        if (suffix.Length > 0 && suffix[^1] == '"') suffix = suffix[..^1];
        if (!TryAtoi(suffix, out int upper)) return false;
        // Native SHL and ADD, not bitwise OR or individually masked halfwords.
        packed = unchecked((upper << 16) + lower);
        return true;
    }

    private static bool TryAtoi(ReadOnlySpan<char> text, out int value)
    {
        value = 0;
        int i = 0;
        while (i < text.Length && text[i] is ' ' or '\t' or '\n' or '\r' or '\v' or '\f') i++;
        bool negative = i < text.Length && text[i] == '-';
        if (i < text.Length && text[i] is '+' or '-') i++;
        long magnitude = 0, limit = negative ? 2147483648L : int.MaxValue;
        while (i < text.Length && text[i] is >= '0' and <= '9')
        {
            magnitude = magnitude * 10 + (text[i++] - '0');
            if (magnitude > limit) return false;
        }
        value = (int)(negative ? -magnitude : magnitude);
        return true;
    }
}
