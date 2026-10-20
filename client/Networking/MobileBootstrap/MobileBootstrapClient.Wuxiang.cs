using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    private sealed record WuxiangRoot(long Epoch,object Hero,uint Serial,ulong Instance,int Stage);
    private WuxiangRoot? _wuxiangRoot;
    private uint _wuxiangLastSerial;
    public MobileWuxiangState? WuxiangState=>CanUseBladeRootPresentation?_tumoState?.Wuxiang:null;
    public bool WuxiangPending=>_wuxiangRoot is not null;
    public bool CanCastWuxiang=>CanUseBladeRootPresentation&&TumoIdle&&!TumoPending&&
        _tumoState is{Saved:true,Wuxiang:{Granted:true,Available:true}}&&_tumoState.Weapon is{Known:true,Approved:true,BagSlot:-1,Type:MobileWuxiangContract.WeaponType}&&
        Presentation.CurrentMp>=MobileWuxiangContract.ManaCost&&_combatSpeedEpoch!=0&&_tumoSerial<uint.MaxValue;
    public bool TryCastWuxiang()
    {
        if(!CanCastWuxiang)return false;
        var motion=RepeatedPath!.Motion;
        if(!MobileTargetCastDirection.IsLegal(motion.Direction))return false;
        uint serial=++_tumoSerial;_wuxiangLastSerial=serial;
        var packet=MobileWorldCodec.EncodeSpellCastRequest(new(MobileWuxiangContract.UnitySpellId,serial,HeroGuid,motion.Position,
            _combatSpeedEpoch,motion.Position,motion.Direction));
        _wuxiangRoot=new(ScopeEpoch,Presentation.Hero!,serial,0,0);
        _tumoRequestedAt=_milliseconds();_tumoError="";
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_tumoCancellation.Token);
        return true; // No predicted state, healing, damage, MP, animation or sound.
    }
    private void ObserveWuxiangState(MobileTumoDemoState state)
    {
        if(state.Wuxiang is not{} support)return;
        if(!BladeRootMode||!MobileWuxiangState.Valid(support)||!support.Granted||support.Available!=(support.Status=="ready")||
            support.Status is not("save_pending" or "dead" or "busy" or "weapon_required" or "source_unavailable" or "cooldown" or "moving" or "mana_insufficient" or "ready" or "capacity_exhausted")||
            support.Available&&(!state.Saved||support.PendingSerial!=0))throw new InvalidDataException("wuxiang_state_domain");
        if(_tumoState?.Wuxiang is{} prior&&(support.Revision<prior.Revision||support.LastAcceptedMs<prior.LastAcceptedMs||support.ReadyAtMs<prior.ReadyAtMs))
            throw new InvalidDataException("wuxiang_state_regression");
        if(_wuxiangRoot is{} held&&support.PendingSerial==held.Serial&&held.Instance!=0&&support.PendingInstance!=held.Instance)
            throw new InvalidDataException("wuxiang_pending_instance");
    }
    private void RetireWuxiang(){_wuxiangRoot=null;_wuxiangVisualEvents.Clear();}
    private bool TryReceiveMobileWuxiangWorld(MobilePacket packet)
    {
        if(!BladeRootMode)return false;
        if(packet.Opcode==188)
        {
            var reply=MobileWorldCodec.DecodeSpellCastResponse(packet);
            if(reply.SpellSerial!=_wuxiangLastSerial||reply.SpellSerial==0)return false;
            if(_wuxiangRoot is not{} root)return true; // Retired response is never rebound.
            RequireWuxiang(root,reply.SpellSerial,HeroGuid,HeroGuid);
            if(reply.Error!=0)
            {
                if(reply.InstanceId!=0||root.Instance!=0)throw new InvalidDataException("wuxiang_rejection_order");
                FinishWuxiang();return true;
            }
            if(reply.InstanceId==0||root.Instance!=0)throw new InvalidDataException("wuxiang_response_order");
            _wuxiangRoot=root with{Instance=reply.InstanceId};return true;
        }
        if(packet.Opcode is 193 or 194 or 195)
        {
            var stage=MobileWorldCodec.DecodeSpellStage(packet);
            if(stage.SpellId!=MobileWuxiangContract.UnitySpellId)return false;
            if(stage.SpellSerial==0||stage.SpellSerial>_wuxiangLastSerial)throw new InvalidDataException("wuxiang_unsolicited_stage");
            if(_wuxiangRoot is not{} root||stage.SpellSerial<root.Serial)return true;
            RequireWuxiang(root,stage.SpellSerial,stage.Caster,stage.Target);
            int expected=packet.Opcode-192;
            if(root.Instance==0||stage.InstanceId!=root.Instance||root.Stage+1!=expected||stage.Level!=1||stage.SubSkillId!=0||stage.Flags!=0||stage.CastSpeed!=1||!MobileTargetCastDirection.IsLegal(stage.Direction)||
                stage.AnimationTime!=(packet.Opcode==195?MobileWuxiangContract.CastMs:0u))throw new InvalidDataException("wuxiang_stage_domain");
            _wuxiangRoot=root with{Stage=expected};AddWuxiangVisual(root,packet.Opcode);return true;
        }
        if(packet.Opcode==197)
        {
            var stop=MobileWorldCodec.DecodeSpellStop(packet);
            if(stop.SpellId!=MobileWuxiangContract.UnitySpellId)return false;
            if(stop.SpellSerial==0||stop.SpellSerial>_wuxiangLastSerial)throw new InvalidDataException("wuxiang_unsolicited_stop");
            if(_wuxiangRoot is not{} root||stop.SpellSerial<root.Serial)return true;
            RequireWuxiang(root,stop.SpellSerial,stop.Caster,stop.Target);
            if(root.Instance==0||stop.InstanceId!=root.Instance||root.Stage!=3||stop.Level!=1||stop.InterruptBy!=0||stop.Flags!=0)
                throw new InvalidDataException("wuxiang_stop_domain");
            AddWuxiangVisual(root,197,stop.IsCanceled);FinishWuxiang();return true;
        }
        return false;
    }
    private void RequireWuxiang(WuxiangRoot root,uint serial,ObjGuid caster,ObjGuid target)
    {
        if(!CanUseBladeRootPresentation||root.Epoch!=ScopeEpoch||!ReferenceEquals(root.Hero,Presentation.Hero)||root.Serial!=serial||caster!=HeroGuid||target!=HeroGuid)
            throw new InvalidDataException("wuxiang_root_owner");
    }
    private void FinishWuxiang()
    {_wuxiangRoot=null;_tumoAwaitFresh=true;_tumoFreshFloor=_tumoState?.StateSequence??0;}
}
