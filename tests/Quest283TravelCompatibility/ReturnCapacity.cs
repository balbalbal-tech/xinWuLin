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
    private Task ReturnCapacity()
    {
        int sample=0;
        (Quest283Result Result,OnlineState State) Finish(OnlineState state)
        {
            BusinessStore.Validate(state);string dir=Path.Combine(temporary,"finish-budget-"+(sample++));Directory.CreateDirectory(dir);
            byte[] before=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);string file=Path.Combine(dir,"business-world.json");File.WriteAllBytes(file,before);
            using var store=new BusinessStore(dir,Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(204).ToHashSet(),Catalog());var p=store.State.AdventurePlayers[id];var a=store.State.Gameplay.Actors[id];
            var clock=new Clock(FactionTravelPolicy.Last(p)!.Data.UnixMs+1000);
            // Isolated capacity test: trusted caller seam, actual earned Xuanci coordinate.
            var tx=new Quest283Transaction(store,(_,_)=>null,(_,_)=>Catalog().CanContactXuanci(p.Position)?null:"actual_contact_required",()=>true,clock);
            var result=tx.Apply(new(id,p.CharacterGeneration,state.Characters[id].Account,1),Quest283Action.Finish,new(Guid.NewGuid().ToString("N"),p.CharacterGeneration,a.Revision,p.Revision));
            var bytes=File.ReadAllBytes(file);if(!result.Accepted)Check(bytes.SequenceEqual(before),"capacity rejection keeps exact disk before");
            return(result,JsonSerializer.Deserialize<OnlineState>(bytes,BusinessStore.Json)!);
        }
        OnlineState Return(OnlineState state)
        {
            string dir=Path.Combine(temporary,"return-budget-"+(sample++));Directory.CreateDirectory(dir);string file=Path.Combine(dir,"business-world.json");File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json));
            using var worlds=TransferWorldCatalog.Load(maps,new[]{204});using var store=new BusinessStore(dir,worlds.Snapshot().Select(x=>x.Map).ToHashSet(),Catalog());
            var p=store.State.AdventurePlayers[id];var a=store.State.Gameplay.Actors[id];var clock=new Clock(Math.Max(FactionTravelPolicy.Last(p)!.Data.UnixMs,p.Quest283!.Completion?.Data.UnixMs??0)+1000);
            using var npc=new NpcLearningService(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),store.State.Gameplay,Path.Combine(dir,"history"),_=>store.Save(),worlds,clock);
            // Tests return capacity, not live contact/Ready. Normal TCP paths above cover those gates.
            var tx=new FactionTravelTransaction(store,npc,Catalog(),(_,_)=>null,()=>true,clock);
            var r=tx.Apply(new(id,p.CharacterGeneration,state.Characters[id].Account,1),new(Guid.NewGuid().ToString("N"),FactionTravelContract.Return,p.CharacterGeneration,a.Revision,p.Revision,Guid.NewGuid().ToString("N")));
            Check(r.Accepted&&r.Saved,"reserved internal return fits: "+r.Code);BusinessStore.Validate(store.State);return Copy(store.State);
        }
        foreach(bool actor in new[]{false,true})
        {
            var state=Earned("A-F-35-36/BeforeF");if(actor)state.Gameplay.Actors[id].Revision=long.MaxValue-1;else state.AdventurePlayers[id].Revision=AdventureInitialPolicy.MaximumRevision-1;
            var rejected=Finish(state);Check(!rejected.Result.Accepted&&rejected.Result.Code=="quest283_revision_exhausted","last return revision protected "+actor);
            Check(Return(rejected.State).AdventurePlayers[id].Position.Map==100,"denied finish can still return "+actor);
        }
        var exact=Earned("A-F-35-36/BeforeF");exact.AdventurePlayers[id].Revision=AdventureInitialPolicy.MaximumRevision-2;exact.Gameplay.Actors[id].Revision=long.MaxValue-2;
        var accepted=Finish(exact);Check(accepted.Result.Accepted,"two remaining revisions permit finish");var home=Return(accepted.State);
        Check(home.AdventurePlayers[id].Revision==AdventureInitialPolicy.MaximumRevision&&home.Gameplay.Actors[id].Revision==long.MaxValue,"finish then return spends exactly last two revisions");
        foreach(bool global in new[]{false,true})
        {
            var state=Earned("A-F-35-36/BeforeF");
            if(global)
            {
                FillGlobal(state);
                foreach(var c in state.Characters.Values.Where(c=>c.Id!=id&&c.ProvenanceKind=="new-test-fixture").ToArray())
                {
                    long room=OnlineSnapshotCapacity.MaximumBytes-OnlineSnapshotCapacity.ProtectedBytes(state)-64;if(room<=0)break;
                    int add=(int)Math.Min(room,512-c.ProvenanceDescription.Length);if(add>0)state.Characters[c.Id]=c with{ProvenanceDescription=c.ProvenanceDescription+new string('x',add)};
                }
            }
            else FillSection(state,64);
            BusinessStore.Validate(state);Check(FactionTravelPolicy.ReserveBytes(state)==FactionTravelPolicy.ReturnReserveBytes,"16KiB return bytes retained before finish");
            var finished=Finish(state);Check(!finished.Result.Accepted,"tight actual "+(global?"global":"section")+" bytes deny quest before consuming return reserve");
            Console.WriteLine("BOUNDARY "+(global?"global":"section")+" bytes="+OnlineSnapshotCapacity.Bytes(state)+" protected="+OnlineSnapshotCapacity.ProtectedBytes(state)+" section="+AdventureCreationService.SectionBytes(state)+" code="+finished.Result.Code);
            Check(Return(finished.State).AdventurePlayers[id].Position.Map==100,"protected bytes permit return after rejected finish");
        }
        return Task.CompletedTask;
    }
}
