using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _femaleEquipmentContact;
    private object? _femaleEquipmentContactDeath,_femaleEquipmentContactHero,_femaleEquipmentViewToken,_femaleEquipmentPriorState;
    private bool _femaleEquipmentOpenAfterState,_femaleEquipmentContactQueued;
    private string _femaleEquipmentSignature="";
    private bool FemaleEquipmentOwnerCurrent(MobileBootstrapClient owner)=>MobileBootstrapEnabled&&_mobileFemaleEquipmentEnabled&&
        ReferenceEquals(owner,_mobile)&&!_mobileExiting&&!_leaving&&!_logoutPending&&_adventure.HeroReady&&owner.CanUseFemaleEquipment&&owner.CanMutateLivingHero;
    private bool FemaleEquipmentContactCurrent(MobileNpcSelection selected)=>FemaleEquipmentOwnerCurrent(selected.Owner)&&
        ReferenceEquals(selected.Owner.Presentation.Hero,_femaleEquipmentContactHero)&&selected.Entry.Guid==ObjGuid.Create(24849,10)&&
        ReferenceEquals(selected.Owner.OrdinaryScope,selected.Scope)&&selected.Scope.Current(selected.Entry)&&
        ReferenceEquals(selected.Entry.CreationIdentity,selected.Creation)&&ReferenceEquals(selected.Entry.DeathIdentity,_femaleEquipmentContactDeath)&&
        !selected.Entry.Snapshot().Body.Unit.IsDead&&selected.Owner.RepeatedPath is {ActiveOperation:null,Motion.Moving:false} path&&selected.Owner.MovementWritesCompleted&&
        !selected.Owner.MovementWritesFailed&&MobileNpcDistance(path.Motion.Position,selected.Entry.Snapshot().Body.Locatable.Position)<=2d;
    private void CloseMobileFemaleEquipment()
    {
        _femaleEquipmentContact=null;_femaleEquipmentContactDeath=_femaleEquipmentContactHero=_femaleEquipmentViewToken=_femaleEquipmentPriorState=null;
        _femaleEquipmentOpenAfterState=_femaleEquipmentContactQueued=false;_femaleEquipmentSignature="";
        _ui?.CloseMobileFemaleEquipment();
    }
    private void OpenMobileFemaleEquipment(MobileNpcSelection selected)
    {
        CloseMobileFemaleEquipment();_femaleEquipmentContactDeath=selected.Entry.DeathIdentity;_femaleEquipmentContactHero=selected.Owner.Presentation.Hero;
        if(!FemaleEquipmentContactCurrent(selected))return;
        _femaleEquipmentContact=selected;_femaleEquipmentPriorState=selected.Owner.FemaleEquipment.Value;
        _femaleEquipmentOpenAfterState=selected.Owner.TryRequestFemaleEquipmentState();RenderMobileFemaleEquipment(selected);
        if(!_femaleEquipmentOpenAfterState)_ui.ShowMobileFemaleEquipmentError("状态查询未发出，请关闭后重新交谈。");
    }
    private void ProcessMobileFemaleEquipment()
    {
        if(_mobile is not {} owner||!FemaleEquipmentOwnerCurrent(owner)){CloseMobileFemaleEquipment();return;}
        if(_femaleEquipmentContact is not {} selected)return;
        if(!FemaleEquipmentContactCurrent(selected)||!_ui.MobileFemaleEquipmentOpen){CloseMobileFemaleEquipment();return;}
        var snapshot=owner.FemaleEquipment;
        if(_femaleEquipmentOpenAfterState&&snapshot.State==MobileFemaleEquipmentLoadState.Ready&&snapshot.Value is not null&&!ReferenceEquals(snapshot.Value,_femaleEquipmentPriorState))
        {
            _femaleEquipmentOpenAfterState=false;_femaleEquipmentContactQueued=owner.TryOpenFemaleEquipment();
            if(!_femaleEquipmentContactQueued){RenderMobileFemaleEquipment(selected);_ui.ShowMobileFemaleEquipmentError("交谈请求未发出，请关闭后重新交谈。");return;}
        }
        RenderMobileFemaleEquipment(selected);
    }
    private void RenderMobileFemaleEquipment(MobileNpcSelection selected)
    {
        var snapshot=selected.Owner.FemaleEquipment;var state=snapshot.Value;
        string signature=$"{snapshot.State}:{snapshot.Error}:{state?.RequestId}:{state?.InventoryRevision}:{state?.ContactToken}:{_femaleEquipmentContactQueued}";
        if(signature==_femaleEquipmentSignature)return;
        _femaleEquipmentSignature=signature;var token=new object();_femaleEquipmentViewToken=token;
        string actor=selected.Owner.Presentation.Hero is {} hero?selected.Owner.Presentation.CurrentName(hero.Guid):"";
        _ui.ShowMobileFemaleEquipment(snapshot,token,actor,_femaleEquipmentContactQueued,type=>
        {
            if(!ReferenceEquals(token,_femaleEquipmentViewToken)||!ReferenceEquals(selected,_femaleEquipmentContact)||!FemaleEquipmentContactCurrent(selected)||
                !_ui.MobileFemaleEquipmentCurrent(token)||!ReferenceEquals(state,selected.Owner.FemaleEquipment.Value)||!_femaleEquipmentContactQueued||
                state is not {ContactToken.Length:>0}||state.Items.SingleOrDefault(x=>x.Type==type) is not {Claimed:false,CanClaim:true})return false;
            bool queued=selected.Owner.TryClaimFemaleEquipment(type);
            if(!queued)_ui.ShowMobileFemaleEquipmentError("领取请求未发出，请关闭后重新交谈。");
            return queued;
        },CloseMobileFemaleEquipment);
    }
}
