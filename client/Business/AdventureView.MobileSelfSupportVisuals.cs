using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual.Jinzhong;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileBootstrapClient? _supportVisualOwner;
    private MobileBootstrapViewBinding? _supportVisualBinding;
    private JinzhongReceiptPresentation? _supportVisual;
    private long _supportVisualLastEvent;
    internal string MobileSelfSupportVisualDiagnostic{get;private set;}="inactive";
    private void ClearMobileSelfSupportVisual()
    {
        if(_supportVisual is{} v&&GodotObject.IsInstanceValid(v))
        {v.Retire();v.GetParent()?.RemoveChild(v);v.QueueFree();}
        _supportVisual=null;_supportVisualBinding=null;MobileSelfSupportVisualDiagnostic="retired";
    }
    private void ProcessMobileSelfSupportVisual(MobileBootstrapClient owner)
    {
        if(!ReferenceEquals(_supportVisualOwner,owner))
        {ClearMobileSelfSupportVisual();_supportVisualOwner=owner;_supportVisualLastEvent=0;}
        if(!(owner.CanUseBladeRootCombat||owner.CanUseBladeRootField||owner.CanUseBladeRootEndurance)||!HeroReady||_player is null||_player.Dead||_held is null||
            _mobileBinding is not{} binding||!MobileCurrent(binding)||binding.ScopeEpoch!=owner.ScopeEpoch||
            owner.Presentation.Hero is not{} hero||hero.Guid!=binding.HeroGuid)
        {ClearMobileSelfSupportVisual();return;}
        if(_supportVisualBinding is not null&&_supportVisualBinding!=binding)ClearMobileSelfSupportVisual();
        foreach(var e in owner.SelfSupportVisualEvents)
        {
            if(e.Sequence<=_supportVisualLastEvent)continue;
            _supportVisualLastEvent=e.Sequence;
            if(e.ScopeEpoch!=binding.ScopeEpoch||e.Caster!=hero.Guid||!ReferenceEquals(e.Hero,hero))continue;
            if(e.Opcode==193)
            {
                if(_supportVisual is null||!GodotObject.IsInstanceValid(_supportVisual)||_supportVisual.IsQueuedForDeletion())
                {_supportVisual=new JinzhongReceiptPresentation();_held.AddChild(_supportVisual);}
                _supportVisualBinding=binding;
            }
            if(_supportVisual is null||!GodotObject.IsInstanceValid(_supportVisual))continue;
            _supportVisual.Observe(e,_player);MobileSelfSupportVisualDiagnostic=_supportVisual.Diagnostic;
        }
    }
}
