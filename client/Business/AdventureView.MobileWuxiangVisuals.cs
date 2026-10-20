using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual.Wuxiang;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileBootstrapClient? _wuxiangVisualOwner;
    private MobileBootstrapViewBinding? _wuxiangVisualBinding;
    private WuxiangReceiptPresentation? _wuxiangVisual;
    private long _wuxiangVisualLastEvent;
    internal string MobileWuxiangVisualDiagnostic{get;private set;}="inactive";
    private void ClearMobileWuxiangVisual()
    {
        if(_wuxiangVisual is{} v&&GodotObject.IsInstanceValid(v))
        {v.Retire();v.GetParent()?.RemoveChild(v);v.QueueFree();}
        _wuxiangVisual=null;_wuxiangVisualBinding=null;MobileWuxiangVisualDiagnostic="retired";
    }
    private void ProcessMobileWuxiangVisual(MobileBootstrapClient owner)
    {
        if(!ReferenceEquals(_wuxiangVisualOwner,owner))
        {ClearMobileWuxiangVisual();_wuxiangVisualOwner=owner;_wuxiangVisualLastEvent=0;}
        if(!(owner.CanUseBladeRootCombat||owner.CanUseBladeRootField||owner.CanUseBladeRootEndurance)||!HeroReady||_player is null||_player.Dead||_held is null||
            _mobileBinding is not{} binding||!MobileCurrent(binding)||binding.ScopeEpoch!=owner.ScopeEpoch||
            owner.Presentation.Hero is not{} hero||hero.Guid!=binding.HeroGuid)
        {ClearMobileWuxiangVisual();return;}
        if(_wuxiangVisualBinding is not null&&_wuxiangVisualBinding!=binding)ClearMobileWuxiangVisual();
        foreach(var e in owner.WuxiangVisualEvents)
        {
            if(e.Sequence<=_wuxiangVisualLastEvent)continue;
            _wuxiangVisualLastEvent=e.Sequence;
            if(e.ScopeEpoch!=binding.ScopeEpoch||e.Caster!=hero.Guid||!ReferenceEquals(e.Hero,hero))continue;
            if(e.Opcode==193)
            {
                if(_wuxiangVisual is null||!GodotObject.IsInstanceValid(_wuxiangVisual)||_wuxiangVisual.IsQueuedForDeletion())
                {_wuxiangVisual=new WuxiangReceiptPresentation();_held.AddChild(_wuxiangVisual);}
                _wuxiangVisualBinding=binding;
            }
            if(_wuxiangVisual is null||!GodotObject.IsInstanceValid(_wuxiangVisual))continue;
            _wuxiangVisual.Observe(e,_player);MobileWuxiangVisualDiagnostic=_wuxiangVisual.Diagnostic;
        }
    }
}
