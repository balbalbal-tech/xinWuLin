namespace Jianxia2.BusinessHost;

public enum SourceItemInitializerParticipation { ListedCommonTemplateLoader, ListedDifferentLoader, NotListedInThisInitializer }
public sealed record SourceItemInitializerCall(int Order,string SourcePath,uint LiteralAddress,uint CallAddress,uint LoaderAddress);
public sealed record SourceDropItemInitializerCandidate(SourceDropItemCandidate Candidate,
    SourceItemInitializerParticipation Participation,IReadOnlyList<SourceItemInitializerCall> Calls)
{
    public bool RuntimeEnabled => false;
}
public sealed record SourceDropItemInitializerRow(SourceDropItemReference ExactReference,
    IReadOnlyList<SourceDropItemInitializerCandidate> Candidates);
public sealed record SourceDropItemInitializerEvidence(SourceMonsterDropItemReferenceQuery ExactQuery,
    IReadOnlyList<SourceDropItemInitializerRow> Rows)
{
    public bool RuntimeEnabled => false;
    public string UnsupportedReason => "initializer_path_participation_only_not_load_success_native_winner_or_item_admission";
    public string UnlistedMeaning => "no_literal_path_call_in_0x78a040_not_proof_of_universal_exclusion";
}

/// <summary>Annotates every exact source candidate; does not filter, rank or pick a native row.</summary>
public static class SourceDropItemInitializerReader
{
    public const string EvidenceRevision="5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string DerivedElfSha256="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
    public const uint InitializerAddress=0x78a040;
    public const uint CommonLoaderAddress=0x78a288;
    public static IReadOnlyList<SourceItemInitializerCall> Calls {get;}=Array.AsReadOnly(new SourceItemInitializerCall[]
    {
        new(0,"settings/item/book.txt",0x13eee62,0x78a05a,0x78a288),
        new(1,"settings/item/cloth.txt",0x13eee7a,0x78a06d,0x78a288),
        new(2,"settings/item/cap.txt",0x13eee93,0x78a080,0x78a288),
        new(3,"settings/item/weapon.txt",0x13eeeaa,0x78a093,0x78a288),
        new(4,"settings/item/shoe.txt",0x13eeec4,0x78a0a6,0x78a288),
        new(5,"settings/item/horse.txt",0x13eeedc,0x78a0b9,0x78a288),
        new(6,"settings/item/usable.txt",0x13eeef5,0x78a0cc,0x78a288),
        new(7,"settings/item/other.txt",0x13eef0f,0x78a0df,0x78a288),
        new(8,"settings/item/stone.txt",0x13eef28,0x78a0f2,0x78a288),
        new(9,"settings/item/ring.txt",0x13eef41,0x78a105,0x78a288),
        new(10,"settings/item/fu.txt",0x13eef59,0x78a118,0x78a288),
        new(11,"settings/item/quest.txt",0x13eef6f,0x78a12b,0x78a288),
        new(12,"settings/item/jue.txt",0x13eef88,0x78a13e,0x78a288),
        new(13,"settings/item/gu_matrix.txt",0x13eef9f,0x78a151,0x78a288),
        new(14,"settings/item/gu_insect.txt",0x13eefbc,0x78a164,0x78a288),
        new(15,"settings/item/pet_book.txt",0x13eefd9,0x78a177,0x78a288),
        new(16,"settings/item/cixiu.txt",0x13eeff5,0x78a18a,0x78a288),
        new(17,"settings/item/pet.txt",0x13ef00e,0x78a19d,0x78a288),
        new(18,"settings/item/cape.txt",0x13ef025,0x78a1b0,0x78a288),
        new(19,"settings/item/foot.txt",0x13ef03d,0x78a1c3,0x78a288),
        new(20,"settings/item/badge.txt",0x13ef055,0x78a1d6,0x78a288),
        new(21,"settings/item/gem.txt",0x13ef06e,0x78a1e9,0x78a288),
        new(22,"settings/item/surface.txt",0x13ef085,0x78a1fc,0x78c11e),
        new(23,"settings/item/skill_app.txt",0x13ef0a0,0x78a20f,0x78a288),
        new(24,"settings/item/gang_tokens.txt",0x13ef0c0,0x78a222,0x78a288),
        new(25,"settings/item/ornament.txt",0x13ef0df,0x78a235,0x78a288),
        new(26,"settings/item/armory.txt",0x13ef0fb,0x78a248,0x78a288),
        new(27,"settings/item/plate_item.txt",0x13ef115,0x78a25b,0x78a288),
        new(28,"settings/item/activity_item.txt",0x13ef138,0x78a26e,0x78a288),
        new(29,"settings/item/left_pearl.txt",0x13ef159,0x78a281,0x78a288),
    });
    public static SourceDropItemInitializerEvidence ReadInitializerEvidence(this SourceMonsterDropItemReferenceQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var rows=query.Rows.Select(row=>new SourceDropItemInitializerRow(row,Array.AsReadOnly(row.Candidates.Select(candidate=>
        {
            var calls=Array.AsReadOnly(Calls.Where(c=>string.Equals(c.SourcePath,candidate.SourcePath,StringComparison.Ordinal)).ToArray());
            var participation=calls.Count==0?SourceItemInitializerParticipation.NotListedInThisInitializer:
                calls.All(c=>c.LoaderAddress==CommonLoaderAddress)?SourceItemInitializerParticipation.ListedCommonTemplateLoader:
                SourceItemInitializerParticipation.ListedDifferentLoader;
            return new SourceDropItemInitializerCandidate(candidate,participation,calls);
        }).ToArray()))).ToArray();
        return new(query,Array.AsReadOnly(rows));
    }
}
