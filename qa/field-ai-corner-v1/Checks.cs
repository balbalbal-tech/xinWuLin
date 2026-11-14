using Jianxia2.BusinessHost.ConfiguredWorld;
static class Checks {
 static void Need(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS "+s);}
 static bool Corridor(double x,double z,double tx,double tz)=>(z==0&&tz==0)||(x==1&&tx==1);
 static void Main(){
  var nav=new Navigation{Route=(x,z,tx,tz)=>new(){new(1,0),new(1,1)},Segment=Corridor};var old=new BeforeMover(nav);var a=new Slot();
  Need(!old.TryMove(a,1,1,2)&&a.X==0&&a.Z==0&&a.PoseRevision==1,"BEFORE exact TryMove L-corner rejects all progress");
  var next=new AfterMover(nav);var b=new Slot();Need(next.TryMove(b,1,1,2,out _)&&b.X==1&&b.Z==0&&b.PoseRevision==2,"AFTER exact TryMove reaches safe corner without chord cut");
  Need(next.TryMove(b,1,1,2,out _)&&b.X==1&&b.Z==1&&b.PoseRevision==3,"following tick reaches destination with fresh path");
  var straight=new Navigation{Route=(x,z,tx,tz)=>new(){new(0,0),new(1,0),new(2,0)}};var c=new Slot();Need(new AfterMover(straight).TryMove(c,2,0,1.5,out _)&&c.X==1.5&&c.Z==0,"straight multipoint retains original speed budget");
  Need(NewFieldPathCornerStep.TryStep(0,0,new[]{(0d,0d),(1d,0d)},0,(x,z)=>true,out var ox,out var oz)&&ox==0&&oz==0&&NewFieldPathCornerStep.TryStep(0,0,new[]{(0d,0d),(1d,0d)},1,(xx,zz)=>true,out ox,out oz)&&ox==1,"zero nodes and exact zero/full budget");
  Need(NewFieldPathCornerStep.TryStep(0,0,new[]{(1d,0d),(1d,1d)},1.5,(x,z)=>Corridor(0,0,x,z),out ox,out oz)&&ox==1&&oz==0&&!NewFieldPathCornerStep.TryStep(0,0,new[]{(1d,0d)},1,(x,z)=>false,out ox,out oz)&&ox==0&&oz==0,"partial corner falls back and initial blocked segment never moves");
  var bad=new Navigation{Route=(x,z,tx,tz)=>new(){new(1,0),new(50,0)}};var d=new Slot();Need(!new AfterMover(bad).TryMove(d,50,0,1,out _)&&d.X==0&&d.PoseRevision==1,"entire route leash checked before any first safe progress");
  Need(!NewFieldPathCornerStep.TryStep(0,0,new[]{(1d,0d)},double.NaN,(x,z)=>true,out ox,out oz)&&!NewFieldPathCornerStep.TryStep(0,0,new[]{(1d,0d)},-1,(x,z)=>true,out ox,out oz),"invalid budget fails closed");
 }
}
