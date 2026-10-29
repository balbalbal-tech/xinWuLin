using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Loader;
using System.Text.Json;
int checks=0;void Check(bool x,string n){if(!x)throw new Exception(n);Console.WriteLine("PASS "+n);checks++;}
if(args.Length!=1)throw new ArgumentException("actual Client directory required");
string directory=Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving+=(_,name)=>{string p=Path.Combine(directory,name.Name+".dll");return File.Exists(p)?AssemblyLoadContext.Default.LoadFromAssemblyPath(p):null;};
var shared=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory,"Jianxia2.Shared.dll"));
var client=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory,"Jianxia2.Client.dll"));
var selectionType=client.GetType("Jianxia2.Client.Business.NewConfiguredBasicAttackSelection",true)!;
var scopeType=client.GetType("Jianxia2.Client.Business.NewAll31ClientScope",true)!;
var attackType=shared.GetType("Jianxia2.Shared.ConfiguredWorld.NewConfiguredAll31Attack",true)!;
var healthType=shared.GetType("Jianxia2.Shared.ConfiguredWorld.NewConfiguredAll31HealthRow",true)!;
const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
object selection=Activator.CreateInstance(selectionType,true)!;string instance=new('a',32);
object scope=Activator.CreateInstance(scopeType,new object[]{1L,1u,1000001u,1L,1L,instance})!;
var dictionary=(IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(typeof(uint),healthType))!;
foreach(uint id in new uint[]{17,18})dictionary.Add(id,Activator.CreateInstance(healthType,new object[]{id,1L,$"{instance}:{id}:1",1L,100,100})!);
object Attack(uint id,long sequence)=>Activator.CreateInstance(attackType,new object[]{1,sequence,1u,1L,1L,id,1L,1L})!;
void Capture(uint id,long seq)=>selectionType.GetMethod("CaptureIssued",Flags)!.Invoke(selection,new[]{scope,instance,Attack(id,seq)});
(bool Found,uint Id) Resolve(){object?[] a={scope,instance,dictionary,true,true,0u};bool found=(bool)selectionType.GetMethod("TryResolve",Flags)!.Invoke(selection,a)!;return(found,(uint)a[5]!);}
Capture(17,1);Check(Resolve()==(true,17u),"A actual issued selection");
selectionType.GetMethod("Clear",Flags)!.Invoke(selection,null);Check(Resolve()==(false,0u),"new B approach clears old A manual selection");
Check(Resolve()==(false,0u),"old A complete health does not restore selection");
Capture(18,2);Check(Resolve()==(true,18u),"B real issue captures B");
dictionary[17u]=Activator.CreateInstance(healthType,new object[]{17u,1L,$"{instance}:17:1",2L,75,100})!;Check(Resolve()==(true,18u),"late A health does not replace issued B selection");
var main=client.GetType("Jianxia2.Client.Business.NewConfiguredWorldMain",true)!;
var opcodes=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).GroupBy(o=>unchecked((ushort)o.Value)).ToDictionary(g=>g.Key,g=>g.First());
List<string> Calls(string method){var m=main.GetMethod(method,Flags)!;byte[] il=m.GetMethodBody()!.GetILAsByteArray()!;var result=new List<string>();for(int i=0;i<il.Length;){ushort v=il[i++];if(v==0xfe)v=(ushort)(0xfe00|il[i++]);var op=opcodes[v];int n=op.OperandType switch{OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(il,i),_=>4};if(op.OperandType==OperandType.InlineMethod){int token=BitConverter.ToInt32(il,i);result.Add(m.Module.ResolveMethod(token)!.Name);}i+=n;}return result;}
var request=Calls("RequestClickAttack");int clear=request.IndexOf("ClearBasicAttackSelection");Check(clear>=0&&clear<request.IndexOf("Begin")&&clear<request.IndexOf("SelectNewCombatTarget"),"actual Main IL clears selection before new intent and visual target");
Check(!request.Contains("CaptureIssued")&&!request.Contains("RememberBasicAttackTarget"),"actual Request does not fake issued capture");
Check(!Calls("CancelClickAttack").Contains("ClearBasicAttackSelection"),"Key1 global cancellation preserves legitimate manual selection");
Check(!Calls("ObserveClickAttackResult").Contains("RememberBasicAttackTarget")&&!Calls("AcceptAll31Result").Contains("RememberBasicAttackTarget"),"late A result cannot recapture manual target");
Check(!Calls("AcceptAll31Health").Contains("RememberBasicAttackTarget")&&!Calls("AcceptAll31Health").Contains("CaptureIssued"),"late A health cannot recapture manual target");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,actualClientMvid=client.ManifestModule.ModuleVersionId,actualSharedMvid=shared.ManifestModule.ModuleVersionId,noGodotNodeConstructed=true,mainEngineRun=false}));
