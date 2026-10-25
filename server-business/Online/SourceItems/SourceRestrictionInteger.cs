using System.Globalization;
namespace Jianxia2.BusinessHost;

internal enum SourceRestrictionIntegerKind
{
    EmptyCellDefaultZero,
    CanonicalSignedInt32,
    AsciiWhitespaceAtoiZero,
    UnsupportedEncoding,
    UnsupportedNativeBufferLength,
    UnsupportedSpellingOrRange
}

// Raw text and reason survive adaptation; this is a bounded domain, NOT full atoi.
internal sealed record SourceRestrictionInteger(string RawText,SourceRestrictionIntegerKind Kind,int? Value)
{
    internal static SourceRestrictionInteger Read(string raw)
    {
        ArgumentNullException.ThrowIfNull(raw);
        if(raw.Any(c=>c>127||c=='\0'))return new(raw,SourceRestrictionIntegerKind.UnsupportedEncoding,null);
        // Native getter requests a 32-byte character buffer. Avoid truncation cases.
        if(raw.Length>31)return new(raw,SourceRestrictionIntegerKind.UnsupportedNativeBufferLength,null);
        if(raw.Length==0)return new(raw,SourceRestrictionIntegerKind.EmptyCellDefaultZero,0);
        if(raw.All(c=>c is ' ' or '\t' or '\r' or '\n' or '\v' or '\f'))
            return new(raw,SourceRestrictionIntegerKind.AsciiWhitespaceAtoiZero,0);
        if(int.TryParse(raw,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int value)&&
            value.ToString(CultureInfo.InvariantCulture)==raw)
            return new(raw,SourceRestrictionIntegerKind.CanonicalSignedInt32,value);
        return new(raw,SourceRestrictionIntegerKind.UnsupportedSpellingOrRange,null);
    }
}
