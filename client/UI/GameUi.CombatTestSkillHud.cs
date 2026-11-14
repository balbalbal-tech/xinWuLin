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
    private readonly Control?[] _combatTestHudExplain = new Control?[CombatTestSkillBook.SlotCount];
    private readonly bool[] _combatTestHudExplainDown = new bool[CombatTestSkillBook.SlotCount];
    private Label? _combatTestHudFeedback,_combatTestHudRecord;
    private string? _combatTestSkillRecordText;
    public void SetCombatTestSkillRecord(string? text)
    {
        _combatTestSkillRecordText=text;
        if(_combatTestHudRecord is{} label&&GodotObject.IsInstanceValid(label)){label.Text=text??"";label.Visible=!string.IsNullOrEmpty(text);}
    }
    private int _combatTestHudFeedbackSlot = -1;
    private Action? _combatTestHudFit, _combatTestHudModalVisibility;
    private Control? _combatTestHudModalOwner;
    private SourcePrefabView? _combatTestHudOwner, _combatTestHudResizeOwner;
    private Action? _combatTestHudResize;
    private long _combatTestHudEpoch;
    public bool CombatTestSkillHudOwnsSlots => _combatTestHudOwner is not null;

    public void RefreshCombatTestSkillsHud()
    {
        RefreshCombatTestSlotManager();
        RefreshCombatTestLearnedDirectory();
        if (Page != "adventure") return;
        if (_combatTestSkillBook.Ready) EnsureCombatTestSkillHud();
        if (_combatTestHudGroup is {} group && GodotObject.IsInstanceValid(group)) group.Visible = !ModalOpen;
        _combatTestHudFit?.Invoke();
        for (int i=0; i<_combatTestSlots.Length; i++)
        {
            if (_combatTestSlots[i] is not {} slot || !GodotObject.IsInstanceValid(slot)) continue;
            slot.Visible = true;
            var binding = _combatTestSkillBook.Bindings[i];
            var skill = binding is null ? null : _combatTestSkillBook.Skill(binding.SkillId);
            var gate = binding is null ? null : _combatTestSkillBook.Gate(binding.SkillId,binding.Level,CombatTestUiNow);
            bool enabled = CombatTestSkillsAvailable && gate?.CanCast == true && !ModalOpen;
            string text = skill is null ? $"快捷槽{i+1}：未绑定。点原技能按钮选择已学技能。" :
                $"快捷槽{i+1}（主键盘{i+1}，无修饰键） · {skill.Name} {binding!.Level}级\n{CombatTestExecutionText(skill)}\n武器：{skill.WeaponRequirement}\n"+
                (_combatTestSkillSuspended ? "等待服务器同步" : gate!.Reason)+"\n"+CombatTestIconDescription(skill);
            // Read the existing owner/stream/rules-scoped cache only. Hovering or
            // refreshing a slot never sends a range query and never affects Gate.
            if (skill is not null && binding is not null)
                text += "\n" + (CombatTestSkillsAvailable
                    ? CombatTestSkillRangeView?.Invoke(binding.SkillId,binding.Level).Text ?? "技能范围未确认；可在技能详情查看。"
                    : "等待当前角色技能同步；范围未确认。");
            slot.TooltipText = text;
            foreach (var button in Tree(slot).OfType<Button>()) { button.Disabled = !enabled; button.TooltipText = text; }
            var icon = CombatTestDisplayIcon(skill); SpriteIn(slot,"$Icon",icon); VisibleIn(slot,"$Icon",icon is not null);
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon") is {} graphic)
                graphic.Modulate = enabled ? Colors.White : new Color(.45f,.45f,.45f,1);
            if (_combatTestHudExplain[i] is {} explain && GodotObject.IsInstanceValid(explain))
            {
                // The original sender remains disabled. A separate transparent
                // receiver explains a known rejection and never invokes TryCast.
                explain.Visible = skill is not null && CombatTestSkillsAvailable && !ModalOpen &&
                    !_combatTestSkillBook.Pending && gate?.CanCast != true;
                if (!explain.Visible) _combatTestHudExplainDown[i] = false;
                explain.TooltipText = text;
            }
            if (_combatTestHudFeedbackSlot == i) ShowCombatTestHudReason(i, false);
            long remaining = gate?.RemainingMs ?? 0;
            TextIn(slot,"$level",binding?.Level.ToString() ?? "");
            TextIn(slot,"$CDTime",remaining>0 ? $"{Math.Ceiling(remaining/100d)/10:0.0}" : skill is null ? (i+1).ToString() : CombatTestKnownIcon(skill) is null ? "未对应" : "");
            VisibleIn(slot,"$SpellCD",remaining>0);
            if (SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$SpellCD") is {} cd)
            { cd.Fill=gate is {DurationMs:>0} ? (float)Math.Clamp(remaining/(double)gate.DurationMs,0,1) : 0; cd.QueueRedraw(); }
        }
    }
    // NEW desktop number shortcuts and original mouse senders share this exact gate.
    private bool CurrentCombatTestHudSlot(int index,long epoch,SourcePrefabView source,Control slot)
        => index>=0 && index<_combatTestSlots.Length && epoch==_combatTestHudEpoch &&
           ReferenceEquals(source,_combatTestHudOwner) && ReferenceEquals(source,_ordinarySkillBar) &&
           ReferenceEquals(slot,_combatTestSlots[index]) && GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion() &&
           GodotObject.IsInstanceValid(source) && !source.IsQueuedForDeletion() &&
           GodotObject.IsInstanceValid(slot) && !slot.IsQueuedForDeletion() && slot.IsVisibleInTree() &&
           _combatTestHudGroup is{} group && GodotObject.IsInstanceValid(group) && group.IsVisibleInTree() &&
           Page=="adventure" && !ModalOpen && CombatTestSkillsAvailable;
    private bool DispatchCombatTestHudSlot(int index,long epoch,SourcePrefabView source,Control slot)
    {
        if(!CurrentCombatTestHudSlot(index,epoch,source,slot) ||
            !Tree(slot).OfType<Button>().Any(b=>GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&b.IsVisibleInTree()&&!b.Disabled))return false;
        // No subscriber means no dispatched intent. Do not set the one-shot latch.
        var requested=CombatTestSkillCastRequested;if(requested is null)return false;
        if(!_combatTestSkillBook.TryCast(index,CombatTestUiNow,out var cast) || cast is null)return false;
        RefreshCombatTestSkillsHud();
        requested.Invoke(cast.SkillId,cast.Level);
        return true; // An event was actually dispatched, not a server acceptance.
    }
    private void EnsureCombatTestSkillHud()
    {
        if (_combatTestHudOwner is {} existing && GodotObject.IsInstanceValid(existing) && ReferenceEquals(existing,_ordinarySkillBar)) return;
        RetireCombatTestSkillHud();
        if (_ordinarySkillBar is not {} source || !GodotObject.IsInstanceValid(source) || _adventureHud is not {} hud ||
            source.Object("MainWindow") is not {} sourceRoot || hud.Object("MainWindow") is not {} hudRoot) return;
        // Reuse original sprites/colliders in the already-loaded view. The
        // source NGUI fan is a mobile-style serialization, not usable PC bottom
        // placement. This NEW compact row never changes authoritative gates.
        _ordinarySkillCanCast = _ordinaryJiayeCanCast = false;
        _combatTestHudOwner=source; long token=++_combatTestHudEpoch;
        _combatTestHudGroup=new Control{Name="CombatTestCompactSkillGroup",MouseFilter=MouseFilterEnum.Ignore}; sourceRoot.AddChild(_combatTestHudGroup);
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
                    DispatchCombatTestHudSlot(slotIndex,token,source,slot);
                };
                button.Name=alias++==0?"CombatTestCastSlot"+(i+1):"CombatTestCastSlot"+(i+1)+"Alias"+alias;
                button.MouseFilter=MouseFilterEnum.Stop; button.FocusMode=FocusModeEnum.None; button.Pressed+=click;
                _combatTestHudClicks.Add((button,click,oldName,oldTooltip,oldDisabled,oldMouse,oldFocus));
            }
            var authored = slot.GetChildren().OfType<Button>().FirstOrDefault()
                ?? throw new InvalidDataException("combat_test_hud_original_collider_missing");
            var explanation = new Control{Name="CombatTestSkillExplain"+(i+1),Position=authored.Position,
                Size=authored.Size,MouseFilter=MouseFilterEnum.Stop,Visible=false};
            slot.AddChild(explanation); _combatTestHudExplain[i]=explanation;
            bool Current() => token==_combatTestHudEpoch && ReferenceEquals(source,_combatTestHudOwner) &&
                ReferenceEquals(slot,_combatTestSlots[slotIndex]) && GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion() &&
                GodotObject.IsInstanceValid(slot) && !slot.IsQueuedForDeletion() && explanation.IsVisibleInTree() &&
                Page=="adventure" && !ModalOpen && CombatTestSkillsAvailable && !_combatTestSkillBook.Pending;
            explanation.MouseEntered+=()=>{if(Current())ShowCombatTestHudReason(slotIndex,false);};
            explanation.GuiInput+=input=>
            {
                if(input is not InputEventMouseButton{ButtonIndex:MouseButton.Left} mouse)return;
                if(!Current()){_combatTestHudExplainDown[slotIndex]=false;return;}
                explanation.AcceptEvent();
                if(mouse.Pressed){_combatTestHudExplainDown[slotIndex]=Current();return;}
                bool pressed=_combatTestHudExplainDown[slotIndex];_combatTestHudExplainDown[slotIndex]=false;
                if(pressed&&Current())ShowCombatTestHudReason(slotIndex,true);
            };
        }
        var fontLabel=Tree(_combatTestSlots[0]!).OfType<Label>().First();
        _combatTestHudFeedback=new Label{Name="CombatTestSkillHudFeedback",MouseFilter=MouseFilterEnum.Ignore,
            HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,
            AutowrapMode=TextServer.AutowrapMode.WordSmart,ClipText=true,Visible=false};
        _combatTestHudFeedback.AddThemeFontOverride("font",fontLabel.GetThemeFont("font"));
        _combatTestHudFeedback.AddThemeColorOverride("font_color",new Color(1,.9f,.55f));
        _combatTestHudFeedback.AddThemeColorOverride("font_outline_color",Colors.Black);
        _combatTestHudFeedback.AddThemeConstantOverride("outline_size",3);
        _combatTestHudGroup.AddChild(_combatTestHudFeedback);
        _combatTestHudRecord=new Label{Name="CombatTestSkillActionRecord",MouseFilter=MouseFilterEnum.Ignore,HorizontalAlignment=HorizontalAlignment.Center,AutowrapMode=TextServer.AutowrapMode.WordSmart,ClipText=true,Visible=false};
        _combatTestHudRecord.AddThemeFontOverride("font",fontLabel.GetThemeFont("font"));
        _combatTestHudRecord.AddThemeColorOverride("font_outline_color",Colors.Black);
        _combatTestHudRecord.AddThemeConstantOverride("outline_size",3);
        _combatTestHudGroup.AddChild(_combatTestHudRecord);SetCombatTestSkillRecord(_combatTestSkillRecordText);
        void Fit()
        {
            if(token!=_combatTestHudEpoch || _combatTestHudGroup is not {} group || !GodotObject.IsInstanceValid(group) ||
                !GodotObject.IsInstanceValid(sourceRoot) || !GodotObject.IsInstanceValid(hudRoot)) return;
            // Explicit local -> viewport -> screen chain also covers an embedded
            // window: CanvasItem.GetScreenTransform may omit viewport stretch.
            var viewportToScreen=GetViewport().GetScreenTransform();
            var viewport=viewportToScreen*GetViewport().GetVisibleRect();
            var sourceTransform=viewportToScreen*sourceRoot.GetGlobalTransformWithCanvas();
            var inverse=sourceTransform.AffineInverse();
            float sourceScale=Math.Max(.001f,sourceTransform.X.Length());
            const float desiredDiameter=48, desiredGap=8, screenMargin=16;
            float shrink=Math.Min(1,Math.Max(1,viewport.Size.X-2*screenMargin)/(9*desiredDiameter+8*desiredGap));
            float diameter=desiredDiameter*shrink, gap=desiredGap*shrink, total=9*diameter+8*gap;
            var notice=hud.FindChild("HudNoticeSourceBackground",true,false) as Control;
            var menu=hud.Object("$AttributeBtn");
            var noticeRect=notice is null?new Rect2(viewport.Position,Vector2.Zero):viewportToScreen*notice.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,notice.Size);
            float left=notice is null?viewport.Position.X+screenMargin:noticeRect.End.X+screenMargin;
            float right=menu is null?viewport.End.X-screenMargin:(viewportToScreen*menu.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,menu.Size)).Position.X-screenMargin;
            float centerY=viewport.End.Y-screenMargin-diameter/2;
            // At small viewports preserve physical touch size by moving the
            // complete row above the notice, never by squeezing cells together.
            if(right-left<total)
            {
                left=viewport.Position.X+screenMargin;right=viewport.End.X-screenMargin;
                centerY=(notice is null?viewport.End.Y-100:noticeRect.Position.Y)-12-diameter/2;
            }
            float firstX=(left+right-total)/2+diameter/2;
            for(int i=0;i<_combatTestSlots.Length;i++)
            {
                if(_combatTestSlots[i] is not{} cell||!GodotObject.IsInstanceValid(cell))continue;
                var collider=cell.GetChildren().OfType<Button>().First();
                // Authored colliders differ (110 versus approximately 102 units).
                // Fit each real sender, not just the largest slot or its artwork.
                float extent=Math.Max(collider.Size.X*sourceTransform.X.Length(),collider.Size.Y*sourceTransform.Y.Length());
                float scale=diameter/Math.Max(.001f,extent);
                cell.Scale=Vector2.One*scale;cell.Position=inverse*new Vector2(firstX+i*(diameter+gap),centerY)-collider.GetRect().GetCenter()*scale;
            }
            if(_combatTestHudRecord is{} record&&GodotObject.IsInstanceValid(record))
            {
                record.Position=inverse*new Vector2(firstX-diameter/2,centerY-diameter/2-98);
                record.Size=new Vector2(total/sourceScale,46/sourceScale);
                record.AddThemeFontSizeOverride("font_size",Math.Max(12,(int)Math.Round(15/sourceScale)));
            }
            if(_combatTestHudFeedback is{} feedback&&GodotObject.IsInstanceValid(feedback))
            {
                feedback.Position=inverse*new Vector2(firstX-diameter/2,centerY-diameter/2-48);
                feedback.Size=new Vector2(total/sourceScale,44/sourceScale);
                feedback.AddThemeFontSizeOverride("font_size",Math.Max(12,(int)Math.Round(16/sourceScale)));
            }
        }
        Action resized=()=>Callable.From(Fit).CallDeferred();
        _combatTestHudResize=resized; _combatTestHudResizeOwner=hud; _combatTestHudFit=Fit; hud.Resized+=resized;
        if(_modal is{} modal&&GodotObject.IsInstanceValid(modal))
        {
            _combatTestHudModalOwner=modal;
            _combatTestHudModalVisibility=()=>
            {if(token==_combatTestHudEpoch&&_combatTestHudGroup is{} current&&GodotObject.IsInstanceValid(current))current.Visible=Page=="adventure"&&!ModalOpen;};
            modal.VisibilityChanged+=_combatTestHudModalVisibility;
        }
        Fit();
    }
    private void ShowCombatTestHudReason(int slotIndex,bool prominent)
    {
        if(slotIndex<0||slotIndex>=_combatTestSkillBook.Bindings.Count||_combatTestSkillBook.Bindings[slotIndex] is not{} binding)
        {if(_combatTestHudFeedback is{} empty&&GodotObject.IsInstanceValid(empty)){empty.Text="";empty.Visible=false;}return;}
        var skill=_combatTestSkillBook.Skill(binding.SkillId);if(skill is null)return;
        var gate=_combatTestSkillBook.Gate(binding.SkillId,binding.Level,CombatTestUiNow);
        string reason=gate.CanCast?"点击原技能图标施放":gate.Reason;
        string text=skill.Name+"："+reason;
        _combatTestHudFeedbackSlot=slotIndex;
        if(_combatTestHudFeedback is{} label&&GodotObject.IsInstanceValid(label)){label.Text=text;label.Visible=!ModalOpen;}
        if(prominent&&!gate.CanCast)SetAdventureNotice(text,true);
    }
    private void RetireCombatTestSkillHud()
    {
        _combatTestHudEpoch++;
        _ordinarySkillCanCast = _ordinaryJiayeCanCast = false;
        if(_combatTestHudResizeOwner is {} hud && GodotObject.IsInstanceValid(hud) && _combatTestHudResize is {} fit) hud.Resized-=fit;
        _combatTestHudResizeOwner=null; _combatTestHudResize=null; _combatTestHudFit=null;
        if(_combatTestHudModalOwner is{} modal&&GodotObject.IsInstanceValid(modal)&&_combatTestHudModalVisibility is{} visibility)modal.VisibilityChanged-=visibility;
        _combatTestHudModalOwner=null;_combatTestHudModalVisibility=null;
        foreach(var explain in _combatTestHudExplain)if(explain is not null&&GodotObject.IsInstanceValid(explain))
        {explain.Visible=false;explain.MouseFilter=MouseFilterEnum.Ignore;explain.QueueFree();}
        Array.Clear(_combatTestHudExplain);Array.Clear(_combatTestHudExplainDown);
        _combatTestHudFeedback=null;_combatTestHudRecord=null;_combatTestHudFeedbackSlot=-1;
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
