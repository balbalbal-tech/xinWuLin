using Godot;
using XinWuLin.NewCombatWorldAggregate;
namespace XinWuLin.NewWorldCombatDemo;

// A schematic of the latest confirmed snapshot, not a physics or input authority.
public partial class WorldBoard:Control
{
    private WorldSnapshot? snapshot;
    public void Present(WorldSnapshot? value){snapshot=value;QueueRedraw();}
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
        var font=ThemeDB.FallbackFont;DrawString(font,owner+new Vector2(-20,-18),"Owner",HorizontalAlignment.Left,-1,14,new Color(.7f,.85f,1));
        DrawString(font,target+new Vector2(-20,-18),s.Target.Hp>0?"Target":"Dead",HorizontalAlignment.Left,-1,14,new Color(1,.7f,.6f));
    }
}
