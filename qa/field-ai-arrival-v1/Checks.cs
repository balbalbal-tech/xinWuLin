using Jianxia2.BusinessHost.ConfiguredWorld;
static class Checks {
 static void Need(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS "+s);}
 static Slot Home(double x,double z,double fromX=0,double fromZ=0)=>new(){Target=new(new(x,z)),X=fromX,Z=fromZ};
 static void Main(){
  const double home=.1;double end=(double)(float)home;var nav=new Navigation{Route=(x,z,tx,tz)=>new(){new(end,end)}};
  var old=new BeforeMover(nav);var a=Home(home,home);Need(old.TryMove(a,home,home,1)&&a.X==end&&a.Z==end&&!BeforeMover.Returned(a,home,home,false),"BEFORE admitted float endpoint cannot satisfy exact home Idle");
  var b=Home(home,home);var next=new AfterMover(nav);Need(next.TryMove(b,home,home,1,out bool arrived)&&arrived&&AfterMover.Returned(arrived,false)&&b.X==end&&b.Z==end&&b.X!=home,"AFTER arrival settles without snapping coordinates");
  Need(!AfterMover.Returned(arrived,true),"arrival does not change chase completion");
  var tiny=Home(home,home,home-.0005,home);Need(next.TryMove(tiny,home,home,1e-10,out arrived)&&!arrived,"near home but partial tiny step is not arrival");
  var outside=new Navigation{Route=(x,z,tx,tz)=>new(){new(home+.002,home)}};var c=Home(home,home);Need(!new AfterMover(outside).TryMove(c,home,home,1,out arrived)&&!arrived&&c.X==0&&c.PoseRevision==1,"outside existing endpoint tolerance still rejects without movement");
  var blocked=new Navigation{Segment=(x,z,tx,tz)=>false};var d=Home(home,home);Need(!new AfterMover(blocked).TryMove(d,home,home,1,out arrived)&&!arrived&&d.X==0,"failed navigation never reports arrival");
  var stationary=Home(home,home,end,end);Need(next.TryMove(stationary,home,home,0,out arrived)&&arrived&&stationary.PoseRevision==1,"zero budget at accepted route endpoint can settle without pose mutation");
 }
}
