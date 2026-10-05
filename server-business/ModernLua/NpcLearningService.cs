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
public sealed record LearningActorSeed(long Id,int Generation,int Level,int Map,IReadOnlyList<LifeSkill> Skills,int X=1607,int Y=2970,NpcEconomy? Economy=null);
public sealed class LearningActor
{
    [JsonRequired] public long Id {get;set;}
    [JsonRequired] public int Generation {get;set;}
    [JsonRequired] public int Level {get;set;}
    [JsonRequired] public int Map {get;set;}
    [JsonRequired] public int X {get;set;}
    [JsonRequired] public int Y {get;set;}
    [JsonRequired] public long Revision {get;set;}=1;
    [JsonRequired] public Dictionary<int,LifeSkill> Skills {get;set;}=[];
    // Absent in older saves means Unknown, never an implicit zero wallet/task.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NpcEconomy? Economy {get;set;}
}
public sealed record LearningEvent(long Sequence,long Player,string Kind,string TextBase64,List<string> ChoicesBase64,int SkillId=0,long Value=0,List<long>? RecipeIds=null,long TargetEntity=0);
public sealed class LearningState
{
    [JsonRequired] public string RuntimeMode {get;set;}=NpcLearningService.Mode;
    [JsonRequired] public int Version {get;set;}=1;
    [JsonRequired] public long NextSequence {get;set;}=1;
    [JsonRequired] public long FirstRetainedSequence {get;set;}=1;
    [JsonRequired] public string ArchiveHead {get;set;}="";
    [JsonRequired] public Dictionary<long,LearningActor> Actors {get;set;}=[];
    [JsonRequired] public List<LearningEvent> Events {get;set;}=[];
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
    internal const int MaximumActorDataBytes=2*1024*1024,ActorGrowthReserveBytes=512,MaximumEventBytes=24*1024;
    public static readonly SourceNpc LiFengShou=new(new("gs-script:100:1607:2970:li-feng-shou",1),"李丰收","村中少年",100,1607,2970,"GS script CreateNpc arguments");
    private static readonly JsonSerializerOptions Json=new(){WriteIndented=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    private static readonly HashSet<string> Implemented=["luaLearnLifeSkill","LearnYes","LearnNo","Info","lifeskill_Info","exit_dialog",
        "update_max_skill_level","update_max_skill_level_ensure","forget_life_skill","forget_now"];
    private readonly object _gate=new();
    private readonly byte[] _module;
    private readonly FileStream _lease;
    private readonly string _file;
    private readonly string _archiveDirectory;
    private readonly byte[] _historyKey=RandomNumberGenerator.GetBytes(32);
    private readonly TimeProvider _time;
    private readonly int _gatherSwitch;
    private readonly LearningState _state;
    private readonly Dictionary<long,Session> _sessions=[];
    private Session? _active;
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
    }

    public NpcLearningService(string dataDirectory,string saveDirectory,IReadOnlyList<LearningActorSeed>? newActors=null,TimeProvider? timeProvider=null,int gatherSwitch=1)
    {
        if(gatherSwitch is not (0 or 1))throw new ArgumentOutOfRangeException(nameof(gatherSwitch));
        _module=VerifiedLearningEntry.Read(dataDirectory);_time=timeProvider??TimeProvider.System;_gatherSwitch=gatherSwitch;
        Directory.CreateDirectory(saveDirectory);
        if(File.Exists(Path.Combine(saveDirectory,"state.json")) || File.Exists(Path.Combine(saveDirectory,"business-state.json")))throw new InvalidDataException("other_business_save_directory_rejected");
        _file=Path.Combine(saveDirectory,"npc-learning-state.json");
        _archiveDirectory=Path.Combine(saveDirectory,"npc-learning-history");
        _lease=new(Path.Combine(saveDirectory,"npc-learning-state.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
        try
        {
            if(File.Exists(_file))
            {
                if(newActors is not null)throw new InvalidOperationException("cannot_reseed_existing_save");
                _state=JsonSerializer.Deserialize<LearningState>(BoundedFile.Read(_file,8*1024*1024),Json)??throw new InvalidDataException("empty_save");
            }
            else
            {
                if(newActors is null || newActors.Count==0)throw new InvalidOperationException("explicit_new_actors_required");
                _state=new();foreach(var a in newActors)_state.Actors.Add(a.Id,new(){Id=a.Id,Generation=a.Generation,Level=a.Level,Map=a.Map,X=a.X,Y=a.Y,Skills=a.Skills.ToDictionary(x=>x.Id),Economy=OwnEconomy(a.Economy)});
            }
            Validate(_state);
            if(_state.ArchiveHead!="")ReadArchive(_state.ArchiveHead,_state.FirstRetainedSequence-1);
            if(newActors is not null)Save();
        }
        catch{_lease.Dispose();throw;}
    }
    public LearningState Snapshot(){lock(_gate){Guard();return JsonSerializer.Deserialize<LearningState>(JsonSerializer.SerializeToUtf8Bytes(_state,Json),Json)!;}}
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
            CloseSession(actor.Id);
            foreach(Session expired in _sessions.Values.Where(s=>_time.GetElapsedTime(s.IssuedAt)>=TimeSpan.FromMinutes(2)).ToArray())CloseSession(expired.Actor.Id);
            if(_sessions.Count>=64)throw new InvalidOperationException("dialogue_capacity_reached");
            LuaVm vm=LuaVm.CreateDialog(Dispatch);
            try{LuaResult loaded=vm.Load(_module);if(!loaded.Success)throw new InvalidOperationException(loaded.Error);}
            catch{vm.Dispose();throw;}
            Session session=new(actor,npc,vm,player.Revision);_sessions.Add(actor.Id,session);
            return Invoke(session,"main");
        }
    }
    public LearningResult Choose(ActorToken actor,NpcToken npc,string sessionId,int revision,string optionToken)
    {
        lock(_gate)
        {
            GuardIdle();LearningActor player=CheckIdentity(actor,npc);
            if(!_sessions.TryGetValue(actor.Id,out Session? session) || session.Id!=sessionId || session.Actor!=actor || session.Npc!=npc || session.Revision!=revision)
                throw new InvalidOperationException("invalid_dialogue_identity_or_revision");
            if(player.Revision!=session.ActorRevision || _time.GetElapsedTime(session.IssuedAt)>=TimeSpan.FromMinutes(2))
            {CloseSession(actor.Id);throw new InvalidOperationException("expired_dialogue");}
            if(!session.Options.TryGetValue(optionToken,out Option? option))throw new InvalidOperationException("option_not_issued_to_session");
            if(!option.Available)return new(false,!_dirty,option.Reason??"feature_not_implemented",null,CopyView(session.View));
            string? admission=EntryAdmission(player,option.Callback);if(admission is not null)return new(false,!_dirty,admission,null,CopyView(session.View));
            if(!PrepareEventRoom())return new(false,false,"history_checkpoint_failed_before_effects",null,CopyView(session.View));
            // Invalidate ALL old choices before any Lua or managed business effect.
            session.Options.Clear();session.View=null;session.Revision++;
            return Invoke(session,option.Callback);
        }
    }
    private LearningResult Invoke(Session session,string entry)
    {
        _active=session;_dirty=true;LuaResult result;
        try{result=session.Vm.RunDialog(session.Actor.Id,entry);}
        finally{_active=null;}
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
                long paymentRevision=NextRevision(player);payment.Cash-=call.A;Changed(player,session,paymentRevision);Emit(player.Id,"cash",[],[],value:-call.A);return DialogHostReply.Integer(1);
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
                long refunded=checked(refund.Cash!.Value+call.A),refundRevision=NextRevision(player);
                refund.Cash=refunded;Changed(player,session,refundRevision);Emit(player.Id,"cash",[],[],value:call.A);return DialogHostReply.Integer(1);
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
    private static NpcEconomy RequireCash(LearningActor player)=>player.Economy?.Cash is null?throw new InvalidOperationException("cash_state_unknown"):player.Economy;
    private static LifeSkill RequireSkill(LearningActor player)=>player.Skills.TryGetValue(3,out LifeSkill? value)?value:throw new InvalidOperationException("required_skill_missing");
    private static long NextRevision(LearningActor player)=>checked(player.Revision+1);
    private static void Changed(LearningActor player,Session session,long next){player.Revision=next;session.ActorRevision=next;}
    private string? EntryAdmission(LearningActor player,string entry)
    {
        int changes=entry switch{"LearnYes"=>1,"update_max_skill_level_ensure"=>2,"forget_now"=>3,_=>0};
        if(player.Revision>long.MaxValue-changes)return "revision_admission_refused";
        if(ActorDataBytes(_state)>MaximumActorDataBytes-ActorGrowthReserveBytes)return "actor_data_budget_exceeded";
        return null;
    }
    internal static int ActorDataBytes(LearningState state)=>JsonSerializer.SerializeToUtf8Bytes(new{Actors=state.Actors},Json).Length;
    private static int EventBytes(LearningEvent entry)=>JsonSerializer.SerializeToUtf8Bytes(new{Events=new[]{entry}},Json).Length;
    private static string? UnavailableReason(string callback,LearningActor player)
    {
        if(!Implemented.Contains(callback))return "feature_not_implemented";
        if(callback is "update_max_skill_level" or "update_max_skill_level_ensure")return player.Economy?.Cash is null?"required_economy_state_unknown":null;
        if(callback is "forget_life_skill" or "forget_now")return player.Economy?.Cash is null||player.Economy.ForgetTask1941 is null||player.Economy.Skill3Recipes is null?"required_economy_state_unknown":null;
        return null;
    }
    private LearningActor CheckIdentity(ActorToken actor,NpcToken npc)
    {
        if(npc!=LiFengShou.Token)throw new InvalidOperationException("unknown_or_stale_npc");
        if(!_state.Actors.TryGetValue(actor.Id,out LearningActor? player)||player.Generation!=actor.Generation)throw new InvalidOperationException("unknown_or_stale_actor");
        if(player.Map!=LiFengShou.Map)throw new InvalidOperationException("npc_not_in_actor_map");
        return player;
    }
    private void Emit(long player,string kind,byte[] text,List<string> choices,int skill=0,long value=0,List<long>? recipes=null,long target=0)
    {
        if(_state.Events.Count>=EventWindow)throw new InvalidOperationException("event_reservation_exhausted");
        LearningEvent entry=new(_state.NextSequence,player,kind,Convert.ToBase64String(text),choices,skill,value,recipes,target);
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
        BeforeSave?.Invoke();Validate(_state);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(_state,Json);
        if(bytes.Length>8*1024*1024)throw new InvalidDataException("save_size_limit");
        string temp=_file+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{using(FileStream f=new(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){f.Write(bytes);f.Flush(true);}File.Move(temp,_file,true);_dirty=false;}
        finally{if(File.Exists(temp))File.Delete(temp);}
    }
    private static void Validate(LearningState state)
    {
        if(state.RuntimeMode!=Mode || state.Version!=1 || state.Actors is null || state.Events is null || state.Actors.Count is <1 or >1000 || state.Events.Count>128 || state.FirstRetainedSequence<1 || (state.FirstRetainedSequence-1)%64!=0 || (state.FirstRetainedSequence==1?state.ArchiveHead!="":!IsHash(state.ArchiveHead)))throw new InvalidDataException("learning_save_schema");
        foreach(var pair in state.Actors)
        {
            LearningActor a=pair.Value;
            if(a is null||a.Id!=pair.Key||a.Id<=0||a.Generation<=0||a.Level<1||a.Map<=0||a.Revision<1||a.Skills is null||a.Skills.Count>7)throw new InvalidDataException("learning_actor_state");
            foreach(var skill in a.Skills)if(skill.Value is null||skill.Key!=skill.Value.Id||skill.Key is <1 or >7||skill.Value.Level is <1 or >99||skill.Value.Maximum<skill.Value.Level||skill.Value.Maximum>99)throw new InvalidDataException("learning_skill_state");
            if(a.Economy is NpcEconomy e && (e.Cash is <0 || e.Skill3Recipes is {Count:>256} || (e.Skill3Recipes is not null && (e.Skill3Recipes.Any(id=>id<=0)||e.Skill3Recipes.Distinct().Count()!=e.Skill3Recipes.Count||(!a.Skills.ContainsKey(3)&&e.Skill3Recipes.Count!=0)))))throw new InvalidDataException("npc_economy_state");
        }
        long sequence=state.FirstRetainedSequence-1;
        foreach(var e in state.Events)
        {
            if(e is null||e.Sequence!=++sequence||!state.Actors.ContainsKey(e.Player)||e.Kind is not("Say" or "Talk" or "Msg2Player" or "skill-learned" or "cash" or "skill-maximum" or "sound" or "actor-sfx" or "task1941" or "skill-forgotten")||e.ChoicesBase64 is null||e.ChoicesBase64.Count>16||e.RecipeIds is {Count:>256})throw new InvalidDataException("learning_event_state");
            if(Convert.FromBase64String(e.TextBase64).Length>4096||e.ChoicesBase64.Any(x=>Convert.FromBase64String(x).Length>4096))throw new InvalidDataException("learning_event_size");
        }
        if(state.NextSequence!=sequence+1)throw new InvalidDataException("learning_event_sequence");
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
    public void Dispose(){lock(_gate){if(_disposed)return;GuardIdle();foreach(Session s in _sessions.Values)s.Vm.Dispose();_sessions.Clear();_lease.Dispose();_disposed=true;}}
}
