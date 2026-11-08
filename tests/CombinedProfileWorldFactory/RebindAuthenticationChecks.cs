using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.SourceItems;
using XinWuLin.All31ManualLevel.Persistence;
internal static class RebindAuthenticationChecks
{
 internal static int Run(CombinedRebindReadSessionFactory factory,string root,OrdinaryGenericFreshCreationPolicy creation)
 {
  int checks=0;
  void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine($"AUTH PASS {++checks} {name}");}
  void Reject(Action a,string name){try{a();}catch(Exception e)when(e is InvalidDataException or ObjectDisposedException){Check(true,name);return;}throw new Exception("accepted_"+name);}
  string credential=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
  string digest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(credential))).ToLowerInvariant();
  var session=factory.Open(root,creation);var expected=session.Read();
  Reject(()=>new CombinedRebindAuthenticatedReadGate(session,"bad"),"invalid_digest_rejected");
  using var gate=new CombinedRebindAuthenticatedReadGate(session,digest);
  using var first=new MemoryStream();using var other=new MemoryStream();
  Reject(()=>gate.Authenticate(new string('z',64),first),"invalid_credential_rejected");
  var owner=gate.Authenticate(credential,first);
  Reject(()=>gate.Select(owner,other,expected.CharacterId,expected.RootSha256),"other_stream_cannot_select");
  Reject(()=>gate.Select(new(),first,expected.CharacterId,expected.RootSha256),"invented_owner_rejected");
  Reject(()=>gate.Select(owner,first,new string('0',32),expected.RootSha256),"foreign_character_rejected");
  Reject(()=>gate.Select(owner,first,expected.CharacterId,new string('0',64)),"foreign_root_rejected");
  var selected=gate.Select(owner,first,expected.CharacterId,expected.RootSha256);
  Check(gate.Read(selected,first)==expected&&!gate.Read(selected,first).EquipmentEnabled,"actual18_read_identity_no_equipment");
  Reject(()=>gate.Select(owner,first,expected.CharacterId,expected.RootSha256),"selection_one_use");
  Reject(()=>gate.Read(new(),first),"invented_selection_rejected");
  Reject(()=>gate.Read(selected,other),"foreign_stream_read_rejected");
  var owner2=gate.Authenticate(credential,first);
  Reject(()=>gate.Read(selected,first),"reauth_retires_previous_selection");
  Reject(()=>gate.Select(owner,first,expected.CharacterId,expected.RootSha256),"reauth_retires_previous_owner");
  var selected2=gate.Select(owner2,first,expected.CharacterId,expected.RootSha256);
  string wrong=credential[0]=='0'?'1'+credential[1..]:'0'+credential[1..];
  Reject(()=>gate.Authenticate(wrong,first),"wrong_credential_rejected");
  Reject(()=>gate.Read(selected2,first),"failed_reauth_also_retires_selection");
  var owner3=gate.Authenticate(credential,other);var selected3=gate.Select(owner3,other,expected.CharacterId,expected.RootSha256);
  other.Dispose();Reject(()=>gate.Read(selected3,other),"closed_transport_rejected");
  gate.Dispose();gate.Dispose();
  Reject(()=>gate.Read(selected3,first),"closed_gate_rejected");
  Reject(()=>session.Read(),"gate_dispose_releases_owned_session");
  using var cold=factory.Open(root,creation);
  Check(cold.Read()==expected,"authentication_did_not_mutate_actual_root");
  return checks;
 }
}
