using Godot;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.SourceAlignedDamage;
namespace XinWuLin.NewWorldCombatDemo;

// A schematic of the latest confirmed snapshot, not a physics or input authority.
public partial class WorldBoard:Control
{
    private WorldSnapshot? snapshot;private WorldVisualEvent? feedback;private long consumed;private double remaining;
    public int FeedbackCount{get;private set;}
    public bool FeedbackActive=>remaining>0;
    public Guid? LastVisualRequestId=>feedback?.RequestId;
    public string FeedbackText=>feedback is null?"":feedback.Outcome==DamageOutcome.Miss?"MISS":(feedback.Critical?"CRITICAL ":"")+"-"+feedback.Damage;
    public void Present(WorldSnapshot? value,WorldVisualEvent? visual)
    {
        snapshot=value;
        if(visual is not null&&visual.Sequence>consumed){consumed=visual.Sequence;feedback=visual;remaining=.7;FeedbackCount++;}
        QueueRedraw();
    }
    public override void _Process(double delta)
    {if(remaining>0){remaining=Math.Max(0,remaining-Math.Max(0,delta));QueueRedraw();}}
    public override void _Ready(){MouseFilter=MouseFilterEnum.Ignore;Resized+=QueueRedraw;}
    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero,Size),new Color(.035f,.055f,.09f));
        DrawRect(new Rect2(Vector2.Zero,Size),new Color(.2f,.28f,.4f),false,1);
        if(snapshot is not { } s)return;
        double cx=(s.OwnerPosition.X+s.TargetPosition.X)/2,cz=(s.OwnerPosition.Z+s.TargetPosition.Z)/2;
        double span=Math.Max(4,Math.Max(Math.Abs(s.OwnerPosition.X-s.TargetPosition.X),Math.Abs(s.OwnerPosition.Z-s.TargetPosition.Z))+2);
        float scale=(float)Math.Min(55,Math.Min(Size.X,Size.Y)/span);
        Vector2 Point(PlanePosition p)=>Size/2+new Vector2((float)(p.X-cx)*scale,(float)(p.Z-cz)*scale);
        var owner=Point(s.OwnerPosition);var target=Point(s.TargetPosition);
        DrawLine(owner,target,new Color(.25f,.33f,.45f),2);
        DrawArc(owner,1.5f*scale,0,Mathf.Tau,48,new Color(.2f,.5f,.8f,.45f),1.5f);
        DrawCircle(owner,11,new Color(.2f,.65f,1));DrawCircle(target,11,s.Target.Hp>0?new Color(1,.4f,.27f):new Color(.4f,.4f,.45f));
        void HpBar(Vector2 point,int hp,int maximum)
        {var at=point+new Vector2(-27,17);DrawRect(new Rect2(at,new Vector2(54,6)),new Color(.13f,.18f,.23f));float fraction=maximum>0?Math.Clamp((float)hp/maximum,0,1):0;DrawRect(new Rect2(at,new Vector2(54*fraction,6)),new Color(.25f,.8f,.45f));}
        HpBar(owner,s.Owner.Hp,s.Owner.MaximumHp);HpBar(target,s.Target.Hp,s.Target.MaximumHp);
        var font=ThemeDB.FallbackFont;
        if(remaining>0&&feedback is not null)
        {var color=feedback.Outcome==DamageOutcome.Miss?new Color(.65f,.75f,.85f):feedback.Critical?new Color(1,.8f,.25f):new Color(1,.4f,.3f);color.A=(float)Math.Min(1,remaining/.25);DrawArc(target,16,0,Mathf.Tau,32,color,2);DrawString(font,target+new Vector2(-25,-38-(float)((.7-remaining)*20)),FeedbackText,HorizontalAlignment.Left,-1,17,color);}DrawString(font,owner+new Vector2(-20,-18),"Owner",HorizontalAlignment.Left,-1,14,new Color(.7f,.85f,1));
        DrawString(font,target+new Vector2(-20,-18),s.Target.Hp>0?"Target":"Dead",HorizontalAlignment.Left,-1,14,new Color(1,.7f,.6f));
    }
}
