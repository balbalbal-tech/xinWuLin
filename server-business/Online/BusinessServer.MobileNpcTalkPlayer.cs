using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.PlayerTaskSetter;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Internal explicit integration domain. The existing default-off RPC adapter
    // remains unchanged; this does not install a network opcode or a timer.
    internal void ExecuteMobileOriginalNpcTalk(uint character,ObjGuid target,
        IsolatePreExportScope isolate,VerifiedNpcScriptIdentity script,string missionResourceDirectory)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(_mobileOptions?.EnableNpcDialogueTest!=true||!MobileBoundedPortalLifetimeEnabled)
                throw new NotSupportedException("mobile_original_npc_talk_test_domain_required");
            var lease=CaptureMobilePlayerSender(character);
            var peer=ValidateMobilePlayerSender(lease);
            if(!ReferenceEquals(isolate,_mobileTaskEventScope))throw new InvalidOperationException("npc_talk_host_center_changed");
            var proof=ResolveMobileNpcDialogueTarget(peer,target);
            script.ValidateLive();
            var actualTarget=new MobileNpcTalkTarget(this,lease,proof,script);
            actualTarget.ValidateLive();
            var player=new MobileNpcTalkPlayer(this,lease,isolate,actualTarget);
            BindMobileNpcTalkMissionOwner(isolate,missionResourceDirectory);
            try
            {
                // NEW bounded interaction target admission, after the actual
                // completed same-scope owner has been checked by mission binding.
                // These source field effects are not original cmd4/FIFO lookup.
                lease.Registry.BindBoundedPlayerTalkTarget(lease.Runtime,proof.NpcRoot);
                actualTarget.ValidateLive();
                isolate.DispatchNpcTalk(player,actualTarget,(name,npcName,index,text)=>
                    TriggerMobileNpcTalkMission(isolate,lease,actualTarget,name,npcName,index,text));
            }
            catch(Exception error)
            {
                RetireMobileNpcTalkMissionOwner(isolate);
                // If native did not return normally or source restoration failed,
                // the actual Player cannot service another request with stale P875.
                if(error.Message is "npc_talk_native_return_unverified_player_must_retire" or "npc_talk_script_restore_failed")
                {peer.EnterRecoveryMode();peer.Close();}
                throw;
            }
        }
    }
    private sealed class MobileNpcTalkTarget(BusinessServer host,MobilePlayerSenderLease lease,
        MobileNpcDialogueProof proof,VerifiedNpcScriptIdentity script):NpcTalkTargetLease
    {
        internal override void ValidateLive()
        {
            if(!Monitor.IsEntered(host._gate))throw new InvalidOperationException("npc_talk_host_gate_required");
            var peer=host.ValidateMobilePlayerSender(lease);
            var current=host.ResolveMobileNpcDialogueTarget(peer,proof.Target);
            if(!proof.SameInteractionOwner(current)||!ReferenceEquals(proof.PlayerLease,lease))
                throw new InvalidOperationException("npc_talk_target_creation_changed");
            script.ValidateLive();
        }
        private Recovered_NpcFreshConstruction Root()
        {
            ValidateLive();
            if(proof.NpcRoot is not Recovered_NpcFreshConstruction root||root.CurrentVirtualType!="KNpc")
                throw new NotSupportedException("npc_talk_target_virtual_type");
            return root;
        }
        internal override int ReadNpcIndex()
        {int value=Root().CurrentIndexAt0c;if(value<=0)throw new InvalidOperationException("npc_talk_target_pool_index");ValidateLive();return value;}
        internal override ReadOnlyMemory<byte> ReadNameBytes()
        {
            var facts=Root().CopyCurrentRange(0xac,32);
            byte[] bytes=new byte[32];
            for(int i=0;i<32;i++)
            {if(!facts[i].IsKnown||facts[i].Value is not byte value)throw new NotSupportedException("npc_talk_target_name_unknown");bytes[i]=value;}
            int length=Array.IndexOf(bytes,(byte)0);
            if(length<0||!bytes.AsSpan(0,length).SequenceEqual(Convert.FromHexString("C0EEB7E1CAD5")))
                throw new InvalidOperationException("npc_talk_target_source_name_changed");
            ValidateLive();return bytes.AsMemory(0,length).ToArray();
        }
        internal override NpcTalkWorldPosition ReadWorldPosition()
        {
            var root=Root();
            var entry=host._mobileOrdinaryMaps!.FindSource(proof.Target.Uid)??throw new InvalidOperationException("npc_talk_target_missing");
            var world=entry.LoadedWorld??throw new NotSupportedException("npc_talk_target_world_unknown");
            var projected=entry.Creature.InspectProjectedState();var location=projected.SourcePoint.Location;
            if(world.IsRetired||host._mobileTypedWorlds is null||world.WorldIndex<0||world.WorldIndex>=host._mobileTypedWorlds.Count||
                unchecked((int)root.ReadKnownDword(0x74))!=world.WorldIndex||!ReferenceEquals(projected.RootLifetime,root)||
                !ReferenceEquals(location.World,world)||location.Region is not New_MobileRegionOwner region||
                !ReferenceEquals(region.World,world)||!ReferenceEquals(world.Regions[location.RegionArrayIndex],region))
                throw new InvalidOperationException("npc_talk_target_position_owner");
            int x=checked((int)(region.OriginX+(long)location.CellX*32+(location.OffsetXQ10>>10)));
            int y=checked((int)(region.OriginY+(long)location.CellY*32+(location.OffsetYQ10>>10)));
            if(x!=projected.SourcePoint.ClassifiedNativeX||y!=projected.SourcePoint.ClassifiedNativeY||
                projected.Location.BaseX+(projected.Location.OffsetX>>10)!=x||projected.Location.BaseY+(projected.Location.OffsetY>>10)!=y)
                throw new InvalidOperationException("npc_talk_target_position_roundtrip");
            ValidateLive();return new(world.Descriptor.MapId,x/32,y/32);
        }
        internal override int ResolveSubWorldIndex(int mapId)=>throw new NotSupportedException("npc_talk_instance_subworld_mapping_unavailable");
        internal override int ReadMapTemplate(int worldIndex)=>throw new NotSupportedException("npc_talk_instance_template_unavailable");
        internal override VerifiedNpcScriptIdentity? ReadScript()
        {
            var root=Root();script.ValidateLive();
            byte[] expected=script.PathBytes.ToArray();var facts=root.CopyCurrentRange(0x1058,80);
            for(int i=0;i<80;i++)
                if(!facts[i].IsKnown||facts[i].Value!=(i<expected.Length?expected[i]:(byte)0))
                    throw new InvalidOperationException("npc_talk_target_script_path_changed");
            if(root.ReadKnownDword(0x10f8)!=script.ScriptId)throw new InvalidOperationException("npc_talk_target_script_hash_changed");
            ValidateLive();return script;
        }
    }
    private sealed class MobileNpcTalkPlayer(BusinessServer host,MobilePlayerSenderLease lease,
        IsolatePreExportScope isolate,NpcTalkTargetLease target):NpcTalkPlayerLease
    {
        internal override void ValidateLive()
        {
            if(!Monitor.IsEntered(host._gate))throw new InvalidOperationException("npc_talk_host_gate_required");
            _=host.ValidateMobilePlayerSender(lease);
            if(!ReferenceEquals(isolate,host._mobileTaskEventScope))
                throw new InvalidOperationException("npc_talk_host_center_changed");
            target.ValidateLive();
        }
        private T Read<T>(Func<T> actualRead)
        {ValidateLive();T value=actualRead();ValidateLive();return value;}
        private Recovered_NpcFreshConstruction PairedRoot()
        {
            var actual=lease.Registry.InspectPlayerBacking(lease.Runtime);
            if(!ReferenceEquals(actual.PlayerLifetime,lease.PlayerLifetime)||actual.PlayerAddress!=lease.PlayerAddress||
               actual.NpcLifetime is not Recovered_NpcFreshConstruction root||root.CurrentVirtualType!="KNpc"||
               lease.Registry.ReadPlayer32(lease.Runtime,checked(lease.PlayerAddress+0x178))!=(uint)actual.NpcPoolIndex)
                throw new InvalidOperationException("npc_talk_paired_root_identity");
            return root;
        }
        internal override int ReadPlayerIndex()=>Read(()=>
        {
            int value=unchecked((int)PairedRoot().ReadKnownDword(0x13c));
            if(value!=lease.Registry.InspectPlayerBacking(lease.Runtime).PlayerPoolIndex)
                throw new InvalidOperationException("npc_talk_paired_player_index");
            return value;
        });
        internal override int ReadPlayerIdSigned()=>Read(()=>unchecked((int)PairedRoot().ReadKnownDword(8)));
        internal override int ReadSubWorldIndex()=>Read(()=>lease.Registry.ReadPlayerSubWorldIndex(lease.Runtime));
        internal override uint ReadRestrictionStateFlag()=>Read(()=>lease.Registry.ReadPlayer32(lease.Runtime,checked(lease.PlayerAddress+0x6838)));
        internal override uint ReadRestrictionElapsed()=>Read(()=>lease.Registry.ReadPlayer32(lease.Runtime,checked(lease.PlayerAddress+0x683c)));
        internal override NpcTalkWorldPosition ReadWorldPosition()
        {
            ValidateLive();
            var value=host.ReadMobileNpcTalkPlayerWorldPosition(isolate,lease);
            ValidateLive();
            return new(value.Map,value.X,value.Y);
        }
        internal override ReadOnlyMemory<byte>? ReadTargetNameBytes()
        {
            ValidateLive();
            byte[]? value=lease.Registry.ReadBoundedPlayerTalkTargetName(lease.Runtime);
            ValidateLive();
            return value is null?null:new ReadOnlyMemory<byte>(value);
        }
        internal override int ReadSubSystemOpen(int index)
        {
            ValidateLive();
            int value=host.ReadMobileNpcTalkSubSystemOpen(isolate,lease,index);
            ValidateLive();
            return value;
        }
        internal override int ReadLifeSkillLevel(int category,int skill)
        {
            ValidateLive();
            int value=host.ReadMobileNpcTalkLifeSkillLevel(isolate,lease,category,skill);
            ValidateLive();return value;
        }
        internal override void IssueSay(ReadOnlyMemory<byte> title,IReadOnlyList<ReadOnlyMemory<byte>> options)
        {
            ValidateLive();
            host.IssueMobileOriginalNpcSay(isolate,lease,target,title,options);
            ValidateLive();
        }
        internal override int ReadLevel()=>Read(()=>host.ReadMobileOriginalNpcLevel(isolate,lease));
        internal override void IssueTalk(int count,ReadOnlyMemory<byte> callback,ReadOnlyMemory<byte> text)
        {
            ValidateLive();host.IssueMobileOriginalNpcTalkText(isolate,lease,target,count,callback,text);ValidateLive();
        }
        internal override int ReadLastLoginTime()=>Read(()=>host.ReadMobileLastLoginTime(lease));
        internal override int ReadTeamSize()=>Read(()=>lease.Registry.ReadPlayerTeamSize(lease.Runtime));
        internal override int ReadTask(int key)=>Read(()=>lease.Registry.InspectPlayerCurrentTaskValue(lease.Runtime,key));
        internal override void WriteTask(int key,int value,int access)
        {
            ValidateLive();
            if(key!=3123||access!=11)throw new NotSupportedException("npc_talk_task_write_domain");
            var peer=host.ValidateMobilePlayerSender(lease);
            if(!peer.TaskValueNotificationsAccepted)throw new NotSupportedException("mobile_task_notification_not_negotiated");
            var configuration=host.MobileTaskConfiguration??throw new InvalidOperationException("mobile_task_configuration_missing");
            var memory=new MobileBitTaskMemory(host,lease,configuration);memory.RequireEmptyMissions();
            var setter=new Recovered_PlayerTaskSetter(memory,configuration,memory.Missions,
                new MobileNpcTalkTaskEvents(host,lease,isolate,this),new UnsupportedChatTaskServices(),host.CreateMobileTaskNotificationSender(lease));
            _=setter.SetSaveVal7e6212(checked(lease.PlayerAddress+0x68f8),key,value,1,access);
            ValidateLive();
        }
        internal override NpcTalkScriptBorrow BorrowCurrentScript(uint scriptId)
        {
            ValidateLive();
            var invocation=lease.Registry.BeginPlayerScriptInvocation(lease.Runtime,scriptId);
            return new MobileNpcTalkScriptBorrow(host,lease,invocation);
        }
        internal override void SetCurrentNpcScript(VerifiedNpcScriptIdentity script)
        {
            ValidateLive();script.ValidateLive();
            lease.Registry.AssignPlayerFixedLearningScript(lease.Runtime,script.PathBytes.Span,script.ScriptId);
            script.ValidateLive();ValidateLive();
        }
    }
    private sealed class MobileNpcTalkScriptBorrow(BusinessServer host,MobilePlayerSenderLease lease,
        NewMobileRuntimeRegistry.PlayerScriptInvocation invocation):NpcTalkScriptBorrow
    {
        internal override void RestoreAfterOrdinaryReturn()
        {
            // Source return cleanup requires the exact live Player, not continued
            // existence of the NPC target. No current-ID equality is imposed.
            _=host.ValidateMobilePlayerSender(lease);
            invocation.RestoreAfterOrdinaryReturn();
            _=host.ValidateMobilePlayerSender(lease);
        }
    }
    private sealed class MobileNpcTalkTaskEvents(BusinessServer host,MobilePlayerSenderLease lease,
        IsolatePreExportScope scope,NpcTalkPlayerLease player):IExternal_PlayerTaskEvents
    {
        public ulong GetCenterD6d65a()
        {
            _=host.ValidateMobilePlayerSender(lease);
            if(!ReferenceEquals(scope,host._mobileTaskEventScope))throw new InvalidOperationException("npc_talk_task_center_changed");
            return MobileTaskCenterAddress;
        }
        public void DispatchD6d774(ulong center,ulong owner,string format,string name,int key,int oldValue,int requested)
        {
            _=host.ValidateMobilePlayerSender(lease);
            if(center!=MobileTaskCenterAddress||owner!=lease.PlayerAddress||key!=3123||
               format!=Recovered_PlayerTaskSetter.ChangeFormat||name!=Recovered_PlayerTaskSetter.ChangeEvent)
                throw new InvalidOperationException("npc_talk_task_event_identity");
            scope.DispatchTaskValueChangeFromNpcTalk(player,key,oldValue,requested);
            _=host.ValidateMobilePlayerSender(lease);
        }
    }
}
