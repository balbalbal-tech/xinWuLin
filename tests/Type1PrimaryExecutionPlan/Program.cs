using System.Text.Json;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using GsFoundation.PlayerZeroAttackSource;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
Exception? Failure(Action f){try{f();return null;}catch(Exception e){return e;}}
LuohanMagicAttackSnapshot Snapshot(bool staff)
{
 const uint seed=12345,creation=6789;
 var item=GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
  staff?MobileTumoEquipmentPolicy.StaffTemplate:MobileTumoEquipmentPolicy.GloveTemplate,seed,creation);
 var attrs=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
 var domain=ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x=>x,_=>0),true);
 var attack=SourceAttack.Project(new(5,0,attrs,new(true,1,true,staff?8:0,70,1,item.PhysicalPacked,item.MagicPacked),item.Series),domain);
 return new(1,1,23456,23456,staff?3:2,1,seed,creation,staff?8:0,70,item.PhysicalPacked,item.MagicPacked,item.Series,1,0,attrs,attack.Physical,attack.Magic);
}
var health=MobileBladeRootEnduranceContract.TargetHealth;
var grant=MobileDachengPassiveContract.Grant;
var writes=SourceTargetDefense.InitialWrites.ToDictionary(w=>w.AttributeIndex,w=>w.Value);
var defense=new DaxumiTargetDefenseSnapshot(SourceTargetDefense.PrimaryPolicyId,SourceTargetDefense.PrimarySnapshotVersion,8,28732,1183,4058,new string('a',32),1,1,writes[0x1a],writes[0x9e],writes[0x9d])
 {SourceDescriptorSha256=SourceTargetDefense.ConfigurationSha256,SourceRowSha256=SourceTargetDefense.Descriptor.RowSha256};
BladeRootCombatTrace Old(int id,LuohanMagicAttackSnapshot s,int hp,uint seed,uint ext,DaxumiTargetDefenseSnapshot? d)=>id switch
{
 35=>PinnedType1PrimaryOracle.Resolve(s,hp,seed,ext,health,grant,d),
 36=>PinnedType1PrimaryOracle.ResolveJiaye(s,hp,seed,ext,health,grant,d),
 38=>PinnedType1PrimaryOracle.ResolveWeituo(s,hp,seed,ext,health,grant,d),
 39=>PinnedType1PrimaryOracle.ResolveWenshu(s,hp,seed,ext,health,grant,d),
 41=>PinnedType1PrimaryOracle.ResolveDaxumi(s,hp,seed,ext,health,grant,d!),
 46=>PinnedType1PrimaryOracle.ResolveFuhu(s,hp,seed,ext,health,grant,d),
 _=>throw new Exception("oracle domain")
};
foreach(int id in new[]{35,36,38,39,41,46})
{
 var plan=Type1PrimaryExecutionPlan.Require(id,1);var snapshot=Snapshot(id==46);
 Check(ReferenceEquals(plan,Type1PrimaryExecutionPlan.Find(id)),"real dispatcher singleton");
 Check((plan.Snapshot==Type1PrimaryExecutionPlan.SnapshotKind.Staff)==(id==46),"capture weapon strategy");
 Check((plan.Defense==Type1PrimaryExecutionPlan.DefenseKind.ExistingDaxumiWitness)==(id==41),"defense capability");
 DaxumiTargetDefenseSnapshot? d=defense;
 var outcomes=new HashSet<string>();
 foreach(uint seed in Enumerable.Range(0,256).Select(v=>(uint)v).Append(uint.MaxValue))
 foreach(uint ext in new uint[]{0,12345,uint.MaxValue})
 foreach(int hp in new[]{1,health.MaxHp})
 {
  var expected=Old(id,snapshot,hp,seed,ext,d);
  var actual=plan.Resolve(snapshot,hp,seed,ext,health,grant,d);
  Check(JsonSerializer.Serialize(actual)==JsonSerializer.Serialize(expected),"whole old/new trace incl RNG and defense");
  outcomes.Add(actual.Outcome);
  if(actual.Outcome=="hit")
  {
   Check(actual.DrawCount==(id==41?6:5),"41 independent amplifier draw before factor");
   Check(actual.MagicAttack!.ExternalDrawCount==2,"actor and weapon sample order");
   if(id==46)Check(actual.RawFactor==actual.MagicAttack.SampledAttack*70/100+90,"46 X truncation then Z");
  }
 }
 Check(outcomes.Contains("hit")&&outcomes.Contains("miss"),"hit and miss covered");
 foreach(var bad in new[]{snapshot with{Detail=3},snapshot with{SourceInstanceId=99},snapshot with{SourceGeneration=2},snapshot with{Durability=0},snapshot with{PlayerLevel=2},snapshot with{WeaponSerial=1},snapshot with{MagicPacked=snapshot.MagicPacked+1},snapshot with{PlayerRoute=4}})
 {
  var old=Failure(()=>Old(id,bad,1,1,1,d));var next=Failure(()=>plan.Resolve(bad,1,1,1,health,grant,d));
  Check(old is not null&&next?.GetType()==old.GetType()&&next.Message==old.Message,"bad snapshot exact rejection");
 }
 foreach(int hp in new[]{0,health.MaxHp+1})
 {var old=Failure(()=>Old(id,snapshot,hp,1,1,d));var next=Failure(()=>plan.Resolve(snapshot,hp,1,1,health,grant,d));Check(old is not null&&next?.GetType()==old.GetType()&&next.Message==old.Message,"health rejection unchanged");}
 Check(Failure(()=>Type1PrimaryExecutionPlan.Require(id,2)) is NotSupportedException,"no new level admission");
 if(id==41)
 {
  foreach(var bad in new DaxumiTargetDefenseSnapshot?[]{null,defense with{FixedDefense1a=defense.FixedDefense1a+1},defense with{CreationGeneration=0},defense with{Uid=1}})
  {var old=Failure(()=>Old(id,snapshot,1,1,1,bad));var next=Failure(()=>plan.Resolve(snapshot,1,1,1,health,grant,bad));Check(old is not null&&next?.GetType()==old.GetType()&&next.Message==old.Message,"41 witness rejection unchanged");}
 }
 else Check(Failure(()=>plan.Resolve(snapshot,1,1,1,health,grant,null)) is InvalidDataException,"all current primary roots require source defense witness");
}
foreach(int id in new[]{0,37,42,51,179,180,99999})Check(Type1PrimaryExecutionPlan.Find(id) is null&&Failure(()=>Type1PrimaryExecutionPlan.Require(id,1)) is NotSupportedException,"unknown and child operations not admitted");
// Read actual compiled Host call sites, not source text or a replacement dispatcher.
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
var storeMethods=new[]{typeof(MobileBladeRootCombatPolicy),typeof(MobileTumoDemoPolicy)}.SelectMany(t=>t.GetMethods(System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic)).ToArray();
bool CallsPlan(System.Reflection.MethodBase m,string name)=>Calls(m).Any(c=>c.DeclaringType==typeof(Type1PrimaryExecutionPlan)&&c.Name==name);
var routes=storeMethods.Where(m=>CallsPlan(m,"Resolve")).ToArray();
Check(routes.Length==1&&CallsPlan(routes[0],"Find")&&CallsPlan(routes[0],"ValidateSnapshot"),"actual compiled Store primary route uses plan lookup, snapshot gate and resolver");
var captures=storeMethods.Where(m=>CallsPlan(m,"Capture")).ToArray();
Check(captures.Length==1&&CallsPlan(captures[0],"Find"),"actual compiled Demo staging uses the same plan capture");
Check(Calls(routes[0]).Any(m=>m.DeclaringType==typeof(WuyingRootCombatArithmetic)&&m.Name=="Resolve")&&
 Calls(routes[0]).Any(m=>m.DeclaringType==typeof(IndraRootCombatArithmetic)&&m.Name=="Resolve"),"42 and51 remain distinct real routes");
var planCapture=typeof(Type1PrimaryExecutionPlan).GetMethod("Capture",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
Check(Calls(planCapture).Any(m=>m.Name=="CaptureFuhu"&&m.DeclaringType==typeof(LuohanRootCombatArithmetic))&&
 Calls(planCapture).Any(m=>m.Name=="Capture"&&m.DeclaringType==typeof(LuohanRootCombatArithmetic)),"plan capture retains real staff and glove owners");
Check(typeof(Type1PrimaryExecutionPlan).GetConstructors(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance).Length==0,"no public plan construction");
Check(Calls(typeof(Type1PrimaryExecutionPlan).TypeInitializer!).Any(c=>c.DeclaringType==typeof(Type1PrimaryExecutionRegistry)&&c.Name=="get_Current"),"compiled plan initializer consumes parsed registry");
// The running plan table is built from the parsed, sealed startup registry.
using(var stream=typeof(Type1PrimaryExecutionRegistry).Assembly.GetManifestResourceStream(Type1PrimaryExecutionRegistry.ResourceName)!)
using(var memory=new MemoryStream())
{
 stream.CopyTo(memory);byte[] original=memory.ToArray();
 var registry=Type1PrimaryExecutionRegistry.Parse(original);
 Check(registry.Entries.Count==6,"six parsed registry entries");
 foreach(var entry in registry.Entries)
 {
  var plan=Type1PrimaryExecutionPlan.Require(entry.SourceId,1);
  Check(plan.DisplayId==entry.DisplayId&&plan.Contract==entry.Contract&&plan.Snapshot==entry.Snapshot&&plan.Defense==entry.Defense,"parsed registry drives real plan");
 }
 void RejectRegistry(string json,string label,string code)
 {var error=Failure(()=>Type1PrimaryExecutionRegistry.Parse(System.Text.Encoding.UTF8.GetBytes(json)));Check(error is InvalidDataException&&error.Message==code,label);}
 string text=System.Text.Encoding.UTF8.GetString(original);
 RejectRegistry(text.Replace("\"schemaVersion\": 1","\"schemaVersion\": 1, \"schemaVersion\": 1"),"duplicate header rejected","type1_registry_fields");
 RejectRegistry(text.Replace("\"schemaVersion\": 1","\"schemaVersion\": 1, \"unknown\": true"),"unknown header rejected","type1_registry_fields");
 var node=System.Text.Json.Nodes.JsonNode.Parse(text)!;
 string Change(Action<System.Text.Json.Nodes.JsonNode> mutation)
 {var copy=node.DeepClone();mutation(copy);return copy.ToJsonString();}
 RejectRegistry(Change(n=>n["entries"]!.AsArray().RemoveAt(0)),"missing registration rejected","type1_registry_count");
 RejectRegistry(Change(n=>n["entries"]![1]!["sourceSkillId"]=35),"duplicate source rejected","type1_registry_entry_domain");
 RejectRegistry(Change(n=>n["entries"]![0]!["sourceSkillId"]=999),"unknown source rejected","type1_registry_source_identity");
 RejectRegistry(Change(n=>n["entries"]![0]!["displaySkillId"]=999),"wrong display rejected","type1_registry_source_identity");
 RejectRegistry(Change(n=>n["entries"]![0]!["sourceSha256"]=new string('0',64)),"source hash rejected","type1_registry_source_identity");
 RejectRegistry(Change(n=>n["entries"]![0]!["tableLineSha256"]=new string('0',64)),"table line hash rejected","type1_registry_source_identity");
 RejectRegistry(Change(n=>n["entries"]![0]!["level"]=2),"level extension rejected","type1_registry_entry_domain");
 RejectRegistry(Change(n=>n["entries"]![0]!["sourceValidator"]="unknown"),"unknown validator rejected","type1_registry_capability");
 RejectRegistry(Change(n=>n["entries"]![0]!["snapshot"]="unknown"),"unknown snapshot rejected","type1_registry_snapshot");
 RejectRegistry(Change(n=>n["entries"]![0]!["defense"]="unknown"),"unknown defense rejected","type1_registry_defense");
 RejectRegistry(Change(n=>n["entries"]![4]!["defense"]="source-initial-writes"),"41 amplifier profile cannot change under old receipts","type1_registry_fixed_equivalence");
 RejectRegistry(Change(n=>n["entries"]![5]!["snapshot"]="glove"),"46 staff source closure cannot change","type1_registry_fixed_equivalence");
 RejectRegistry(Change(n=>n["entries"]![0]!["contract"]="changed"),"contract substitution rejected","type1_registry_fixed_equivalence");
 RejectRegistry(Change(n=>n["entries"]![0]!["extra"]=true),"unknown row field rejected","type1_registry_fields");
 RejectRegistry(text.Replace("\"sourceSkillId\": 35","\"sourceSkillId\": 35, \"sourceSkillId\": 35"),"duplicate row field rejected","type1_registry_fields");
 Check(Failure(()=>Type1PrimaryExecutionRegistry.Parse(new byte[16385])) is InvalidDataException,"registry size bound");
 Check(ReferenceEquals(Type1PrimaryExecutionRegistry.Current,Type1PrimaryExecutionRegistry.Current),"startup registry singleton no reload");
 var callerBytes=original.ToArray();var capturedRegistry=Type1PrimaryExecutionRegistry.Parse(callerBytes);
 Array.Fill(callerBytes,(byte)0);
 Check(capturedRegistry.Entries.Select(e=>e.Contract).SequenceEqual(registry.Entries.Select(e=>e.Contract)),"returned registry does not retain caller byte storage");
 var racing=original.ToArray();int contractIndex=System.Text.Encoding.UTF8.GetString(racing).IndexOf("NEW-luohan35",StringComparison.Ordinal);
 if(contractIndex<0)throw new Exception("race fixture contract not found");
 int acceptedInputs=0,rejectedInputs=0;bool divergent=false;
 using(var stop=new CancellationTokenSource())
 {
  var mutation=Task.Run(()=>{while(!stop.IsCancellationRequested){racing[contractIndex]^=1;Thread.Yield();}});
  try
  {
   for(int attempt=0;attempt<300;attempt++)
   {
    try
    {
     var candidate=Type1PrimaryExecutionRegistry.Parse(racing);acceptedInputs++;
     divergent|=!candidate.Entries.Select(e=>(e.SourceId,e.DisplayId,e.Contract,e.Snapshot,e.Defense,e.ValidateSource.Method)).SequenceEqual(registry.Entries.Select(e=>(e.SourceId,e.DisplayId,e.Contract,e.Snapshot,e.Defense,e.ValidateSource.Method)));
    }
    catch(Exception error)when(error is InvalidDataException or JsonException or InvalidOperationException){rejectedInputs++;}
   }
  }
  finally{stop.Cancel();mutation.GetAwaiter().GetResult();}
 }
 Check(acceptedInputs+rejectedInputs==300&&!divergent,"concurrent caller buffer cannot separate parsed entries from sealed bytes");

}
foreach(var assembly in new[]{typeof(Type1PrimaryExecutionPlan).Assembly,System.Reflection.Assembly.GetExecutingAssembly()})
{
 using var pdb=File.OpenRead(Path.ChangeExtension(assembly.Location,".pdb"));
 using var provider=MetadataReaderProvider.FromPortablePdbStream(pdb);var reader=provider.GetMetadataReader();int documents=0;
 foreach(var handle in reader.Documents)
 {
  var doc=reader.GetDocument(handle);string path=reader.GetString(doc.Name);
  if(!File.Exists(path)||!reader.GetBlobBytes(doc.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))))throw new Exception("PDB source mismatch: "+path);
  documents++;
 }
 Check(documents>3,"compiled PDB source checksums "+assembly.GetName().Name+"/"+documents);
 Console.WriteLine("PDB verified "+assembly.GetName().Name+" "+documents+" documents");
}
Console.WriteLine($"PASS {checks} typed primary dispatcher checks; pinned current resolver oracle; no world/game/network started.");
