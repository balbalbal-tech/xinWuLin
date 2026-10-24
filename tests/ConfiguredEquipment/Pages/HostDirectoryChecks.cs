using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Buffers.Binary;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
internal static class HostDirectoryChecks
{
    internal static void Run(string[] args)
    {
var root=Path.GetFullPath(args[0]);QaEnvironment.Initialize(root,Path.Combine(root,"server-business/Online/CombatTestItems/Resources"));
using var f=new Fixture(Path.Combine(args[1],"host-"+Guid.NewGuid().ToString("N")),true);
var h=new HostDispatch(f,root);int checks=0;void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var client=Assembly.LoadFrom(Path.GetFullPath(args[2]));var decode=client.GetType("Jianxia2.Client.Business.CombatTestEnvelope",true)!.GetMethod("TryReply",BindingFlags.Static|BindingFlags.NonPublic)!;
bool Consume(){var frame=h.Frames.Single();object?[] a=[new Packet(BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)),frame.AsSpan(4).ToArray()),null];return (bool)decode.Invoke(null,a)!;}
bool OwnerRefused(){var frame=h.Frames.Single();return BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))==Op.Result&&WireJson.Decode<ActionResult>(frame.AsSpan(4)) is{Success:false,Error:"combat_test_owner_required"};}
int nonce=10;CombatTestReply Query(CombatTestEquipmentDirectoryRequest? q)=>h.Send(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId=(++nonce).ToString("x32"),EquipmentDirectory=q});
var opened=h.Send(CombatTestOp.Open,new CombatTestOpenRequest{RequestId=new string('a',32),MovementSession=h.Session});Check(opened.Accepted&&opened.State?.MenuToken.Length==32,"production Host Open with real NPC contact");
Check(h.Authority()=="combat_test_movement_session_stale","Open restores empty scoped session");
var token=opened.State!.MenuToken;string before=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);byte[] disk=File.ReadAllBytes(f.File);var initialQuery=new CombatTestEquipmentDirectoryRequest(0,"",token);
var first=Query(initialQuery);Check(first.Accepted&&first.Saved&&first.State?.EquipmentDirectory is not null,"real Host directory dispatch succeeds after scoped fix");Check(Consume(),"actual compiled client consumes Host-emitted page frame");var identity=first.State!.EquipmentDirectory!.DirectorySha256;
Check(h.Authority()=="combat_test_movement_session_stale","directory finally restores empty session");
var rows=first.State.EquipmentDirectory.Entries.ToList();
for(int i=1;i<8;i++){var p=Query(initialQuery with{Page=i,DirectorySha256=identity});Check(p.Accepted&&p.State!.EquipmentDirectory!.Page==i&&Consume(),"real Host plus client page "+i);rows.AddRange(p.State!.EquipmentDirectory!.Entries);}
Check(rows.Count==87&&rows.Count(x=>x.InDefaultGrantPlan)==28&&rows.Count(x=>x.Presentation=="unproven")==59,"Host pages retain 87 / 28 / 59");
Check(first.State.MenuExpiresUnixMs==Query(initialQuery).State!.MenuExpiresUnixMs,"directory read never renews lease");
var ordinary=Query(null);Check(ordinary.Accepted&&ordinary.State?.EquipmentDirectory is null&&Consume(),"old ordinary StateRequest remains accepted without directory");
foreach(var q in new[]{initialQuery with{Page=-1},initialQuery with{Page=8,DirectorySha256=identity},initialQuery with{Page=1},initialQuery with{DirectorySha256=new string('0',64)},initialQuery with{MenuToken=new string('0',32)}}){var p=Query(q);Check(!p.Accepted&&p.State is null&&Consume(),"Host rejects invalid page/hash/token "+q.Page);}
HostDispatch.Set(h.Host,"_combatTestMovementSession","outer-sentinel");Check(Query(initialQuery).Accepted,"directory overrides only scoped outer session");Check((string)HostDispatch.Get(h.Host,"_combatTestMovementSession")! == "outer-sentinel","directory finally restores nonempty outer context");HostDispatch.Set(h.Host,"_combatTestMovementSession","");
var selected=(System.Collections.IDictionary)HostDispatch.Get(h.Host,"_selected")!;selected[(uint)1]=2L;
var denied=Query(initialQuery);Check(OwnerRefused(),"replaced selected owner cannot read directory");selected[(uint)1]=1L;
HostDispatch.Set(h.Peer,"Account","otherowner");denied=Query(initialQuery);Check(OwnerRefused(),"wrong authenticated account denied");HostDispatch.Set(h.Peer,"Account","testowner");
var generation=f.Store.State.AdventurePlayers[1].CharacterGeneration;f.Store.State.AdventurePlayers[1].CharacterGeneration=2;denied=Query(initialQuery);Check(OwnerRefused(),"wrong actor generation denied");f.Store.State.AdventurePlayers[1].CharacterGeneration=generation;
var ticket=((System.Collections.IDictionary)HostDispatch.Get(h.Host,"_tickets")!)["fixture-ticket"]!;HostDispatch.Set(ticket,"Expires",0L);denied=Query(initialQuery);Check(OwnerRefused(),"expired real authentication ticket denied");HostDispatch.Set(ticket,"Expires",long.MaxValue);
var actor=f.Store.State.Gameplay.Actors[1];actor.Revision++;denied=Query(initialQuery);Check(!denied.Accepted&&denied.State is null,"stale menu actor revision denied");actor.Revision--;
var player=f.Store.State.AdventurePlayers[1];player.Revision++;denied=Query(initialQuery);Check(!denied.Accepted&&denied.State is null,"stale player revision denied");player.Revision--;
h.Movement.Unbind(1,1);denied=Query(initialQuery);Check(!denied.Accepted&&denied.State is null,"missing server movement owner denied");h.Movement.Bind(1,1);
var p0=player.Position;player.Position=p0 with{XQ16=p0.XQ16+100*65536};denied=Query(initialQuery);Check(!denied.Accepted&&denied.State is null,"out-of-contact player denied");player.Position=p0;
f.Clock.Advance(30000);denied=Query(initialQuery);Check(!denied.Accepted&&denied.State is null,"lease exact expiration boundary denied");
Check(before==JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)&&disk.SequenceEqual(File.ReadAllBytes(f.File)),"all Host directory reads/refusals preserve memory and durable store");
Console.WriteLine($"PASS {checks} production Host dispatch checks, real authority and movement, actual Client DLL decoder. In-memory no-socket fixture only; no GUI or listener.");

    }
}
