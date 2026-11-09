using Jianxia2.SourceComponents;
using System.Buffers.Binary;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
byte[] Bytes(params (short id,int value)[] items){byte[] b=new byte[items.Length*8];for(int i=0;i<items.Length;i++){BinaryPrimitives.WriteInt16LittleEndian(b.AsSpan(i*8),items[i].id);BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(i*8+4),items[i].value);}return b;}
var originalKeys=new HashSet<int>{100,101,102,103,104,68,75};
var target=new NonPlayerDefenseRefresh(new int[0x174]);target.WriteReachedEffectDispatchContext(900,1,18,0,null);
var input=Bytes((-1,99),(0x172,50),(0x173,70),(0x172,20),(0x282,99));var run=new AbsorbItemDispatch(input,5,target);input.AsSpan().Clear();
while(run.Boundary==AbsorbDispatchBoundary.Ready){run.DispatchReachedCurrent();if(run.Boundary==AbsorbDispatchBoundary.AwaitPostHandler){bool rejected=false;try{run.DispatchReachedCurrent();}catch(InvalidOperationException){rejected=true;}Check(rejected);run.ContinueReachedNoAttenuation(true,originalKeys);}}
Check(run.Boundary==AbsorbDispatchBoundary.PostLoop&&run.Index==5&&target.ReadAttribute(0x172)==70&&target.ReadAttribute(0x173)==70);Check(target.ApplyReachedAbsorption(10,80,0,()=>throw new Exception()).Amount==10);
var partial=new AbsorbItemDispatch(Bytes((0x172,10),(1,999),(0x173,999)),3,target);partial.DispatchReachedCurrent();partial.ContinueReachedNoAttenuation(false,new HashSet<int>{0x172});partial.DispatchReachedCurrent();Check(partial.Index==1&&partial.Boundary==AbsorbDispatchBoundary.UnsupportedBinding&&target.ReadAttribute(0x172)==10&&target.ReadAttribute(0x173)==70);
var pending=new AbsorbItemDispatch(Bytes((0x173,5)),1,target);pending.DispatchReachedCurrent();pending.ContinueReachedNoAttenuation(true,new HashSet<int>{0x173});Check(pending.Index==0&&pending.Boundary==AbsorbDispatchBoundary.UnsupportedAttenuation&&target.ReadAttribute(0x173)==75);
for(int id=short.MinValue;id<=short.MaxValue;id++){
 var own=new NonPlayerDefenseRefresh(new int[0x174]);var one=new AbsorbItemDispatch(Bytes(((short)id,1)),1,own);one.DispatchReachedCurrent();Check(one.Boundary==(id<=0||id>0x281?AbsorbDispatchBoundary.PostLoop:id==0x172||id==0x173?AbsorbDispatchBoundary.AwaitPostHandler:AbsorbDispatchBoundary.UnsupportedBinding));
}
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,originalRuleKeysUsed=true,itemValuesSynthetic=true,postLoopNotExecuted=true,hostIntegrated=false}));
