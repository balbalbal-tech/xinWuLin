using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
var assembly=typeof(NewConfiguredWorldHost).Assembly;
if(typeof(NewConfiguredWorldCatalog).Assembly!=assembly||typeof(NewConfiguredWorldSave).Assembly!=assembly||typeof(NewConfiguredWorldTravel).Assembly!=assembly||typeof(NewConfiguredWorldEntry).Assembly!=assembly||typeof(XinWuLin.NewWorldCombatHostBridge.ConfiguredWorldHitGeometry).Assembly!=assembly)throw new Exception("source closure type mismatch");
int checkedTypes=0,checkedSignatures=0;
void Check(Type t)
{
 if(t.HasElementType){Check(t.GetElementType()!);return;}
 if((t.Namespace=="Jianxia2.BusinessHost.ConfiguredWorld"||t.FullName=="XinWuLin.NewWorldCombatHostBridge.ConfiguredWorldHitGeometry")&&t.Assembly!=assembly)throw new Exception("old configured type leaked: "+t.FullName);
 if(t.IsGenericType)foreach(var arg in t.GetGenericArguments())Check(arg);
}
const BindingFlags flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
foreach(var type in assembly.GetTypes().Where(t=>t.Namespace=="Jianxia2.BusinessHost.ConfiguredWorld"||t.FullName=="XinWuLin.NewWorldCombatHostBridge.ConfiguredWorldHitGeometry"))
{
 checkedTypes++;if(type.BaseType is{} b)Check(b);foreach(var i in type.GetInterfaces())Check(i);
 foreach(var field in type.GetFields(flags)){checkedSignatures++;Check(field.FieldType);}
 foreach(var method in type.GetMethods(flags)){checkedSignatures++;Check(method.ReturnType);foreach(var parameter in method.GetParameters())Check(parameter.ParameterType);}
 foreach(var constructor in type.GetConstructors(flags)){checkedSignatures++;foreach(var parameter in constructor.GetParameters())Check(parameter.ParameterType);}
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_ACTUAL_CONFIGURED_HOST_SOURCE_CLOSURE_NOT_STARTED",checkedTypes,checkedSignatures,assemblyMvid=assembly.ManifestModule.ModuleVersionId,hostStarted=false,mapOpened=false}));

if(args.Length==2)await NativeTcpProbe.Run(args[0],args[1]);

if(args.Length==3&&args[2]=="--mount-handoff")await NativeTcpProbe.Run(args[0],args[1],67,true);
