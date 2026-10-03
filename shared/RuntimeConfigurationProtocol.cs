namespace Jianxia2.Shared;
public sealed record ConfigurationFieldOrigin
{
    public string Table {get;init;}="";public uint Id {get;init;}public string Field {get;init;}="";public string Origin {get;init;}="NEW";
}
public sealed record RuntimeConfigurationProvenance
{
    public string ValueAuthority {get;init;}="";public string SourceCommit {get;init;}="";public string ConfigSha256 {get;init;}="";public string ManifestSha256 {get;init;}="";
    public string Verification {get;init;}="";public int ChangedFieldCount {get;init;}public bool FieldOriginsTruncated {get;init;}public List<ConfigurationFieldOrigin> FieldOrigins {get;init;}=[];
    public string Notice {get;init;}="";
}
