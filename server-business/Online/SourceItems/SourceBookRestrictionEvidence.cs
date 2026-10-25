namespace Jianxia2.BusinessHost;

// Source-only evidence for book details 107/112, not equip/learning permission.
// Columns 16/17 are book-quality data, NOT sex/body restrictions. The constructor
// directly writes these two constants at 77b384..77b3a4; there is no authored
// sex/body integer and no body decrement to invent for this family.
internal sealed record SourceBookRestrictionEvidence(
    int PhysicalLine,string RawRowSha256,int Detail,SourceRestrictionInteger RouteEvidence)
{
    internal const short NativeSexConstructorConstant=0;
    internal const short NativeBodyConstructorConstant=-1;
    public short NativeSex=>NativeSexConstructorConstant;
    public short NativeBody=>NativeBodyConstructorConstant;
    public int RawRoute=>RouteEvidence.Value??throw new InvalidDataException("book_restriction_numeric_evidence_domain");
    public short NativeRoute=>unchecked((short)RawRoute);
}

internal static class SourceBookRestrictionEvidenceView
{
    // Caller authenticates the exact table, row and genre before this bounded
    // adapter is used. Only column28 is parsed; all other raw cells stay in Source.
    internal static SourceBookRestrictionEvidence ReadAuthenticated(
        int physicalLine,string rawRowSha256,int detail,IReadOnlyList<string> cells)
    {
        if(cells.Count!=30||detail is not (107 or 112))
            throw new InvalidDataException("book_restriction_source_domain");
        var route=SourceRestrictionInteger.Read(cells[27]);
        if(route.Value is null)throw new InvalidDataException("book_restriction_numeric_evidence_domain");
        return new(physicalLine,rawRowSha256,detail,route);
    }
}
