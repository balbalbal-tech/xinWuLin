using System.Collections.ObjectModel;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Presentation-only, exact GS itemCatalog -> Unity item/model/hand binding.
// Source: server/data/unity_items.json (existing export); never infer a model
// from a weapon class, item name, sprite icon or a similar resource filename.
internal sealed record CombatTestWeaponAppearance(int Genre, int Detail, int Particular,
    string Name, uint UnityItem, uint Model, int HandType, string Resource)
{
    // Only these three exact source rows are added for the verified Body2 actor.
    internal bool RequiresFemaleBody => CombatTestEquipmentAppearance.RequiresFemaleBody(UnityItem);
    internal string Path => "res://assets/characters/" + Resource + ".gltf";
    // Original PlayerController 918..932 assigns the same model to both parts for handType3.
    internal bool HasNoHandheldModel => HandType == 0 && Model == 0 && Resource.Length == 0;
    private static readonly IReadOnlyList<string> NoSockets=Array.Empty<string>();
    private static readonly IReadOnlyList<string> Left=Array.AsReadOnly(new[]{"$zuoshou"});
    private static readonly IReadOnlyList<string> Right=Array.AsReadOnly(new[]{"$youshou"});
    private static readonly IReadOnlyList<string> Both=Array.AsReadOnly(new[]{"$youshou","$zuoshou"});
    internal IReadOnlyList<string> SourceSockets => HandType switch { 0 when HasNoHandheldModel=>NoSockets,1=>Left,2=>Right,3=>Both,_=>throw new InvalidDataException("unverified_weapon_hand") };
    internal string SourceSocket => SourceSockets.Count==1?SourceSockets[0]:throw new InvalidDataException(SourceSockets.Count==0?"weapon_has_no_source_socket":"weapon_has_two_source_sockets");
    internal string Identity => $"gs:{Genre}/{Detail}/{Particular}:unity:{UnityItem}:model:{Model}:hand:{HandType}";
}
// Separate NEW display descriptor: never an original item/Unity mapping.
internal sealed record CombatTestWeaponFallbackDisplay(EquipmentFallbackDisplay Profile,int SourceWeaponType,string SourceSha256)
{
    internal string Path=>"res://assets/characters/"+Profile.Resource+".gltf";
    internal string Identity=>"NEW-fallback:"+Profile.Key+":"+SourceWeaponType+":"+CombatTestEquipmentDisplayFallbacks.Catalog.Sha256;
    internal IReadOnlyList<string> SourceSockets=>Profile.HandType switch
    {1=>Array.AsReadOnly(new[]{"$zuoshou"}),2=>Array.AsReadOnly(new[]{"$youshou"}),3=>Array.AsReadOnly(new[]{"$youshou","$zuoshou"}),_=>throw new InvalidDataException("equipment_fallback_hand")};
}
internal static class CombatTestEquipmentAppearance
{
    // Runtime configuration, not inventory or skill admission. Legacy named
    // fields remain compatibility wrappers; new rows need no new C# field.
    internal const string DefinitionSha256 = "9cbbf51137b482dd6b2370831b7755440975b4a208a3657e2a8dad30ea392878";
    internal const string WeaponSourceSha256 = "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    // DefinitionSha256 is the original snapshot pin retained for existing const consumers.
    internal static string LoadedDefinitionSha256 => Catalog.Value.Sha256;
    private const string ResourceName = "Jianxia2.Client.EquipmentAppearance.v1.json";
    private static readonly HashSet<string> ReservedSymbols = new(StringComparer.Ordinal)
    { "Definition", "Definitions", "ByUnity", "ByGs", "Find", "FindByUnity", "Registered", "RequiresFemaleBody", "TestSuffix", "NewDisplayLabel", "DisplayName", "Description", "DefinitionSha256", "WeaponSourceSha256" };
    private static readonly Lazy<AppearanceCatalog> Catalog = new(LoadCatalog);
    internal static readonly CombatTestWeaponAppearance Blade = Required("Blade");
    internal static readonly CombatTestWeaponAppearance Staff = Required("Staff");
    internal static readonly CombatTestWeaponAppearance OriginalSword = Required("OriginalSword");
    internal static readonly CombatTestWeaponAppearance OriginalBlade = Required("OriginalBlade");
    internal static readonly CombatTestWeaponAppearance OriginalStaff = Required("OriginalStaff");
    internal static readonly CombatTestWeaponAppearance IronSpear = Required("IronSpear");
    internal static readonly CombatTestWeaponAppearance BambooBow = Required("BambooBow");
    internal static readonly CombatTestWeaponAppearance WaterFireStick = Required("WaterFireStick");
    internal static readonly CombatTestWeaponAppearance JudgePen = Required("JudgePen");
    internal static readonly CombatTestWeaponAppearance WillowDualBlade = Required("WillowDualBlade");
    internal static readonly CombatTestWeaponAppearance FlyingFishHand = Required("FlyingFishHand");
    internal static readonly CombatTestWeaponAppearance WillowDart = Required("WillowDart");
    internal static readonly CombatTestWeaponAppearance BlackIronClaw = Required("BlackIronClaw");
    internal static readonly CombatTestWeaponAppearance NoviceDagger = Required("NoviceDagger");
    internal static readonly CombatTestWeaponAppearance JadeMelodyQin = Required("JadeMelodyQin");
    internal static readonly CombatTestWeaponAppearance ShortFlute = Required("ShortFlute");
    internal static readonly CombatTestWeaponAppearance WhiteFeather = Required("WhiteFeather");
    private readonly record struct Definition(CombatTestWeaponAppearance Value, bool FemaleBody, bool CombatTest, bool TestSuffix, bool NewDisplayLabel);
    private sealed record AppearanceCatalog(string Sha256, IReadOnlyDictionary<string, Definition> Symbols,
        IReadOnlyDictionary<uint, Definition> Unity, IReadOnlyDictionary<(int Genre, int Detail, int Particular), Definition> Gs);
    private static IReadOnlyDictionary<uint, Definition> ByUnity => Catalog.Value.Unity;
    private static IReadOnlyDictionary<(int Genre, int Detail, int Particular), Definition> ByGs => Catalog.Value.Gs;
    private static CombatTestWeaponAppearance Required(string symbol) => Catalog.Value.Symbols.TryGetValue(symbol, out var d)
        ? d.Value : throw new InvalidDataException("equipment_legacy_symbol_missing:" + symbol);
    private static AppearanceCatalog LoadCatalog()
    {
        using var input = typeof(CombatTestEquipmentAppearance).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("equipment_resource_missing");
        using var bytes = new MemoryStream();
        var buffer = new byte[4096]; int count;
        while ((count = input.Read(buffer, 0, buffer.Length)) != 0)
        {
            if (bytes.Length + count > 1048576) throw new InvalidDataException("equipment_resource_budget");
            bytes.Write(buffer, 0, count);
        }
        return ParseCatalog(bytes.ToArray());
    }
    private static AppearanceCatalog ParseCatalog(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 1048576) throw new InvalidDataException("equipment_resource_budget");
        // Parse the same immutable bytes that supply the runtime digest.
        bytes = (byte[])bytes.Clone();
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(bytes, new System.Text.Json.JsonDocumentOptions { MaxDepth = 8 });
            var root = doc.RootElement; Shape(root, "schemaVersion", "source", "weapons");
            if (Integer(root, "schemaVersion") != 1) throw BadConfiguration("schema");
            var source = root.GetProperty("source"); Shape(source, "baselineCommit", "weaponSourceSha256", "attribution");
            if (!Hex(Text(source, "baselineCommit"), 40) || Text(source, "weaponSourceSha256") != WeaponSourceSha256 ||
                string.IsNullOrWhiteSpace(Text(source, "attribution"))) throw BadConfiguration("source");
            var rows = root.GetProperty("weapons");
            if (rows.ValueKind != System.Text.Json.JsonValueKind.Array || rows.GetArrayLength() is < 1 or > 4096) throw BadConfiguration("rows");
            var symbols = new Dictionary<string, Definition>(StringComparer.Ordinal);
            var unity = new Dictionary<uint, Definition>();
            var gs = new Dictionary<(int, int, int), Definition>(); var allGs = new HashSet<(int, int, int)>();
            foreach (var row in rows.EnumerateArray())
            {
                Shape(row, "symbol", "genre", "detail", "particular", "name", "unityItem", "model", "handType", "resource",
                    "requiresFemaleBody", "combatTestLookup", "displayTestSuffix", "newDisplayLabel");
                string symbol = Text(row, "symbol"), name = Text(row, "name"), resource = Text(row, "resource");
                if (!System.Text.RegularExpressions.Regex.IsMatch(symbol, @"\A[A-Z][A-Za-z0-9]*\z", System.Text.RegularExpressions.RegexOptions.CultureInvariant) ||
                    ReservedSymbols.Contains(symbol)) throw BadConfiguration("symbol");
                int genre = Integer(row, "genre"), detail = Integer(row, "detail"), particular = Integer(row, "particular"),
                    item = Integer(row, "unityItem"), model = Integer(row, "model"), hand = Integer(row, "handType");
                if (genre != 0 || detail > 14 || particular == 0 || item == 0 || name.Length == 0 || name.Any(c => c < 32)) throw BadConfiguration("identity");
                if (hand == 0 ? model != 0 || resource.Length != 0 : hand is not (1 or 2 or 3) || model == 0 ||
                    !System.Text.RegularExpressions.Regex.IsMatch(resource, @"\Awea_[a-z0-9_]+\z", System.Text.RegularExpressions.RegexOptions.CultureInvariant))
                    throw BadConfiguration("model_contract");
                var value = new CombatTestWeaponAppearance(genre, detail, particular, name, (uint)item, (uint)model, hand, resource);
                var definition = new Definition(value, Boolean(row, "requiresFemaleBody"), Boolean(row, "combatTestLookup"), Boolean(row, "displayTestSuffix"), Boolean(row, "newDisplayLabel"));
                if (!symbols.TryAdd(symbol, definition) || !unity.TryAdd((uint)item, definition) || !allGs.Add((genre, detail, particular))) throw BadConfiguration("duplicate_identity");
                if (definition.CombatTest) gs.Add((genre, detail, particular), definition);
            }
            return new(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant(),
                new ReadOnlyDictionary<string, Definition>(symbols), new ReadOnlyDictionary<uint, Definition>(unity),
                new ReadOnlyDictionary<(int, int, int), Definition>(gs));
        }
        catch (Exception error) when (error is System.Text.Json.JsonException or InvalidOperationException or FormatException or OverflowException)
        { throw new InvalidDataException("equipment_configuration_structure", error); }
    }
    private static void Shape(System.Text.Json.JsonElement value, params string[] names)
    {
        if (value.ValueKind != System.Text.Json.JsonValueKind.Object) throw BadConfiguration("object");
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var p in value.EnumerateObject()) if (!expected.Remove(p.Name)) throw BadConfiguration("unknown_or_duplicate_field");
        if (expected.Count != 0) throw BadConfiguration("missing_field");
    }
    private static string Text(System.Text.Json.JsonElement value, string key) => value.GetProperty(key).GetString() ?? throw BadConfiguration("null_string");
    private static int Integer(System.Text.Json.JsonElement value, string key)
    { var p = value.GetProperty(key); if (!p.TryGetInt32(out int result) || result < 0) throw BadConfiguration("integer"); return result; }
    private static bool Boolean(System.Text.Json.JsonElement value, string key) => value.GetProperty(key).GetBoolean();
    private static bool Hex(string value, int count) => value.Length == count && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static InvalidDataException BadConfiguration(string reason) => new("equipment_configuration_" + reason);
    private sealed record CosmeticAlias(CombatTestEquipmentVisualAlias Source, CombatTestWeaponAppearance Value);
    private static readonly Lazy<IReadOnlyDictionary<uint, CosmeticAlias>> CosmeticAliases = new(LoadCosmeticAliases);
    private static IReadOnlyDictionary<uint, CosmeticAlias> LoadCosmeticAliases()
    {
        CombatTestEquipmentVisualAliases.ValidateRegisteredTypes(ByUnity.Keys);
        var result = new Dictionary<uint, CosmeticAlias>();
        foreach (var source in CombatTestEquipmentVisualAliases.Entries)
        {
            // A direct original registration only: never resolve a donor through another alias.
            if (source.SourceSha256 != WeaponSourceSha256 || !ByUnity.TryGetValue(source.DonorUnityItem, out var donor) || !donor.CombatTest ||
                donor.Value.Genre != source.DonorGenre || donor.Value.Detail != source.DonorDetail || donor.Value.Particular != source.DonorParticular ||
                donor.Value.Name != source.DonorName || donor.Value.Model != source.DonorModel || donor.Value.HandType != source.DonorHandType ||
                donor.Value.Resource != source.DonorResource || source.Detail != donor.Value.Detail ||
                Jianxia2.Client.World.SourceEquippedLocomotion.ThirdClass(source.DonorUnityItem) != source.DonorThirdClass ||
                Catalog.Value.Symbols.Values.Any(d => (d.Value.Genre,d.Value.Detail,d.Value.Particular)==(source.Genre,source.Detail,source.Particular)) ||
                ConfiguredWeaponDefinitions.FindSource(source.Genre,source.Detail,source.Particular) is not null)
                throw new InvalidDataException("combat_test_cosmetic_alias_donor_or_identity");
            foreach (int body in source.SupportedBodies)
            {
                if (donor.FemaleBody && body != 2 ||
                    Jianxia2.Client.World.SourceEquippedLocomotion.Select(body,source.DonorThirdClass,false).SourceClip.Length == 0 ||
                    Jianxia2.Client.World.SourceEquippedLocomotion.Select(body,source.DonorThirdClass,true).SourceClip.Length == 0 ||
                    Jianxia2.Client.World.SourceEquippedLocomotion.Select(body,source.DonorThirdClass,true,true).SourceClip.Length == 0)
                    throw new InvalidDataException("combat_test_cosmetic_alias_body_capability");
            }
            var value = donor.Value with { Genre=source.Genre,Detail=source.Detail,Particular=source.Particular,Name=source.Name,UnityItem=source.PresentationType };
            if (!result.TryAdd(source.PresentationType,new(source,value))) throw new InvalidDataException("combat_test_cosmetic_alias_duplicate");
        }
        return new ReadOnlyDictionary<uint, CosmeticAlias>(result);
    }
    private static bool IsCosmeticType(uint type) => type is >= CombatTestEquipmentVisualAliases.MinimumPresentationType and <= CombatTestEquipmentVisualAliases.MaximumPresentationType;
    private static bool RegisteredCosmeticAlias(CombatTestWeaponAppearance value) =>
        IsCosmeticType(value.UnityItem) && CosmeticAliases.Value.TryGetValue(value.UnityItem,out var alias) && alias.Value == value;
    private static CombatTestWeaponAppearance? FindCosmeticSource(int genre,int detail,int particular) =>
        CosmeticAliases.Value.Values.SingleOrDefault(a => a.Value.Genre==genre && a.Value.Detail==detail && a.Value.Particular==particular)?.Value;
    internal static bool SupportsCosmeticBody(CombatTestWeaponAppearance value,int body) =>
        !IsCosmeticType(value.UnityItem) || CosmeticAliases.Value.TryGetValue(value.UnityItem,out var alias) && alias.Value == value && alias.Source.SupportedBodies.Contains(body);
    internal static uint LocomotionItem(CombatTestWeaponAppearance? value) => value is null ? 0u :
        IsCosmeticType(value.UnityItem) && CosmeticAliases.Value.TryGetValue(value.UnityItem,out var alias) && alias.Value == value ? alias.Source.DonorUnityItem : value.UnityItem;
    internal static CombatTestWeaponAppearance? FindByUnity(uint itemType) => ByUnity.TryGetValue(itemType, out var d) ? d.Value : ConfiguredWeaponAppearance.FindByUnity(itemType);
    internal static bool RequiresFemaleBody(uint itemType) => ByUnity.TryGetValue(itemType, out var d) && d.FemaleBody;
    internal static bool Registered(CombatTestWeaponAppearance value) => value is not null && (ByUnity.TryGetValue(value.UnityItem, out var d) && d.Value == value || ConfiguredWeaponAppearance.Registered(value) || RegisteredCosmeticAlias(value));
    private static bool TestSuffix(CombatTestWeaponAppearance value) => ByUnity.TryGetValue(value.UnityItem, out var d) && d.Value == value && d.TestSuffix;
    private static bool NewDisplayLabel(CombatTestWeaponAppearance value) => ByUnity.TryGetValue(value.UnityItem, out var d) && d.Value == value && d.NewDisplayLabel || ConfiguredWeaponAppearance.Registered(value) || RegisteredCosmeticAlias(value);

    internal static CombatTestWeaponAppearance? Find(CombatTestItemSnapshot? item)
    {
        if(item is not { Genre:0, AllowedEquipmentSlot:2, Quantity:1 } || item.SourceCatalogSha256 != WeaponSourceSha256)
            return null;
        var binding = ByGs.TryGetValue((item.Genre, item.Detail, item.Particular), out var definition) ? definition.Value : ConfiguredWeaponAppearance.FindSource(item.Genre,item.Detail,item.Particular) ?? FindCosmeticSource(item.Genre,item.Detail,item.Particular);
        return binding is not null && item.Name == binding.Name && item.WeaponType == binding.Detail ? binding : null;
    }
    private static readonly Lazy<IReadOnlyDictionary<int,CombatTestWeaponFallbackDisplay>> DisplayFallbacks=new(LoadDisplayFallbacks);
    private static IReadOnlyDictionary<int,CombatTestWeaponFallbackDisplay> LoadDisplayFallbacks()=>ValidateDisplayFallbacks(CombatTestEquipmentDisplayFallbacks.Catalog);
    internal static IReadOnlyDictionary<int,CombatTestWeaponFallbackDisplay> ValidateDisplayFallbacks(EquipmentFallbackCatalog catalog)
    {
        var result=new Dictionary<int,CombatTestWeaponFallbackDisplay>();
        foreach(var profile in catalog.Displays)
        {
            // Evidence is a registered resource, not a new association to any source tuple.
            if(!ByUnity.TryGetValue(profile.ResourceEvidenceUnityItem,out var evidence)||!evidence.CombatTest||
                evidence.Value.Detail!=profile.SourceWeaponType||evidence.Value.Model!=profile.Model||evidence.Value.HandType!=profile.HandType||
                evidence.Value.Resource!=profile.Resource||evidence.FemaleBody&&profile.SupportedBodies.Any(b=>b!=2))
                throw new InvalidDataException("equipment_fallback_resource_evidence");
            foreach(int body in profile.SupportedBodies)
            {
                var motion=catalog.Motions.Single(m=>m.SourceWeaponType==profile.SourceWeaponType&&m.Body==body);
                // Separate explicit NEW type policy. Never derive class from a model, hand or detail+1.
                if(!ByUnity.TryGetValue(motion.ActionEvidenceUnityItem,out var action)||!action.CombatTest||
                    action.Value.Detail!=motion.SourceWeaponType||action.FemaleBody&&body!=2||
                    Jianxia2.Client.World.SourceEquippedLocomotion.ThirdClass(motion.ActionEvidenceUnityItem)!=motion.ThirdClass||
                    Jianxia2.Client.World.SourceEquippedLocomotion.Select(body,motion.ThirdClass,false).SourceClip.Length==0||
                    Jianxia2.Client.World.SourceEquippedLocomotion.Select(body,motion.ThirdClass,true).SourceClip.Length==0||
                    Jianxia2.Client.World.SourceEquippedLocomotion.Select(body,motion.ThirdClass,true,true).SourceClip.Length==0)
                    throw new InvalidDataException("equipment_fallback_motion_evidence");
            }
            result.Add(profile.SourceWeaponType,new(profile,profile.SourceWeaponType,catalog.SourceSha256));
        }
        return new ReadOnlyDictionary<int,CombatTestWeaponFallbackDisplay>(result);
    }
    internal static CombatTestWeaponFallbackDisplay? FallbackDisplay(CombatTestItemSnapshot? item)
    {
        if(item is not{Genre:0,AllowedEquipmentSlot:2,Quantity:1}||item.SourceCatalogSha256!=WeaponSourceSha256||
            item.WeaponType!=item.Detail)return null;
        // A malformed or unloadable known mapping must never silently become a fallback.
        if(ByGs.ContainsKey((item.Genre,item.Detail,item.Particular))||
            ConfiguredWeaponDefinitions.FindSource(item.Genre,item.Detail,item.Particular) is not null||
            CombatTestEquipmentVisualAliases.FindSource(item.Genre,item.Detail,item.Particular) is not null)return null;
        return DisplayFallbacks.Value.GetValueOrDefault(item.WeaponType);
    }
    internal static bool RegisteredFallback(CombatTestWeaponFallbackDisplay value,int sourceWeaponType)=>
        value.SourceWeaponType==sourceWeaponType&&value.SourceSha256==WeaponSourceSha256&&
        DisplayFallbacks.Value.TryGetValue(sourceWeaponType,out var registered)&&registered==value;
    internal static int FallbackMotionClass(CombatTestWeaponFallbackDisplay value,int sourceWeaponType,int body)
    {
        if(!RegisteredFallback(value,sourceWeaponType)||!value.Profile.SupportedBodies.Contains(body))throw new InvalidDataException("equipment_fallback_body_or_type");
        return CombatTestEquipmentDisplayFallbacks.Catalog.Motions.Single(m=>m.SourceWeaponType==sourceWeaponType&&m.Body==body).ThirdClass;
    }
    internal static string DisplayName(CombatTestItemSnapshot item) => Find(item) is { } found && TestSuffix(found) ? item.Name + " [外观测试]" : item.Name;
    internal static string Description(CombatTestItemSnapshot item)
    {
        if(Find(item) is { HasNoHandheldModel:true })
            return "原配置无手持模型，仍占武器槽；服务器确认装备后清除旧手持模型，空手普通攻击仍需先卸下武器";
        if(Find(item) is { } exact)
            return $"{(NewDisplayLabel(exact)?"NEW 外观测试武器":"原GS显示字段等价桥")}；原模型 {exact.Resource}，原{(exact.HandType==3?"双":exact.HandType==1?"左":"右")}手挂点\n服务器确认装备后刷新场景角色；卸下恢复。背包角色预览未接入";
        if(FallbackDisplay(item) is{} fallback)
            return $"原武器外观未知；NEW 临时同类展示 {fallback.Profile.Resource}，仅已支持体型。源装备类型与数值不变；不代表原配模型或原版动作";
        if(CombatTestClothingAppearance.Find(item) is not null)
            return "原蓝鲸皮甲：男体型原衣片 mod_m1_1030_2；服务器确认后刷新，女性保留基础衣片";
        if(item.Genre != 0) return "";
        if(item.AllowedEquipmentSlot == 5) return "该饰品没有已验证的角色模型，保留基础外观";
        return item.AllowedEquipmentSlot == 2
            ? "原武器外观尚未对应；装备时不显示武器，避免沿用上一把模型"
            : "原衣帽部件尚未对应；保留基础衣帽外观，不使用替代部件";
    }
}

internal sealed record CombatTestEquipmentBinding(long Authentication, long View, uint Character,
    int Generation, string Session, string MapEpoch, int GsMap, int ClientMap);
internal sealed record CombatTestEquipmentFrame(CombatTestEquipmentBinding Binding, long Revision,
    long ActorRevision, long PlayerRevision, IReadOnlyList<CombatTestItemSnapshot> Equipped,
    CombatTestWeaponAppearance? Weapon, string Diagnostic)
{ internal CombatTestClothingBinding? UpperBody {get;init;} internal CombatTestWeaponFallbackDisplay? FallbackDisplay {get;init;} }

// Holds an immutable admitted equipment projection even while map geometry is
// loading. Requests carry captured context; a late reply cannot bind a new view.
internal sealed class CombatTestEquipmentProjection
{
    private CombatTestEquipmentBinding? _binding;
    internal CombatTestEquipmentFrame? Frame { get; private set; }
    internal string Diagnostic { get; private set; } = "inactive";
    internal static bool ValidBinding(CombatTestEquipmentBinding? b) => b is not null && b.Authentication > 0 && b.View > 0 &&
        b.Character > 0 && b.Generation > 0 && !string.IsNullOrEmpty(b.Session) && !string.IsNullOrEmpty(b.MapEpoch) &&
        (b.GsMap,b.ClientMap) is (100,10025) or (105,10008);
    internal bool Bind(CombatTestEquipmentBinding binding)
    {
        if(!ValidBinding(binding)){Retire();return Reject("invalid_equipment_view_binding");}
        if(_binding == binding)return true;
        Retire();_binding=binding;Diagnostic="awaiting_equipment_snapshot";return true;
    }
    internal void Retire(){_binding=null;Frame=null;Diagnostic="inactive";}
    private bool Reject(string reason){Diagnostic=reason;return false;}
    internal bool TryApply(CombatTestEquipmentBinding captured, CombatTestState? state, bool saved)
    {
        if(!saved)return Reject("unsaved_equipment_snapshot");
        if(_binding is null || captured != _binding)return Reject("retired_or_mismatched_equipment_binding");
        if(state is null || !CombatTestItemGate.ValidInventory(state) || state.CharacterId != _binding.Character ||
            state.Generation != _binding.Generation || state.Map != _binding.GsMap || state.Revision < 0 ||
            state.ActorRevision < 1 || state.PlayerRevision < 1)return Reject("invalid_equipment_snapshot");
        var equipped = state.Items.Where(i=>i.EquipmentSlot>0).OrderBy(i=>i.EquipmentSlot).ToArray();
        var weapon = equipped.SingleOrDefault(i=>i.EquipmentSlot==2);
        if(state.EquippedWeaponType != (weapon?.WeaponType ?? -1) || weapon is not null &&
            (weapon.Genre != 0 || weapon.Detail is <0 or >14 || weapon.WeaponType != weapon.Detail))
            return Reject("equipment_weapon_type_conflict");
        if(Frame is { } old)
        {
            if(state.Revision < old.Revision || state.ActorRevision < old.ActorRevision || state.PlayerRevision < old.PlayerRevision)
                return Reject("equipment_revision_regression");
            if((state.Revision == old.Revision || state.PlayerRevision == old.PlayerRevision) && !equipped.SequenceEqual(old.Equipped))
                return Reject("equipment_same_revision_conflict");
        }
        var exact=CombatTestEquipmentAppearance.Find(weapon);
        var fallback=exact is null?CombatTestEquipmentAppearance.FallbackDisplay(weapon):null;
        string diagnostic=weapon is null?"unarmed":exact is null?"unmapped_weapon:"+$"{weapon.Genre}/{weapon.Detail}/{weapon.Particular}":exact.HasNoHandheldModel?"exact_weapon_without_hand_model:"+exact.UnityItem:"exact_weapon:"+exact.Resource;
        if(fallback is not null)diagnostic+=";NEW_temporary_display:"+fallback.Profile.Key;
        if(equipped.Any(i=>i.EquipmentSlot is 1 or 3 or 4 && CombatTestClothingAppearance.Find(i) is null))diagnostic+=";unmapped_clothing_using_base";
        Frame = new(_binding,state.Revision,state.ActorRevision,state.PlayerRevision,
            new ReadOnlyCollection<CombatTestItemSnapshot>(equipped),exact,diagnostic)
        {FallbackDisplay=fallback,UpperBody=CombatTestClothingAppearance.Find(equipped.SingleOrDefault(i=>i.EquipmentSlot==1))};
        Diagnostic=diagnostic;return true;
    }
}
