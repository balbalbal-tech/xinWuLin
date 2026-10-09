using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Quest283Transactions;
internal sealed partial class CompatSuite
{
    private static T Copy<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json),BusinessStore.Json)!;
    private OnlineState Earned(string key)=>JsonSerializer.Deserialize<OnlineState>(earnedStates[key],BusinessStore.Json)!;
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
        // Tune only synthetic filler character names, preserving creation hashes.
        foreach(var creation in s.AdventureCreations.Values.Where(c=>c.CharacterId!=id))
        {
            long remaining=limit-AdventureCreationService.SectionBytes(s);if(remaining<=0)break;
            int add=(int)Math.Min(20-creation.Name.Length,remaining);if(add<=0)continue;
            creation.Name+=new string('x',add);creation.RequestSha256=AdventureInitialPolicy.RequestDigest(creation.Name,creation.AppearanceId,creation.Gender);
            s.Characters[creation.CharacterId]=s.Characters[creation.CharacterId] with{Name=creation.Name};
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
    private async Task RegisteredReturnCapacity()
    {
        foreach(string boundary in new[]{"player-last","actor-last","exact-two","section","global"})
        {
            var state=Earned("A-F-35-36/BeforeF");
            if(boundary=="player-last")state.AdventurePlayers[id].Revision=AdventureInitialPolicy.MaximumRevision-1;
            if(boundary=="actor-last")state.Gameplay.Actors[id].Revision=long.MaxValue-1;
            if(boundary=="exact-two"){state.AdventurePlayers[id].Revision=AdventureInitialPolicy.MaximumRevision-2;state.Gameplay.Actors[id].Revision=long.MaxValue-2;}
            if(boundary=="section")FillSection(state,64);
            if(boundary=="global")
            {
                FillGlobal(state);
                foreach(var c in state.Characters.Values.Where(c=>c.Id!=id&&c.ProvenanceKind=="new-test-fixture").ToArray())
                {
                    long room=OnlineSnapshotCapacity.MaximumBytes-OnlineSnapshotCapacity.ProtectedBytes(state)-64;if(room<=0)break;
                    int add=(int)Math.Min(room,512-c.ProvenanceDescription.Length);if(add>0)state.Characters[c.Id]=c with{ProvenanceDescription=c.ProvenanceDescription+new string('x',add)};
                }
            }
            BusinessStore.Validate(state);var p=state.AdventurePlayers[id];long at=FactionTravelPolicy.Last(p)!.Data.UnixMs+1000;
            byte[] seed=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);
            await using var f=new HostFixture(root,maps,Path.Combine(temporary,"wire-capacity-"+boundary),seed,auth,id,at,lifecycle:boundary=="global");
            await f.Host.StartAsync();Wire w=await f.Login();
            try
            {
                await Ready(w);var q=await QuestState(w);var open=(await w.Call(Quest283Op.Open,new Quest283OpenRequest{NpcKey="xuan-ci",Generation=q.Generation,
                    ExpectedActorRevision=q.ActorRevision,ExpectedPlayerRevision=q.PlayerRevision,ExpectedPositionRevision=q.PositionRevision,MovementSession=q.MovementSession,MapEpoch=q.MapEpoch})).Json<Quest283Reply>();
                Quest283Reply outcome=open;
                if(open.Accepted)
                {
                    var menu=open.State!.Menu!;outcome=(await w.Call(Quest283Op.Commit,new Quest283CommitRequest{OperationId=Guid.NewGuid().ToString("N"),Action="finish",MenuToken=menu.Token,
                        Generation=q.Generation,ExpectedActorRevision=q.ActorRevision,ExpectedPlayerRevision=q.PlayerRevision,ExpectedPositionRevision=q.PositionRevision,MovementSession=q.MovementSession,MapEpoch=q.MapEpoch})).Json<Quest283Reply>();
                }
                Check(outcome.Accepted==(boundary=="exact-two"),"real wire finish boundary "+boundary+":"+outcome.Code);
                if(!outcome.Accepted)Check(f.Disk.SequenceEqual(seed),"denied wire capacity has exact old bytes "+boundary);
                Console.WriteLine("REGISTERED_CAPACITY "+boundary+" bytes="+OnlineSnapshotCapacity.Bytes(state)+" protected="+OnlineSnapshotCapacity.ProtectedBytes(state)+" section="+AdventureCreationService.SectionBytes(state)+" code="+outcome.Code);
                // Reconnection intentionally stays loading. Production recovery
                // return preserves its exact load position and consumes no walk.
                await w.DisposeAsync();w=await f.Login();var travel=await State(w);
                Check(travel.Phase=="loading"&&travel.RecoveryReturnAllowed,"capacity recovery return available before spending movement revisions");
                var returned=(await w.Call(FactionTravelOp.Commit,new FactionTravelCommitRequest{OperationId=Guid.NewGuid().ToString("N"),Action=FactionTravelContract.Return,Generation=travel.Generation,
                    ExpectedActorRevision=travel.ActorRevision,ExpectedPlayerRevision=travel.PlayerRevision,MovementSession=travel.MovementSession,MenuToken=travel.MapLoadToken})).Json<FactionTravelReply>();
                Check(returned.Accepted&&returned.Saved&&returned.State?.GsMap==100,"real reserved return commits after finish boundary "+boundary+":"+returned.Code);
                if(boundary=="exact-two")Check(f.Host.Store.State.AdventurePlayers[id].Revision==AdventureInitialPolicy.MaximumRevision&&f.Host.Store.State.Gameplay.Actors[id].Revision==long.MaxValue,"wire finish then return spends exactly last two revisions");
                BusinessStore.Validate(f.Host.Store.State);
            }
            finally{await w.DisposeAsync();}
        }
    }
}
