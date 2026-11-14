// Explicit outer dependencies: no real server, authentication, Store or sockets.
namespace Jianxia2.Shared {
public sealed record Packet(ushort Opcode,byte[] Payload) { public T Json<T>() => System.Text.Json.JsonSerializer.Deserialize<T>(Payload,Options)!; public static readonly System.Text.Json.JsonSerializerOptions Options=new(System.Text.Json.JsonSerializerDefaults.Web); }
}
namespace Jianxia2.BusinessHost.CombatTest {
internal sealed record Skill(int UseRange=250);
internal static class CombatTestCatalog { internal static string Sha256=new('b',64); internal static bool TryGet(int id,out Skill s){s=new();return id==35;} }
internal static class CombatTestCombatService { internal static bool Executable(Skill s)=>s.UseRange>0; }
internal sealed class CombatTestCombatRules {internal string Sha256=new('c',64);internal double TargetRangeLimit(int value)=>Math.Clamp(value*.01,.5,12);}
internal sealed record Stream(string Session,long Revision,string Hash);
internal sealed record CombatTestCaller(uint CharacterId=1,int Generation=1);
internal sealed class Service {internal bool Enabled=true; internal List<Jianxia2.Shared.CombatTestSkillSnapshot> Skills=[]; internal IReadOnlyList<Jianxia2.Shared.CombatTestSkillSnapshot> ViewSkills(CombatTestCaller c)=>Skills;}
}
namespace Jianxia2.BusinessHost {
using Jianxia2.Shared;using Jianxia2.BusinessHost.CombatTest;
public sealed partial class BusinessServer {
 internal sealed class Peer {internal Jianxia2.BusinessHost.CombatTest.Stream? SkillSync;}
 private Service? _combatTest;
 internal bool Authorized=true,Detached=true;internal CombatTestSkillRangeReply? Last;internal int Reads,AuthChecks;
 private CombatTestCaller? CombatTestCallerFor(Peer peer)=>new();
 private bool AuthorizeCombatTestSkillPublication(Peer peer,CombatTestCaller caller){AuthChecks++;return Authorized;}
 private bool CombatTestSkillsDetached(Peer peer,CombatTestCaller caller)=>Detached;
 private T Read<T>(Packet p){Reads++;return p.Json<T>();}
 private void Send(Peer peer,ushort opcode,CombatTestSkillRangeReply value){Last=value;}
 internal void Setup(bool enabled,IReadOnlyList<CombatTestSkillSnapshot> skills){_combatTestSkillRangeEnabled=enabled;_combatTestSkillRangeRules=new();_combatTest=new(){Skills=skills.ToList()};}
 internal CombatTestSkillRangeReply? Query(CombatTestSkillRangeRequest q,Peer p){Last=null;HandleCombatTestSkillRange(p,new(2708,System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(q,Packet.Options)),q.RequestId);return Last;}
}
}
