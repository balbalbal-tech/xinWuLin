using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Shared.ConfiguredWorld;

public sealed record NewQuest487SourceContact(uint EntityId,uint SpawnId,uint PrototypeId,uint MapId,string Name,string SourceRecordSha256,double X,double Y,double Z);
public sealed record NewQuest487SourceCheque(byte Type,ulong Amount,bool Extra,double Chance);
public sealed record NewQuest487SourceItem(uint TypeId,uint Count,uint Career,uint Gender,bool Extra,bool Binding,double Chance);

[Flags]
public enum NewQuest487Unresolved
{
    None=0, TalkConditionProducer=1, Item34501StackAndCapacity=2, RuntimeGoldDomain=4,
    AtomicTaskAndRewardReceipt=8, NewSaveDeployment=16, LiveMapContactClosure=32, SourceRewardChanceAndExtraSemantics=64
}

/// <summary>Finite source plan, not eligibility, a capability, an active quest, or a reward receipt.</summary>
public sealed class NewQuest487SourcePlan
{
    public const uint QuestId=487;
    public string CatalogDecodedSha256=>NewConfiguredNpcSourceCatalog.DecodedSha256;
    public bool RuntimeAdmissionAllowed=>false;
    public bool NewSaveOnly=>true;
    public NewQuest487Unresolved Unresolved=>NewQuest487Unresolved.TalkConditionProducer|NewQuest487Unresolved.Item34501StackAndCapacity|
        NewQuest487Unresolved.RuntimeGoldDomain|NewQuest487Unresolved.AtomicTaskAndRewardReceipt|NewQuest487Unresolved.NewSaveDeployment|NewQuest487Unresolved.LiveMapContactClosure|NewQuest487Unresolved.SourceRewardChanceAndExtraSemantics;
    public string Title{get;}
    public int MinimumLevel{get;}
    public uint CareerMask{get;}
    public NewQuest487SourceContact Publisher{get;}
    public NewQuest487SourceContact Verifier{get;}
    public uint ConditionType{get;}
    public ulong ConditionCount{get;}
    public ImmutableArray<uint> ConditionIds{get;}
    public ImmutableArray<uint> ConditionArgs{get;}
    public ImmutableArray<NewQuest487SourceCheque> Cheques{get;}
    public ImmutableArray<NewQuest487SourceItem> Items{get;}
    // Preserve every other source flag/field for future semantic review, without exposing a mutable JsonDocument.
    public string SourceFieldsJson{get;}

    private NewQuest487SourcePlan(JsonElement q,string title,NewQuest487SourceContact publisher,NewQuest487SourceContact verifier)
    {
        Title=title;Publisher=publisher;Verifier=verifier;MinimumLevel=q.GetProperty("questReqMinLv").GetInt32();CareerMask=U(q,"questReqCareer");
        var condition=q.GetProperty("questConditions")[0];ConditionType=U(condition,"conditionType");ConditionCount=condition.GetProperty("conditionNum").GetUInt64();
        ConditionIds=condition.GetProperty("conditionIds").EnumerateArray().Select(x=>x.GetUInt32()).ToImmutableArray();
        ConditionArgs=condition.GetProperty("conditionArgs").EnumerateArray().Select(x=>x.GetUInt32()).ToImmutableArray();
        Cheques=q.GetProperty("questRewardCheques").EnumerateArray().Select(x=>new NewQuest487SourceCheque(x.GetProperty("chequeType").GetByte(),x.GetProperty("chequeValue").GetUInt64(),x.GetProperty("isExtra").GetBoolean(),x.GetProperty("chance").GetDouble())).ToImmutableArray();
        Items=q.GetProperty("questRewardItems").EnumerateArray().Select(x=>new NewQuest487SourceItem(U(x,"itemTypeID"),U(x,"itemCount"),U(x,"reqCareer"),U(x,"reqGender"),x.GetProperty("isExtra").GetBoolean(),x.GetProperty("isBinding").GetBoolean(),x.GetProperty("chance").GetDouble())).ToImmutableArray();
        SourceFieldsJson=q.GetRawText();
    }

    // The exact existing decoded catalog bytes are required. A caller-authored subset or a claimed hash is not accepted.
    // Snapshot before hashing/parsing: callers cannot race mutable input into a different definition.
    public static NewQuest487SourcePlan Compile(ReadOnlyMemory<byte> decodedNpcCatalog)
    {
        if(decodedNpcCatalog.Length is <1 or >12*1024*1024)throw Bad("catalog_budget");
        byte[] owned=decodedNpcCatalog.ToArray();
        if(Convert.ToHexString(SHA256.HashData(owned)).ToLowerInvariant()!=NewConfiguredNpcSourceCatalog.DecodedSha256)throw Bad("catalog_identity");
        using var doc=JsonDocument.Parse(owned,new JsonDocumentOptions{MaxDepth=24});
        var matches=doc.RootElement.GetProperty("npcs").EnumerateArray()
            .SelectMany(n=>n.GetProperty("choices").EnumerateArray().Where(c=>c.GetProperty("kind").GetString()=="Quest"&&U(c,"sourceId")==QuestId).Select(c=>(Npc:n,Choice:c))).ToArray();
        if(matches.Length!=2)throw Bad("exact_role_count");
        var pub=matches.Single(x=>x.Choice.GetProperty("role").GetString()=="publisher");
        var ver=matches.Single(x=>x.Choice.GetProperty("role").GetString()=="verifier");
        var q=pub.Choice.GetProperty("sourceFields");
        if(q.GetRawText()!=ver.Choice.GetProperty("sourceFields").GetRawText()||U(q,"questTypeID")!=QuestId)throw Bad("role_source_mismatch");
        var plan=new NewQuest487SourcePlan(q,pub.Choice.GetProperty("label").GetString()!,Contact(pub.Npc),Contact(ver.Npc));
        if(plan.Title!="风云初现"||plan.MinimumLevel!=10||plan.CareerMask!=0||q.GetProperty("questReqQuests").ValueKind!=JsonValueKind.Null||
            plan.Publisher.EntityId!=100013588||plan.Publisher.SpawnId!=13588||plan.Publisher.PrototypeId!=1116||plan.Publisher.MapId!=2||
            plan.Verifier.EntityId!=100013675||plan.Verifier.SpawnId!=13675||plan.Verifier.PrototypeId!=1188||plan.Verifier.MapId!=3||
            plan.ConditionType!=1||plan.ConditionCount!=1||!plan.ConditionIds.SequenceEqual(new uint[]{1188})||!plan.ConditionArgs.SequenceEqual(new uint[]{0,0})||
            !plan.Cheques.SequenceEqual(new[]{new NewQuest487SourceCheque(1,1240,false,0),new NewQuest487SourceCheque(11,1000,false,0)})||
            !plan.Items.SequenceEqual(new[]{new NewQuest487SourceItem(34501,99,0,0,false,false,0)}))throw Bad("finite_definition");
        return plan;
    }
    private static NewQuest487SourceContact Contact(JsonElement n)
    {var p=n.GetProperty("sourcePosition");return new(U(n,"entityId"),U(n,"spawnId"),U(n,"prototypeId"),U(n,"mapId"),n.GetProperty("name").GetString()!,n.GetProperty("sourceRecordSha256").GetString()!,p.GetProperty("x").GetDouble(),p.GetProperty("y").GetDouble(),p.GetProperty("z").GetDouble());}
    private static uint U(JsonElement value,string name)=>value.GetProperty(name).GetUInt32();
    private static InvalidDataException Bad(string reason)=>new("quest487_source_plan_"+reason);
}
