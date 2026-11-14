using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
static class Program
{
    static string Id(char c)=>new(c,32);
    static void Need(bool value,string label){if(!value)throw new Exception(label);Console.WriteLine(label);}
    static void Reject(Action action,string label){try{action();}catch(InvalidDataException){Need(true,label);return;}throw new Exception(label);}
    static void Main()
    {
        var p=AdventureInitialPolicy.NewPlayer(7,DateTimeOffset.UnixEpoch,1011,"male");
        var intent=new OrdinaryRestCreationIntent(OrdinaryRestCreationPolicy.Id,1,OrdinaryRestCreationPolicy.Sha256);
        var creation=new StoredAdventureCreation{Account="owner",NonceSha256=new string('a',64),Name="player",CharacterId=7,CharacterGeneration=1,AppearanceId=1011,Gender="male",PolicyId=p.PolicyId,PolicySha256=p.PolicySha256,CreatedUtc=p.CreatedUtc,
            RequestSha256=OrdinaryRestCreationPolicy.RequestDigest("player",1011,"male",p.PolicyId,p.PolicyVersion,intent)};
        OrdinaryRestCreationPolicy.BindFresh(p,creation,intent);
        p.Inventory.NextInstanceId=2;
        var state=new OnlineState();state.AdventurePlayers.Add(7,p);state.AdventureCreations.Add("owner:nonce",creation);
        var craft=new StoredCraftReceipt{RequestId=Id('b'),Generation=1,RecipeId=2,ExpectedActorRevision=1,ExpectedPlayerRevision=1,StartedUnixMs=1000,DueUnixMs=4000,ExecutionEpoch=Id('e'),OwnerSession=5,StartPosition=p.Position,Status="completed",TerminalUnixMs=4000,TerminalActorRevision=3,TerminalPlayerRevision=3,ItemInstanceId=1};
        p.OrdinaryCrafting=new(){Version=3,PolicyId=OrdinaryRestModel.Policy,OriginalCreationPolicySha256=p.PolicySha256,Generation=1,AdoptionActorRevision=1,AdoptionPlayerRevision=1,Stamina=90,Receipts=[craft],RestReceipts=[]};p.Revision=3;
        OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,3);Need(true,"actual completed craft projection accepts fresh empty v3 rest history");
        var observation=new RestObservation(7,1,3,3,90,"5",Id('f'),OrdinaryCraftingRestHistory.Position(p.Position),5000,1000,true,true,true,true);
        var start=OrdinaryRestModel.Start(3,[],new(Id('c'),Id('c'),7,1,3,3),observation);Need(start.Accepted,"pure start proposal");
        p.OrdinaryCrafting.RestReceipts=[start.Record!];p.Revision=4;
        OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,4);Need(true,"persisted pending projection conserves debit");
        long reserve=OrdinaryCraftingRestHistory.ReserveBytes(state);
        // Serialization bound only: the wide record is deliberately an upper-bound
        // shape, not an authorized/valid terminal transaction.
        var widest=start.Record! with{Status="cancelled",Reason="rest_revision_interrupted",Credit=20,StaminaAtTerminal=100,
            TerminalActorRevision=long.MaxValue,TerminalPlayerRevision=long.MaxValue,TerminalUtcMs=long.MaxValue,TerminalMonotonicMs=long.MaxValue,
            Cancel=new(Id('f'),Id('f'),uint.MaxValue,int.MaxValue,long.MaxValue,long.MaxValue),CancelHash=new string('f',64)};
        long beforeNested=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json).Length;
        p.OrdinaryCrafting.RestReceipts=[widest];
        long nestedDelta=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json).Length-beforeNested;
        p.OrdinaryCrafting.RestReceipts=[start.Record!];
        long isolatedDelta=JsonSerializer.SerializeToUtf8Bytes(widest,BusinessStore.Json).Length-JsonSerializer.SerializeToUtf8Bytes(start.Record,BusinessStore.Json).Length;
        Need(isolatedDelta+64<nestedDelta+64,"isolated wide-record bound omits persisted outer indentation");
        Need(reserve>=nestedDelta+64,"new reserve covers actual DTO nesting wide-record delta and root allowance");
        var complete=OrdinaryRestModel.Advance(start.Record!,observation with{ActorRevision=4,PlayerRevision=4,UtcMs=15000,MonotonicMs=11000});
        long delta=JsonSerializer.SerializeToUtf8Bytes(complete.Record,BusinessStore.Json).Length-JsonSerializer.SerializeToUtf8Bytes(start.Record,BusinessStore.Json).Length;
        Need(reserve>=delta+64,"derived pending reserve covers completed receipt plus root digits");
        p.OrdinaryCrafting.RestReceipts=[complete.Record!];p.OrdinaryCrafting.Stamina=complete.NextStamina;p.Revision=5;
        OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,5);Need(complete.NextStamina==100,"actual craft then rest projection credits exact cap10");
        Reject(()=>OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,4),"terminal beyond actual actor revision rejected");
        var original=p.RestCreation;p.RestCreation=original! with{NonceSha256=new string('d',64)};
        Reject(()=>OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,5),"unpaired fresh marker rejected");p.RestCreation=original;
        var wire=JsonSerializer.Serialize(start.Record);Need(JsonSerializer.Deserialize<RestRecord>(wire)==start.Record,"required record roundtrip");
        try{JsonSerializer.Deserialize<RestRecord>(wire.Replace("\"Cancel\":null,",""));throw new Exception("missing cancel accepted");}catch(JsonException){Need(true,"required nullable cancel cannot be omitted");}
        var secondCraft=new StoredCraftReceipt{RequestId=Id('d'),Generation=1,RecipeId=2,ExpectedActorRevision=5,ExpectedPlayerRevision=5,StartedUnixMs=16000,DueUnixMs=19000,ExecutionEpoch=Id('e'),OwnerSession=5,StartPosition=p.Position,Status="completed",TerminalUnixMs=19000,TerminalActorRevision=7,TerminalPlayerRevision=7,ItemInstanceId=2};
        p.Inventory.NextInstanceId=3;p.OrdinaryCrafting.Receipts.Add(secondCraft);p.OrdinaryCrafting.Stamina=90;p.Revision=8;
        var next=OrdinaryRestModel.Start(3,[complete.Record!],new(Id('a'),Id('a'),7,1,7,7),observation with{ActorRevision=7,PlayerRevision=7,UtcMs=20000,MonotonicMs=16000});
        Need(next.Accepted,"next pending proposal after new debit");
        p.OrdinaryCrafting.RestReceipts=[complete.Record!,next.Record!];OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,8);Need(true,"ordered terminal then pending accepts");
        p.OrdinaryCrafting.RestReceipts=[next.Record!,complete.Record!];Reject(()=>OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,8),"hidden non-final pending rejected without sorting");
        p.OrdinaryCrafting.Receipts.Remove(secondCraft);p.OrdinaryCrafting.Stamina=100;p.Revision=5;
        p.OrdinaryCrafting.RestReceipts=null;Reject(()=>OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,5),"v3 missing history rejected");
        p.RestCreation=null;creation.RestCreation=null;creation.RequestSha256=AdventureInitialPolicy.RequestDigest("player",1011,"male");p.OrdinaryCrafting.Version=2;p.OrdinaryCrafting.PolicyId=OrdinaryCraftingPolicy.Id;p.OrdinaryCrafting.Stamina=90;
        OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,5);Need(true,"legacy v2 exact resource rule preserved");
        p.OrdinaryCrafting.RestReceipts=[];Reject(()=>OrdinaryCraftingRestHistory.ValidateResourceHistory(state,p,5),"v2 cannot acquire rest branch");
    }
}
