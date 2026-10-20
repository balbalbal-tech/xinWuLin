using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private MobileNpcSelection? _rootWeaponContact;
    private object? _rootWeaponContactDeath,_rootWeaponContactHero,_rootWeaponViewToken;
    private string _rootWeaponSignature="";
    private bool RootWeaponContactCurrent(MobileNpcSelection s)=>MobileBootstrapEnabled&&ReferenceEquals(s.Owner,_mobile)&&!_mobileExiting&&!_leaving&&!_logoutPending&&
        _adventure.HeroReady&&s.Owner.CanUseRootWeaponSupply&&s.Owner.CanMutateLivingHero&&ReferenceEquals(s.Owner.Presentation.Hero,_rootWeaponContactHero)&&
        s.Entry.Guid==ObjGuid.Create(24849,10)&&ReferenceEquals(s.Owner.OrdinaryScope,s.Scope)&&s.Scope.Current(s.Entry)&&
        ReferenceEquals(s.Entry.CreationIdentity,s.Creation)&&ReferenceEquals(s.Entry.DeathIdentity,_rootWeaponContactDeath)&&!s.Entry.Snapshot().Body.Unit.IsDead&&
        s.Owner.RepeatedPath is{ActiveOperation:null,Motion.Moving:false} p&&s.Owner.MovementWritesCompleted&&!s.Owner.MovementWritesFailed&&
        MobileNpcDistance(p.Motion.Position,s.Entry.Snapshot().Body.Locatable.Position)<=2d;
    private void CloseMobileRootWeapons()
    {_rootWeaponContact=null;_rootWeaponContactDeath=_rootWeaponContactHero=_rootWeaponViewToken=null;_rootWeaponSignature="";_ui?.CloseMobileRootWeapons();}
    private void OpenMobileRootWeapons(MobileNpcSelection selected)
    {
        CloseMobileRootWeapons();_rootWeaponContactDeath=selected.Entry.DeathIdentity;_rootWeaponContactHero=selected.Owner.Presentation.Hero;
        if(!RootWeaponContactCurrent(selected))return;
        _rootWeaponContact=selected;
        if(!selected.Owner.TryOpenRootWeaponSupply(24849)){CloseMobileRootWeapons();return;}
        RenderMobileRootWeapons(selected);
    }
    private void ProcessMobileRootWeapons()
    {
        if(_rootWeaponContact is not{} selected)return;
        if(!RootWeaponContactCurrent(selected)||!_ui.MobileRootWeaponsOpen){CloseMobileRootWeapons();return;}
        RenderMobileRootWeapons(selected);
    }
    private void RenderMobileRootWeapons(MobileNpcSelection selected)
    {
        var snapshot=selected.Owner.RootWeaponSupply;var state=snapshot.Value;
        string signature=$"{snapshot.Pending}:{snapshot.Error}:{state?.Sequence}:{state?.ContactToken}";
        if(signature==_rootWeaponSignature)return;_rootWeaponSignature=signature;
        var token=new object();_rootWeaponViewToken=token;
        string actor=selected.Owner.Presentation.Hero is{} hero?selected.Owner.Presentation.CurrentName(hero.Guid):"";
        _ui.ShowMobileRootWeapons(snapshot,token,actor,()=>
        {
            if(!ReferenceEquals(token,_rootWeaponViewToken)||!ReferenceEquals(selected,_rootWeaponContact)||!RootWeaponContactCurrent(selected)||
                !_ui.MobileRootWeaponsCurrent(token)||!ReferenceEquals(state,selected.Owner.RootWeaponSupply.Value)||snapshot.Pending||state is not{CanGrant:true})return false;
            return selected.Owner.TryGrantRootWeapons();
        },CloseMobileRootWeapons);
    }
}
