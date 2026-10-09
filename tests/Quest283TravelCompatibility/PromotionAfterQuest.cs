using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    private async Task PromotionAfterQuest()
    {
        byte[] cold;long at;await using(var f=New("promotion-after-quest"))
        {
            await f.Host.StartAsync();Wire w=await f.Login();try
            {
                await Ready(w);var p=f.Host.Store.State.AdventurePlayers[id];Check(p.NoviceHunting!.Combat is null,"real basic-only earned input has no prior promotion");
                await f.WalkNpc(w,"yesou");Check((await Quest(f,w,Quest283Action.Accept)).Result.Accepted,"actual basic-only accepts283");
                w=await Travel(f,w,true);await f.WalkNpc(w,"xuan-ci");var finished=await Quest(f,w,Quest283Action.Finish);Check(finished.Result.Accepted,"complete283 before first live skill promotion");
                string retained=Hash(p.Quest283);w=await Travel(f,w,false);
                int rabbit=p.NoviceHunting.Rabbits.First(r=>r.Hp==50).Id;
                var hunt=(await w.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State!;await f.Walk(w,hunt.Targets.Single(t=>t.TargetId==rabbit).Position);
                for(int n=0;n<4;n++)
                {
                    hunt=(await w.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State!;f.Clock.Advance(700);
                    var hit=(await w.Call(NoviceHuntingOp.Attack,new NoviceHuntingAttackRequest{Session=hunt.Session,ExpectedRevision=hunt.Revision,TargetId=rabbit,TargetGeneration=1})).Json<NoviceHuntingReply>();Check(hit.Accepted,"real post283 basic prep "+hit.Code);
                }
                while(p.NoviceHunting.Rabbits.Single(r=>r.Id==rabbit).Hp>0)
                {Check(p.CombatResources!.Gas>0,"finite actual gas available for post283 source death");await StartActualCast(f,w,rabbit);await SettleActualCast(f,w);}
                var combat=p.NoviceHunting.Combat!;
                Check(combat.PrefixPlayer.Quest283?.Completion is not null&&Hash(combat.PrefixPlayer.Quest283)==retained&&Hash(p.Quest283)==retained,"first promotion captures and preserves genuine finished quest");
                Check(combat.Receipts.Any(r=>r.Target.LocalId==rabbit&&r.Source is not null&&r.Death is not null),"real source-bearing skill death after283 completion");
                BusinessStore.Validate(f.Host.Store.State);cold=f.Disk;at=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
                foreach(string mutation in new[]{"prefix-owner","prefix-quest","source-receipt","owner-generation"})
                {
                    var copy=Copy(f.Host.Store.State);var cp=copy.AdventurePlayers[id];var c=cp.NoviceHunting!.Combat!;
                    switch(mutation)
                    {
                        case "prefix-owner":c.PrefixOwner.CharacterId++;c.PrefixOwnerSha256=Hash(c.PrefixOwner);break;
                        case "prefix-quest":c.PrefixPlayer.Quest283=null;c.PrefixPlayerSha256=Hash(c.PrefixPlayer);break;
                        case "source-receipt":c.Receipts.RemoveAt(c.Receipts.Count-1);break;
                        case "owner-generation":cp.Quest283!.Completion=Quest283Policy.Receipt(cp.Quest283.Completion!.Data with{Request=cp.Quest283.Completion.Data.Request with{Generation=2}});break;
                    }
                    ColdReject(copy,"post283-live-promotion-"+mutation);
                }
            }finally{await w.DisposeAsync();}
        }
        await using var restarted=New("promotion-after-quest-cold",cold,at);await restarted.Host.StartAsync();await using var login=await restarted.Login();await Ready(login);
        Check(restarted.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Combat!.PrefixPlayer.Quest283?.Completion is not null,"bounded recursive historical cold validation succeeds");
    }
}
