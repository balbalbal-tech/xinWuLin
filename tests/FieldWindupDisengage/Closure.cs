using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
static class Closure{internal static void Run(){
var assembly=typeof(NewMapScopedFieldAiController).Assembly;
foreach(var type in new[]{typeof(Jianxia2.Shared.ConfiguredWorld.NewFieldWindupHitFeedback),typeof(Jianxia2.Shared.ConfiguredWorld.NewFieldWindupFeedback),typeof(Jianxia2.Shared.ConfiguredWorld.NewConfiguredMapSourceContracts)})
{if(type.Assembly!=assembly)throw new Exception("current Shared source leaked: "+type.FullName);Console.WriteLine("CURRENT_SHARED_SOURCE "+type.FullName+" "+type.Assembly.ManifestModule.ModuleVersionId);}

if(typeof(NewConfiguredWorldCatalog).Assembly!=assembly||typeof(NewConfiguredWorldTravel).Assembly!=assembly||typeof(NewMapScopedPlayerHealthAuthority).Assembly!=assembly||typeof(NewMapScopedFieldPolicyBundle).Assembly!=assembly||typeof(XinWuLin.NewWorldCombatHostBridge.ConfiguredWorldHitGeometry).Assembly!=assembly)throw new Exception("actual field controller closure type mismatch");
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
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_ACTUAL_FIELD_CONTROLLER_SOURCE_CLOSURE_NOT_HOST",checkedTypes,checkedSignatures,assemblyMvid=assembly.ManifestModule.ModuleVersionId,hostStarted=false,mapOpened=false}));

}}
