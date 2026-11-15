using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.HeadgearFocus;
using Jianxia2.BusinessHost.Quest293Transactions;
internal static class PairChecks
{
 static void Check(bool ok,string code){if(!ok)throw new Exception(code);}
 static T Cold<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value,BusinessStore.Json),BusinessStore.Json)!;
 static void Reject(Action a,string code){try{a();}catch(Exception e)when(e is InvalidDataException or JsonException){return;}throw new Exception(code);}
 static (StoredAdventurePlayer,StoredAdventureCreation) Fresh(OrdinaryHeadgearFocusIntent intent)
 {
  var p=new StoredAdventurePlayer{CharacterId=7,CharacterGeneration=1,Revision=1,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=1,PolicySha256=AdventureInitialPolicy.Sha256,CreatedUtc=DateTimeOffset.FromUnixTimeSeconds(100)};
  var r=new StoredAdventureCreation{CharacterId=7,CharacterGeneration=1,AppearanceId=1011,Gender="male",PolicyId=p.PolicyId,PolicySha256=p.PolicySha256,CreatedUtc=p.CreatedUtc,Account="owner",Name="tester",NonceSha256=new string('a',64)};
  r.RequestSha256=HeadgearBirthPolicy.RequestDigest(r.Name,r.AppearanceId,r.Gender,p.PolicyId,p.PolicyVersion,intent);HeadgearBirthPolicy.BindFresh(p,r,intent);return(p,r);
 }
 public static void Main()
 {
  var identity=new OrdinaryHeadgearFocusIdentity(OrdinaryHeadgearFocusDefinitions.Policy,1,OrdinaryHeadgearFocusDefinitions.DefinitionSha256);
  var quest=new OrdinaryQuest293Identity(Quest293BirthPolicy.Id,1,Quest293BirthPolicy.SourceSha256);
  foreach(var intent in new[]{new OrdinaryHeadgearFocusIntent(identity,null),new OrdinaryHeadgearFocusIntent(identity,quest)})
  {
   var(p,r)=Fresh(intent);p=Cold(p);r=Cold(r);
   Check(!ReferenceEquals(p.HeadgearFocusBirth,r.HeadgearFocusBirth)&&p.HeadgearFocusBirth==r.HeadgearFocusBirth,"cold marker value equality");
   Check(!ReferenceEquals(p.HeadgearFocusBirth!.Intent,r.HeadgearFocusBirth!.Intent),"cold finite intent separate references");
   Check(HeadgearBirthPolicy.PairValid(p,r),"cold pair");
   var ledger=new StoredHeadgearFocus{BirthSha256=HeadgearBirthPolicy.ManifestHash(p.HeadgearFocusBirth)};var another=Cold(ledger);
   Check(!ReferenceEquals(ledger.Receipts,another.Receipts),"cold lists distinct");p.HeadgearFocus=another;Check(HeadgearBirthPolicy.PairValid(p,r),"pair does not depend on ledger list identity");
   var state=new OnlineState();state.Characters[7]=new("owner","tester");state.AdventureCreations[AdventureInitialPolicy.CreationKey("owner",r.NonceSha256)]=r;
   Check(HeadgearBirthPolicy.Authorised(state,p),"map pairing algorithm with explicit root double");state.Characters[7]=new("other","tester");Check(!HeadgearBirthPolicy.Authorised(state,p),"foreign owner");
   p.RestCreation=new();Check(!HeadgearBirthPolicy.PairValid(p,r),"extra rest capability");p.RestCreation=null;
   r.NonceSha256=new string('b',64);Check(!HeadgearBirthPolicy.PairValid(p,r),"durable nonce mismatch");
  }
  var (combo,receipt)=Fresh(new(identity,quest));combo.Quest293Birth=null;Check(!HeadgearBirthPolicy.PairValid(combo,receipt),"missing combo projection");
  var (solo,soloReceipt)=Fresh(new(identity,null));solo.Quest293Birth=receipt.Quest293Birth;Check(!HeadgearBirthPolicy.PairValid(solo,soloReceipt),"extra quest projection");
  Reject(()=>HeadgearBirthPolicy.BindFresh(solo,soloReceipt,new(identity,null)),"no re-adopt");
  var missing="{\"Headgear\":"+JsonSerializer.Serialize(identity)+"}";
  Reject(()=>JsonSerializer.Deserialize<OrdinaryHeadgearFocusIntent>(missing,BusinessStore.Json),"missing finite field");
  var extra=JsonSerializer.Serialize(new OrdinaryHeadgearFocusIntent(identity,null));extra=extra[..^1]+",\"Rest\":true}";
  Reject(()=>JsonSerializer.Deserialize<OrdinaryHeadgearFocusIntent>(extra,BusinessStore.Json),"extra finite field");
  var result=new CreationEntryCut().CreateHeadgearFocus("owner","nonce","tester",1011,"male",AdventureInitialPolicy.Id,1,null,true);
  Check(!result.Accepted&&result.Code=="headgear_creation_intent"&&result.Saved,"real null entry cut rejects before unreachable core");
  Console.WriteLine("PASS actual birth/pair algorithm and null-entry source cut with explicit outer DTO doubles; no Store/Host execution");
 }
}
