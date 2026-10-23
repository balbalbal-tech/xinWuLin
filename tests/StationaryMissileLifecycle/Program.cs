using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using System.Reflection;

int count = 0;
string Outcome(Func<object> action)
{
    try { return "value:" + action(); }
    catch (Exception e) { return e.GetType().FullName + ":" + e.Message; }
}
void Equal(string expected, string actual)
{
    if (expected != actual) throw new InvalidDataException($"mismatch {expected} / {actual}");
    count++;
}
var owners = new (string Name, Func<int,int,long,long,long?,long?,object> Old, Func<int,int,long,long,long?,long?,object> Current)[]
{
    ("weituo", (s,o,d,f,a,c)=>LegacyLifecycleOracle.WeituoMissileSourceOld(s,o,d,f,a,c), (s,o,d,f,a,c)=>WeituoMissileSource.InspectTick(s,o,d,f,a,c)),
    ("wenshu", (s,o,d,f,a,c)=>LegacyLifecycleOracle.MobileWenshuCollisionOld(s,o,d,f,a,c), (s,o,d,f,a,c)=>MobileWenshuCollision.InspectTick(s,o,d,f,a,c)),
    ("daxumi", (s,o,d,f,a,c)=>LegacyLifecycleOracle.DaxumiMissileSourceOld(s,o,d,f,a,c), (s,o,d,f,a,c)=>DaxumiMissileSource.InspectTick(s,o,d,f,a,c))
};
foreach (var owner in owners)
foreach (int stage in new[]{-1,0,1,2})
foreach (int ordinal in new[]{-1,0,1,2})
foreach (long dispatch in new[]{-1L,0L,10L,long.MaxValue-20})
foreach (long offset in new[]{-1L,0L,1L,2L,3L,4L,5L,6L,7L,8L,9L,10L,12L,13L,14L,15L,16L,19L,20L})
{
    long frame = checked(dispatch+offset);
    long?[] states = {null, -1, dispatch, dispatch+1, frame-1, frame, frame==long.MaxValue ? frame : frame+1};
    foreach (long? activation in states)
    foreach (long? collision in states)
        Equal(Outcome(()=>owner.Old(stage,ordinal,dispatch,frame,activation,collision)),
              Outcome(()=>owner.Current(stage,ordinal,dispatch,frame,activation,collision)));
}
// Explicit per-allocation timeline confirms action counts as well as one-step decisions.
foreach (var (root,stage,ordinal) in new[]{(38,0,0),(38,0,1),(38,1,0),(39,0,0),(39,0,1),(39,1,0),(41,0,0)})
{
    var allocation = MobilePracticeMissileSource.Allocation(root,stage,ordinal);
    long? activation = null;
    for(long frame=0;frame<=allocation.LifeFrames+1;frame++)
    {
        var actual=MobilePracticeMissileSource.InspectTick(root,stage,ordinal,0,frame,activation,null);
        string expected = activation is null ? (frame>=allocation.DelayFrames?"Activate":"Wait") :
            frame==activation?"Wait":frame>=allocation.LifeFrames?"Retire":"ProbeCollision";
        Equal("value:"+expected,"value:"+actual);
        if(actual==MobileWenshuCollision.TickAction.Activate)activation=frame;
    }
}
// Verify compiled wrapper -> shared evaluator calls. Both real Host and ledger
// continue to call MobilePracticeMissileSource; this is IL evidence, not a live transaction.
var asm=typeof(MobilePracticeMissileSource).Assembly;
var opcodes=typeof(System.Reflection.Emit.OpCodes).GetFields(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static)
 .Where(f=>f.FieldType==typeof(System.Reflection.Emit.OpCode)).Select(f=>(System.Reflection.Emit.OpCode)f.GetValue(null)!)
 .ToDictionary(o=>unchecked((ushort)o.Value));
IEnumerable<System.Reflection.MethodBase> Calls(System.Reflection.MethodBase method)
{
 var il=method.GetMethodBody()?.GetILAsByteArray();if(il is null)yield break;
 for(int i=0;i<il.Length;)
 {
  ushort raw=il[i++];if(raw==0xfe)raw=(ushort)(0xfe00|il[i++]);var op=opcodes[raw];
  int size=op.OperandType switch
  {
   System.Reflection.Emit.OperandType.InlineNone=>0,
   System.Reflection.Emit.OperandType.ShortInlineBrTarget or System.Reflection.Emit.OperandType.ShortInlineI or System.Reflection.Emit.OperandType.ShortInlineVar=>1,
   System.Reflection.Emit.OperandType.InlineVar=>2,
   System.Reflection.Emit.OperandType.InlineI8 or System.Reflection.Emit.OperandType.InlineR=>8,
   System.Reflection.Emit.OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,i),
   _=>4
  };
  if(op.OperandType==System.Reflection.Emit.OperandType.InlineMethod)
  {var target=method.Module.ResolveMethod(BitConverter.ToInt32(il,i),method.DeclaringType?.GetGenericArguments(),method.IsGenericMethod?method.GetGenericArguments():null);if(target is not null)yield return target;}
  i+=size;
 }
}
bool CallsNamed(MethodBase m,string type,string name) => Calls(m).Any(c=>c.DeclaringType?.FullName==type&&c.Name==name);
foreach(var type in new[]{typeof(WeituoMissileSource),typeof(DaxumiMissileSource),typeof(MobileWenshuCollision)})
    Equal("True",CallsNamed(type.GetMethod("InspectTick",BindingFlags.NonPublic|BindingFlags.Static)!,typeof(StationaryMissileLifecycle).FullName!,"Inspect").ToString());
foreach(string typeName in new[]{"Jianxia2.BusinessHost.BusinessServer","Jianxia2.BusinessHost.MobilePracticeSkillPolicy"})
{
    var type=asm.GetType(typeName,true)!;
    bool found=type.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance)
        .Any(m=>CallsNamed(m,typeof(MobilePracticeMissileSource).FullName!,"InspectTick"));
    Equal("True",found.ToString());
}
Console.WriteLine($"PASS stationary missile lifecycle {count}");
