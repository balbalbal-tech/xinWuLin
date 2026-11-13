namespace Jianxia2.Shared.ConfiguredWorld;

// Explicit compile-time boundary, NOT the production catalog implementation.
// No catalog artifact, row, identity or validation result is supplied by this type.
sealed class CatalogBoundaryReached : Exception
{
    public CatalogBoundaryReached(string message):base(message){}
}
public sealed class NewConfiguredNpcSourceCatalog
{
    public int IdentityReads {get;private set;}
    public int ValidationCalls {get;private set;}
    public string IdentitySha256
    {
        get {IdentityReads++;throw new CatalogBoundaryReached("catalog_identity_boundary");}
    }
    public void ValidateResultContent(NewConfiguredNpcReadResult value)
    {ValidationCalls++;throw new CatalogBoundaryReached("catalog_validation_boundary");}
}
