using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Local presentation admission only. No source row, server capability or store mutation.
public static class NewConfiguredNpcTestEntryPolicy
{
 public static bool Supports(NewConfiguredNpcReadResult menu)=>menu is
 {Version:1,ClientMapId:25,EntityId:100024849,SourceSpawnId:24849,PrototypeId:1116,
  Kind:"Menu",ChoiceKey:"",Page:0,Choices.Length:0,ExecutionEnabled:false,ExecutionStatus:"unsupported-read-only"};
 public static bool InContact(double x,double z,double npcX,double npcZ)
 {
  double dx=x-npcX,dz=z-npcZ;
  return double.IsFinite(dx)&&double.IsFinite(dz)&&dx*dx+dz*dz<=NewConfiguredNpcReadProtocol.ContactDistance*NewConfiguredNpcReadProtocol.ContactDistance;
 }
}
