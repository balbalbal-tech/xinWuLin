using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Security.Cryptography;
using System.Globalization;

namespace Jianxia2.BusinessScripts;

public sealed record NpcToken(string Key,int Generation);
public sealed record SourceNpc(NpcToken Token,string Name,string Template,int Map,int X,int Y,string CoordinateSpace);
public sealed record LifeSkill(int Id,int Level,int Maximum,int LearningFlag);
public sealed class NpcEconomy
{
    public long? Cash {get;set;}
    public long? ForgetTask1941 {get;set;}
    public List<long>? Skill3Recipes {get;set;}
}
public sealed record LearningActorSeed(long Id,int Generation,int Level,int Map,IReadOnlyList<LifeSkill> Skills,int X=1607,int Y=2970,NpcEconomy? Economy=null,ActorTravelState? Travel=null);
public sealed class LearningActor
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NpcCashHistory? CashHistory {get;set;}
    [JsonRequired] public long Id {get;set;}
    [JsonRequired] public int Generation {get;set;}
    [JsonRequired] public int Level {get;set;}
    // Optional actual potential authority. Legacy saves retain Unknown.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? Potential {get;set;}
    [JsonRequired] public int Map {get;set;}
    [JsonRequired] public int X {get;set;}
    [JsonRequired] public int Y {get;set;}
    [JsonRequired] public long Revision {get;set;}=1;
    [JsonRequired] public Dictionary<int,LifeSkill> Skills {get;set;}=[];
    // Absent in older saves means Unknown, never an implicit zero wallet/task.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NpcEconomy? Economy {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ActorTravelState? Travel {get;set;}
}
public sealed record LearningEvent(long Sequence,long Player,string Kind,string TextBase64,List<string> ChoicesBase64,int SkillId=0,long Value=0,List<long>? RecipeIds=null,long TargetEntity=0,int PositionX=0,int PositionY=0);
public sealed class LearningState
{
    [JsonRequired] public string RuntimeMode {get;set;}=NpcLearningService.Mode;
    [JsonRequired] public int Version {get;set;}=1;
    [JsonRequired] public long NextSequence {get;set;}=1;
    [JsonRequired] public long FirstRetainedSequence {get;set;}=1;
    [JsonRequired] public string ArchiveHead {get;set;}="";
    [JsonRequired] public Dictionary<long,LearningActor> Actors {get;set;}=[];
    [JsonRequired] public List<LearningEvent> Events {get;set;}=[];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public Dictionary<long,HeldParty>? Parties {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? WorldProfile {get;set;}
}
public sealed record DialogueOption(string Token,string LabelBase64,bool Available,string? UnavailableReason);
public sealed record DialogueView(string Session,int Revision,long Player,NpcToken Npc,string TitleBase64,IReadOnlyList<DialogueOption> Options);
public sealed record LearningResult(bool ScriptSucceeded,bool Saved,string Code,string? HostError,DialogueView? Dialogue);
public sealed record LearningHistoryPage(IReadOnlyList<LearningEvent> Events,string? OlderArchiveCursor);

/// <summary>NEW owned interaction session around source-proven NPC learning logic.
/// Not a recovered client protocol, template parser, or complete world startup.</summary>
public sealed class NpcLearningService : IDisposable
{
    public const string Mode="gs-business-lua55-npc-learning-v1";
    internal const int EventWindow=128,ReservedEventsPerEntry=8;
    internal const int MaximumPartyDataBytes=256*1024,PartyGrowthReserveBytes=64;
    internal const int MaximumActorDataBytes=2*1024*1024,ActorGrowthReserveBytes=512,MaximumEventBytes=24*1024;
    public static readonly SourceNpc LiFengShou=new(new("gs-script:100:1607:2970:li-feng-shou",1),"李丰收","村中少年",100,1607,2970,"GS script CreateNpc arguments");
    private static readonly JsonSerializerOptions Json=new(){WriteIndented=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    private static readonly HashSet<string> Implemented=["luaLearnLifeSkill","LearnYes","LearnNo","Info","lifeskill_Info","exit_dialog",
        "update_max_skill_level","update_max_skill_level_ensure","forget_life_skill","forget_now",
        "GotoWorld_Confirm","GotoWorld_Confirm1","GotoWorld_Confirm2","GotoWorld_Confirm3"];
    private static readonly Dictionary<string,(int Map,int X,int Y)> TransferChoices=new()
    {
        ["#GotoWorld(713,1477,2948)"]=(713,1477,2948),["#GotoWorld(718,1708,3405)"]=(718,1708,3405),["#GotoWorld(723,1700,3448)"]=(723,1700,3448)
    };
    private readonly object _gate=new();
    private readonly byte[] _module;
    private readonly FileStream? _lease;
    private readonly Action<LearningState>? _externalSave;
    private readonly Func<string,string?>? _externalAdmission;
    private readonly bool _allowEmptyActors;
    private readonly string _file;
    private readonly string _archiveDirectory;
    private readonly byte[] _historyKey=RandomNumberGenerator.GetBytes(32);
    private readonly TimeProvider _time;
    private readonly int _gatherSwitch;
    private readonly LearningState _state;
    private readonly TransferWorldCatalog? _worlds;
    private readonly Dictionary<int,HashSet<long>> _worldMembers=[];
    private readonly Dictionary<long,Session> _sessions=[];
    private Session? _active;
    private string? _cashEntry;
    private bool _disposed,_dirty;
    internal Action<DialogHostCall>? BeforeHostCall {get;set;}
    internal Action? BeforeSave {get;set;}
    internal Func<DialogHostCall,DialogHostReply>? LearningOutcomeOverride {get;set;}
    internal Func<DialogHostCall,DialogHostReply>? AbandonOutcomeOverride {get;set;}
    private sealed record ArchiveBlock(long First,long Last,string PreviousHash,List<LearningEvent> Events);

    private sealed class Option(string token,string callback,string? reason) {internal string Token=token,Callback=callback;internal bool Available=reason is null;internal string? Reason=reason;}
    private sealed class Session(ActorToken actor,NpcToken npc,LuaVm vm,long revision)
    {
        internal string Id=Guid.NewGuid().ToString("N");internal ActorToken Actor=actor;internal NpcToken Npc=npc;internal LuaVm Vm=vm;
        internal int Revision;internal long ActorRevision=revision,IssuedAt;internal Dictionary<string,Option> Options=[];internal DialogueView? View;
        internal int Map,X,Y;internal bool InteractionCleaned;internal long? PartyId;internal long PartyRevision;internal int PartyGeneration;
    }

    public NpcLearningService(string dataDirectory,string saveDirectory,IReadOnlyList<LearningActorSeed>? newActors=null,TimeProvider? timeProvider=null,int gatherSwitch=1,TransferWorldCatalog? worlds=null,IReadOnlyList<TravelPartySeed>? newParties=null)
    {
        if(gatherSwitch is not (0 or 1))throw new ArgumentOutOfRangeException(nameof(gatherSwitch));
        _module=VerifiedLearningEntry.Read(dataDirectory);_time=timeProvider??TimeProvider.System;_gatherSwitch=gatherSwitch;_worlds=worlds;
        Directory.CreateDirectory(saveDirectory);
        if(File.Exists(Path.Combine(saveDirectory,"state.json")) || File.Exists(Path.Combine(saveDirectory,"business-state.json")))throw new InvalidDataException("other_business_save_directory_rejected");
        _file=Path.Combine(saveDirectory,"npc-learning-state.json");
        _archiveDirectory=Path.Combine(saveDirectory,"npc-learning-history");
        _lease=new(Path.Combine(saveDirectory,"npc-learning-state.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
        try
        {
            if(File.Exists(_file))
            {
                if(newActors is not null||newParties is not null)throw new InvalidOperationException("cannot_reseed_existing_save");
                _state=JsonSerializer.Deserialize<LearningState>(BoundedFile.Read(_file,8*1024*1024),Json)??throw new InvalidDataException("empty_save");
            }
            else
            {
                if(newActors is null || newActors.Count==0)throw new InvalidOperationException("explicit_new_actors_required");
                _state=new();foreach(var a in newActors)_state.Actors.Add(a.Id,new(){Id=a.Id,Generation=a.Generation,Level=a.Level,Map=a.Map,X=a.X,Y=a.Y,Skills=a.Skills.ToDictionary(x=>x.Id),Economy=OwnEconomy(a.Economy),Travel=OwnTravel(a.Travel)});
                _state.Parties=newParties?.ToDictionary(p=>p.Id,p=>new HeldParty{Id=p.Id,Generation=p.Generation,Leader=p.Leader,Members=p.Members.ToList()});
                _state.WorldProfile=worlds is null?null:TransferWorldCatalog.PackageSha256;
            }
            Validate(_state);
            if(_state.ArchiveHead!="")ReadArchive(_state.ArchiveHead,_state.FirstRetainedSequence-1);
            BindWorlds();
            if(newActors is not null)Save();
        }
        catch{_lease.Dispose();throw;}
    }
    // The online host owns this exact state and the single combined save lease.
    // Internal friend boundary, not a network-facing arbitrary state constructor.
    internal NpcLearningService(string dataDirectory,LearningState state,string historyDirectory,Action<LearningState> save,TransferWorldCatalog worlds,TimeProvider? timeProvider=null,Func<string,string?>? admission=null)
    {
        _module=VerifiedLearningEntry.Read(dataDirectory);_time=timeProvider??TimeProvider.System;_gatherSwitch=1;_worlds=worlds;
        _state=state;_externalSave=save;_externalAdmission=admission;_allowEmptyActors=true;_file="";_archiveDirectory=historyDirectory;
        Validate(_state,true);if(_state.ArchiveHead!="")ReadArchive(_state.ArchiveHead,_state.FirstRetainedSequence-1);BindWorlds();
    }
    private void BindWorlds()
    {
        if(_worlds is null)return;
        if(_state.WorldProfile is not null&&_state.WorldProfile!=TransferWorldCatalog.PackageSha256)throw new InvalidDataException("world_profile_mismatch");
        foreach(var w in _worlds.Snapshot())_worldMembers.Add(w.Map,[]);
        foreach(var a in _state.Actors.Values){if(!_worldMembers.TryGetValue(a.Map,out var members))throw new InvalidDataException("actor_world_not_held");members.Add(a.Id);}
    }
    internal bool Checkpoint(){lock(_gate){GuardIdle();_dirty=true;try{Save();return true;}catch(Exception){return false;}}}
    internal bool IsSaved {get{lock(_gate){Guard();return !_dirty;}}}
    internal void Detach(ActorToken actor){lock(_gate){GuardIdle();if(_sessions.TryGetValue(actor.Id,out var s)&&s.Actor==actor)CloseSession(actor.Id);}}
    // The online owner holds its serialization gate across preparation, the
    // durable snapshot write and this preallocated membership commit.
    internal Action PrepareNewActorMembership(long actorId,int map)
    {
        lock(_gate)
        {
            GuardIdle();
            if(_dirty||actorId<1||_state.Actors.ContainsKey(actorId))
                throw new InvalidOperationException("adventure_actor_membership_context");
            if(_worlds is null||!_worlds.IsActive(map)||!_worldMembers.TryGetValue(map,out var members)||members.Contains(actorId))
                throw new InvalidOperationException("adventure_actor_world_unavailable");
            members.EnsureCapacity(checked(members.Count+1));
            return ()=>members.Add(actorId);
        }
    }
    // Called only by a host-held whole transaction. Preparation allocates capacity;
    // Validate is repeated before and after replacement; Publish changes only sets.
    // Player/actor position publication remains the transaction owner's duty.
    internal (Action Validate, Action Publish) PrepareAdventureTransferMembership(ActorToken token,int destinationMap)
    {
        lock(_gate)
        {
            GuardIdle();
            if(_dirty||!_state.Actors.TryGetValue(token.Id,out var actor)||actor.Generation!=token.Generation||actor.Map==destinationMap||
                _worlds?.IsActive(actor.Map)!=true||_worlds.IsActive(destinationMap)!=true||
                !_worldMembers.TryGetValue(actor.Map,out var source)||!_worldMembers.TryGetValue(destinationMap,out var destination)||
                !source.Contains(token.Id)||destination.Contains(token.Id)||_worldMembers.Values.Count(s=>s.Contains(token.Id))!=1)
                throw new InvalidOperationException("travel_membership_unavailable");
            int sourceMap=actor.Map;var actors=_state.Actors;
            destination.EnsureCapacity(checked(destination.Count+1));
            void ValidateTransfer()
            {
                lock(_gate)
                {
                    GuardIdle();
                    if(_dirty||!ReferenceEquals(_state.Actors,actors)||!actors.TryGetValue(token.Id,out var held)||!ReferenceEquals(held,actor)||
                        actor.Generation!=token.Generation||actor.Map!=sourceMap||_worlds.IsActive(sourceMap)!=true||_worlds.IsActive(destinationMap)!=true||
                        !_worldMembers.TryGetValue(sourceMap,out var from)||!ReferenceEquals(from,source)||
                        !_worldMembers.TryGetValue(destinationMap,out var to)||!ReferenceEquals(to,destination)||
                        !source.Contains(token.Id)||destination.Contains(token.Id)||_worldMembers.Values.Count(s=>s.Contains(token.Id))!=1)
                        throw new InvalidOperationException("travel_membership_stale");
                }
            }
            void PublishTransfer(){source.Remove(token.Id);destination.Add(token.Id);}
            return(ValidateTransfer,PublishTransfer);
        }
    }
    internal void ApplyPlayerGrowth(ActorToken token, long potentialGain, Action applyCombinedState)
    {
        lock(_gate)
        {
            GuardIdle();var actor=_state.Actors[token.Id];
            if(_dirty||actor.Generation!=token.Generation||actor.Level!=86||actor.Potential is null||potentialGain!=11||actor.Revision==long.MaxValue)
                throw new InvalidOperationException("player_growth_actor_context_changed");
            long potential=checked(actor.Potential.Value+potentialGain);
            if(potential>int.MaxValue)throw new InvalidOperationException("player_growth_potential_budget");
            _dirty=true;actor.Level=87;actor.Potential=potential;actor.Revision++;CloseSession(actor.Id);
            applyCombinedState();
        }
    }
    internal LearningActor ActorSnapshot(ActorToken actor)
    {
        lock(_gate){Guard();if(!_state.Actors.TryGetValue(actor.Id,out var a)||a.Generation!=actor.Generation)throw new InvalidOperationException("unknown_or_stale_actor");return JsonSerializer.Deserialize<LearningActor>(JsonSerializer.SerializeToUtf8Bytes(a,Json),Json)!;}
    }
    internal (long First,long Last,List<LearningEvent> Events) PlayerEvents(ActorToken actor)
    {
        lock(_gate){Guard();if(!_state.Actors.TryGetValue(actor.Id,out var a)||a.Generation!=actor.Generation)throw new InvalidOperationException("unknown_or_stale_actor");
            var events=_state.Events.Where(e=>e.Player==actor.Id).ToList();return(_state.FirstRetainedSequence,_state.NextSequence-1,JsonSerializer.Deserialize<List<LearningEvent>>(JsonSerializer.SerializeToUtf8Bytes(events,Json),Json)!);}
    }
    public LearningState Snapshot(){lock(_gate){Guard();return JsonSerializer.Deserialize<LearningState>(JsonSerializer.SerializeToUtf8Bytes(_state,Json),Json)!;}}
    public IReadOnlyList<WorldMembershipView> WorldMemberships()
    {
        lock(_gate){Guard();if(_worlds is null)throw new InvalidOperationException("world_resources_not_bound");return _worldMembers.OrderBy(p=>p.Key).Select(p=>new WorldMembershipView(p.Key,_worlds.IsActive(p.Key),p.Value.Order().ToArray())).ToArray();}
    }
    public bool HasOwnedInteraction(ActorToken actor){lock(_gate){Guard();return _sessions.TryGetValue(actor.Id,out Session? s)&&s.Actor==actor&&!s.InteractionCleaned;}}
    // NEW trusted-server position update seam, not a client move/teleport opcode
    // or a pathfinding/interaction-distance rule. It invalidates prior choices.
    public LearningResult SetPositionFromServer(ActorToken actor,int map,int x,int y)
    {
        lock(_gate)
        {
            GuardIdle();if(!_state.Actors.TryGetValue(actor.Id,out LearningActor? player)||player.Generation!=actor.Generation)throw new InvalidOperationException("unknown_or_stale_actor");
            if(player.Revision==long.MaxValue)return new(false,!_dirty,"revision_admission_refused",null,null);
            string? admission=EntryAdmission(player,"server-position");if(admission is not null)return new(false,!_dirty,admission,null,null);
            if(_worlds is null||!_worlds.IsActive(map)||!_worldMembers.ContainsKey(map))return new(false,!_dirty,"world_resources_unavailable",null,null);
            if(!PrepareEventRoom())return new(false,false,"history_checkpoint_failed_before_effects",null,null);
            admission=_externalAdmission?.Invoke("server-position");if(admission is not null)return new(false,!_dirty,admission,null,null);
            _worldMembers[map].EnsureCapacity(_worldMembers[map].Count+1);_dirty=true;
            MoveWorld(player,null,map,x,y,"position-updated");CloseSession(player.Id);
            try{Save();return new(true,true,"",null,null);}catch(Exception){return new(true,false,"storage_save_failed",null,null);}
        }
    }
    // Narrow production primitive, reachable only through the admitted warrant host.
    // It shares MoveWorld's actual membership sets; the test position seam is not used.
    internal string PrepareSourceWarrantTravel(ActorToken token,int map)
    {
        lock(_gate)
        {
            GuardIdle();
            if(!_state.Actors.TryGetValue(token.Id,out var actor)||actor.Generation!=token.Generation)return "unknown_or_stale_actor";
            if(_dirty)return "wanted_warrant_save_failed";
            if(actor.Revision>long.MaxValue-2)return "revision_admission_refused";
            if(actor.Travel is null||actor.Travel.FightState is not (0 or 1))return "wanted_warrant_travel_unknown";
            if(actor.Travel.InteractionDomain!="owned-npc-only"||_state.Parties is null||actor.Travel.PartyId is not null)return "wanted_warrant_party_unsupported";
            if(_worlds is null||!_worlds.IsActive(map)||!_worldMembers.TryGetValue(map,out var destination))return "world_resources_unavailable";
            if(!_worldMembers.TryGetValue(actor.Map,out var origin)||!origin.Contains(actor.Id))return "actor_world_membership_missing";
            if(actor.Map!=map&&destination.Contains(actor.Id))return "duplicate_world_membership";
            string? admission=_externalAdmission?.Invoke("wanted-warrant");if(admission is not null)return admission;
            if(_state.NextSequence>long.MaxValue-2)return "wanted_warrant_event_budget";
            if(!PrepareEventRoom())return "history_checkpoint_failed_before_effects";
            destination.EnsureCapacity(destination.Count+1);
            return "";
        }
    }
    internal void ApplySourceWarrantWorld(ActorToken token,int map,int x,int y)
    {
        lock(_gate)
        {
            GuardIdle();var actor=_state.Actors[token.Id];
            if(actor.Generation!=token.Generation||actor.Revision==long.MaxValue||_dirty)throw new InvalidOperationException("wanted_warrant_world_context_stale");
            if(actor.Travel is not {FightState:0 or 1,PartyId:null,InteractionDomain:"owned-npc-only"})throw new InvalidOperationException("wanted_warrant_travel_unknown");
            if(_worlds is null||!_worlds.IsActive(map)||!_worldMembers.TryGetValue(map,out var destination))throw new InvalidOperationException("world_resources_unavailable");
            destination.EnsureCapacity(destination.Count+1);
            if(_state.Events.Count>EventWindow-2||_state.NextSequence>long.MaxValue-2)throw new InvalidOperationException("wanted_warrant_event_budget");
            _dirty=true;MoveWorld(actor,null,map,x,y,"warrant-new-world");CloseSession(actor.Id);
        }
    }
    internal void ApplySourceWarrantFight(ActorToken token)
    {
        lock(_gate)
        {
            GuardIdle();var actor=_state.Actors[token.Id];
            if(actor.Generation!=token.Generation||_dirty||actor.Travel is not {FightState:0 or 1,PartyId:null,InteractionDomain:"owned-npc-only"})
                throw new InvalidOperationException("wanted_warrant_fight_context_stale");
            if(actor.Travel.FightState!=1&&actor.Revision==long.MaxValue)throw new InvalidOperationException("revision_admission_refused");
            if(_state.Events.Count>=EventWindow||_state.NextSequence==long.MaxValue)throw new InvalidOperationException("wanted_warrant_event_budget");
            _dirty=true;
            if(actor.Travel.FightState!=1){actor.Travel.FightState=1;actor.Revision=checked(actor.Revision+1);}
            Emit(actor.Id,"fight-state",[],[],value:1);CloseSession(actor.Id);
        }
    }
    // NEW recovery uses this same held-world authority as ordinary movement. This
    // is a fixed server policy, never a destination/HP supplied by a client.
    internal bool IsAtRecoveryStation(ActorToken token)
    {
        lock(_gate)
        {
            Guard();return _state.Actors.TryGetValue(token.Id,out var actor)&&actor.Generation==token.Generation&&
                actor.Map==100&&actor.X==1607&&actor.Y==2970&&_worlds?.IsActive(100)==true&&
                _worldMembers.TryGetValue(100,out var members)&&members.Contains(actor.Id)&&
                _worldMembers.Values.Count(set=>set.Contains(actor.Id))==1;
        }
    }
    internal string RecoveryReturnAvailability(ActorToken token)
    {
        lock(_gate)
        {
            GuardIdle();
            if(!_state.Actors.TryGetValue(token.Id,out var actor)||actor.Generation!=token.Generation)return "unknown_or_stale_actor";
            if(_dirty)return "wanted_recovery_save_failed";
            if(actor.Revision>long.MaxValue-2)return "revision_admission_refused";
            if(actor.Travel is not {FightState:0 or 1,PartyId:null,InteractionDomain:"owned-npc-only"})return "wanted_recovery_travel_unknown";
            if(_worlds?.IsActive(100)!=true||!_worldMembers.ContainsKey(100))return "world_resources_unavailable";
            if(!_worldMembers.TryGetValue(actor.Map,out var origin)||!origin.Contains(actor.Id)||_worldMembers.Values.Count(set=>set.Contains(actor.Id))!=1)return "actor_world_membership_missing";
            if(_state.NextSequence>long.MaxValue-2)return "wanted_recovery_event_budget";
            return "";
        }
    }
    internal string PrepareRecoveryReturn(ActorToken token)
    {
        lock(_gate)
        {
            string code=RecoveryReturnAvailability(token);if(code.Length!=0)return code;
            if(_externalAdmission?.Invoke("wanted-recovery") is { } admission)return admission;
            if(!PrepareEventRoom())return "history_checkpoint_failed_before_effects";
            _worldMembers[100].EnsureCapacity(_worldMembers[100].Count+1);return "";
        }
    }
    internal void ApplyRecoveryReturn(ActorToken token,Action applied)
    {
        lock(_gate)
        {
            string code=RecoveryReturnAvailability(token);if(code.Length!=0)throw new InvalidOperationException(code);
            if(_state.Events.Count>=EventWindow)throw new InvalidOperationException("wanted_recovery_event_budget");
            var actor=_state.Actors[token.Id];_dirty=true;
            MoveWorld(actor,null,100,1607,2970,"new-wanted-recovery-return");actor.Travel!.FightState=0;CloseSession(actor.Id);applied();
        }
    }
    public LearningHistoryPage ReadHistory(string? olderArchiveCursor=null)
    {
        lock(_gate)
        {
            Guard();
            if(olderArchiveCursor is null)return HistoryPage(_state.Events,_state.ArchiveHead,_state.FirstRetainedSequence-1);
            string[] parts=olderArchiveCursor.Split('.');
            if(parts.Length!=3||!IsHash(parts[0])||!IsHash(parts[2])||!long.TryParse(parts[1],NumberStyles.None,CultureInfo.InvariantCulture,out long last)||last<1)throw new InvalidOperationException("invalid_history_cursor");
            byte[] expected=HMACSHA256.HashData(_historyKey,Encoding.ASCII.GetBytes(parts[0]+":"+parts[1]));
            if(!CryptographicOperations.FixedTimeEquals(expected,Convert.FromHexString(parts[2])))throw new InvalidOperationException("invalid_history_cursor");
            ArchiveBlock block=ReadArchive(parts[0],last);
            return HistoryPage(block.Events,block.PreviousHash,block.First-1);
        }
    }
    public LearningResult Open(ActorToken actor,NpcToken npc)
    {
        lock(_gate)
        {
            GuardIdle();LearningActor player=CheckIdentity(actor,npc);
            string? admission=EntryAdmission(player,"main");if(admission is not null)return new(false,!_dirty,admission,null,null);
            if(!PrepareEventRoom())return new(false,false,"history_checkpoint_failed_before_effects",null,null);
            admission=_externalAdmission?.Invoke("main");if(admission is not null)return new(false,!_dirty,admission,null,null);
            CloseSession(actor.Id);
            foreach(Session expired in _sessions.Values.Where(s=>_time.GetElapsedTime(s.IssuedAt)>=TimeSpan.FromMinutes(2)).ToArray())CloseSession(expired.Actor.Id);
            if(_sessions.Count>=64)throw new InvalidOperationException("dialogue_capacity_reached");
            LuaVm vm=LuaVm.CreateDialog(Dispatch);
            try{LuaResult loaded=vm.Load(_module);if(!loaded.Success)throw new InvalidOperationException(loaded.Error);}
            catch{vm.Dispose();throw;}
            Session session=new(actor,npc,vm,player.Revision){Map=player.Map,X=player.X,Y=player.Y};CapturePartyContext(session,player);_sessions.Add(actor.Id,session);
            return Invoke(session,"main");
        }
    }
    public LearningResult Choose(ActorToken actor,NpcToken npc,string sessionId,int revision,string optionToken)
        =>ChooseCore(actor,npc,sessionId,revision,optionToken,false);
    // NEW explicit mobile test subset. Original issued option ordering is retained;
    // unsupported callbacks are rejected before any Lua/business side effect.
    internal LearningResult ChooseMobileTest(ActorToken actor,NpcToken npc,string sessionId,int revision,string optionToken)
        =>ChooseCore(actor,npc,sessionId,revision,optionToken,true);
    private LearningResult ChooseCore(ActorToken actor,NpcToken npc,string sessionId,int revision,string optionToken,bool mobileTest)
    {
        lock(_gate)
        {
            GuardIdle();LearningActor player=CheckIdentity(actor,npc);
            if(!_sessions.TryGetValue(actor.Id,out Session? session) || session.Id!=sessionId || session.Actor!=actor || session.Npc!=npc || session.Revision!=revision)
                throw new InvalidOperationException("invalid_dialogue_identity_or_revision");
            if(player.Revision!=session.ActorRevision || player.Map!=session.Map||player.X!=session.X||player.Y!=session.Y || _time.GetElapsedTime(session.IssuedAt)>=TimeSpan.FromMinutes(2))
            {CloseSession(actor.Id);throw new InvalidOperationException("expired_dialogue");}
            if(!session.Options.TryGetValue(optionToken,out Option? option))throw new InvalidOperationException("option_not_issued_to_session");
            if(mobileTest&&option.Callback is not ("luaLearnLifeSkill" or "LearnYes" or "LearnNo" or "Info" or "lifeskill_Info" or "exit_dialog"))
                return new(false,!_dirty,"mobile_test_callback_unsupported",null,CopyView(session.View));
            if(!option.Available)return new(false,!_dirty,option.Reason??"feature_not_implemented",null,CopyView(session.View));
            if(IsTransfer(option.Callback))
            {
                string? travel=TransferAdmission(player,session);if(travel is not null)return new(false,!_dirty,travel,null,CopyView(session.View));
            }
            string? admission=EntryAdmission(player,option.Callback);if(admission is not null)return new(false,!_dirty,admission,null,CopyView(session.View));
            if(!PrepareEventRoom())return new(false,false,"history_checkpoint_failed_before_effects",null,CopyView(session.View));
            admission=_externalAdmission?.Invoke(option.Callback);if(admission is not null)return new(false,!_dirty,admission,null,CopyView(session.View));
            // Invalidate ALL old choices before any Lua or managed business effect.
            session.Options.Clear();session.View=null;session.Revision++;
            return Invoke(session,option.Callback);
        }
    }
    private LearningResult Invoke(Session session,string entry)
    {
        _active=session;_cashEntry=entry;_dirty=true;LuaResult result;
        try{result=TransferChoices.TryGetValue(entry,out var destination)?session.Vm.RunTransfer(session.Actor.Id,destination.Map,destination.X,destination.Y):session.Vm.RunDialog(session.Actor.Id,entry);}
        finally{_active=null;_cashEntry=null;}
        string? host=session.Vm.LastHostError;DialogueView? view=result.Success?CopyView(session.View):null;
        if(!result.Success || session.View is null)CloseSession(session.Actor.Id);
        try{Save();return new(result.Success,true,result.Error,host,view);}
        catch(Exception){return new(result.Success,false,"storage_save_failed",host,view);}
    }
    private DialogHostReply Dispatch(DialogHostCall call)
    {
        Session session=_active??throw new InvalidOperationException("missing_owned_session");
        LearningActor player=_state.Actors[session.Actor.Id];
        if(call.Player!=player.Id || player.Generation!=session.Actor.Generation || session.Npc!=LiFengShou.Token)throw new InvalidOperationException("dialogue_actor_or_npc_mismatch");
        BeforeHostCall?.Invoke(call);
        switch(call.Operation)
        {
            case 16:return DialogHostReply.Position(player.Map,player.X,player.Y);
            case 17:return DialogHostReply.Bytes(Encode(LiFengShou.Name));
            case 18:if(call.A!=22)throw new InvalidOperationException("unsupported_system_switch");return DialogHostReply.Integer(_gatherSwitch);
            case 19:CheckSkillRequest(call.A,call.B);return DialogHostReply.Integer(player.Skills.TryGetValue(3,out LifeSkill? skill)?skill.Level:0);
            case 20:return DialogHostReply.Integer(player.Level);
            case 21:if(call.A!=0)throw new InvalidOperationException("unsupported_skill_genre");return DialogHostReply.Integer(player.Skills.Count);
            case 22:
                CheckSkillRequest(call.A,call.B);
                if(call.C!=1 || call.D!=79 || call.E!=0)throw new InvalidOperationException("unsupported_learning_parameters");
                if(LearningOutcomeOverride is not null)return LearningOutcomeOverride(call);
                if(player.Skills.ContainsKey(3))throw new InvalidOperationException("already_learned_host_conflict");
                long learningRevision=NextRevision(player);player.Skills.Add(3,new(3,1,79,0));Changed(player,session,learningRevision);
                Emit(player.Id,"skill-learned",[],[],3);return DialogHostReply.Integer(1);
            case 23:PublishMenu(session,call.Payload);return DialogHostReply.Nil;
            case 24:Emit(player.Id,"Talk",SingleString(call.Payload),[]);return DialogHostReply.Nil;
            case 25:Emit(player.Id,"Msg2Player",SingleString(call.Payload),[]);return DialogHostReply.Nil;
            case 26:CheckSkillRequest(call.A,call.B);return DialogHostReply.Integer(RequireSkill(player).Maximum);
            case 27:
                if(call.A<=0)throw new InvalidOperationException("invalid_payment");
                NpcEconomy payment=RequireCash(player);if(payment.Cash!.Value<call.A)return DialogHostReply.Integer(0);
                var paymentReceipt=PrepareCashReceipt(player,-call.A);
                long paymentRevision=NextRevision(player);payment.Cash-=call.A;Changed(player,session,paymentRevision);
                if(paymentReceipt is not null)player.CashHistory!.Receipts.Add(paymentReceipt);Emit(player.Id,"cash",[],[],value:-call.A);return DialogHostReply.Integer(1);
            case 28:
                CheckSkillRequest(call.A,call.B);LifeSkill current=RequireSkill(player);
                if(call.C!=99||current.Level>99)throw new InvalidOperationException("unsupported_skill_maximum");
                long maximumRevision=NextRevision(player);player.Skills[3]=current with{Maximum=99};Changed(player,session,maximumRevision);Emit(player.Id,"skill-maximum",[],[],3,99);return DialogHostReply.Nil;
            case 29:
                byte[] sound=SingleString(call.Payload);
                if(!sound.AsSpan().SequenceEqual("\\sound\\sound_i016.wav"u8))throw new InvalidOperationException("unsupported_sound_event");
                Emit(player.Id,"sound",sound,[]);return DialogHostReply.Nil;
            case 30:return DialogHostReply.Integer(player.Id); // NEW owned render-target mapping, not a GS memory index.
            case 31:
                if(call.A!=player.Id||call.B!=905||call.C!=0||call.D!=0)throw new InvalidOperationException("unsupported_actor_effect");
                Emit(player.Id,"actor-sfx",[],[],value:905,target:player.Id);return DialogHostReply.Nil;
            case 32:
                if(call.A!=1941||player.Economy?.ForgetTask1941 is null)throw new InvalidOperationException("forget_task_state_unknown");
                if(player.Economy.ForgetTask1941==long.MaxValue)throw new InvalidOperationException("counter_overflow"); // NEW admission, before the source Pay.
                return DialogHostReply.Integer(player.Economy.ForgetTask1941.Value);
            case 33:
                if(call.A!=1941||player.Economy?.ForgetTask1941 is null)throw new InvalidOperationException("forget_task_state_unknown");
                if(call.B!=checked(player.Economy.ForgetTask1941.Value+1))throw new InvalidOperationException("unexpected_forget_counter_update");
                long taskRevision=NextRevision(player);player.Economy.ForgetTask1941=call.B;Changed(player,session,taskRevision);Emit(player.Id,"task1941",[],[],value:call.B);return DialogHostReply.Nil;
            case 34:
                CheckSkillRequest(call.A,call.B);RequireSkill(player);
                if(player.Economy?.Skill3Recipes is null)throw new InvalidOperationException("recipe_ownership_unknown");
                if(AbandonOutcomeOverride is not null)return AbandonOutcomeOverride(call);
                long abandonRevision=NextRevision(player);
                List<long> removed=player.Economy.Skill3Recipes.ToList();
                // NEW owned-adapter policy: remove this held skill and its explicitly
                // supplied recipes only. No original recipe mapping is invented.
                player.Skills.Remove(3);player.Economy.Skill3Recipes.Clear();Changed(player,session,abandonRevision);
                Emit(player.Id,"skill-forgotten",[],[],3,recipes:removed);return DialogHostReply.Integer(1);
            case 35:
                if(call.A<=0)throw new InvalidOperationException("invalid_refund");NpcEconomy refund=RequireCash(player);
                var refundReceipt=PrepareCashReceipt(player,call.A);
                long refunded=checked(refund.Cash!.Value+call.A),refundRevision=NextRevision(player);
                refund.Cash=refunded;Changed(player,session,refundRevision);
                if(refundReceipt is not null)player.CashHistory!.Receipts.Add(refundReceipt);Emit(player.Id,"cash",[],[],value:call.A);return DialogHostReply.Integer(1);
            case 36:
                RequireTravel(player);session.Options.Clear();session.View=null;session.InteractionCleaned=true;
                Emit(player.Id,"interaction-cleared",[],[]);return DialogHostReply.Nil; // VM remains borrowed until Invoke returns.
            case 37:
                ActorTravelState travel=RequireTravel(player);long left=travel.PartyId??0;
                if(travel.PartyId is long partyId)
                {
                    HeldParty party=_state.Parties![partyId];string? reason=PartyAdmission(player);if(reason is not null)throw new InvalidOperationException(reason);
                    long partyNext=checked(party.Revision+1),actorNext=NextRevision(player);
                    if(!party.Members.Remove(session.Actor))throw new InvalidOperationException("party_member_not_held");
                    travel.PartyId=null;party.Revision=partyNext;Changed(player,session,actorNext);
                }
                Emit(player.Id,"party-left",[],[],value:left);return DialogHostReply.Nil;
            case 38:
                if(call.A!=0)throw new InvalidOperationException("unsupported_fight_state");ActorTravelState fighting=RequireTravel(player);
                if(fighting.FightState!=0){long peaceRevision=NextRevision(player);fighting.FightState=0;Changed(player,session,peaceRevision);}
                Emit(player.Id,"fight-state",[],[],value:0);return DialogHostReply.Nil;
            case 39:
                if(!session.InteractionCleaned)throw new InvalidOperationException("interaction_not_cleaned");
                if(!TransferChoices.Values.Any(p=>p.Map==call.A&&p.X==call.B&&p.Y==call.C))throw new InvalidOperationException("unapproved_destination");
                MoveWorld(player,session,(int)call.A,(int)call.B,(int)call.C,"world-changed");return DialogHostReply.Integer(1);
            default:throw new InvalidOperationException("unknown_dialogue_host_api");
        }
    }
    private void PublishMenu(Session session,byte[] payload)
    {
        int offset=0;byte[] title=ReadString(payload,ref offset);int count=ReadCount(payload,ref offset);
        if(count>16)throw new InvalidDataException("dialogue_option_limit");
        List<DialogueOption> views=[];List<string> originals=[];Dictionary<string,Option> options=[];
        for(int i=0;i<count;i++)
        {
            byte[] raw=ReadString(payload,ref offset);originals.Add(Convert.ToBase64String(raw));int separator=Array.LastIndexOf(raw,(byte)'/');
            if(separator<0)throw new InvalidDataException("dialogue_callback_separator");
            string callback=Encoding.ASCII.GetString(raw.AsSpan(separator+1));string? reason=UnavailableReason(callback,_state.Actors[session.Actor.Id]);
            string token=Guid.NewGuid().ToString("N");options.Add(token,new(token,callback,reason));
            views.Add(new(token,Convert.ToBase64String(raw.AsSpan(0,separator)),reason is null,reason));
        }
        if(offset!=payload.Length)throw new InvalidDataException("dialogue_payload_tail");
        Emit(session.Actor.Id,"Say",title,originals);session.Options=options;session.IssuedAt=_time.GetTimestamp();session.Revision++;
        session.View=count==0?null:new(session.Id,session.Revision,session.Actor.Id,session.Npc,Convert.ToBase64String(title),views);
    }
    private static int ReadCount(byte[] data,ref int offset)
    {
        if(offset>data.Length-4)throw new InvalidDataException("dialogue_frame_header");
        uint value=BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(offset,4));offset+=4;
        if(value>16384)throw new InvalidDataException("dialogue_frame_length");return (int)value;
    }
    private static byte[] ReadString(byte[] data,ref int offset)
    {int size=ReadCount(data,ref offset);if(size>4096 || size>data.Length-offset)throw new InvalidDataException("dialogue_frame_string");byte[] s=data.AsSpan(offset,size).ToArray();offset+=size;return s;}
    private static byte[] SingleString(byte[] data){int offset=0;byte[] s=ReadString(data,ref offset);if(offset!=data.Length)throw new InvalidDataException("dialogue_message_tail");return s;}
    private static DialogueView? CopyView(DialogueView? view)=>view is null?null:view with{Options=view.Options.ToArray()};
    private static void CheckSkillRequest(long genre,long id){if(genre!=0 || id!=3)throw new InvalidOperationException("unsupported_life_skill");}
    private static NpcEconomy? OwnEconomy(NpcEconomy? e)=>e is null?null:new(){Cash=e.Cash,ForgetTask1941=e.ForgetTask1941,Skill3Recipes=e.Skill3Recipes?.ToList()};
    private static ActorTravelState? OwnTravel(ActorTravelState? t)=>t is null?null:new(){FightState=t.FightState,PartyId=t.PartyId,InteractionDomain=t.InteractionDomain};
    private static NpcEconomy RequireCash(LearningActor player)=>player.Economy?.Cash is null?throw new InvalidOperationException("cash_state_unknown"):player.Economy;
    private static LifeSkill RequireSkill(LearningActor player)=>player.Skills.TryGetValue(3,out LifeSkill? value)?value:throw new InvalidOperationException("required_skill_missing");
    private NpcCashReceipt? PrepareCashReceipt(LearningActor player,long delta)
    {
        if(player.CashHistory is not{} history)return null; // Preserve old/default behavior byte-for-byte.
        var receipt=NpcCashLedger.Prepare(history,player.Id,player.Generation,player.Revision,
            RequireCash(player).Cash!.Value,delta,_state.NextSequence,_cashEntry??"",Hash(Encoding.UTF8.GetBytes((_active?.Id??"")+":"+(_active?.Revision??0).ToString(CultureInfo.InvariantCulture)+":"+(_cashEntry??""))));
        // The existing event and ledger share the actor's next save, never a
        // separately committed append. Check all bounded event constraints first.
        var e=new LearningEvent(_state.NextSequence,player.Id,"cash","",[],Value:delta);
        if(_state.Events.Count>=EventWindow||EventBytes(e)>MaximumEventBytes)
            throw new InvalidOperationException("npc_cash_event_reservation");
        return receipt;
    }
    private static long NextRevision(LearningActor player)=>checked(player.Revision+1);
    private static void Changed(LearningActor player,Session session,long next){player.Revision=next;session.ActorRevision=next;}
    private string? EntryAdmission(LearningActor player,string entry)
    {
        int changes=TransferChoices.ContainsKey(entry)?3:entry switch{"LearnYes"=>1,"update_max_skill_level_ensure"=>2,"forget_now"=>3,"server-position"=>1,_=>0};
        if(player.Revision>long.MaxValue-changes)return "revision_admission_refused";
        int cashReserve=0;
        if(player.CashHistory is{} history&&NpcCashLedger.EntryChangesCash(entry))
        {
            NpcCashLedger.Validate(history,player.Id,player.Generation,player.Revision);
            if(!NpcCashLedger.HasEntryRoom(history))return "npc_cash_history_capacity";
            cashReserve=NpcCashLedger.ReservedBytesPerEntry;
            history.Receipts.EnsureCapacity(history.Receipts.Count+2);
        }
        if(ActorDataBytes(_state)>MaximumActorDataBytes-ActorGrowthReserveBytes-cashReserve)return "actor_data_budget_exceeded";
        if(IsTransfer(entry)&&PartyDataBytes(_state)>MaximumPartyDataBytes-PartyGrowthReserveBytes)return "party_data_budget_exceeded";
        return null;
    }
    internal static int PartyDataBytes(LearningState state)=>JsonSerializer.SerializeToUtf8Bytes(new{Parties=state.Parties},Json).Length;
    internal static int ActorDataBytes(LearningState state)=>JsonSerializer.SerializeToUtf8Bytes(new{Actors=state.Actors},Json).Length;
    private static int EventBytes(LearningEvent entry)=>JsonSerializer.SerializeToUtf8Bytes(new{Events=new[]{entry}},Json).Length;
    private string? UnavailableReason(string callback,LearningActor player)
    {
        if(IsTransfer(callback))return TransferAdmission(player,null);
        if(!Implemented.Contains(callback))return "feature_not_implemented";
        if(callback is "update_max_skill_level" or "update_max_skill_level_ensure")return player.Economy?.Cash is null?"required_economy_state_unknown":null;
        if(callback is "forget_life_skill" or "forget_now")return player.Economy?.Cash is null||player.Economy.ForgetTask1941 is null||player.Economy.Skill3Recipes is null?"required_economy_state_unknown":null;
        return null;
    }
    private static bool IsTransfer(string callback)=>callback is "GotoWorld_Confirm" or "GotoWorld_Confirm1" or "GotoWorld_Confirm2" or "GotoWorld_Confirm3" || TransferChoices.ContainsKey(callback);
    private static ActorTravelState RequireTravel(LearningActor actor)=>actor.Travel is {InteractionDomain:"owned-npc-only"} travel?travel:throw new InvalidOperationException("transfer_interaction_state_unknown_or_unsupported");
    private void CapturePartyContext(Session session,LearningActor actor)
    {
        session.PartyId=actor.Travel?.PartyId;
        if(session.PartyId is long id&&_state.Parties?.TryGetValue(id,out HeldParty? party)==true){session.PartyRevision=party.Revision;session.PartyGeneration=party.Generation;}
    }
    private string? PartyAdmission(LearningActor actor)
    {
        if(actor.Travel is null||_state.Parties is null)return "transfer_party_state_unknown";
        if(actor.Travel.PartyId is not long id)return null;
        if(!_state.Parties.TryGetValue(id,out HeldParty? p)||!p.Members.Contains(new(actor.Id,actor.Generation)))return "party_member_not_held";
        if(p.Leader==new ActorToken(actor.Id,actor.Generation))return "party_leader_transition_unsupported";
        if(p.Members.Count<3)return "small_party_transition_unsupported";
        if(p.Revision==long.MaxValue)return "party_revision_exhausted";
        return null;
    }
    private string? TransferAdmission(LearningActor actor,Session? session)
    {
        if(actor.Travel is null)return "transfer_state_unknown";
        if(actor.Travel.InteractionDomain!="owned-npc-only")return "transfer_interaction_domain_unsupported";
        if(_worlds is null||_state.WorldProfile!=TransferWorldCatalog.PackageSha256||new[]{100,713,718,723}.Any(m=>!_worlds.IsActive(m)))return "world_resources_unavailable";
        if(!_worldMembers.TryGetValue(actor.Map,out var members)||!members.Contains(actor.Id))return "actor_world_membership_missing";
        string? party=PartyAdmission(actor);if(party is not null)return party;
        if(session is not null)
        {
            if(session.PartyId!=actor.Travel.PartyId)return "party_context_changed";
            if(session.PartyId is long id&&(_state.Parties![id].Generation!=session.PartyGeneration||_state.Parties[id].Revision!=session.PartyRevision))return "party_context_changed";
        }
        // Bounded reservation before any source clean/leave/fight effect; Add can
        // then move the real member without an allocation between Remove/Add.
        foreach(int map in new[]{713,718,723})_worldMembers[map].EnsureCapacity(_worldMembers[map].Count+1);
        return null;
    }
    private void MoveWorld(LearningActor player,Session? session,int map,int x,int y,string kind)
    {
        if(_worlds is null||!_worldMembers.TryGetValue(player.Map,out var origin)||!origin.Contains(player.Id)||!_worldMembers.TryGetValue(map,out var destination))throw new InvalidOperationException("world_membership_not_held");
        if(player.Map!=map&&destination.Contains(player.Id))throw new InvalidOperationException("duplicate_world_membership");
        long next=NextRevision(player);
        _worlds.Admit(map,()=>{
            if(player.Map!=map){origin.Remove(player.Id);destination.Add(player.Id);}
            player.Map=map;player.X=x;player.Y=y;player.Revision=next;if(session is not null)session.ActorRevision=next;
            Emit(player.Id,kind,[],[],value:map,target:player.Id,x:x,y:y);
        });
    }
    private LearningActor CheckIdentity(ActorToken actor,NpcToken npc)
    {
        if(npc!=LiFengShou.Token)throw new InvalidOperationException("unknown_or_stale_npc");
        if(!_state.Actors.TryGetValue(actor.Id,out LearningActor? player)||player.Generation!=actor.Generation)throw new InvalidOperationException("unknown_or_stale_actor");
        if(player.Map!=LiFengShou.Map)throw new InvalidOperationException("npc_not_in_actor_map");
        return player;
    }
    private void Emit(long player,string kind,byte[] text,List<string> choices,int skill=0,long value=0,List<long>? recipes=null,long target=0,int x=0,int y=0)
    {
        if(_state.Events.Count>=EventWindow)throw new InvalidOperationException("event_reservation_exhausted");
        LearningEvent entry=new(_state.NextSequence,player,kind,Convert.ToBase64String(text),choices,skill,value,recipes,target,x,y);
        if(EventBytes(entry)>MaximumEventBytes)throw new InvalidDataException("event_byte_budget_exceeded");
        _state.NextSequence++;_state.Events.Add(entry);
    }
    // NEW bounded history: reserve eight effects before invoking Lua. The audited
    // entries emit at most five. Old messages remain in immutable hash archives.
    // The snapshot's hash head commits the chain; failed commits leave harmless
    // unreferenced files, not an authority that a later divergent run must adopt.
    private bool PrepareEventRoom()
    {
        if(_state.Events.Count<=EventWindow-ReservedEventsPerEntry)return true;
        List<LearningEvent> original=_state.Events;long oldFirst=_state.FirstRetainedSequence;string oldHead=_state.ArchiveHead;bool oldDirty=_dirty;
        try
        {
            ArchiveBlock block=new(oldFirst,oldFirst+63,oldHead,original.Take(64).ToList());
            byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(block,Json);if(bytes.Length>2*1024*1024)throw new InvalidDataException("archive_size_limit");
            string hash=Hash(bytes);Directory.CreateDirectory(_archiveDirectory);string path=Path.Combine(_archiveDirectory,hash+".json");
            if(File.Exists(path))
            {if(!BoundedFile.Read(path,2*1024*1024).AsSpan().SequenceEqual(bytes))throw new InvalidDataException("existing_archive_mismatch");}
            else
            {
                string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
                try{using(FileStream stream=new(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){stream.Write(bytes);stream.Flush(true);}File.Move(temp,path,false);}
                finally{if(File.Exists(temp))File.Delete(temp);}
            }
            _state.Events=original.Skip(64).ToList();_state.FirstRetainedSequence=oldFirst+64;_state.ArchiveHead=hash;_dirty=true;
            Save();return true;
        }
        catch(Exception){_state.Events=original;_state.FirstRetainedSequence=oldFirst;_state.ArchiveHead=oldHead;_dirty=oldDirty;return false;}
    }
    private ArchiveBlock ReadArchive(string hash,long expectedLast)
    {
        byte[] bytes=BoundedFile.Read(Path.Combine(_archiveDirectory,hash+".json"),2*1024*1024);
        if(Hash(bytes)!=hash)throw new InvalidDataException("history_archive_hash_mismatch");
        ArchiveBlock block=JsonSerializer.Deserialize<ArchiveBlock>(bytes,Json)??throw new InvalidDataException("empty_history_archive");
        if(block.Events is null||block.Events.Count!=64||block.First<1||(block.First-1)%64!=0||block.Last!=block.First+63||block.Last!=expectedLast
            ||block.Events.Where((e,i)=>e is null||e.Sequence!=block.First+i).Any()||!(block.PreviousHash==""||IsHash(block.PreviousHash))
            ||(block.First==1)!=(block.PreviousHash==""))throw new InvalidDataException("history_archive_chain_contract");
        return block;
    }
    private LearningHistoryPage HistoryPage(List<LearningEvent> events,string previous,long expectedLast)
    {
        var copy=JsonSerializer.Deserialize<List<LearningEvent>>(JsonSerializer.SerializeToUtf8Bytes(events,Json),Json)!;
        string last=expectedLast.ToString(CultureInfo.InvariantCulture);
        return new(copy,previous==""?null:previous+"."+last+"."+Convert.ToHexString(HMACSHA256.HashData(_historyKey,Encoding.ASCII.GetBytes(previous+":"+last))).ToLowerInvariant());
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static bool IsHash(string? value)=>value is {Length:64} && value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private void Save()
    {
        BeforeSave?.Invoke();Validate(_state,_allowEmptyActors);if(_externalSave is not null){_externalSave(_state);_dirty=false;return;}byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(_state,Json);
        if(bytes.Length>8*1024*1024)throw new InvalidDataException("save_size_limit");
        string temp=_file+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{using(FileStream f=new(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes);f.Flush(true);}File.Move(temp,_file,true);_dirty=false;}
        finally{if(File.Exists(temp))File.Delete(temp);}
    }
    internal static void Validate(LearningState state,bool allowEmpty=false)
    {
        if(state.RuntimeMode!=Mode || state.Version!=1 || state.Actors is null || state.Events is null || (state.Actors.Count<(allowEmpty?0:1)||state.Actors.Count>1000) || state.Events.Count>128 || state.FirstRetainedSequence<1 || (state.FirstRetainedSequence-1)%64!=0 || (state.FirstRetainedSequence==1?state.ArchiveHead!="":!IsHash(state.ArchiveHead)))throw new InvalidDataException("learning_save_schema");
        foreach(var pair in state.Actors)
        {
            LearningActor a=pair.Value;
            if(a?.CashHistory is{} history)NpcCashLedger.Validate(history,a.Id,a.Generation,a.Revision);
            if(a is null||a.Id!=pair.Key||a.Id<=0||a.Generation<=0||a.Level<1||a.Map<=0||a.Revision<1||a.Potential is <0 or >int.MaxValue||a.Skills is null||a.Skills.Count>7)throw new InvalidDataException("learning_actor_state");
            foreach(var skill in a.Skills)if(skill.Value is null||skill.Key!=skill.Value.Id||skill.Key is <1 or >7||skill.Value.Level is <1 or >99||skill.Value.Maximum<skill.Value.Level||skill.Value.Maximum>99)throw new InvalidDataException("learning_skill_state");
            if(a.Economy is NpcEconomy e && (e.Cash is <0 || e.Skill3Recipes is {Count:>256} || (e.Skill3Recipes is not null && (e.Skill3Recipes.Any(id=>id<=0)||e.Skill3Recipes.Distinct().Count()!=e.Skill3Recipes.Count||(!a.Skills.ContainsKey(3)&&e.Skill3Recipes.Count!=0)))))throw new InvalidDataException("npc_economy_state");
            if(a.Travel is ActorTravelState t&&(t.FightState is not(0 or 1)||t.PartyId is <=0||t.InteractionDomain is not("owned-npc-only" or "other-interactions")||state.Parties is null||state.WorldProfile!=TransferWorldCatalog.PackageSha256))throw new InvalidDataException("transfer_state_incomplete");
        }
        if(state.Parties is not null)
        {
            if(state.Parties.Count>1000||PartyDataBytes(state)>MaximumPartyDataBytes)throw new InvalidDataException("party_data_budget_exceeded");
            HashSet<long> membership=[];
            foreach(var pair in state.Parties)
            {
                HeldParty p=pair.Value;if(p is null||p.Id!=pair.Key||p.Id<=0||p.Generation<=0||p.Revision<=0||p.Members is null||p.Members.Count is <1 or >64||!p.Members.Contains(p.Leader))throw new InvalidDataException("invalid_held_party");
                foreach(ActorToken member in p.Members)if(!membership.Add(member.Id)||!state.Actors.TryGetValue(member.Id,out var a)||a.Generation!=member.Generation||a.Travel?.PartyId!=p.Id)throw new InvalidDataException("party_membership_inconsistent");
            }
            foreach(var a in state.Actors.Values)if(a.Travel?.PartyId is not null&&!membership.Contains(a.Id))throw new InvalidDataException("party_membership_incomplete");
        }
        long sequence=state.FirstRetainedSequence-1;
        foreach(var e in state.Events)
        {
            if(e is null||e.Sequence!=++sequence||!state.Actors.ContainsKey(e.Player)||e.Kind is not("Say" or "Talk" or "Msg2Player" or "skill-learned" or "cash" or "skill-maximum" or "sound" or "actor-sfx" or "task1941" or "skill-forgotten" or "interaction-cleared" or "party-left" or "fight-state" or "world-changed" or "position-updated" or "warrant-new-world" or "new-wanted-recovery-return")||e.ChoicesBase64 is null||e.ChoicesBase64.Count>16||e.RecipeIds is {Count:>256})throw new InvalidDataException("learning_event_state");
            if(Convert.FromBase64String(e.TextBase64).Length>4096||e.ChoicesBase64.Any(x=>Convert.FromBase64String(x).Length>4096))throw new InvalidDataException("learning_event_size");
        }
        if(state.NextSequence!=sequence+1)throw new InvalidDataException("learning_event_sequence");
        foreach(var a in state.Actors.Values)
            if(a.CashHistory is{} history)
            {
                if(history.FirstEventSequence>state.NextSequence)throw new InvalidDataException("npc_cash_anchor_event");
                foreach(var e in state.Events.Where(e=>e.Player==a.Id&&e.Kind=="cash"&&e.Sequence>=history.FirstEventSequence))
                    if(history.Receipts.Count(r=>r.Change.EventSequence==e.Sequence)!=1)
                        throw new InvalidDataException("npc_cash_event_missing_receipt");
                foreach(var r in history.Receipts)
                {
                    if(r.Change.EventSequence>=state.NextSequence)throw new InvalidDataException("npc_cash_future_event");
                    if(r.Change.EventSequence<state.FirstRetainedSequence)continue; // Ledger survives ordinary event archiving.
                    var e=state.Events[checked((int)(r.Change.EventSequence-state.FirstRetainedSequence))];
                    if(e.Player!=a.Id||e.Kind!="cash"||e.Value!=r.Change.Delta)
                        throw new InvalidDataException("npc_cash_event_identity");
                }
            }
        // NEW persisted bounds: <=2 MiB exact root-formatted actor section plus
        // <=128 * 24 KiB events and small metadata remain below the 8 MiB reader.
        // 512 actor bytes are reserved before every effectful entry; the pinned
        // source can grow only one fixed skill record or a bounded scalar.
        if(ActorDataBytes(state)>MaximumActorDataBytes)throw new InvalidDataException("actor_data_budget_exceeded");
        if(state.Events.Any(e=>EventBytes(e)>MaximumEventBytes))throw new InvalidDataException("event_byte_budget_exceeded");
    }
    public static string Decode(string base64)=>Gbk().GetString(Convert.FromBase64String(base64));
    private static byte[] Encode(string text)=>Gbk().GetBytes(text);
    private static Encoding Gbk(){Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);}
    private void CloseSession(long player){if(_sessions.Remove(player,out Session? session))session.Vm.Dispose();}
    private void Guard(){ObjectDisposedException.ThrowIf(_disposed,this);}
    private void GuardIdle(){Guard();if(_active is not null)throw new InvalidOperationException("dialogue_reentry_rejected");}
    public void Dispose(){lock(_gate){if(_disposed)return;GuardIdle();foreach(Session s in _sessions.Values)s.Vm.Dispose();_sessions.Clear();_lease?.Dispose();_disposed=true;}}
}
