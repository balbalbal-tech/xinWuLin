using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Quest283Transactions;
internal sealed partial class CompatSuite
{
    // Trusted hooks, not client powers. Equal-valued owner replacements must not
    // silently release the exclusive publication hold around preserved histories.
    private static void ReplaceSkillIdentity(OnlineState state,uint player,string kind)
    {
        var s=state.ActiveSkills[player];var second=s.SecondLesson!;
        switch(kind)
        {
            case "travel-journal":state.AdventurePlayers[player].FactionTravel=Copy(state.AdventurePlayers[player].FactionTravel);break;
            case "travel-receipts":state.AdventurePlayers[player].FactionTravel!.Receipts=Copy(state.AdventurePlayers[player].FactionTravel!.Receipts);break;
            case "owners":state.ActiveSkills=new(state.ActiveSkills);break;
            case "owner":state.ActiveSkills[player]=Copy(s);break;
            case "learned":s.Learned=new(s.Learned);break;
            case "first-lesson":s.OrdinaryTraining=Copy(s.OrdinaryTraining);break;
            case "second-lesson":s.SecondLesson=Copy(second);break;
            case "second-receipt":second.Receipt=Copy(second.Receipt);break;
            case "whole":s.Whole=Copy(s.Whole);break;
            case "whole-casts":s.Whole!.Casts=Copy(s.Whole.Casts);break;
            case "lifecycle":s.Whole!.TargetLifecycle=Copy(s.Whole.TargetLifecycle);break;
            case "target":s.Target=Copy(s.Target);break;
            case "casts":s.Casts=new(s.Casts);break;
            case "events":s.Events=new(s.Events);break;
            case "prefix-player":second.PrefixPlayer=Copy(second.PrefixPlayer);break;
            case "prefix-actor":second.PrefixActor=Copy(second.PrefixActor);break;
            case "prefix-owner":second.PrefixOwner=Copy(second.PrefixOwner);break;
            case "combat-dictionary":state.CombatSkills=new(state.CombatSkills);break;
            default:throw new InvalidOperationException("unknown_identity_kind");
        }
    }
    private Task SkillIdentityFences()
    {
        foreach(var action in new[]{Quest283Action.Accept,Quest283Action.Finish})
        foreach(bool after in new[]{false,true})
        foreach(string kind in new[]{"owners","owner","learned","first-lesson","second-lesson","second-receipt","whole","whole-casts","lifecycle","target","casts","events","prefix-player","prefix-actor","prefix-owner","combat-dictionary","travel-journal","travel-receipts"})
        {
            if(action==Quest283Action.Accept&&kind.StartsWith("travel-",StringComparison.Ordinal))continue;
            string key="35-36-A-F/"+(action==Quest283Action.Accept?"BeforeA":"BeforeF");var state=Earned(key);
            string dir=Path.Combine(temporary,"skill-identity-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string file=Path.Combine(dir,"business-world.json");File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json));
            using var store=new BusinessStore(dir,Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(204).ToHashSet(),Catalog());var p=store.State.AdventurePlayers[id];var a=store.State.Gameplay.Actors[id];
            long at=Math.Max(Quest283SkillCompatibility.LatestQuestTime(p),Quest283SkillCompatibility.LatestCompatibleTime(store.State,id))+1000;
            var tx=new Quest283Transaction(store,(_,_)=>null,(_,_)=>action==Quest283Action.Finish&&!Catalog().CanContactXuanci(p.Position)?"contact_required":null,()=>true,new Clock(at));
            var request=new Quest283Request(Guid.NewGuid().ToString("N"),p.CharacterGeneration,a.Revision,p.Revision);var caller=new Quest283Caller(id,p.CharacterGeneration,store.State.Characters[id].Account,1);
            string before=Hash(store.State);byte[] disk=File.ReadAllBytes(file);long revision=p.Revision;int called=0;
            void Replace(){called++;ReplaceSkillIdentity(store.State,id,kind);Check(Hash(store.State)==before,"equal-value skill identity hook "+kind);}
            if(after)store.AfterWholeTransitionReplace=Replace;else store.BeforeReplace=Replace;
            var result=tx.Apply(caller,action,request);
            Check(called==1&&!result.Accepted&&p.Revision==revision&&Hash(store.State)==before,"skill identity prevents detached publication "+kind);
            if(after)
            {
                Check(result.Code=="quest283_cold_reload_required"&&store.WholeTransitionUnpublished&&!File.ReadAllBytes(file).SequenceEqual(disk),"after-replace skill identity preserves durable after "+kind);
                bool failed=false;try{store.Save();}catch(InvalidOperationException){failed=true;}Check(failed,"after-replace old memory cannot overwrite "+kind);
                string coldDir=dir+"-cold";Directory.CreateDirectory(coldDir);File.WriteAllBytes(Path.Combine(coldDir,"business-world.json"),File.ReadAllBytes(file));
                using var cold=new BusinessStore(coldDir,Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(204).ToHashSet(),Catalog());var repeat=new Quest283Transaction(cold,(_,_)=>null,(_,_)=>null,()=>true,new Clock(at));
                Check(repeat.Apply(caller,action,request) is{Accepted:true,WasReplay:true},"cold identity fault exact once replay "+kind);
            }
            else
            {
                Check(!store.WholeTransitionUnpublished&&!store.HasPreparedWholeHold&&File.ReadAllBytes(file).SequenceEqual(disk),"pre-replace skill identity keeps durable before "+kind);
                store.BeforeReplace=null;Check(tx.Apply(caller,action,request).Accepted,"fresh call binds new canonical skill identity "+kind);
            }
        }
        return Task.CompletedTask;
    }
}
