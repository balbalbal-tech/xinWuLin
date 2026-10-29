using GsAiStaticRecovery.Compiled;
using System.Text.Json;
int checks=0;var rows=new List<string>();
void Check(bool value){checks++;if(!value)throw new InvalidOperationException("check_"+checks);}
void Case(string name,Action run){run();rows.Add(name);}
bool Fails(Action run,string message){try{run();return false;}catch(InvalidOperationException e){return e.Message==message;}}
Case("null_self",()=>{var n=new Native();Check(EscapeDisengageControl.EscapeRequestE0A4C2(n,null,new Actor())==0);Check(n.Log.Count==0);});
Case("null_other",()=>{var n=new Native();Check(EscapeDisengageControl.EscapeRequestE0A4C2(n,new Actor(),null)==0);Check(n.Log.Count==0);});
Case("other_before_self_late_mode",()=>{var a=new Actor{P=new(100,50)};a.V[0x70]=3;var b=new Actor{P=new(10,-10)};var n=new Native{Self=a,OnPosition=x=>{if(ReferenceEquals(x,a))a.V[0x70]=9;}};Check(EscapeDisengageControl.EscapeRequestE0A4C2(n,a,b)==1);Check(n.Last==new CommandRequest(2,390,310,9,0,0,0,0)&&string.Join(",",n.Log)=="other,self,request");});
Case("equal_axes_take_minus",()=>{var a=new Actor{P=new(7,9)};var n=new Native{Self=a};Check(EscapeDisengageControl.EscapeRequestE0A4C2(n,a,new Actor{P=a.P})==1);Check(n.Last.P1==-193&&n.Last.P2==-191);});
Case("wrapped_axes",()=>{var a=new Actor{P=new(int.MaxValue,int.MinValue)};var n=new Native{Self=a};Check(EscapeDisengageControl.EscapeRequestE0A4C2(n,a,new Actor{P=new(0,1)})==1);Check(n.Last.P1==-202&&n.Last.P2==199);});
Case("required_position",()=>{var n=new Native{PositionError=true};Check(Fails(()=>EscapeDisengageControl.EscapeRequestE0A4C2(n,new Actor(),new Actor()),"position_required"));Check(string.Join(",",n.Log)=="other");});
Case("required_request",()=>{var a=new Actor();var n=new Native{Self=a,RequestError=true};Check(Fails(()=>EscapeDisengageControl.EscapeRequestE0A4C2(n,a,new Actor()),"request_required"));Check(string.Join(",",n.Log)=="other,self,request");});
Case("state2_not_implemented",()=>{var a=new Actor();a.V[0xf24]=2;var n=new Native();Check(EscapeDisengageControl.DisengageReset5B0931(n,a)==DisengageResetOutcome.OtherStateRequired);Check(n.Log.Count==0&&a.Writes.Count==0);});
Case("exact_not_greater",()=>{var a=Actor.Ready(7);var n=new Native{Config=3};Check(EscapeDisengageControl.DisengageReset5B0931(n,a)==DisengageResetOutcome.CounterNotEqual);Check(a.V[0xf5c]==8&&a.V[0xf24]==1&&string.Join(",",n.Log)=="global");});
Case("attribute5_short_circuit",()=>{var a=Actor.Ready(5);var n=new Native{Config=3,A5=-1};Check(EscapeDisengageControl.DisengageReset5B0931(n,a)==DisengageResetOutcome.ClearedByAttribute);Check(a.V[0xf24]==0&&a.V[0xf5c]==0&&string.Join(",",n.Log)=="global,attr5");});
Case("attribute6_blocks",()=>{var a=Actor.Ready(5);var n=new Native{Config=3,A6=1};Check(EscapeDisengageControl.DisengageReset5B0931(n,a)==DisengageResetOutcome.ClearedByAttribute);Check(a.V[0xf24]==0&&string.Join(",",n.Log)=="global,attr5,attr6");});
Case("full_reset_before_flag2",()=>{var a=Actor.Ready(5);var n=new Native{Config=3,OnReset=x=>{if(x.V[0xf24]!=1||x.V[0xf5c]!=0)throw new InvalidOperationException("reset_order");}};Check(EscapeDisengageControl.DisengageReset5B0931(n,a)==DisengageResetOutcome.FullResetCompleted);Check(a.V[0xf24]==2&&string.Join(",",n.Log)=="global,attr5,attr6,reset");});
Case("counter_and_limit_wrap",()=>{var a=Actor.Ready(int.MaxValue);var n=new Native{Config=-1073741824,A5=1};Check(EscapeDisengageControl.DisengageReset5B0931(n,a)==DisengageResetOutcome.ClearedByAttribute);Check(a.Writes[0]==(0xf5c,int.MinValue)&&a.V[0xf24]==0);});
Case("fresh_read_after_write",()=>{var a=Actor.Ready(2);a.OnWrite=(o,v)=>{if(o==0xf5c&&v==3)a.V[o]=6;};var n=new Native{Config=3};Check(EscapeDisengageControl.DisengageReset5B0931(n,a)==DisengageResetOutcome.FullResetCompleted);Check(a.Writes[0]==(0xf5c,3)&&a.V[0xf24]==2);});
Case("reset_error_no_flag2",()=>{var a=Actor.Ready(5);var n=new Native{Config=3,ResetError=true};Check(Fails(()=>EscapeDisengageControl.DisengageReset5B0931(n,a),"reset_required"));Check(a.V[0xf5c]==0&&a.V[0xf24]==1);});
Case("global_error_preserves_increment",()=>{var a=Actor.Ready(2);var n=new Native{GlobalError=true};Check(Fails(()=>EscapeDisengageControl.DisengageReset5B0931(n,a),"global_required"));Check(a.V[0xf5c]==3&&a.V[0xf24]==1);});
Check(rows.Count==16&&checks==32);
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_CONTROL_ONLY",cases=rows.Count,checks,rows}));
sealed class Actor:IActorImage
{
 public Dictionary<int,int> V=new();public Point32 P;public List<(int,int)> Writes=new();public Action<int,int>? OnWrite;
 public static Actor Ready(int counter){var a=new Actor();a.V[0xf24]=1;a.V[0xf5c]=counter;return a;}
 public int ReadI32(int o)=>V.TryGetValue(o,out var v)?v:o==0x70?0:throw new InvalidOperationException("unprovided_actor_field");
 public void WriteI32(int o,int v){V[o]=v;Writes.Add((o,v));OnWrite?.Invoke(o,v);}
 public short ReadI16(int o)=>throw new InvalidOperationException("unprovided_short");public uint ReadU32(int o)=>throw new InvalidOperationException("unprovided_u32");public void WriteU32(int o,uint v)=>throw new InvalidOperationException("unprovided_write_u32");public void WriteU8(int o,byte v)=>throw new InvalidOperationException("unprovided_write_u8");
}
sealed class Native:IEscapeRequestNative,IDisengageResetNative
{
 public Actor? Self;public List<string> Log=new();public CommandRequest Last;public Action<Actor>? OnPosition,OnReset;
 public int Config,A5,A6;public bool PositionError,RequestError,GlobalError,ResetError;
 public Point32 Position5FFC8A(IActorImage x){Log.Add(ReferenceEquals(x,Self)?"self":"other");if(PositionError)throw new InvalidOperationException("position_required");OnPosition?.Invoke((Actor)x);return ((Actor)x).P;}
 public void Request5ACA52(IActorImage a,CommandRequest c){Log.Add("request");Last=c;if(RequestError)throw new InvalidOperationException("request_required");}
 public int ReadGlobalI32(int o){if(o!=0x126f84)throw new InvalidOperationException("global_offset");Log.Add("global");if(GlobalError)throw new InvalidOperationException("global_required");return Config;}
 public int Attribute4D483A(IActorImage a,int i){Log.Add("attr"+i);return i==5?A5:i==6?A6:throw new InvalidOperationException("attribute_required");}
 public void FullReset5E2022AtChild1240(IActorImage a){Log.Add("reset");if(ResetError)throw new InvalidOperationException("reset_required");OnReset?.Invoke((Actor)a);}
}
