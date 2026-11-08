using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
int[] values={int.MinValue,-2,-1,0,1,2,int.MaxValue};
foreach(int d in values)foreach(int f in values)foreach(int family in new[]{0,1,-1})foreach(bool target in new[]{false,true})
{
 var c=new Calls{Family=family,Target=target,Frames=new Queue<int>(Enumerable.Repeat(f,3))};var p=new EffectPostLoop();p.ExecuteReached(695,20,d,c);
 bool gate=family!=0&&(d>f||d==-1);
 Check(c.Log.Contains("lookup")==gate);
 Check(c.Log.Contains("notify")== (gate&&target));
 Check(c.Log.Contains("dispatch")==gate);
 Check(c.Log.Contains("rules")==((uint)f<(uint)d));
 Check(c.Reads==(family==0?1:2)+(gate&&target&&d!=-1?1:0));
 Check(p.Completed);
}
var moving=new Calls{Frames=new Queue<int>(new[]{10,30,40})};
var once=new EffectPostLoop();once.ExecuteReached(-2,0x8000,20,moving);
Check(moving.Remaining==-10);Check(moving.Packed==2147483646L);
Check(string.Join(",",moving.Log)=="family,frame,lookup,frame,notify,dispatch,frame");
try{once.ExecuteReached(1,1,1,moving);throw new Exception();}catch(InvalidOperationException){Check(true);}
var failed=new Calls{ThrowNotify=true,Frames=new Queue<int>(new[]{1,2,3})};var fault=new EffectPostLoop();
try{fault.ExecuteReached(1,1,5,failed);throw new Exception();}catch(ApplicationException){Check(!fault.Completed&&fault.Started);Check(!failed.Log.Contains("dispatch"));}
try{fault.ExecuteReached(1,1,5,failed);throw new Exception();}catch(InvalidOperationException){Check(true);}
// Actual reserve handlers feed the reached post-loop; callbacks remain explicit evidence boundaries.
byte[] items=new byte[16];BinaryPrimitives.WriteInt16LittleEndian(items,0x172);BinaryPrimitives.WriteInt32LittleEndian(items.AsSpan(4),100);
BinaryPrimitives.WriteInt16LittleEndian(items.AsSpan(8),0x173);BinaryPrimitives.WriteInt32LittleEndian(items.AsSpan(12),200);
var held=new NonPlayerDefenseRefresh(new int[0x174]);var dispatch=new AbsorbItemDispatch(items,2,held);
for(int i=0;i<2;i++){dispatch.DispatchReachedCurrent();dispatch.ContinueReachedNoAttenuation(false,new HashSet<int>());}
Check(dispatch.Boundary==AbsorbDispatchBoundary.PostLoop);var post=new EffectPostLoop();post.ExecuteReached(695,1,-1,new Calls{Frames=new Queue<int>(new[]{0,0})});
Check(post.Completed&&held.ReadAttribute(0x172)==100&&held.ReadAttribute(0x173)==200);
Console.WriteLine($"PASS {checks} checks; explicit callback boundaries, not Host integration.");
sealed class Calls:IEffectPostLoopCalls
{
 public int Family=1,Reads,Remaining;public bool Target=true,ThrowNotify;public long Packed;public Queue<int> Frames=new();public List<string> Log=new();
 public int QuerySkillFamily5d740e(int skill){Log.Add("family");return Family;}
 public int ReadGlobalFrame1C(){Reads++;Log.Add("frame");return Frames.Dequeue();}
 public object? ResolveTarget5ffb94(){Log.Add("lookup");return Target?this:null;}
 public void Notify70f7a0(int skill,object target,int mode,int remaining){Log.Add("notify");Remaining=remaining;if(mode!=1)throw new Exception();if(ThrowNotify)throw new ApplicationException();}
 public void Dispatch5ab1b0(int command,long packed,int a,int b,int c,int d){Log.Add("dispatch");Packed=packed;if((command,a,b,c,d)!=(11,1,0,1,0))throw new Exception();}
 public void ApplyRules6c278a(int skill,int level){Log.Add("rules");}
}
