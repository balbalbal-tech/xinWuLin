using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal static class TrainingHostChecks
{
    internal static async Task<int> Run(string data,string maps,string directory)
    {
        int assertions=0;
        void Check(bool value,string label){assertions++;if(!value)throw new Exception("training_host_assertion:"+label);}
        string password=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        ImportedActor Actor(string account,string name)=>new(){Account=account,Name=name,Level=20,Map=100,X=1607,Y=2970,
            AuthorizedBusinessNpcs=[NpcLearningService.LiFengShou.Token.Key],Skills=[],
            Economy=new(){Cash=10400000,ForgetTask1941=0,Skill3Recipes=[]},
            Travel=new(){FightState=1,PartyId=null,InteractionDomain="owned-npc-only"}};
        async Task Login(Client c,string name,uint id){Check((await c.Call(Op.AuthLogin,new AuthRequest{Username=name,Password=password})).Json<AuthResult>().Success,"authenticate");Check((await c.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>().Success,"select owned");}
        TrainingCommandRequest Command(TrainingRoundView? r)=>new(){RoundId=r?.RoundId??"",Revision=r?.Revision??0};
        async Task<TrainingReply> State(Client c)=>(await c.Call(TrainingOp.StateRequest,new EmptyRequest())).Json<TrainingReply>();
        string file=Path.Combine(directory,"business-world.json");
        await using(var server=new BusinessServer(new(data,directory,maps,0)))
        {
            await server.StartAsync();await using var c=await Client.Connect(server.Port);
            Check((await c.Call(TrainingOp.StateRequest,new EmptyRequest())).Json<ActionResult>().Error=="authentication_required","no anonymous training");
            foreach(string name in new[]{"trainee_a","trainee_b"})Check((await c.Call(Op.AuthRegister,new AuthRequest{Username=name,Password=password})).Json<AuthResult>().Success,"isolated account registration");
        }
        using(var store=new BusinessStore(directory))store.Import(new(){Version=1,ProvenanceKind="new-test-fixture",
            ProvenanceDescription="Isolated training validation; explicit test values, no original initial-state claim",Characters=[Actor("trainee_a","训练甲"),Actor("trainee_b","训练乙")]});
        // Migration check: pre-training saves had no Training member.
        var legacy=JsonNode.Parse(File.ReadAllText(file))!.AsObject();legacy.Remove("Training");File.WriteAllText(file,legacy.ToJsonString(BusinessStore.Json));
        StoredTrainingRound final=null!;string gameplayBefore="";
        await using(var server=new BusinessServer(new(data,directory,maps,0)))
        {
            await server.StartAsync();await using var a=await Client.Connect(server.Port);await using var b=await Client.Connect(server.Port);
            await Login(a,"trainee_a",1);await Login(b,"trainee_b",2);
            gameplayBefore=JsonSerializer.Serialize(server.Store.State.Gameplay,BusinessStore.Json);
            var initial=await State(a);Check(initial.Round is null&&initial.Profile.Id==TrainingService.ProfileId&&initial.Saved,"legacy absent round remains absent");
            Check(initial.Profile.Player.MaximumHp==180&&initial.Profile.Player.AttackMinimum==60&&initial.Profile.Player.Hit==70&&initial.Profile.Mirror.Hit==60,"explicit fixed profile visible");
            var seeds=new Queue<uint>([12345,0]);server.Training.SeedForTest=()=>seeds.Dequeue();
            var start=(await a.Call(TrainingOp.Start,Command(null))).Json<TrainingReply>();server.Training.SeedForTest=null;
            Check(start.Accepted&&start.Saved&&start.Round is {Turn:0,Revision:1,PlayerHp:180,MirrorHp:180},"new isolated round saved");
            Check((await State(b)).Round is null,"other player has no round");
            var wrong=await b.Call(TrainingOp.Strike,Command(start.Round));Check(wrong.Json<ActionResult>().Error=="training_round_stale","cross player round refused");
            var cmd=Command(start.Round) with{RequestId="training_first_turn"};
            var turn=(await a.Call(TrainingOp.Strike,cmd)).Json<TrainingReply>();
            Check(turn.Accepted&&turn.Round is{Turn:1,Revision:2,PlayerHp:180,MirrorHp:180},"known seed first turn two misses");
            Check(turn.Round!.LastExchange.Count==2&&turn.Round.LastExchange[0].HitDraw==73&&turn.Round.LastExchange[1].HitDraw==94,"server probability stream exact recorded misses");
            Check(server.Store.State.Training[1].AttackState==12345&&server.Store.State.Training[1].ProbabilityState==114684094,"misses do not consume external attack stream");
            string after=JsonSerializer.Serialize(server.Store.State.Training[1]);
            var duplicate=(await a.Call(TrainingOp.Strike,cmd)).Json<TrainingReply>();
            Check(duplicate.Round!.Revision==2&&JsonSerializer.Serialize(server.Store.State.Training[1])==after,"same request duplicate replays without effect");
            Check((await a.Call(TrainingOp.Strike,Command(start.Round))).Json<ActionResult>().Error=="training_round_stale","new ID stale revision refused");
            foreach(string body in new[]{"\"roundId\":null,\"revision\":2","\"roundId\":\""+turn.Round.RoundId+"\",\"revision\":\"2\"","\"roundId\":\""+turn.Round.RoundId+"\",\"revision\":2,\"damage\":999","\"roundId\":\""+turn.Round.RoundId+"\",\"revision\":2,\"characterId\":2"})
            {var malformed=await a.Raw(TrainingOp.Strike,"{\"version\":1,\"requestId\":\"bad_"+Guid.NewGuid().ToString("N")+"\","+body+"}");Check(!malformed.Json<ActionResult>().Success,"malformed/client authority refused");}
            Check(JsonSerializer.Serialize(server.Store.State.Training[1])==after,"malformed no HP or RNG effect");
            byte[] saved=File.ReadAllBytes(file);server.Store.BeforeReplace=()=>throw new IOException("isolated_training_replace_failure");
            var failed=(await a.Call(TrainingOp.Strike,Command(turn.Round))).Json<TrainingReply>();
            Check(!failed.Accepted&&!failed.Saved&&failed.Code=="training_save_failed","save failure explicit");
            Check(JsonSerializer.Serialize(server.Store.State.Training[1])==after&&saved.SequenceEqual(File.ReadAllBytes(file)),"failed training HP RNG revision and disk unchanged");
            server.Store.BeforeReplace=null;
            var next=(await a.Call(TrainingOp.Strike,Command(turn.Round))).Json<TrainingReply>();
            Check(next.Accepted&&next.Saved&&next.Round!.Revision==3,"new request retries same uncommitted transition");
            Check(next.Round!.LastExchange[0].Hit&&next.Round.LastExchange[0].HitDraw==23&&next.Round.LastExchange[0].AttackValue>=60&&next.Round.LastExchange[0].AttackValue<101&&next.Round.MirrorHp<180,"real hit, sampled attack, ordered defense changes HP");
            while(next.Round!.Status=="active")next=(await a.Call(TrainingOp.Strike,Command(next.Round))).Json<TrainingReply>();
            Check(next.Round.Turn<=64&&next.Round.Status is "player_won" or "mirror_won" or "turn_limit","bounded training terminal");
            if(next.Round.MirrorHp==0)Check(next.Round.LastExchange.Count==1,"no counterattack after mirror reaches zero");
            var ended=(await a.Call(TrainingOp.Strike,Command(next.Round))).Json<TrainingReply>();Check(!ended.Accepted&&ended.Code=="training_round_finished"&&ended.Round==next.Round with{LastExchange=ended.Round!.LastExchange},"terminal no repeat damage");
            Check(JsonSerializer.Serialize(server.Store.State.Gameplay,BusinessStore.Json)==gameplayBefore,"no quest cash skills map interaction or business event changes");
            final=server.Store.State.Training[1];
            // Replacement selection invalidates the old socket's ownership.
            await using var replacement=await Client.Connect(server.Port);await Login(replacement,"trainee_a",1);
            Check((await a.Call(TrainingOp.StateRequest,new EmptyRequest())).Json<ActionResult>().Error=="character_required","old selected session denied");
            Check((await State(replacement)).Round!.Revision==final.Revision,"replacement sees same authoritative saved round");
        }
        using(var reopened=new BusinessStore(directory))
        {
            Check(JsonSerializer.Serialize(reopened.State.Training[1])==JsonSerializer.Serialize(final),"process-owner reload retains HP RNG revision and terminal");
            Check(JsonSerializer.Serialize(reopened.State.Gameplay,BusinessStore.Json)==gameplayBefore,"gameplay snapshot still unchanged after shutdown");
        }
        await using(var server=new BusinessServer(new(data,directory,maps,0)))
        {
            await server.StartAsync();await using var a=await Client.Connect(server.Port);await Login(a,"trainee_a",1);
            var prior=(await State(a)).Round!;var restart=(await a.Call(TrainingOp.Start,Command(prior))).Json<TrainingReply>();
            Check(restart.Accepted&&restart.Round!.RoundId!=prior.RoundId&&restart.Round.Revision==prior.Revision+1&&restart.Round.PlayerHp==180,"explicit restart new identity monotonic revision");
            Check((await a.Call(TrainingOp.Strike,Command(prior))).Json<ActionResult>().Error=="training_round_stale","old round request never targets new round");
            var max=server.Store.State.Training[1] with{Revision=long.MaxValue};server.Store.State.Training[1]=max;
            var bad=(await a.Call(TrainingOp.Strike,new TrainingCommandRequest{RoundId=max.RoundId,Revision=max.Revision})).Json<ActionResult>();
            Check(!bad.Success&&server.Store.State.Training[1]==max,"revision overflow before RNG or HP changes");
            server.Store.State.Training[1]=max with{Revision=restart.Round!.Revision};
        }
        return assertions;
    }
}
