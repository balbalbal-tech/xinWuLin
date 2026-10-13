// Independent source fixture identities received after pre-production oracle freeze.
internal static class FrozenInputs
{
    public const int SourceCount = 355, LinkedCount = 84, ChainedCount = 2, ResetCount = 8;
    public static readonly IReadOnlyDictionary<string, string> Sha256 = new Dictionary<string, string>
    {
        ["source_scenarios.json"] = "fb2b1e115f745d9ae3e27b5536dbc0663ceb6bc31cd93fe46f0000ddb5cb84d2",
        ["linked_scenarios.json"] = "ace7efd8f8f99ec39f3bcc5f7774a85e9593cde1466fa34def52d8325a5372c7",
        ["chained_scenarios.json"] = "2ed35c89ff14d57af53f8b5fd7977e67e91bb4a4aebc2e0e7abebba61bf0af76",
        ["reset_scenarios.json"] = "73f8fa5a344278d3f9665a4932b1de23acfbdcf6b8fc4a546934730a1d4a5b53",
    };
    // Wire identities are transport pins; Sha256 above remains the original decoded freeze.
    public static readonly IReadOnlyDictionary<string, (long Bytes, string Sha256, int DecodedBytes)> Gzip =
        new Dictionary<string, (long, string, int)>
    {
        ["linked_scenarios.json"] = (61030, "5c9971b872d41e3ad594a84d58f792999002e189088890c38aa8d65b5653e9d2", 4389084),
        ["source_scenarios.json"] = (114890, "5c8c3b010ad05be548c922653e34b175c9a0c4cac997ee2f72a4fa2827c79f12", 9182128),
    };
}
