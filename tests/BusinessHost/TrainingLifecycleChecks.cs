using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal static class TrainingLifecycleChecks
{
    internal static async Task<int> Run(string data,string maps,string directory)
    {
        int assertions=0;
        void Check(bool value,string label)
        {
            assertions++;
            if(!value)throw new Exception("training_lifecycle_assertion:"+label);
        }
        // NEW isolated fixtures only. The per-run password stays in memory and is
        // never printed or included in a report; persisted accounts contain hashes.
        string password=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        string FileAt(string path)=>Path.Combine(path,"business-world.json");
        string Stored(StoredTrainingRound r)=>JsonSerializer.Serialize(r,BusinessStore.Json);
        string Comparable(StoredTrainingRound r)=>Stored(r with{RoundId=""});
        TrainingCommandRequest Command(TrainingRoundView? r)=>new(){RoundId=r?.RoundId??"",Revision=r?.Revision??0};
        async Task<TrainingReply> Read(Client c)=>(await c.Call(TrainingOp.StateRequest,new EmptyRequest())).Json<TrainingReply>();
        async Task<TrainingReply> Strike(Client c,TrainingRoundView r)=>(await c.Call(TrainingOp.Strike,Command(r))).Json<TrainingReply>();
        async Task Login(Client c,string account,uint character)
        {
            Check((await c.Call(Op.AuthLogin,new AuthRequest{Username=account,Password=password})).Json<AuthResult>().Success,"actual password login");
            Check((await c.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character})).Json<ActionResult>().Success,"actual owned selection");
        }
        async Task Prepare(string path,string account)
        {
            Check(!Directory.Exists(path),"fresh isolated fixture directory");
            await using(var server=new BusinessServer(new(data,path,maps,0)))
            {
                await server.StartAsync();await using var client=await Client.Connect(server.Port);
                Check((await client.Call(Op.AuthRegister,new AuthRequest{Username=account,Password=password})).Json<AuthResult>().Success,"actual local registration");
            }
            using var store=new BusinessStore(path);
            store.Import(new(){Version=1,ProvenanceKind="new-test-fixture",
                ProvenanceDescription="NEW isolated training lifecycle fixture; no original actor initial-state claim",
                Characters=[new(){Account=account,Name="NEW training actor",Level=20,Map=100,X=1607,Y=2970,
                    AuthorizedBusinessNpcs=[],Skills=[],Economy=null,
                    Travel=new(){FightState=1,PartyId=null,InteractionDomain="owned-npc-only"}}]});
        }
        async Task<TrainingReply> Start(BusinessServer server,Client client,TrainingRoundView? previous,uint attack,uint probability)
        {
            var seeds=new Queue<uint>([attack,probability]);
            server.Training.SeedForTest=()=>seeds.Dequeue();
            try{return(await client.Call(TrainingOp.Start,Command(previous))).Json<TrainingReply>();}
            finally{server.Training.SeedForTest=null;}
        }

        // Independent servers start with identical explicit profile/seeds. One
        // remains alive; the other loses its owner and reconnects while active.
        string livePath=Path.Combine(directory,"uninterrupted");
        string resumePath=Path.Combine(directory,"resumed");
        await Prepare(livePath,"new_live");await Prepare(resumePath,"new_resume");
        await using(var live=new BusinessServer(new(data,livePath,maps,0)))
        {
            await live.StartAsync();await using var liveClient=await Client.Connect(live.Port);
            await Login(liveClient,"new_live",1);
            string liveGameplay=JsonSerializer.Serialize(live.Store.State.Gameplay,BusinessStore.Json);
            var liveReply=await Start(live,liveClient,null,12345,0);
            Check(liveReply.Accepted&&liveReply.Saved,"uninterrupted seeded round saved");
            StoredTrainingRound checkpoint=null!;string resumedGameplay="";
            await using(var interrupted=new BusinessServer(new(data,resumePath,maps,0)))
            {
                await interrupted.StartAsync();await using var client=await Client.Connect(interrupted.Port);
                await Login(client,"new_resume",1);
                resumedGameplay=JsonSerializer.Serialize(interrupted.Store.State.Gameplay,BusinessStore.Json);
                var reply=await Start(interrupted,client,null,12345,0);
                Check(reply.Accepted&&reply.Saved&&reply.Round!.RoundId!=liveReply.Round!.RoundId,"paired independently owned round identities");
                Check(JsonSerializer.Serialize(reply.Profile)==JsonSerializer.Serialize(liveReply.Profile),"paired exact same explicit profile");
                for(int turn=1;turn<=2;turn++)
                {
                    liveReply=await Strike(liveClient,liveReply.Round!);reply=await Strike(client,reply.Round!);
                    Check(liveReply.Accepted&&liveReply.Saved&&reply.Accepted&&reply.Saved,"paired pre-reload turn committed");
                    Check(Comparable(live.Store.State.Training[1])==Comparable(interrupted.Store.State.Training[1]),"paired pre-reload HP RNG revision and exchange equal");
                }
                checkpoint=interrupted.Store.State.Training[1];
                Check(checkpoint is{Status:"active",Turn:2}&&checkpoint.LastExchange.Any(e=>e.Hit&&e.Damage>0),"reload checkpoint is active after actual damage");
            }
            using(var reopened=new BusinessStore(resumePath))
                Check(Stored(reopened.State.Training[1])==Stored(checkpoint),"active persisted round reload retains both RNG states");
            await using(var resumed=new BusinessServer(new(data,resumePath,maps,0)))
            {
                await resumed.StartAsync();await using var client=await Client.Connect(resumed.Port);
                await Login(client,"new_resume",1);var reply=await Read(client);
                Check(reply.Saved&&reply.Round is{Status:"active",Turn:2}&&reply.Round.RoundId==checkpoint.RoundId,"actual reconnect exposes existing active round");
                Check(Stored(resumed.Store.State.Training[1])==Stored(checkpoint),"reconnect does not reseed or advance round");
                int continued=0;
                for(int turn=checkpoint.Turn;turn<TrainingService.MaximumTurns&&liveReply.Round!.Status=="active";turn++)
                {
                    liveReply=await Strike(liveClient,liveReply.Round!);reply=await Strike(client,reply.Round!);continued++;
                    Check(liveReply.Accepted&&liveReply.Saved&&reply.Accepted&&reply.Saved,"paired post-reload turn committed");
                    Check(Comparable(live.Store.State.Training[1])==Comparable(resumed.Store.State.Training[1]),"every resumed outcome equals uninterrupted HP RNG revision and exchange");
                    Check(reply.Round!.LastExchange.Count<=2,"resumed round keeps only bounded last exchange");
                }
                Check(continued>0&&liveReply.Round!.Status!="active"&&reply.Round!.Status==liveReply.Round.Status,"resumed and uninterrupted reach same bounded terminal");
                Check(JsonSerializer.Serialize(resumed.Store.State.Gameplay,BusinessStore.Json)==resumedGameplay,"resumed training leaves gameplay untouched");
            }
            Check(JsonSerializer.Serialize(live.Store.State.Gameplay,BusinessStore.Json)==liveGameplay,"uninterrupted training leaves gameplay untouched");
        }

        string rollbackPath=Path.Combine(directory,"start-rollback");
        await Prepare(rollbackPath,"new_rollback");
        string validActiveSave="";
        await using(var server=new BusinessServer(new(data,rollbackPath,maps,0)))
        {
            await server.StartAsync();await using var client=await Client.Connect(server.Port);
            await Login(client,"new_rollback",1);
            string file=FileAt(rollbackPath);byte[] before=File.ReadAllBytes(file);
            string gameplay=JsonSerializer.Serialize(server.Store.State.Gameplay,BusinessStore.Json);
            int replaceAttempts=0;
            server.Store.BeforeReplace=()=>{replaceAttempts++;throw new IOException("NEW_training_start_replace_failure");};
            try
            {
                var failed=await Start(server,client,null,12345,0);
                Check(!failed.Accepted&&!failed.Saved&&failed.Code=="training_save_failed"&&failed.Round is null,"failed initial start explicit and no round exposed");
                Check(replaceAttempts==1&&!server.Store.State.Training.ContainsKey(1),"failed initial start removes staged identity HP RNG and revision");
                Check(before.SequenceEqual(File.ReadAllBytes(file)),"failed initial start leaves actual persisted file unchanged");
                Check(!Directory.EnumerateFiles(rollbackPath,"*.tmp").Any(),"failed initial start cleans temporary snapshot");
            }
            finally{server.Store.BeforeReplace=null;}
            var current=await Start(server,client,null,12345,0);
            Check(current.Accepted&&current.Saved&&current.Round is{Revision:1,Turn:0},"successful start after failure has no phantom revision");
            for(int i=0;i<2;i++)
            {
                current=await Strike(client,current.Round!);
                Check(current.Accepted&&current.Saved,"prepare damaged active round through real strikes");
            }
            var prior=server.Store.State.Training[1];
            Check(prior.Status=="active"&&prior.LastExchange[0].Hit&&prior.LastExchange[0].Damage>0,"restart rollback starts with actual changed HP and RNG");
            validActiveSave=File.ReadAllText(file);before=File.ReadAllBytes(file);replaceAttempts=0;
            server.Store.BeforeReplace=()=>{replaceAttempts++;throw new IOException("NEW_training_restart_replace_failure");};
            try
            {
                var failed=await Start(server,client,current.Round,987654321,123456789);
                Check(!failed.Accepted&&!failed.Saved&&failed.Code=="training_save_failed","failed restart reported without success");
                Check(replaceAttempts==1&&Stored(server.Store.State.Training[1])==Stored(prior),"failed restart retains identity HP both RNG states turn revision and exchange");
                Check(failed.Round!.RoundId==prior.RoundId&&failed.Round.Revision==prior.Revision&&failed.Round.PlayerHp==prior.PlayerHp&&failed.Round.MirrorHp==prior.MirrorHp,"failed restart response shows original round");
                Check(before.SequenceEqual(File.ReadAllBytes(file)),"failed restart leaves actual persisted file unchanged");
                Check(!Directory.EnumerateFiles(rollbackPath,"*.tmp").Any(),"failed restart cleans temporary snapshot");
            }
            finally{server.Store.BeforeReplace=null;}
            var restarted=await Start(server,client,current.Round,987654321,123456789);
            Check(restarted.Accepted&&restarted.Saved&&restarted.Round!.RoundId!=prior.RoundId&&restarted.Round.Revision==prior.Revision+1,"restart retry commits exactly one new identity and revision");
            Check(server.Store.State.Training[1] is{Turn:0,PlayerHp:180,MirrorHp:180,AttackState:987654321,ProbabilityState:123456789,LastExchange.Length:0},"restart retry installs requested NEW seeds and fresh HP together");
            Check(JsonSerializer.Serialize(server.Store.State.Gameplay,BusinessStore.Json)==gameplay,"failed and successful starts leave gameplay unchanged");
        }

        // Mutate real persisted output, keeping the older superficial relations
        // self-consistent, and exercise the constructor's production load boundary.
        void RejectPersisted(string name,Action<JsonObject> corrupt)
        {
            string path=Path.Combine(directory,"malformed-"+name);Directory.CreateDirectory(path);
            JsonObject document=JsonNode.Parse(validActiveSave)!.AsObject();
            corrupt(document["Training"]!["1"]!.AsObject());
            string file=FileAt(path);File.WriteAllText(file,document.ToJsonString(BusinessStore.Json));
            byte[] malformed=File.ReadAllBytes(file);bool rejected=false;
            try{using var opened=new BusinessStore(path);}
            catch(InvalidDataException ex){rejected=ex.Message.StartsWith("training_",StringComparison.Ordinal);}
            Check(rejected,"actual persisted "+name+" rejected on reopen");
            Check(malformed.SequenceEqual(File.ReadAllBytes(file)),"rejected "+name+" is not silently normalized or overwritten");
        }
        RejectPersisted("damage",round=>
        {
            var e=round["LastExchange"]![0]!;
            e["Damage"]=e["Damage"]!.GetValue<int>()+1;
            e["HpAfter"]=e["HpAfter"]!.GetValue<int>()-1;
            round["MirrorHp"]=e["HpAfter"]!.GetValue<int>();
        });
        RejectPersisted("after-defense",round=>
        {
            var e=round["LastExchange"]![0]!;e["AfterDefense"]=e["AfterDefense"]!.GetValue<int>()+1;
        });
        RejectPersisted("both-hp-zero",round=>
        {
            JsonNode e=round["LastExchange"]![0]!.DeepClone();
            e["HpBefore"]=e["Damage"]!.GetValue<int>();e["HpAfter"]=0;
            round["LastExchange"]=new JsonArray(e);round["PlayerHp"]=0;round["MirrorHp"]=0;round["Status"]="player_won";
        });
        RejectPersisted("first-turn-before-hp",round=>
        {
            var e=round["LastExchange"]![0]!;round["Turn"]=1;
            e["HpBefore"]=e["HpBefore"]!.GetValue<int>()-1;e["HpAfter"]=e["HpAfter"]!.GetValue<int>()-1;
            round["MirrorHp"]=e["HpAfter"]!.GetValue<int>();
        });
        RejectPersisted("third-exchange-record",round=>
        {
            var exchange=round["LastExchange"]!.AsArray();exchange.Add(exchange[1]!.DeepClone());
        });

        // NEW bounded capacity fixture, not a claim about an authentic historical
        // combat sequence. Wide legal IDs/revisions/seeds exercise actual JSON
        // size. 250 synthetic accounts own four actors each; one random fixture
        // hash avoids hundreds of unnecessary PBKDF2/network registrations.
        string budgetPath=Path.Combine(directory,"near-budget");
        const int actorCount=1000;const uint firstId=4294966000;
        long revision=long.MaxValue-1;
        var credentials=PasswordCredentials.Create(password);
        int trainingBytes,metadataBytes,actorBytes;
        using(var store=new BusinessStore(budgetPath))
        {
            for(int i=0;i<250;i++)
            {
                string account="new_budget_"+i.ToString("D3");
                store.State.Accounts.Add(account,new(){Username=account,Salt=credentials.Salt,PasswordHash=credentials.Hash});
            }
            for(int i=0;i<actorCount;i++)
            {
                uint id=firstId+(uint)i;string account="new_budget_"+(i/4).ToString("D3");
                store.State.Characters.Add(id,new(id,account,"NEW training "+i.ToString("D4"),"new-test-fixture",
                    "NEW bounded capacity fixture; no original actor initial-state claim",[]));
                store.State.Gameplay.Actors.Add(id,new(){Id=id,Generation=1,Level=20,Map=100,X=1607,Y=2970,Skills=[],
                    Economy=null,Travel=new(){FightState=1,PartyId=null,InteractionDomain="owned-npc-only"}});
                store.State.Training.Add(id,new(TrainingService.ProfileId,1,Guid.NewGuid().ToString("N"),revision,63,"active",123,113,
                    uint.MaxValue,uint.MaxValue,
                    [new(1,100,70,69,true,99,false,67,67,180,113),new(2,90,60,59,true,99,false,57,57,180,123)]));
            }
            store.State.NextCharacterId=firstId+actorCount;
            trainingBytes=JsonSerializer.SerializeToUtf8Bytes(store.State.Training,BusinessStore.Json).Length;
            metadataBytes=BusinessStore.MetadataBytes(store.State);actorBytes=NpcLearningService.ActorDataBytes(store.State.Gameplay);
            Check(trainingBytes>900*1024&&trainingBytes<1024*1024,"actual maximum-record two-exchange training JSON is near budget with positive margin");
            Check(metadataBytes<512*1024&&actorBytes<2*1024*1024,"actual full fixture stays within independent metadata and actor budgets");
            Check(store.State.Accounts.Count==250&&store.State.Characters.Values.GroupBy(c=>c.Account).All(g=>g.Count()==4),"all thousand actors have valid bounded ownership");
            store.Save();
            Check(new FileInfo(FileAt(budgetPath)).Length<8*1024*1024,"actual combined snapshot stays within bounded reader limit");
        }
        using(var reopened=new BusinessStore(budgetPath))
        {
            Check(reopened.State.Characters.Count==actorCount&&reopened.State.Gameplay.Actors.Count==actorCount&&reopened.State.Training.Count==actorCount,"all thousand owned rounds reopen from actual saved file");
            Check(JsonSerializer.SerializeToUtf8Bytes(reopened.State.Training,BusinessStore.Json).Length==trainingBytes&&reopened.State.Training.Values.All(r=>r.LastExchange.Length==2),"near-budget reload preserves exact bounded training section");
        }
        string continuedRound="";
        await using(var server=new BusinessServer(new(data,budgetPath,maps,0)))
        {
            await server.StartAsync();await using var client=await Client.Connect(server.Port);
            await Login(client,"new_budget_000",firstId);var prior=(await Read(client)).Round!;
            Check(prior is{Turn:63,Status:"active"}&&prior.Revision==revision,"actual owned client selects existing near-budget round");
            var next=await Strike(client,prior);
            Check(next.Accepted&&next.Saved&&next.Round!.RoundId==prior.RoundId&&next.Round.Revision==long.MaxValue&&next.Round.Turn==64&&next.Round.Status=="turn_limit","existing near-budget round actually continues and saves at maximum turn");
            Check(server.Store.State.Training.Count==actorCount&&server.Store.State.Training.Values.All(r=>r.LastExchange.Length<=2),"continued capacity fixture never appends unbounded training history");
            Check(server.Store.State.Gameplay.Events.Count==0&&server.Store.State.Gameplay.NextSequence==1,"capacity training creates no gameplay event history");
            Check(JsonSerializer.SerializeToUtf8Bytes(server.Store.State.Training,BusinessStore.Json).Length<1024*1024,"continued actual training JSON retains budget margin");
            continuedRound=Stored(server.Store.State.Training[firstId]);
            var finished=await Strike(client,next.Round!);
            Check(!finished.Accepted&&finished.Code=="training_round_finished"&&Stored(server.Store.State.Training[firstId])==continuedRound,"full-capacity terminal repeat cannot advance state");
        }
        using(var reopened=new BusinessStore(budgetPath))
            Check(Stored(reopened.State.Training[firstId])==continuedRound&&reopened.State.Training.Count==actorCount,"continued near-budget result survives another owner reopen");
        Console.WriteLine($"NEW training capacity: records={actorCount}; trainingBytes={trainingBytes}; trainingMarginBytes={1024*1024-trainingBytes}; metadataBytes={metadataBytes}; actorBytes={actorBytes}");
        return assertions;
    }
}
