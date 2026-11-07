using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW reconstruction against published CombatTest protocol. Shape and bounds
// are presentation admission only; connection ownership and current revisions
// must still be checked by the controller before a state or result is applied.
internal static class CombatTestEnvelope
{
    private static readonly JsonSerializerOptions StrictOptions=new(WireJson.Options){NumberHandling=System.Text.Json.Serialization.JsonNumberHandling.Strict};
    private const long MaximumRevision = 1_000_000_000;
    private static bool Text(string? s,int maximum=256,bool empty=true) => s is not null && s.Length <= maximum && (empty || s.Length > 0);
    private static bool Hex(string? s,int count) => s is not null && s.Length == count && s.All(char.IsAsciiHexDigit);
    private static bool Revision(long n,bool zero=false) => n >= (zero?0:1) && n <= MaximumRevision;
    private static bool Resource(int n,int max) => max is >=0 and <=1_000_000_000 && n >=0 && n <=max;
    private static bool Object(JsonElement element,string fields) => AdventureEnvelope.Object(element,fields.Split(' '));
    private static bool Array(JsonElement element,string fields,int limit)
    {
        if(element.ValueKind!=JsonValueKind.Array || element.GetArrayLength()>limit)return false;
        foreach(var value in element.EnumerateArray())if(!Object(value,fields))return false;
        return true;
    }
    private const string StateFields = "policyId characterId generation actorRevision playerRevision revision enabled npcKey menuToken menuExpiresUnixMs level potential nextLevelExperience hp maxHp mana maxMana stamina maxStamina map skillPage skillPageCount learnedSkillCount skillCatalogSha256 learnedSkillsSha256 skills menu items equippedWeaponType inventoryFreeCells inventoryWeight inventoryMaximumWeight itemCatalogSha256 combat combatManaCost combatStaminaCost combatCooldownMs";
    private const string SkillFields = "skillId name faction route level maxLevel type classification executable executionKind visualCoverage unavailableCode sourceClientSkillId iconKey weaponRequirement cooldownMs";
    private const string MenuFields = "action label enabled code";
    private const string ItemFields = "instanceId generation genre detail particular name quantity maximumStack weight requiredLevel bagCell equipmentSlot allowedEquipmentSlot weaponType canEquip canUnequip canUse unavailableCode hpRestorePercent manaRestorePercent cooldownUntilUnixMs sourceCatalogSha256";
    private const string CombatFields = "policyId epoch rulesSha256 sourceCatalogSha256 gsMap clientMap serverTimeMs cooldownUntilMs lastEventId monsters events differences";
    private const string MonsterFields = "entityId generation revision templateKey sourceKey name modelResource position level hp maxHp lifecycle";
    private const string EventFields = "eventId operationId kind skillId skillLevel targetId targetGeneration damage hpBefore hpAfter playerHpBefore playerHpAfter manaBefore manaAfter serverTimeMs";
    internal static bool TryReply(Packet packet,out CombatTestReply reply)
    {
        if(!TryTransportReply(packet,out reply)||(reply.State is{} state&&!Valid(state,reply.SkillsDetached)))return false;
        if(reply.WorldSync is not{} metadata)return true;
        return reply.State is{} full&&CombatTestWorldSyncCodec.ValidMetadata(metadata)&&
            metadata.Inventory.Mode=="snapshot"&&metadata.Monsters.Mode=="snapshot"&&
            metadata.Inventory.Count==full.Items.Count&&metadata.Monsters.Count==(full.Combat?.Monsters.Count??0)&&
            metadata.Inventory.Hash==CombatTestWorldSyncCodec.InventoryHash(full)&&metadata.Monsters.Hash==CombatTestWorldSyncCodec.MonsterHash(full);
    }
    internal static bool TryTransportReply(Packet packet,out CombatTestReply reply)
    {
        reply=null!;
        if(packet.Opcode!=CombatTestOp.Reply || packet.Payload.Length>65531)return false;
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload,new JsonDocumentOptions{MaxDepth=16});var root=doc.RootElement;
            bool hasDetached=root.TryGetProperty("skillsDetached",out var detached);
            if(hasDetached&&detached.ValueKind is not (JsonValueKind.True or JsonValueKind.False))return false;
            bool hasWorld=root.TryGetProperty("worldSync",out var world);
            if(hasWorld && (!Object(world,"version inventory monsters") ||
                !Object(world.GetProperty("inventory"),"mode hash count") || !Object(world.GetProperty("monsters"),"mode hash count") ||
                System.Text.Encoding.UTF8.GetByteCount(world.GetRawText())>CombatTestWorldSyncCodec.MaximumMetadataBytes))return false;
            if(!Object(root,"version requestId requestOpcode accepted saved wasReplay code state"+(hasDetached?" skillsDetached":"")+(hasWorld?" worldSync":"")))return false;
            var state=root.GetProperty("state");
            if(state.ValueKind!=JsonValueKind.Null)
            {
                bool hasReach=state.TryGetProperty("combatApproachReach",out var reach);
                if(hasReach&&(reach.ValueKind!=JsonValueKind.Number||!reach.TryGetDouble(out double n)||!CombatTestApproachReachContract.Valid(n)))return false;
                bool hasDirectory=state.TryGetProperty("equipmentDirectory",out var directory);
                if(hasDirectory&&(!CombatTestEquipmentDirectoryView.ValidJson(directory)))return false;
                if(!Object(state,StateFields+(hasDirectory?" equipmentDirectory":"")+(hasReach?" combatApproachReach":""))||!Array(state.GetProperty("skills"),SkillFields,CombatTestContract.PageSize)||
                    !Array(state.GetProperty("menu"),MenuFields,TownActions.Length+2+ConfiguredEquipmentGrantAction.MaximumSelections+ConfiguredConsumableGrantAction.MaximumSelections)||!Array(state.GetProperty("items"),ItemFields,512))return false;
                var combat=state.GetProperty("combat");
                if(combat.ValueKind!=JsonValueKind.Null)
                {
                    bool hasDeployment=combat.TryGetProperty("deploymentId",out var deployment);
                    if(hasDeployment&&(deployment.ValueKind!=JsonValueKind.String||!CombatTestDeployment.Known(deployment.GetString())))return false;
                    if(!Object(combat,CombatFields+(hasDeployment?" deploymentId":""))||
                        !Array(combat.GetProperty("monsters"),MonsterFields,CombatTestDeployment.Count(hasDeployment?deployment.GetString():null))||
                        !Array(combat.GetProperty("events"),EventFields,hasDeployment&&CombatTestDeployment.IsField(deployment.GetString())?CombatTestDeployment.FieldEventTail:128))return false;
                    foreach(var monster in combat.GetProperty("monsters").EnumerateArray())
                    {
                        var position=monster.GetProperty("position");
                        if(!Object(position,"x y z")||position.EnumerateObject().Any(p=>!p.Value.TryGetSingle(out float n)||!float.IsFinite(n)))return false;
                    }
                }
            }
            var parsed=JsonSerializer.Deserialize<CombatTestReply>(packet.Payload,StrictOptions);
            if(parsed is null||!CombatTestApproachReachContract.ValidReply(parsed)||!Hex(parsed.RequestId,32)||parsed.RequestOpcode is not(CombatTestOp.StateRequest or CombatTestOp.Open or CombatTestOp.Command)||
                !Text(parsed.Code))return false;
            // Accepted/null or Accepted/unsaved is retained as a matched result
            // so the controller can enter recovery rather than invent success.
            reply=parsed;return true;
        }
        catch(Exception e) when(e is JsonException or InvalidOperationException or FormatException or OverflowException or ArgumentException){return false;}
    }
    // Header-only attribution of an otherwise malformed response never admits
    // data. It only bounds recovery to the exact outstanding request.
    internal static bool MatchesIdentity(Packet packet,string id,ushort opcode)
    {
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload,new JsonDocumentOptions{MaxDepth=16});var root=doc.RootElement;
            return root.ValueKind==JsonValueKind.Object&&root.EnumerateObject().Count(x=>x.Name=="requestId")==1&&
                root.EnumerateObject().Count(x=>x.Name=="requestOpcode")==1&&root.GetProperty("requestId").GetString()==id&&root.GetProperty("requestOpcode").GetUInt16()==opcode;
        }
        catch(Exception e) when(e is JsonException or InvalidOperationException or FormatException or KeyNotFoundException or OverflowException){return false;}
    }
    internal static bool Valid(CombatTestState? state,bool detached=false)
    {
        if(state is not {} s ||!CombatTestApproachReachContract.Valid(s.CombatApproachReach)||s.EquipmentDirectory is{} directory&&(s.Map!=100||s.MenuToken is not{Length:32}||!CombatTestEquipmentDirectoryContract.ValidPage(directory))||s.PolicyId!=CombatTestContract.Policy||!s.Enabled||s.CharacterId==0||s.Generation<=0||
            !Revision(s.ActorRevision)||!Revision(s.PlayerRevision)||!Revision(s.Revision,true)||s.NpcKey!=CombatTestContract.NpcKey||
            s.MenuToken is null||s.MenuToken.Length!=0&&!Hex(s.MenuToken,32)||s.MenuExpiresUnixMs<0||
            (s.MenuToken.Length==0)!=(s.MenuExpiresUnixMs==0)||s.Level is <1 or >60||s.Potential<0||s.NextLevelExperience<0||
            !Resource(s.Hp,s.MaxHp)||s.MaxHp==0||!Resource(s.Mana,s.MaxMana)||!Resource(s.Stamina,s.MaxStamina)||
            s.Map is not(100 or 105)||s.LearnedSkillCount<0||s.LearnedSkillCount>(detached?CombatTestSkillSyncCodec.MaximumCount:4096)||s.SkillPageCount!=(detached?1:Math.Max(1,(s.LearnedSkillCount+CombatTestContract.PageSizeFor(s.Combat?.DeploymentId)-1)/CombatTestContract.PageSizeFor(s.Combat?.DeploymentId)))||
            s.SkillPage<0||s.SkillPage>=s.SkillPageCount||!Hex(s.SkillCatalogSha256,64)||!Hex(s.LearnedSkillsSha256,64)||
            s.Skills is null||s.Skills.Count!=(detached?0:Math.Min(CombatTestContract.PageSizeFor(s.Combat?.DeploymentId),Math.Max(0,s.LearnedSkillCount-s.SkillPage*CombatTestContract.PageSizeFor(s.Combat?.DeploymentId))))||
            s.Skills.Any(x=>!Skill(x))||s.Skills.Select(x=>x.SkillId).Distinct().Count()!=s.Skills.Count||
            s.Menu is null||s.Menu.Any(m=>m is null||!Text(m.Label,256,false)||!Text(m.Code))||
            !ValidMenuActions(s.Menu.Select(m=>m.Action).ToArray(),s.Map)||
            s.Items is null||s.Items.Count>512||s.Items.Any(i=>!Item(i))||s.Items.Select(i=>i.InstanceId).Distinct().Count()!=s.Items.Count||
            s.EquippedWeaponType is <-1 or >14||s.InventoryFreeCells is <0 or >512||s.InventoryWeight<0||s.InventoryMaximumWeight<0||
            s.InventoryWeight>s.InventoryMaximumWeight||!Hex(s.ItemCatalogSha256,64)||s.CombatManaCost<0||s.CombatStaminaCost<0||s.CombatCooldownMs<0)return false;
        if(s.Map==105&&s.Combat is null)return false;
        return s.Combat is null||Combat(s.Combat,s.Map);
    }
    internal static readonly string[] TownActions=["level-60","learn-all-skills","grant-equipment","grant-potions","grant-appearance-weapons","grant-configured-equipment","travel-out"];
    internal static bool IsTownAction(string? action)=>action is not null&&((action is "enable-source-primary-v1" or "grant-basic-source-weapons"||TownActions.Contains(action,StringComparer.Ordinal))||ConfiguredEquipmentGrantAction.TryParse(action,out _,out _,out _)||ConfiguredConsumableGrantAction.TryParse(action,out _,out _,out _));
    private static bool ValidMenuActions(string[] actions,int map)
    {
        var unique=actions.ToHashSet(StringComparer.Ordinal);
        if(unique.Count!=actions.Length)return false;
        if(map!=100)return actions.Length==FieldActions.Length&&unique.SetEquals(FieldActions);
        return actions.Length>=TownActions.Length&&actions.Length<=TownActions.Length+2+ConfiguredEquipmentGrantAction.MaximumSelections+ConfiguredConsumableGrantAction.MaximumSelections&&
            TownActions.All(unique.Contains)&&actions.All(IsTownAction)&&
            actions.Count(a=>ConfiguredEquipmentGrantAction.TryParse(a,out _,out _,out _))<=ConfiguredEquipmentGrantAction.MaximumSelections&&
            actions.Count(a=>ConfiguredConsumableGrantAction.TryParse(a,out _,out _,out _))<=ConfiguredConsumableGrantAction.MaximumSelections;
    }
    private static readonly string[] FieldActions=["travel-return","reset-monsters"];
    private static bool Skill(CombatTestSkillSnapshot? s) => s is not null&&s.SkillId>0&&Text(s.Name,256,false)&&s.Faction>=0&&s.Route>=0&&
        s.Level>0&&s.MaxLevel>=s.Level&&s.MaxLevel<=10000&&s.Type>=0&&Text(s.Classification)&&Text(s.ExecutionKind,128,false)&&
        Text(s.VisualCoverage,128,false)&&Text(s.UnavailableCode)&&s.SourceClientSkillId is null or >0&&
        (s.IconKey is null||Text(s.IconKey,256,false))&&s.WeaponRequirement>=-1&&s.CooldownMs is null or >=0;
    private static bool Item(CombatTestItemSnapshot? i) => i is not null&&i.InstanceId>0&&i.Generation>0&&i.Genre>=0&&i.Detail>=0&&i.Particular>=0&&
        Text(i.Name,256,false)&&i.Quantity>0&&i.MaximumStack>=i.Quantity&&i.MaximumStack<=10000&&i.Weight>=0&&i.RequiredLevel>=0&&
        i.BagCell is >=-1 and <512&&i.EquipmentSlot is >=0 and <=5&&i.AllowedEquipmentSlot is >=0 and <=5&&i.WeaponType is >=-1 and <=14&&
        Text(i.UnavailableCode)&&i.HpRestorePercent is >=0 and <=100&&i.ManaRestorePercent is >=0 and <=100&&i.CooldownUntilUnixMs>=0&&Hex(i.SourceCatalogSha256,64);
    private static bool Combat(CombatTestCombatSnapshot c,int map)
    {
        if(c.PolicyId!="new-source-monster-single-impact-five-models-v2"||!CombatTestDeployment.Known(c.DeploymentId)||!Hex(c.Epoch,32)||!Hex(c.RulesSha256,64)||!Hex(c.SourceCatalogSha256,64)||
            c.GsMap!=map||c.ClientMap!=(map==100?10025:10008)||c.ServerTimeMs<0||c.CooldownUntilMs<0||c.LastEventId<0||
            !Text(c.Differences,4096,false)||c.Monsters is null||c.Monsters.Count!=(map==100?0:CombatTestDeployment.Count(c.DeploymentId))||c.Events is null||c.Events.Count>(CombatTestDeployment.IsField(c.DeploymentId)?CombatTestDeployment.FieldEventTail:128)||
            c.Monsters.Any(m=>m is null||!CombatTestDeployment.TryBinding(c.DeploymentId,m.EntityId,out var template,out var source,out var model)||
                m.TemplateKey!=template||m.SourceKey!=source||m.ModelResource!=model||m.Generation<=0||!Revision(m.Revision)||!Text(m.TemplateKey,256,false)||
                !Text(m.SourceKey,64,false)||!Text(m.Name,256,false)||!Text(m.ModelResource,64,false)||!m.Position.IsFinite||m.Level<0||
                !Resource(m.Hp,m.MaxHp)||m.MaxHp==0||m.Lifecycle!=(m.Hp==0?"dead":"alive"))||
            c.Monsters.Select(m=>m.EntityId).Distinct().Count()!=c.Monsters.Count)return false;
        long previous=0;
        foreach(var e in c.Events)
        {
            if(e is null||e.EventId<=0||e.EventId>c.LastEventId||previous>0&&e.EventId!=previous+1||!Hex(e.OperationId,32)||
                !Text(e.Kind,128,false)||e.SkillId<0||e.SkillLevel<0||e.TargetId<=0||e.TargetGeneration<=0||e.Damage<0||
                e.HpBefore<0||e.HpAfter<0||e.PlayerHpBefore<0||e.PlayerHpAfter<0||e.ManaBefore<0||e.ManaAfter<0||e.ServerTimeMs<0)return false;
            if(e.Kind=="Respawn")
            {
                // A system respawn is only a canonical snapshot change. It is
                // never admitted as a cast, hurt, death, number, or skill FX.
                if(!CombatTestDeployment.IsField(c.DeploymentId) ||
                    !CombatTestDeployment.TryBinding(c.DeploymentId,e.TargetId,out _,out _,out _) ||
                    e.SkillId!=0 || e.SkillLevel!=0 || e.Damage!=0 || e.TargetGeneration<2 ||
                    e.HpBefore!=0 || e.HpAfter<=0 || e.PlayerHpBefore!=e.PlayerHpAfter || e.ManaBefore!=e.ManaAfter)
                    return false;
                var target=c.Monsters.SingleOrDefault(m=>m.EntityId==e.TargetId);
                if(map==105 && (target is null || e.TargetGeneration>target.Generation || e.HpAfter!=target.MaxHp))return false;
            }
            else if(e.HpBefore<e.HpAfter)return false;
            previous=e.EventId;
        }
        return true;
    }
}
