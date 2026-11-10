using Jianxia2.SourceComponents;
int checks=0;void Check(bool yes,string why){checks++;if(!yes)throw new Exception(why);}
MissileReachedVisitBoundary Run(Fixture f,object? linked=null)=>MissileReachedVisitTail.RunReachedE23a5f(f.Missile,linked,f);
{
 var f=new Fixture();f.Missile.D[0x8c]=1;f.Missile.D[0x88]=10;f.Template.D[0x50]=1;
 Check(Run(f)==MissileReachedVisitBoundary.TailCompleted,"expired phase1 reaches exact tail");
 Check(f.Missile.D[0x8c]==3&&f.Missile.D[0x88]==11&&f.Queue2.Count==0&&f.Positions==1,"phase3 write does not dispatch phase3 during same visit");
 Check(f.Trace.Count(x=>x=="read:8c")==1,"phase sampled once");
 Check(Run(f)==MissileReachedVisitBoundary.TailCompleted,"separate later phase3 visit completes");
 Check(f.Queue2.Count==1&&f.Missile.D[0x88]==12&&f.Positions==2,"later phase3 enqueues then increments once");
 Check(f.Queue2.TryPop(out var m)&&m==new WorldMessage(0xfa1,3,0,0),"real deferred request payload");
}
foreach(int phase in new[]{0,1,2})
{
 var f=new Fixture();f.Missile.D[0x8c]=phase;
 var expected=phase switch{0=>MissileReachedVisitBoundary.UnsupportedPhaseZero,1=>MissileReachedVisitBoundary.PhaseOneContinuationRequired,_=>MissileReachedVisitBoundary.UnsupportedPhaseTwo};
 Check(Run(f,new object())==expected,"explicit unresolved phase boundary");
 Check(f.Positions==0&&f.Moves==0&&f.Missile.D.GetValueOrDefault(0x88)==0&&f.Queue2.Count==0,"unsupported path does not fabricate tail effects");
}
foreach(int phase in new[]{int.MinValue,-1,4,int.MaxValue})
foreach(int age in new[]{int.MinValue,-1,0,int.MaxValue})
{
 var f=new Fixture();f.Missile.D[0x8c]=phase;f.Missile.D[0x88]=age;
 Check(Run(f)==MissileReachedVisitBoundary.TailCompleted,"native default reaches tail");
 Check(f.Missile.D[0x88]==unchecked(age+1)&&f.Positions==1&&f.Queue2.Count==0,"signed age wraps after one position read");
}
{
 var f=new Fixture();var linked=new object();f.Missile.D[0x8c]=3;
 Check(Run(f,linked)==MissileReachedVisitBoundary.TailCompleted,"nonnull captured NPC tail");
 Check(ReferenceEquals(f.MovedNpc,linked)&&f.MovedValues==(120,140,0,0),"exact captured object, current position and two zero arguments");
 Check(f.Trace.IndexOf("position")<f.Trace.IndexOf("linked")&&f.Trace.IndexOf("linked")<f.Trace.LastIndexOf("read:88"),"position then linked update then fresh age");
}
{
 var f=new Fixture();f.Missile.D[0x8c]=4;f.OnPosition=()=>f.Missile.D[0x88]=99;
 Run(f);Check(f.Missile.D[0x88]==100&&f.Moves==0,"null association still reads position and fresh mutated age");
}
{
 var f=new Fixture();f.Missile.D[0x8c]=4;f.OnMove=()=>f.Missile.D[0x88]=int.MaxValue;
 Run(f,new object());Check(f.Missile.D[0x88]==int.MinValue,"age after linked update wraps without saturation");
}
{
 var f=new Fixture();f.Missile.D[0x8c]=1;f.Missile.D[0x88]=10;f.Template.D[0x50]=1;f.Original.Selector47=1;f.Original.Selector48=1;
 Run(f);Check(f.Emissions==2&&f.Positions==1&&f.Missile.D[0x88]==11,"actual stage1/stage2 successors complete before tail once");
 Check(f.Trace.Last()=="write:88:11","age write is final normal effect");
}
foreach(bool positionFailure in new[]{true,false})
{
 var f=new Fixture();f.Missile.D[0x8c]=3;f.Missile.D[0x88]=71;f.ThrowPosition=positionFailure;f.ThrowMove=!positionFailure;
 try{Run(f,new object());throw new Exception("expected tail failure");}catch(InvalidOperationException){checks++;}
 Check(f.Queue2.Count==1&&f.Missile.D[0x88]==71,"already queued request survives tail failure but age not advanced");
 Check(f.Moves==(positionFailure?0:1),"no fabricated linked callback after failed position");
}
{
 var f=new Fixture();f.Missile.D[0x8c]=3;Run(f);int positions=f.Positions,age=f.Missile.D[0x88];
 try{Run(f);throw new Exception("expected full queue failure");}catch(InvalidOperationException){checks++;}
 Check(f.Queue2.Count==1&&f.Positions==positions&&f.Missile.D[0x88]==age,"queue failure cannot fabricate tail or duplicate success");
}
{
 var f=new Fixture();f.Missile.D[0x8c]=1;f.Missile.D[0x88]=10;f.Template.D[0x50]=1;f.Original.Selector47=1;f.ThrowEmit=true;
 try{Run(f);throw new Exception("expected successor failure");}catch(InvalidOperationException){checks++;}
 Check(f.Missile.D[0x8c]==2&&f.Missile.D[0x88]==10&&f.Positions==0&&f.Queue2.Count==0,"failed earlier phase retains writes without retirement or tail");
}
Console.WriteLine($"PASS {checks} reached single-visit expiry/retirement/queue/tail checks; not full Update or actual lifetime-owner admission");
