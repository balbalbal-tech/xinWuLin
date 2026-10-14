using Jianxia2.BusinessHost.Adventure;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
using LegacyPacket = Jianxia2.Shared.Packet;

namespace Jianxia2.BusinessHost;

/// <summary>Explicit NEW source-table projection for a restricted bootstrap.
/// Source IDs must come from verified rows; no model ID is inferred from a filename.
/// Native sample inputs and fixed-region membership remain declared fixture policy.</summary>
public sealed record MobileBootstrapProjection(uint HeroCreateConfigId,uint HeroPrototypeId,uint HeroModelId,
    uint CreatureSpawnId,uint CreaturePrototypeId,uint CreatureModelId,string CreatureName,
    Vector3f CreaturePosition,Vector3f CreatureDirection,int NativeX,int NativeY,byte NativeDirection64,
    ushort InstanceType,string SourceSha256,int CreatureLevel=80)
{
    internal void Validate()
    {
        if(HeroCreateConfigId!=1011||HeroPrototypeId==0||HeroModelId!=0||CreatureSpawnId==0||
            CreaturePrototypeId==0||CreatureModelId==0||string.IsNullOrWhiteSpace(CreatureName)||
            !Finite(CreaturePosition)||!Finite(CreatureDirection)||NativeDirection64>63||
            CreatureLevel<1||SourceSha256 is not{Length:64}||!SourceSha256.All(char.IsAsciiHexDigit))
            throw new InvalidDataException("mobile_bootstrap_source_projection_required");
    }
    private static bool Finite(Vector3f v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
}
public enum MobileBootstrapAudience { HeadlessFixture, GodotStaticBootstrap }
public sealed record MobileBootstrapOptions(MobileBootstrapProjection Projection,int PollMilliseconds=5,
    MobileBootstrapAudience Audience=MobileBootstrapAudience.HeadlessFixture);

public sealed partial class BusinessServer
{
    public const string MobileBootstrapRuntimeMode="gs-business-lua55-mobile-decompressed-bootstrap-v1";
    private MobileBootstrapOptions? _mobileOptions;
    private StableCurrentRegionSampler? _mobileSampler;
    private KCoreServerShell? _mobileCore;
    private MobileFrameClock? _mobileClock;
    private Task? _mobileLoop;
    private bool _mobileStaticRetired;
    private long _mobileAcceptedFrames,_mobileRejectedPolls,_mobileSamples,_mobileNpcUpdates;
    private string AuthenticationRuntimeMode=>_mobileOptions is null?BusinessStore.Mode:MobileBootstrapRuntimeMode;
    private sealed class MobileSelection(uint character,ObjGuid hero,InstGuid instance,Vector3f position)
    {
        internal readonly uint Character=character;
        internal readonly ObjGuid Hero=hero;
        internal readonly InstGuid Instance=instance;
        internal readonly Vector3f Position=position;
        internal bool Ready,CreatureKnown;
        internal int ReceiverIndex;
    }
    private sealed class MobileFrameClock(TimeProvider time):IFrameClock
    {
        private readonly long _origin=time.GetTimestamp();
        public long ElapsedMilliseconds=>checked((long)time.GetElapsedTime(_origin,time.GetTimestamp()).TotalMilliseconds);
        public long WallClockSeconds=>time.GetUtcNow().ToUnixTimeSeconds();
    }
    private static void ValidateMobileBootstrapOptions(BusinessServerOptions o)
    {
        if(o.MobileBootstrap is not{} mobile)return;
        if(mobile.Projection is null)throw new InvalidDataException("mobile_bootstrap_source_projection_required");
        mobile.Projection.Validate();
        if(mobile.Audience is not (MobileBootstrapAudience.HeadlessFixture or MobileBootstrapAudience.GodotStaticBootstrap))
            throw new InvalidDataException("mobile_bootstrap_unknown_audience");
        if(mobile.Audience==MobileBootstrapAudience.GodotStaticBootstrap)MobileBootstrapLaunch.ValidateGodotProjection(mobile.Projection);
        if(mobile.PollMilliseconds is <1 or >1000||o.AdventureNavigationPath is null||
            o.WantedSourceRoot is not null||o.WantedCatalogRoot is not null||o.WantedTurnInRoot is not null||
            o.WantedLifecycleRoot is not null||o.WantedCombatConfig is not null||o.WantedDeathSourceRoot is not null||
            o.WantedExperienceRoot is not null||o.WantedWarrantRoot is not null||o.WantedRecoveryEnabled||o.PlayerGrowthRoot is not null||
            o.StarterStoryRoot is not null||o.StarterStoryEnabled||o.CityTourRoot is not null||o.CombatSkillRoot is not null||
            o.CombatIsolatedQaEnabled||o.CombatQaInitialSeed is not null||o.ActiveSkillQaEnabled||o.ActiveSkillQaInitialSeed is not null||
            o.StarterTrainingRoot is not null||o.StarterTownRoot is not null||o.StarterTownTeacherGuardPolicy is not null||
            o.OrdinaryGrowthRoot is not null||o.OrdinaryGrowthExperienceRoot is not null||o.NoviceHuntingRoot is not null||
            o.OrdinaryCraftingRoot is not null||o.OrdinaryStorageEnabled||o.OrdinaryCombatEnabled||o.AdventurePathEnabled||
            o.FactionTravelEnabled||o.ShaolinNavigationPath is not null||o.Quest283Enabled||o.CombatTestEnabled||
            o.CombatTestMapRoot is not null||o.CombatTestItemRoot is not null||o.CombatTestRulesPath is not null)
            throw new InvalidDataException("mobile_bootstrap_requires_bounded_map100_profile");
    }
    private void InitializeMobileBootstrap(MobileBootstrapOptions? options)
    {
        _mobileOptions=options;if(options is null)return;
        var projection=options.Projection;
        // NEW fixed single-subject primary membership. No dynamic player insert,
        // neighbor AOI, expiry producer, AI or alternate NPC update stage.
        var subject=new StableSourceSubject(projection.CreatureSpawnId,0,()=>new SourceSubjectState(
            0,_mobileStaticRetired?2:0,0,0,0,new(projection.NativeX,projection.NativeY,projection.NativeDirection64,0,255)));
        _mobileSampler=new(0,0,0,0,0,[subject]);
        _mobileClock=new(_time);
        // Empty legacy world set: each accepted core event visits only the bounded
        // sampler below, so no NPC receives two updates from two region loops.
        _mobileCore=new(_mobileClock,new KSubWorldSet(Array.Empty<WorldLoop>()));
    }
    private void StartMobileBootstrapLoop()
    {
        if(_mobileCore is null)return;
        _mobileCore.Init();_mobileLoop=Task.Run(MobileBootstrapLoop);
    }
    private async Task MobileBootstrapLoop()
    {
        using var timer=new PeriodicTimer(TimeSpan.FromMilliseconds(_mobileOptions!.PollMilliseconds),_time);
        try
        {
            while(await timer.WaitForNextTickAsync(_stop.Token))lock(_gate)
            {
                if(_disposed)break;
                if(ObserveUnpublishedRecovery())continue;
                var result=_mobileCore!.Breathe();
                if(!result.Advanced){_mobileRejectedPolls++;continue;}
                _mobileAcceptedFrames++;
                _mobileSampler!.Visit(AcceptedCoreFrame.From(result,_mobileClock!.ElapsedMilliseconds),
                    PublishMobileSample,(_,_)=>_mobileNpcUpdates++);
            }
        }
        catch(OperationCanceledException)when(_stop.IsCancellationRequested){}
        catch
        {
            // A failed source gate cannot leave a live server pretending the
            // selected profile is healthy. Preserve its fault for Dispose/Wait.
            _stop.Cancel();_listener.Stop();throw;
        }
    }
    private static bool MobileControlInbound(ushort op)=>op is Op.AuthRegister or Op.AuthLogin or Op.AuthResume or
        Op.Logout or Op.CharacterList or Op.CharacterSelect or Op.CharacterLeave or Op.Ping or
        AdventureOp.CreationCatalogRequest or AdventureOp.Create;
    private static bool MobileOutboundAllowed(ushort op)=>op is Op.AuthResult or Op.Result or Op.CharacterListResult or
        Op.Pong or AdventureOp.CreationCatalog or AdventureOp.CreateResult or 42 or 43 or 44 or 82 or 83;
    private bool TryHandleMobileProfile(Peer peer,LegacyPacket packet)
    {
        if(!peer.MobileBootstrap)return false;
        if(MobileControlInbound(packet.Opcode))return false; // Its one parser is existing strict JSON.
        if(packet.Opcode!=45){peer.Close();return true;} // No alternate parser or unsupported gameplay.
        try
        {
            MobileWorldCodec.DecodeLoadMapFinish(new(45,packet.Payload));
            if(!MobileAuthority(peer)||peer.MobileWorld is not{} selected){peer.Close();return true;}
            if(selected.Ready)return true; // NEW bounded duplicate-Ready policy: no republish/no cursor reset.
            int index=Enumerable.Range(1,1799).First(i=>!_peers.Values.Any(p=>p.MobileWorld?.ReceiverIndex==i));
            if(!_mobileSampler!.TryAttachReceiver(new(index,selected.Character,checked((int)peer.Id),false)))
                throw new InvalidOperationException("mobile_receiver_attach_failed");
            selected.ReceiverIndex=index;selected.Ready=true;
            SendMobile(peer,MobileWorldCodec.EncodeEnterMap(new(selected.Hero,selected.Instance,selected.Position,new(0,0,1))));
            SendMobile(peer,MobileWorldCodec.EncodeCreateObject(new(selected.Hero,BuildMobileHero(selected)),selected.Hero));
            // Creature discovery is exclusively an accepted source sample event.
        }
        catch(ProtocolException){peer.Close();}
        return true;
    }
    private bool MobileAuthority(Peer peer)=>peer.MobileBootstrap&&_mobileOptions is not null&&
        !peer.TravelTerminal&&!ObserveUnpublishedRecovery()&&AllBusinessSaved&&HasLiveIdentity(peer)&&
        peer.Character is uint id&&_selected.TryGetValue(id,out var owner)&&owner==peer.Id&&
        _store.State.AdventurePlayers.TryGetValue(id,out var player)&&player.Position.Map==100;
    private bool MobileSelectionSupported(Peer peer,uint id)
    {
        if(!peer.MobileBootstrap)return true;
        // Empty/full-state projection is truthful only for this initial policy;
        // never erase an existing developed character's owned inventory/skills.
        if(!_store.State.AdventurePlayers.TryGetValue(id,out var p)||!_store.State.Gameplay.Actors.TryGetValue(id,out var a))return false;
        return AdventureInitialPolicy.ProfileValid(p)&&p.Position==AdventureInitialPolicy.Spawn&&p.AppearanceId==1011&&p.Gender=="male"&&
            p.Experience==0&&p.Sect==0&&p.Route==0&&p.Hp==100&&p.MaxHp==100&&a.Level==1&&a.Skills.Count==0&&
            p.Inventory.Items.Count==0&&p.Inventory.Equipment.Count==0&&p.Inventory.BagSlots.All(v=>v==0)&&
            p.CombatResources is null&&p.OrdinaryGrowth is null&&p.NoviceHunting is null&&p.OrdinaryCrafting is null&&
            p.OrdinaryProgression is null&&p.OrdinaryStorage is null&&p.HeadgearUse is null&&p.Quest283 is null&&
            p.FactionTravel is null&&p.CityTour is null&&p.StarterTraining is null&&p.StarterTown is null&&AllBusinessSaved;
    }
    private void BeginMobileSelection(Peer peer,uint id)
    {
        if(!MobileAuthority(peer))throw new InvalidOperationException("mobile_selection_authority");
        var p=_store.State.AdventurePlayers[id];var pos=AdventureNavigation.Project(p.Position);
        // NEW finite GUID bridge: existing character ID and source spawn ID occupy
        // their proper distinct mobile type domains. Instance UID1 is explicit
        // fixed-map scope policy, not recovered original server allocation.
        var scope=new MobileSelection(id,ObjGuid.Create(id,11),InstGuid.Create(1,25,_mobileOptions!.Projection.InstanceType),new(pos.X,pos.Y,pos.Z));
        peer.MobileWorld=scope;
        SendMobile(peer,MobileWorldCodec.EncodeLoadMap(new(scope.Hero,scope.Instance,new(pos.X,pos.Y,pos.Z,0))));
    }
    private void RetireMobileSelection(Peer peer)
    {
        if(peer.MobileWorld is not{} scope)return;
        if(scope.ReceiverIndex!=0)_mobileSampler!.TryDetachReceiver(scope.ReceiverIndex);
        // Leaving receiver must not remove the shared static creature from any
        // other observer. Client retires its own scope on leave/reconnect.
        peer.MobileWorld=null;
    }
    private HeroCreateBody BuildMobileHero(MobileSelection scope)
    {
        var projection=_mobileOptions!.Projection;var player=_store.State.AdventurePlayers[scope.Character];
        var actor=_store.State.Gameplay.Actors[scope.Character];
        var body=new HeroCreateBody
        {
            Locatable=new(){InstanceGuidConsumedDiscarded=scope.Instance,Position=scope.Position,Direction=new(0,0,1),ModelId=projection.HeroModelId},
            Unit=new(){CharPrototypeId=projection.HeroPrototypeId,IsDead=player.Hp<=0},
            Player=new(){Name=_store.State.Characters[scope.Character].Name,CreateConfigId=projection.HeroCreateConfigId},
            Hero=new(){Inventory=new(){BagCapacity=checked((uint)(player.Inventory.Width*player.Inventory.Height))}}
        };
        body.Values32[4]=actor.Level; // jian2Code Unit.Level.
        // HeroModel0 is the source-defined PlayerController equipment assembly sentinel.
        body.Values64[3]=player.Hp;body.Values64[4]=player.MaxHp;body.Values64[22]=player.Experience;
        // Remaining arrays/empty nested containers are declared NEW restricted
        // bootstrap defaults, not an assertion of complete original player state.
        return body;
    }
    private CreatureCreateBody BuildMobileCreature(MobileSelection scope)
    {
        var p=_mobileOptions!.Projection;
        var body=new CreatureCreateBody
        {
            Locatable=new(){InstanceGuidConsumedDiscarded=scope.Instance,Position=p.CreaturePosition,Direction=p.CreatureDirection,ModelId=p.CreatureModelId},
            Unit=new(){CharPrototypeId=p.CreaturePrototypeId},
            Creature=new(){SpawnId=p.CreatureSpawnId,NameOverride=p.CreatureName}
            // No absolute HP is invented from the source's lossy HP byte.
        };
        body.Values32[4]=p.CreatureLevel;return body;
    }
    private void PublishMobileSample(ObjectSampleForRecipient sample)
    {
        _mobileSamples++;
        if(_mobileStaticRetired||sample.SourceNpcId!=_mobileOptions!.Projection.CreatureSpawnId)return;
        var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==sample.RecipientPlayerIndex);
        if(peer is null||peer.Id!=sample.RecipientLink||!MobileAuthority(peer)||peer.MobileWorld is not{Ready:true} scope||scope.CreatureKnown)return;
        SendMobile(peer,MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(sample.SourceNpcId,10),BuildMobileCreature(scope)),scope.Hero));
        scope.CreatureKnown=true;
    }
    private static void SendMobile(Peer peer,MobilePacket packet)
    {
        if(!peer.MobileBootstrap)throw new InvalidOperationException("mobile_outbound_profile_mismatch");
        // No request replay capture for source world events. All frames still
        // traverse exact-ticket/selection authorization at actual write start.
        peer.Enqueue(FrameCodec.Encode(packet.Opcode,packet.Payload));
    }
    // NEW explicit authoritative fixture-retirement boundary, not an emulated
    // source expiry/removal producer. It does not mutate the immutable main chain.
    internal void RetireMobileBootstrapObject()
    {
        lock(_gate)
        {
            if(_mobileOptions is null||_mobileStaticRetired)return;
            _mobileStaticRetired=true;
            foreach(var peer in _peers.Values)
                if(MobileAuthority(peer)&&peer.MobileWorld is{CreatureKnown:true} scope)
                {SendMobile(peer,MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(_mobileOptions.Projection.CreatureSpawnId,10)));scope.CreatureKnown=false;}
        }
    }
    internal (long Accepted,long Rejected,long Samples,long NpcUpdates,int Cursor,int Receivers,bool LegacyTickerActive) MobileBootstrapDiagnostics
    { get{lock(_gate)return(_mobileAcceptedFrames,_mobileRejectedPolls,_mobileSamples,_mobileNpcUpdates,_mobileSampler?.SharedCursor??0,_mobileSampler?.LinkedReceiverCount??0,_lifecycleTick is not null);} }
}

