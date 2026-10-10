using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private static readonly string[] CombatTestSourceSlotNames =
        ["BaseSkill1","BaseSkill2","BaseSkill3","BaseSkill4","BaseSkill5","BaseSkillT1","BaseSkillT2","BaseSkillT3","BaseSkillT4"];
    private readonly Control?[] _combatTestSlots = new Control?[CombatTestSkillBook.SlotCount];
    private readonly List<(Button Button, Action Action, string Name, string Tooltip, bool Disabled, MouseFilterEnum Mouse, FocusModeEnum Focus)> _combatTestHudClicks = [];
    private readonly List<(Control Node, Node Parent, Vector2 Position, Vector2 Scale, float Rotation, float Left, float Top, float Right, float Bottom, string Tooltip)> _combatTestHudMoves = [];
    private readonly Dictionary<Control,bool> _combatTestHudVisibility = [];
    private readonly List<(SourcePrefabImage Graphic,Texture2D? Texture,Color Modulate,float Fill)> _combatTestHudImages = [];
    private readonly List<(Label Label,string Text)> _combatTestHudLabels = [];
    private Control? _combatTestHudGroup;
    private SourcePrefabView? _combatTestHudOwner, _combatTestHudResizeOwner;
    private Action? _combatTestHudResize;
    private long _combatTestHudEpoch;
    public bool CombatTestSkillHudOwnsSlots => _combatTestHudOwner is not null;

    public void RefreshCombatTestSkillsHud()
    {
        if (Page != "adventure") return;
        if (_combatTestSkillBook.Ready) EnsureCombatTestSkillHud();
        for (int i=0; i<_combatTestSlots.Length; i++)
        {
            if (_combatTestSlots[i] is not {} slot || !GodotObject.IsInstanceValid(slot)) continue;
            slot.Visible = true;
            var binding = _combatTestSkillBook.Bindings[i];
            var skill = binding is null ? null : _combatTestSkillBook.Skill(binding.SkillId);
            var gate = binding is null ? null : _combatTestSkillBook.Gate(binding.SkillId,binding.Level,CombatTestUiNow);
            bool enabled = CombatTestSkillsAvailable && gate?.CanCast == true && !ModalOpen;
            string text = skill is null ? $"快捷槽{i+1}：未绑定。点原技能按钮选择已学技能。" :
                $"快捷槽{i+1} · {skill.Name} {binding!.Level}级\n{CombatTestExecutionText(skill)}\n武器：{skill.WeaponRequirement}\n"+
                (_combatTestSkillSuspended ? "等待服务器同步" : gate!.Reason);
            slot.TooltipText = text;
            foreach (var button in Tree(slot).OfType<Button>()) { button.Disabled = !enabled; button.TooltipText = text; }
            var icon = CombatTestKnownIcon(skill); SpriteIn(slot,"$Icon",icon); VisibleIn(slot,"$Icon",icon is not null);
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon") is {} graphic)
                graphic.Modulate = enabled ? Colors.White : new Color(.45f,.45f,.45f,1);
            long remaining = gate?.RemainingMs ?? 0;
            TextIn(slot,"$level",binding?.Level.ToString() ?? "");
            TextIn(slot,"$CDTime",remaining>0 ? $"{Math.Ceiling(remaining/100d)/10:0.0}" : icon is null ? skill is null ? (i+1).ToString() : "GS"+skill.SkillId : "");
            VisibleIn(slot,"$SpellCD",remaining>0);
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$SpellCD") is {} cd)
            { cd.Fill=gate is {DurationMs:>0} ? (float)Math.Clamp(remaining/(double)gate.DurationMs,0,1) : 0; cd.QueueRedraw(); }
        }
    }
    private void EnsureCombatTestSkillHud()
    {
        if (_combatTestHudOwner is {} existing && GodotObject.IsInstanceValid(existing) && ReferenceEquals(existing,_ordinarySkillBar)) return;
        RetireCombatTestSkillHud();
        if (_ordinarySkillBar is not {} source || !GodotObject.IsInstanceValid(source) || _adventureHud is not {} hud ||
            source.Object("MainWindow") is not {} sourceRoot || hud.Object("MainWindow") is not {} hudRoot) return;
        // Reuse the already-loaded view; never export its private graphics or
        // create another LegacyMainWindow. Only the whole group is translated to
        // fit the retained UGUI HUD. Individual authored positions stay intact.
        _ordinarySkillCanCast = _ordinaryJiayeCanCast = false;
        _combatTestHudOwner=source; long token=++_combatTestHudEpoch;
        _combatTestHudGroup=new Control{Name="CombatTestAuthoredSkillGroup",MouseFilter=MouseFilterEnum.Ignore}; sourceRoot.AddChild(_combatTestHudGroup);
        for(int i=0;i<CombatTestSourceSlotNames.Length;i++)
        {
            int slotIndex=i;
            var slot=source.Object(CombatTestSourceSlotNames[i]) ?? throw new InvalidDataException("combat_test_skill_source_hud_missing:"+CombatTestSourceSlotNames[i]);
            _combatTestSlots[i]=slot;
            _combatTestHudMoves.Add((slot,slot.GetParent(),slot.Position,slot.Scale,slot.Rotation,slot.AnchorLeft,slot.AnchorTop,slot.AnchorRight,slot.AnchorBottom,slot.TooltipText));
            foreach(var c in Tree(slot))
            {
                _combatTestHudVisibility[c]=c.Visible;
                if(c is SourcePrefabImage image) _combatTestHudImages.Add((image,image.Texture,image.Modulate,image.Fill));
                if(c is Label label) _combatTestHudLabels.Add((label,label.Text));
                if(c.HasMeta("unity_file_id")) c.Visible=source.SerializedNode(c).GetProperty("active").GetBoolean();
            }
            slot.Reparent(_combatTestHudGroup,false); slot.SetAnchorsPreset(LayoutPreset.TopLeft); slot.Scale=Vector2.One; slot.Rotation=0;
            var pos=source.SerializedNode(slot).GetProperty("transform").GetProperty("m_LocalPosition");
            slot.Position=new Vector2(pos.GetProperty("x").GetSingle(),-pos.GetProperty("y").GetSingle());
            foreach(string hidden in new[]{"SpellJoyStick","$OnClicksfx","$SpellCD","BackGround"}) VisibleIn(slot,hidden,false);
            int alias=0;
            foreach(var button in Tree(slot).OfType<Button>())
            {
                string oldName=button.Name.ToString(),oldTooltip=button.TooltipText; bool oldDisabled=button.Disabled; var oldMouse=button.MouseFilter; var oldFocus=button.FocusMode;
                // Both original root and icon colliders resolve through one book.
                // TryCast sets pending synchronously before any subscriber runs.
                Action click=()=>
                {
                    if(token!=_combatTestHudEpoch || !ReferenceEquals(source,_combatTestHudOwner) || !ReferenceEquals(slot,_combatTestSlots[slotIndex]) ||
                        !GodotObject.IsInstanceValid(slot) || !slot.IsVisibleInTree() || !button.IsVisibleInTree() || button.Disabled || !CombatTestSkillsAvailable || ModalOpen || Page!="adventure") return;
                    if(!_combatTestSkillBook.TryCast(slotIndex,CombatTestUiNow,out var cast) || cast is null) return;
                    RefreshCombatTestSkillsHud();
                    CombatTestSkillCastRequested?.Invoke(cast.SkillId,cast.Level);
                };
                button.Name=alias++==0?"CombatTestCastSlot"+(i+1):"CombatTestCastSlot"+(i+1)+"Alias"+alias;
                button.MouseFilter=MouseFilterEnum.Stop; button.FocusMode=FocusModeEnum.None; button.Pressed+=click;
                _combatTestHudClicks.Add((button,click,oldName,oldTooltip,oldDisabled,oldMouse,oldFocus));
            }
        }
        void Fit()
        {
            if(token!=_combatTestHudEpoch || _combatTestHudGroup is not {} group || !GodotObject.IsInstanceValid(group) ||
                !GodotObject.IsInstanceValid(sourceRoot) || !GodotObject.IsInstanceValid(hudRoot)) return;
            // The baseline ordinary resize callback runs deferred and still knows
            // slots 1/2. Reassert the same authored local positions afterwards.
            foreach(var cell in _combatTestSlots.OfType<Control>())
            {
                var p=source.SerializedNode(cell).GetProperty("transform").GetProperty("m_LocalPosition");
                cell.Position=new Vector2(p.GetProperty("x").GetSingle(),-p.GetProperty("y").GetSingle());
            }
            group.Position=sourceRoot.GetGlobalTransform().AffineInverse()*(hudRoot.GetGlobalTransform()*new Vector2(hudRoot.Size.X/2-100,hudRoot.Size.Y-92));
        }
        Action resized=()=>Callable.From(Fit).CallDeferred();
        _combatTestHudResize=resized; _combatTestHudResizeOwner=hud; hud.Resized+=resized; Fit();
    }
    private void RetireCombatTestSkillHud()
    {
        _combatTestHudEpoch++;
        _ordinarySkillCanCast = _ordinaryJiayeCanCast = false;
        if(_combatTestHudResizeOwner is {} hud && GodotObject.IsInstanceValid(hud) && _combatTestHudResize is {} fit) hud.Resized-=fit;
        _combatTestHudResizeOwner=null; _combatTestHudResize=null;
        foreach(var item in _combatTestHudClicks)
            if(GodotObject.IsInstanceValid(item.Button))
            { item.Button.Pressed-=item.Action; item.Button.Name=item.Name; item.Button.TooltipText=item.Tooltip; item.Button.Disabled=item.Disabled; item.Button.MouseFilter=item.Mouse; item.Button.FocusMode=item.Focus; }
        _combatTestHudClicks.Clear();
        foreach(var item in _combatTestHudImages)
            if(GodotObject.IsInstanceValid(item.Graphic)) { item.Graphic.Texture=item.Texture; item.Graphic.Modulate=item.Modulate; item.Graphic.Fill=item.Fill; item.Graphic.QueueRedraw(); }
        foreach(var item in _combatTestHudLabels) if(GodotObject.IsInstanceValid(item.Label)) SourcePrefabView.SetSourceText(item.Label,item.Text);
        foreach(var item in _combatTestHudMoves)
            if(GodotObject.IsInstanceValid(item.Node) && GodotObject.IsInstanceValid(item.Parent) && !item.Parent.IsQueuedForDeletion())
            { item.Node.Reparent(item.Parent,false); item.Node.AnchorLeft=item.Left; item.Node.AnchorTop=item.Top; item.Node.AnchorRight=item.Right; item.Node.AnchorBottom=item.Bottom; item.Node.Position=item.Position; item.Node.Scale=item.Scale; item.Node.Rotation=item.Rotation; item.Node.TooltipText=item.Tooltip; }
        foreach(var (node,visible) in _combatTestHudVisibility) if(GodotObject.IsInstanceValid(node)) node.Visible=visible;
        if(_combatTestHudGroup is {} group && GodotObject.IsInstanceValid(group)) group.QueueFree();
        _combatTestHudGroup=null; _combatTestHudOwner=null;
        _combatTestHudImages.Clear(); _combatTestHudLabels.Clear(); _combatTestHudMoves.Clear(); _combatTestHudVisibility.Clear(); Array.Clear(_combatTestSlots);
    }
}
