using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using System.Globalization;

namespace Jianxia2.Client.SkillVisual;

internal sealed record CombatTestTargetFeedbackResult(long FirstEventId, long LastEventId,
    long TargetId, int TargetGeneration, bool HurtPlayed, bool DeathPlayed,
    bool DamageTextShown, bool MissTextShown, string Diagnostic)
{
    internal bool NumberPlayed=>DamageTextShown||MissTextShown;
}

/// <summary>Target-side presentation from a consumed Saved receipt. Skill FX
/// coverage never authorizes or suppresses this component. It sends no packet,
/// changes no canonical HP, and never obtains history from a later snapshot.</summary>
internal partial class CombatTestTargetFeedback : Node
{
    private CombatTestViewBinding? _binding;
    private string _combatEpoch="";
    private long _lastEvent;
    private readonly Dictionary<(long,int),ActorView> _actors=[];
    private readonly List<FloatingText> _texts=[];
    private CanvasLayer? _layer;
    private Font? _font;
    internal int HurtCount { get; private set; }
    internal int DeathCount { get; private set; }
    internal int DamageTextCount { get; private set; }
    internal int MissTextCount { get; private set; }
    internal int ActiveTextCount => _texts.Count;
    internal string Diagnostic { get; private set; }="inactive";
    internal CombatTestTargetFeedbackResult? LastResult { get; private set; }

    private sealed class FloatingText(ActorView target, Label label, bool miss)
    {
        internal readonly ActorView Target=target;
        internal readonly Label Label=label;
        internal readonly bool Miss=miss;
        internal double Age;
    }
    internal bool Activate(CombatTestViewBinding binding,string combatEpoch)
    {
        if (!IsInsideTree() || !CombatTestMonsterProjection.ValidBinding(binding) ||
            combatEpoch is not {Length:32} || !combatEpoch.All(char.IsAsciiHexDigit)) return false;
        if (_binding is not null) return _binding==binding && _combatEpoch==combatEpoch;
        _binding=binding; _combatEpoch=combatEpoch;
        _layer=new CanvasLayer{Name="SavedTargetCombatText",Layer=2}; AddChild(_layer);
        Diagnostic="ready"; return true;
    }
    internal CombatTestTargetFeedbackResult Play(CombatTestVisualBatch batch,ActorView target,int currentGeneration)
    {
        CombatTestTargetFeedbackResult Finish(bool hurt,bool death,bool damage,bool miss,string why)
        { Diagnostic=why; return LastResult=new(batch.Events.Count==0?0:batch.FirstEventId,batch.Events.Count==0?0:batch.LastEventId,batch.TargetId,
            batch.TargetGeneration,hurt,death,damage,miss,why); }
        if (_binding is null || batch.Binding!=_binding || batch.CombatEpoch!=_combatEpoch ||
            !Valid(target) || currentGeneration!=batch.TargetGeneration || target.EntityId!=batch.TargetId ||
            target.ModelPath!=batch.TargetModelPath || batch.Events.Count is <3 or >6)
            return Finish(false,false,false,false,"stale_target_feedback_context");
        if (batch.FirstEventId<=_lastEvent) return Finish(false,false,false,false,"target_feedback_already_consumed");
        // Consume before touching native resources: a failure can never retry on
        // poll, recovery, actor loading or the next different cast.
        _lastEvent=batch.LastEventId;
        var key=(batch.TargetId,currentGeneration);
        if (_actors.TryGetValue(key,out var prior) && !ReferenceEquals(prior,target) || _actors.Count>=64 && !_actors.ContainsKey(key))
            return Finish(false,false,false,false,"target_feedback_instance_or_budget_mismatch");
        _actors[key]=target;
        if (target.Dead) return Finish(false,false,false,false,"target_feedback_already_terminal");
        var result=batch.Events[1];
        bool miss=result.Kind=="Miss", lethal=batch.TargetDied;
        if (batch.Events[0].Kind!="Cast" || batch.Events[^1].Kind!="Completed" ||
            result.Kind is not("Miss" or "Damage") ||
            (miss ? result.Damage!=0 || result.HpBefore!=result.HpAfter || lethal || batch.Events.Any(e=>e.Kind=="Hurt") :
                result.Damage<=0 || (long)result.HpBefore-result.HpAfter!=result.Damage ||
                !batch.Events.Any(e=>e.Kind=="Hurt") || lethal!=(result.HpAfter==0)))
            return Finish(false,false,false,false,"invalid_target_feedback_result");
        bool hurt=false,death=false,shown=false;
        string why=miss?"server_miss_no_hit_reaction":lethal?"original_death_transition":"original_hurt_transition";
        // A lethal event selects the death transition once. Starting Hurt and
        // replacing it synchronously with Death cannot prove a visible Hurt.
        if (!miss)
        {
            string clip=lethal?"death":"hurt";
            try
            {
                if (target.TrainingClipTrackCount(clip)<=0) throw new InvalidDataException("original_reaction_has_no_tracks");
                target.PlayActiveSkillReaction(clip);
                if (lethal) { death=true; DeathCount++; } else { hurt=true; HurtCount++; }
            }
            catch(Exception error) { why="original_target_clip_unavailable:"+clip+":"+error.GetType().Name; }
        }
        // jian2Code HealthComponent/CombatLog/BattleTip display a Miss separately
        // from damage, and display actual clamped damage (not a client formula).
        // Godot projection/font rendering is a NEW compatibility implementation.
        try
        {
            shown=ShowText(target,miss?"Miss":result.Damage.ToString(CultureInfo.InvariantCulture),miss);
            if (shown) { if (miss) MissTextCount++; else DamageTextCount++; }
            else why+=";target_text_unavailable";
        }
        catch(Exception error) { why+=";target_text_failed:"+error.GetType().Name; }
        return Finish(hurt,death,shown&&!miss,shown&&miss,why);
    }
    private bool ShowText(ActorView target,string text,bool miss)
    {
        Prune();
        if (_layer is null || !GodotObject.IsInstanceValid(_layer) || _layer.IsQueuedForDeletion() ||
            _texts.Count>=32 || GetViewport().GetCamera3D() is null) return false;
        _font??=SourceFonts.Load("res://assets/fonts/simhei.ttf");
        var label=new Label{Name="SavedCombatNumber",Text=text,MouseFilter=Control.MouseFilterEnum.Ignore,
            FocusMode=Control.FocusModeEnum.None,HorizontalAlignment=HorizontalAlignment.Center};
        label.AddThemeFontOverride("font",_font);
        label.AddThemeFontSizeOverride("font_size",miss?43:48);
        label.AddThemeColorOverride("font_color",miss?new Color("1a1a1a"):Colors.White);
        label.AddThemeColorOverride("font_outline_color",miss?Colors.White:Colors.Black);
        label.AddThemeConstantOverride("outline_size",2);
        _layer.AddChild(label); var entry=new FloatingText(target,label,miss);
        try
        {
            // Resolve actual font metrics before centering. "Shown" requires a
            // live, initially visible projected rectangle, not mere allocation.
            label.Size=label.GetCombinedMinimumSize();
            if (!Place(entry)) { label.QueueFree(); return false; }
            _texts.Add(entry); return true;
        }
        catch { if(GodotObject.IsInstanceValid(label)&&!label.IsQueuedForDeletion())label.QueueFree(); throw; }
    }
    private bool Place(FloatingText text)
    {
        var camera=GetViewport().GetCamera3D();
        if (camera is null || !Valid(text.Target)) { text.Label.Visible=false; return false; }
        // Same model-relative overhead anchor as the existing combat name/HP
        // presentation. Screen-space 100px rise/lifetime comes from BattleTip.
        Vector3 world=text.Target.ToGlobal(new Vector3(0,.08f,-1.1f));
        if (camera.IsPositionBehind(world)) { text.Label.Visible=false; return false; }
        float progress=(float)Math.Clamp(text.Age/(text.Miss ? .1 : .25),0,1);
        Vector2 point=camera.UnprojectPosition(world)+new Vector2(text.Miss?-20:0,-100*progress);
        text.Label.Position=point-new Vector2(text.Label.Size.X*.5f,text.Label.Size.Y);
        bool shown=point.IsFinite()&&text.Label.Size.IsFinite()&&text.Label.Size.X>0&&text.Label.Size.Y>0&&
            GetViewport().GetVisibleRect().Intersects(new Rect2(text.Label.Position,text.Label.Size));
        text.Label.Visible=shown;
        return shown&&text.Label.IsVisibleInTree();
    }
    private void Prune()
    {
        for(int i=_texts.Count-1;i>=0;i--)
        {
            var text=_texts[i];
            if (text.Age<.5 && Valid(text.Target) && GodotObject.IsInstanceValid(text.Label) && !text.Label.IsQueuedForDeletion()) continue;
            if (GodotObject.IsInstanceValid(text.Label) && !text.Label.IsQueuedForDeletion()) text.Label.QueueFree();
            _texts.RemoveAt(i);
        }
    }
    internal void RetireTarget(long id,int generation)
    {
        if (!_actors.Remove((id,generation),out var actor)) return;
        for(int i=_texts.Count-1;i>=0;i--) if(ReferenceEquals(_texts[i].Target,actor))
        { if(GodotObject.IsInstanceValid(_texts[i].Label))_texts[i].Label.QueueFree(); _texts.RemoveAt(i); }
    }
    internal void Invalidate()
    {
        foreach(var text in _texts) if(GodotObject.IsInstanceValid(text.Label))text.Label.QueueFree();
        _texts.Clear(); _actors.Clear(); _binding=null; _combatEpoch=""; _lastEvent=0; Diagnostic="retired_target_feedback";
        if (_layer is not null && GodotObject.IsInstanceValid(_layer) && !_layer.IsQueuedForDeletion()) _layer.QueueFree();
        _layer=null;
    }
    public override void _Process(double delta)
    {
        if (_binding is null) return;
        if (!double.IsFinite(delta) || delta<0) { Invalidate(); return; }
        foreach(var text in _texts) text.Age+=delta;
        Prune(); foreach(var text in _texts) Place(text);
    }
    public override void _ExitTree()=>Invalidate();
    private static bool Valid(ActorView actor)=>GodotObject.IsInstanceValid(actor)&&actor.IsInsideTree()&&
        !actor.IsQueuedForDeletion()&&actor.NativePresentation&&actor.SourceMeshCount>0;
}
