using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    private sealed record SelfSupportRoot(long Epoch,object Hero,uint Serial,ulong Instance,int Stage);
    private SelfSupportRoot? _selfSupportRoot;
    private uint _selfSupportLastSerial;
    public MobileSelfSupportState? SelfSupportState=>CanUseBladeRootPresentation?_tumoState?.SelfSupport:null;
    public bool SelfSupportPending=>_selfSupportRoot is not null;
    public bool CanCastSelfSupport=>CanUseBladeRootPresentation&&TumoIdle&&!TumoPending&&
        _tumoState is{Saved:true,SelfSupport:{Granted:true,Available:true}}&&MobileSelfSupportContract.WeaponAllowed(_tumoState.Weapon)&&
        Presentation.CurrentMp>=MobileSelfSupportContract.ManaCost&&_combatSpeedEpoch!=0&&_tumoSerial<uint.MaxValue;
    public bool TryCastSelfSupport()
    {
        if(!CanCastSelfSupport)return false;
        var motion=RepeatedPath!.Motion;
        if(!MobileTargetCastDirection.IsLegal(motion.Direction))return false;
        uint serial=++_tumoSerial;_selfSupportLastSerial=serial;
        var packet=MobileWorldCodec.EncodeSpellCastRequest(new(MobileSelfSupportContract.DisplaySkillId,serial,HeroGuid,motion.Position,
            _combatSpeedEpoch,motion.Position,motion.Direction));
        _selfSupportRoot=new(ScopeEpoch,Presentation.Hero!,serial,0,0);
        _tumoRequestedAt=_milliseconds();_tumoError="";
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_tumoCancellation.Token);
        return true; // No predicted state, healing, damage, MP, animation or sound.
    }
    private void ObserveSelfSupportState(MobileTumoDemoState state)
    {
        if(state.SelfSupport is not{} support)return;
        if(!BladeRootMode||!MobileSelfSupportContract.Valid(support)||!support.Granted||support.Available!=(support.Status=="ready")||
            support.Status is not("save_pending" or "dead" or "busy" or "weapon_required" or "cooldown" or "moving" or "mana_insufficient" or "ready" or "capacity_exhausted")||
            support.Available&&(!state.Saved||support.PendingSerial!=0))throw new InvalidDataException("support_state_domain");
        if(_tumoState?.SelfSupport is{} prior&&(support.Revision<prior.Revision||support.LastAcceptedMs<prior.LastAcceptedMs||support.ReadyAtMs<prior.ReadyAtMs))
            throw new InvalidDataException("support_state_regression");
        if(_selfSupportRoot is{} held&&support.PendingSerial==held.Serial&&held.Instance!=0&&support.PendingInstance!=held.Instance)
            throw new InvalidDataException("support_pending_instance");
    }
    private void RetireSelfSupport(){_selfSupportRoot=null;_selfSupportVisualEvents.Clear();}
    private bool TryReceiveMobileSelfSupportWorld(MobilePacket packet)
    {
        if(!BladeRootMode)return false;
        if(packet.Opcode==188)
        {
            var reply=MobileWorldCodec.DecodeSpellCastResponse(packet);
            if(reply.SpellSerial!=_selfSupportLastSerial||reply.SpellSerial==0)return false;
            if(_selfSupportRoot is not{} root)return true; // Retired response is never rebound.
            RequireSelfSupport(root,reply.SpellSerial,HeroGuid,HeroGuid);
            if(reply.Error!=0)
            {
                if(reply.InstanceId!=0||root.Instance!=0)throw new InvalidDataException("support_rejection_order");
                FinishSelfSupport();return true;
            }
            if(reply.InstanceId==0||root.Instance!=0)throw new InvalidDataException("support_response_order");
            _selfSupportRoot=root with{Instance=reply.InstanceId};return true;
        }
        if(packet.Opcode is 193 or 194 or 195)
        {
            var stage=MobileWorldCodec.DecodeSpellStage(packet);
            if(stage.SpellId!=MobileSelfSupportContract.DisplaySkillId)return false;
            if(stage.SpellSerial==0||stage.SpellSerial>_selfSupportLastSerial)throw new InvalidDataException("support_unsolicited_stage");
            if(_selfSupportRoot is not{} root||stage.SpellSerial<root.Serial)return true;
            RequireSelfSupport(root,stage.SpellSerial,stage.Caster,stage.Target);
            int expected=packet.Opcode-192;
            if(root.Instance==0||stage.InstanceId!=root.Instance||root.Stage+1!=expected||stage.Level!=1||stage.SubSkillId!=0||stage.Flags!=0||stage.CastSpeed!=1||!MobileTargetCastDirection.IsLegal(stage.Direction)||
                stage.AnimationTime!=(packet.Opcode==195?MobileSelfSupportContract.CastMs:0u))throw new InvalidDataException("support_stage_domain");
            _selfSupportRoot=root with{Stage=expected};AddSelfSupportVisual(root,packet.Opcode);return true;
        }
        if(packet.Opcode==197)
        {
            var stop=MobileWorldCodec.DecodeSpellStop(packet);
            if(stop.SpellId!=MobileSelfSupportContract.DisplaySkillId)return false;
            if(stop.SpellSerial==0||stop.SpellSerial>_selfSupportLastSerial)throw new InvalidDataException("support_unsolicited_stop");
            if(_selfSupportRoot is not{} root||stop.SpellSerial<root.Serial)return true;
            RequireSelfSupport(root,stop.SpellSerial,stop.Caster,stop.Target);
            if(root.Instance==0||stop.InstanceId!=root.Instance||root.Stage!=3||stop.Level!=1||stop.InterruptBy!=0||stop.Flags!=0)
                throw new InvalidDataException("support_stop_domain");
            AddSelfSupportVisual(root,197,stop.IsCanceled);FinishSelfSupport();return true;
        }
        return false;
    }
    private void RequireSelfSupport(SelfSupportRoot root,uint serial,ObjGuid caster,ObjGuid target)
    {
        if(!CanUseBladeRootPresentation||root.Epoch!=ScopeEpoch||!ReferenceEquals(root.Hero,Presentation.Hero)||root.Serial!=serial||caster!=HeroGuid||target!=HeroGuid)
            throw new InvalidDataException("support_root_owner");
    }
    private void FinishSelfSupport()
    {_selfSupportRoot=null;_tumoAwaitFresh=true;_tumoFreshFloor=_tumoState?.StateSequence??0;}
}
