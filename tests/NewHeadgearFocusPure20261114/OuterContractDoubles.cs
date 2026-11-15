using Jianxia2.BusinessHost.HeadgearFocus;
using Jianxia2.BusinessHost.Quest293Transactions;
namespace Jianxia2.BusinessHost.Adventure
{
// Explicit structural doubles for unexecuted persistence containers. These are
// not a Store, not the production full player/receipt types, and perform no I/O.
internal sealed class StoredAdventurePlayer
{
 public uint CharacterId{get;set;} public int CharacterGeneration{get;set;} public long Revision{get;set;}
 public uint AppearanceId{get;set;} public string Gender{get;set;}=""; public string PolicyId{get;set;}="";
 public int PolicyVersion{get;set;} public string PolicySha256{get;set;}=""; public DateTimeOffset CreatedUtc{get;set;}
 public Dictionary<int,int> Tasks{get;set;}=[];public object? RestCreation{get;set;} public object? Quest293{get;set;}
 public Quest293BirthManifest? Quest293Birth{get;set;} public HeadgearBirthManifest? HeadgearFocusBirth{get;set;}
 public StoredHeadgearFocus? HeadgearFocus{get;set;}
}
internal sealed class StoredAdventureCreation
{
 public uint CharacterId{get;set;} public int CharacterGeneration{get;set;} public uint AppearanceId{get;set;}
 public string Gender{get;set;}=""; public string PolicyId{get;set;}="";public string PolicySha256{get;set;}="";
 public DateTimeOffset CreatedUtc{get;set;} public string Account{get;set;}="";public string Name{get;set;}="";
 public string NonceSha256{get;set;}=""; public string RequestSha256{get;set;}="";
 public object? RestCreation{get;set;} public Quest293BirthManifest? Quest293Birth{get;set;}
 public HeadgearBirthManifest? HeadgearFocusBirth{get;set;}
}
}
namespace Jianxia2.BusinessHost
{
internal sealed record OwnerDouble(string Account,string Name);
internal sealed class OnlineState
{
 public Dictionary<uint,OwnerDouble> Characters{get;set;}=[];
 public Dictionary<string,Adventure.StoredAdventureCreation> AdventureCreations{get;set;}=[];
}
}
