internal static class FrozenInputs
{
    public const int SourceCount = 260;
    public const int LinkedCount = 67;
    public const int ChainedCount = 1;
    public const int ResetCount = 8;
    public static readonly IReadOnlyDictionary<string, string> Sha256 = new Dictionary<string, string>
    {
        ["source_scenarios.json.gz"] = "a987ac1519982c4bbeda2432b292964fdd6e47212b71a8ded4b552ce607fe4e0",
        ["linked_scenarios.json.gz"] = "817f5a130c280f5b7cdd57d9a3073df836a0f1a4956b7e8aa0b3d52bbdebf729",
        ["chained_scenarios.json.gz"] = "f943786069063c840bfb9f4f03acc1f28e18ee12e6e6ac75dc74739a276c1655",
        ["reset_scenarios.json.gz"] = "91a9a1399d9c5aa706c4126adcac667a787a06d8e24c9d5f70898165f5e37515",
    };
    public static readonly IReadOnlyDictionary<string, string> JsonSha256 = new Dictionary<string, string>
    {
        ["source_scenarios.json.gz"] = "a6ce216871c49072a71a468ab1550fab303b1022b10d85683e7cc0bda3445f3f",
        ["linked_scenarios.json.gz"] = "790768aaf227a1db2e7bd3f3feaa2f390311144eeb3e6ebbe98652de508600ff",
        ["chained_scenarios.json.gz"] = "a70c1668aa65e4beeff8a8063b9ae33ec52036aafd455150da9f915a26749de7",
        ["reset_scenarios.json.gz"] = "1d3061d5b999787d57a1d2c70e97fd5f2b4f038c9ea5065004589f897bbb0871",
    };
}
