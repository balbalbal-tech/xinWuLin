using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
internal sealed partial class TravelSuite
{
    // Explicit isolated schema-valid boundary arrangements. These filler owners,
    // event payloads and revision limits are NOT an earned ordinary gameplay chain.
    private void AddBoundaryActor(OnlineState s,bool adventure)
    {
        uint next=s.NextCharacterId++;string account="boundary_"+((next-1)/4);string name="边界角色"+next;
        if(!s.Accounts.ContainsKey(account))s.Accounts.Add(account,new(){Username=account,Salt=Convert.ToBase64String(new byte[16]),PasswordHash=Convert.ToBase64String(new byte[32])});
        s.Characters.Add(next,new(next,account,name,adventure?AdventureInitialPolicy.ProvenanceKind:"new-test-fixture",
            adventure?AdventureInitialPolicy.Provenance:"Explicit byte-capacity boundary actor; not an earned player",[]));
        s.Gameplay.Actors.Add(next,new(){Id=next,Generation=1,Level=1,Potential=0,Map=100,X=1450,Y=2805,Economy=new(){Cash=0,ForgetTask1941=0,Skill3Recipes=[]},Travel=new(){FightState=0,InteractionDomain="owned-npc-only"}});
        if(adventure)
        {
            var p=AdventureInitialPolicy.NewPlayer(next,DateTimeOffset.FromUnixTimeMilliseconds(now),AdventureInitialPolicy.AppearanceId,"male");s.AdventurePlayers.Add(next,p);
            string nonce=AdventureInitialPolicy.Digest("boundary-"+next),key=AdventureInitialPolicy.CreationKey(account,nonce);
            s.AdventureCreations.Add(key,new(){Account=account,NonceSha256=nonce,RequestSha256=AdventureInitialPolicy.RequestDigest(name,p.AppearanceId,p.Gender),Name=name,
                CharacterId=next,CharacterGeneration=1,AppearanceId=p.AppearanceId,Gender=p.Gender,PolicyId=p.PolicyId,PolicySha256=p.PolicySha256,CreatedUtc=p.CreatedUtc});
        }
    }
    private void RemoveLastBoundaryActor(OnlineState s)
    {
        uint last=--s.NextCharacterId;s.Characters.Remove(last);s.Gameplay.Actors.Remove(last);s.AdventurePlayers.Remove(last);
        foreach(var key in s.AdventureCreations.Where(x=>x.Value.CharacterId==last).Select(x=>x.Key).ToArray())s.AdventureCreations.Remove(key);
    }
    private void FillSection(OnlineState s,int room)
    {
        long limit=AdventureInitialPolicy.MaximumSectionBytes-room-FactionTravelPolicy.ReserveBytes(s);
        for(;;)
        {
            AddBoundaryActor(s,true);
            if(AdventureCreationService.SectionBytes(s)>limit){RemoveLastBoundaryActor(s);break;}
        }
        BusinessStore.Validate(s);
    }
    private void FillGlobal(OnlineState s)
    {
        FillSection(s,128*1024);
        for(;;)
        {
            AddBoundaryActor(s,false);var actor=s.Gameplay.Actors[s.NextCharacterId-1];
            actor.Skills=Enumerable.Range(1,7).ToDictionary(x=>x,x=>new LifeSkill(x,1,99,1));
            actor.Economy!.Skill3Recipes=Enumerable.Range(1,256).Select(x=>long.MaxValue-x).ToList();
            if(NpcLearningService.ActorDataBytes(s.Gameplay)>NpcLearningService.MaximumActorDataBytes-4096){RemoveLastBoundaryActor(s);break;}
        }
        string text=Convert.ToBase64String(new byte[4096]);s.Gameplay.Events=[];s.Gameplay.FirstRetainedSequence=1;s.Gameplay.ArchiveHead="";
        for(int i=1;i<=128;i++)s.Gameplay.Events.Add(new(i,id,"Say",text,[text,text,text],RecipeIds:Enumerable.Range(1,80).Select(x=>long.MaxValue-x).ToList()));
        s.Gameplay.NextSequence=129;
        long maximum=OnlineSnapshotCapacity.MaximumBytes-FactionTravelPolicy.ReserveBytes(s)-1024;
        foreach(uint other in s.Characters.Keys.Where(k=>!s.AdventurePlayers.ContainsKey(k)).ToArray())
        {
            var actor=s.Gameplay.Actors[other];string note=new('界',512);
            s.WantedLifecycles.Add(other,new(){CharacterId=other,CharacterGeneration=1,ProfileGeneration=1,ProvenanceKind="new-test-fixture",ProvenanceDescription=note,OfficerAuthorized=false,
                PlayerSex="少侠",Tasks=WantedTaskAccess.LifecycleIds.ToDictionary(k=>k,k=>0L),TaskAccessCodes=WantedTaskAccess.LifecycleIds.ToDictionary(k=>k,k=>0),
                VerificationBinding=new(){Kind="known-nil",Observation=note},Calendar=new(){OffsetMinutes=0,TimeZoneObservation=note},MissionSlots=Enumerable.Repeat(0,36).ToList(),
                TaskObserverMode=WantedLifecycleService.ObserverMode,Inventory=new(){CompleteSnapshot=true,Width=8,Height=8,Grid=Enumerable.Repeat(0,64).ToList(),MaximumWeight=1000,NextItemIndex=1}});
            if(OnlineSnapshotCapacity.Bytes(s)>maximum){s.WantedLifecycles.Remove(other);break;}
        }
        BusinessStore.Validate(s);
        Check(OnlineSnapshotCapacity.MaximumBytes-OnlineSnapshotCapacity.ProtectedBytes(s)<FactionTravelPolicy.ReturnReserveBytes,
            "synthetic full-schema global protected bytes actually within one return reserve of8MiB");
    }
    private async Task ByteAndRevisionCapacity()
    {
        byte[] atGuide;
        await using(var f=New("budget-guide")){await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,FactionTravelContract.Guide);atGuide=f.Disk;}
        var nav=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
        var catalog=new AdventureMapCatalog(nav,ShaolinTravelProfile.Load(Path.Combine(root,"server-business/Online/FactionTravel/Resources/shaolin-navigation.json.gz")));
        var clock=new Clock(now);
        int sample=0;
        (FactionTravelResult Result,byte[] Disk,OnlineState State) ApplyBoundary(OnlineState state,string action)
        {
            BusinessStore.Validate(state);string dir=Path.Combine(temporary,"budget-store-"+(sample++));Directory.CreateDirectory(dir);
            byte[] before=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),before);
            using var worlds=TransferWorldCatalog.Load(maps,new[]{204});using var store=new BusinessStore(dir,worlds.Snapshot().Select(x=>x.Map).ToHashSet(),catalog);
            using var npc=new NpcLearningService(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),store.State.Gameplay,Path.Combine(dir,"history"),_=>store.Save(),worlds,clock);
            var p=store.State.AdventurePlayers[id];var a=store.State.Gameplay.Actors[id];
            var tx=new FactionTravelTransaction(store,npc,catalog,(_,q)=>q.Action==FactionTravelContract.Depart&&!catalog.CanContactGuide(p.Position)?"not_in_range":null,()=>true,clock);
            var result=tx.Apply(new(id,p.CharacterGeneration,store.State.Characters[id].Account,1),new(Guid.NewGuid().ToString("N"),action,p.CharacterGeneration,a.Revision,p.Revision,Guid.NewGuid().ToString("N")));
            var disk=File.ReadAllBytes(Path.Combine(dir,"business-world.json"));
            if(!result.Accepted)Check(before.SequenceEqual(disk),"capacity denial leaves exact disk untouched");
            return(result,disk,JsonSerializer.Deserialize<OnlineState>(disk,BusinessStore.Json)!);
        }
        OnlineState Copy()=>JsonSerializer.Deserialize<OnlineState>(atGuide,BusinessStore.Json)!;
        foreach(string section in new[]{"section","global"})
        {
            var state=Copy();if(section=="section")FillSection(state,1024);else FillGlobal(state);
            long bytes=OnlineSnapshotCapacity.Bytes(state),protectedBytes=OnlineSnapshotCapacity.ProtectedBytes(state);int segment=AdventureCreationService.SectionBytes(state);
            var denied=ApplyBoundary(state,FactionTravelContract.Depart);Check(!denied.Result.Accepted,"actual "+section+" bytes deny departure before stranded");
            Console.WriteLine($"BOUNDARY {section} denied: bytes={bytes}, protected={protectedBytes}, adventureSection={segment}, code={denied.Result.Code}");
            var departed=ApplyBoundary(Copy(),FactionTravelContract.Depart);Check(departed.Result.Accepted,"actual staged departure before filled "+section+" reserve");
            state=departed.State;if(section=="section")FillSection(state,1024);else FillGlobal(state);
            Check(FactionTravelPolicy.ReserveBytes(state)==FactionTravelPolicy.ReturnReserveBytes,"away byte reservation included");
            var returned=ApplyBoundary(state,FactionTravelContract.Return);Check(returned.Result.Accepted&&returned.State.AdventurePlayers[id].Position.Map==100,"actual "+section+" reserved return fits");
            Console.WriteLine($"BOUNDARY {section} returned: bytes={OnlineSnapshotCapacity.Bytes(returned.State)}, protected={OnlineSnapshotCapacity.ProtectedBytes(returned.State)}, adventureSection={AdventureCreationService.SectionBytes(returned.State)}");
            // QA only: the Debug async state machine retains these multi-MiB
            // fully asserted snapshots across later cases. Drop them after all
            // assertions; keep the fixed256MiB runtime heap and every scenario.
            state = null!; denied = default; departed = default; returned = default;
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            GC.WaitForPendingFinalizers();
        }
        foreach(bool actor in new[]{false,true})
        {
            var state=Copy();if(actor)state.Gameplay.Actors[id].Revision=long.MaxValue-1;else state.AdventurePlayers[id].Revision=AdventureInitialPolicy.MaximumRevision-1;
            Check(!ApplyBoundary(state,FactionTravelContract.Depart).Result.Accepted,"one remaining "+(actor?"actor":"player")+" revision denies departure");
        }
        var boundary=Copy();boundary.AdventurePlayers[id].Revision=AdventureInitialPolicy.MaximumRevision-2;boundary.Gameplay.Actors[id].Revision=long.MaxValue-2;
        var outLeg=ApplyBoundary(boundary,FactionTravelContract.Depart);Check(outLeg.Result.Accepted,"exactly two remaining revisions admit departure");
        var home=ApplyBoundary(outLeg.State,FactionTravelContract.Return);Check(home.Result.Accepted&&home.State.AdventurePlayers[id].Revision==AdventureInitialPolicy.MaximumRevision&&home.State.Gameplay.Actors[id].Revision==long.MaxValue,
            "last reserved player and actor revision completes return");
    }
}
