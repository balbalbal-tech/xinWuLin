using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Quest283Transactions;

internal sealed partial class AtomicSuite
{
    private static T Clone<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json),BusinessStore.Json)!;
    // Trusted test hooks replace canonical references with value-equal objects.
    // They are not client intents or operations an ordinary player can invoke.
    private static void ReplaceIdentity(Fixture f,string kind)
    {
        var state=f.Store.State;var player=f.Player;var actor=f.Actor;
        switch(kind)
        {
            case "state":typeof(BusinessStore).GetProperty("State",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(f.Store,Clone(state));break;
            case "gameplay":state.Gameplay=Clone(state.Gameplay);break;
            case "players":state.AdventurePlayers=new(state.AdventurePlayers);break;
            case "actors":state.Gameplay.Actors=new(state.Gameplay.Actors);break;
            case "player":state.AdventurePlayers[f.Id]=Clone(player);break;
            case "actor":state.Gameplay.Actors[f.Id]=Clone(actor);break;
            case "inventory":player.Inventory=Clone(player.Inventory);break;
            case "inventory-items":player.Inventory.Items=new(player.Inventory.Items);break;
            case "economy":actor.Economy=Clone(actor.Economy);break;
            case "skills":actor.Skills=new(actor.Skills);break;
            case "travel":actor.Travel=Clone(actor.Travel);break;
            case "growth":player.OrdinaryGrowth=Clone(player.OrdinaryGrowth);break;
            case "growth-receipts":player.OrdinaryGrowth!.Receipts=new(player.OrdinaryGrowth.Receipts);break;
            case "tasks":player.Tasks=new(player.Tasks);break;
            case "characters":state.Characters=new(state.Characters);break;
            case "character":state.Characters[f.Id]=Clone(state.Characters[f.Id]);break;
            case "accounts":state.Accounts=new(state.Accounts);break;
            case "account":state.Accounts[f.Caller.Account]=Clone(state.Accounts[f.Caller.Account]);break;
            default:throw new InvalidOperationException("unknown_identity_test");
        }
    }
    private void IdentityFences()
    {
        foreach(var action in new[]{Quest283Action.Accept,Quest283Action.Finish})
        foreach(bool after in new[]{false,true})
        foreach(string kind in new[]{"player","actor","state","gameplay","players","actors","inventory","inventory-items","economy","skills","travel","growth","growth-receipts","tasks","characters","character","accounts","account"})
        {
            using var f=new Fixture(checkpoints,"earned-level9");
            if(action==Quest283Action.Finish)Check(f.Apply(Quest283Action.Accept,f.Request("identity-setup")).Accepted,"identity setup acceptance");
            var request=f.Request("identity-replacement");string before=f.Live;byte[] disk=f.Disk;
            var oldPlayer=f.Player;var oldActor=f.Actor;long oldRevision=oldPlayer.Revision;long oldActorRevision=oldActor.Revision;
            int hooks=0;
            void Replace(){hooks++;ReplaceIdentity(f,kind);Check(f.Live==before,"replacement deliberately value-equal "+kind);}
            if(after)f.Store.AfterWholeTransitionReplace=Replace;else f.Store.BeforeReplace=Replace;
            var result=f.Apply(action,request);
            if(result.Accepted)Console.WriteLine("COUNTEREXAMPLE identity="+kind+" action="+action+" afterReplace="+after+" returnedSuccess=true canonicalPlayerRevisionStayedBefore="+(f.Player.Revision==oldRevision)+" heldPlayerRevisionChanged="+(oldPlayer.Revision!=oldRevision)+" canonicalActorRevisionChanged="+(f.Actor.Revision!=oldActorRevision)+" coldRequired="+f.Service.Faulted);
            Check(hooks==1&&!result.Accepted,"identity-changing handoff cannot report success "+action+"/"+after+"/"+kind);
            Check(f.Live==before&&oldPlayer.Revision==oldRevision&&oldActor.Revision==oldActorRevision,"no publication into detached held objects "+kind);
            if(after)
            {
                Check(result.Code=="quest283_cold_reload_required"&&f.Service.Faulted&&f.Store.WholeTransitionUnpublished&&!f.Disk.SequenceEqual(disk),"post-replace identity mismatch remains cold-only "+kind);
                bool denied=false;try{f.Store.Save();}catch(InvalidOperationException){denied=true;}Check(denied,"identity mismatch cannot overwrite durable after");
                string coldPath=Path.Combine(f.DirectoryPath,"identity-cold");Directory.CreateDirectory(coldPath);File.WriteAllBytes(Path.Combine(coldPath,"business-world.json"),f.Disk);
                using var cold=new BusinessStore(coldPath);var service=new Quest283Transaction(cold,(_,_)=>null,(_,_)=>null,()=>true,f.Clock);
                Check(service.Apply(f.Caller,action,request) is{Accepted:true,WasReplay:true},"identity fault cold replay exactly once");
            }
            else
            {
                Check(!f.Service.Faulted&&!f.Store.HasPreparedWholeHold&&f.Disk.SequenceEqual(disk),"pre-replace identity denial leaves durable before "+kind);
                f.Store.BeforeReplace=null;
                Check(f.Apply(action,request).Accepted,"fresh synchronous call binds current canonical identities "+kind);
            }
        }
        using(var aggregate=new Fixture(checkpoints,"earned282-level1"))
        {
            var request=aggregate.Request("aggregate-reentry");Quest283Result? nested=null;
            aggregate.Store.HasUnpublishedDurableSnapshot=()=>{aggregate.Store.HasUnpublishedDurableSnapshot=null;nested=aggregate.Apply(Quest283Action.Accept,request);return false;};
            Check(aggregate.Apply(Quest283Action.Accept,request).Accepted&&nested?.Code=="quest283_reentry","aggregate saved-state callback also guarded against reentry");
        }
    }
}
