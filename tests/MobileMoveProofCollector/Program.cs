using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using System.Text.Json;
using Packet = Jianxia2.MobileWorldProtocol.Packet;
int checks=0;
void Check(bool v){if(!v)throw new Exception($"check {checks+1}");checks++;}
Packet[] Drain(MobileRepeatedPathState s)=>s.DrainActions().Where(x=>!x.FlushProof).Select(x=>x.Packet!).ToArray();
using var doc=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[0,0,100,0,100,100,0,100],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]}""");
var nav=NavigationMesh.FromJson(doc.RootElement);
MobileRepeatedPathState New(bool proof)
{
 var s=new MobileRepeatedPathState(ObjGuid.Create(5,11),new(10,0,10),new(1,0,0),proof);
 s.SetNavigation(nav);s.Install(new(17,19,4));Check(Drain(s).Single().Opcode==57);s.AcknowledgmentQueued();return s;
}
var plain=New(false);var a=plain.TryWalk(new(11,0,10))!;Drain(plain);plain.Advance(a,.125);plain.EndRenderFrame();Check(Drain(plain).Length==0);plain.Advance(a,.125);Check(Drain(plain).Single().Opcode==49);
var s=New(true);a=s.TryWalk(new(11,0,10))!;Check(Drain(s).Single().Opcode==47);s.Advance(a,.125);Check(Drain(s).Length==0);s.EndRenderFrame();var f=MobileWorldCodec.DecodeMovementProof(Drain(s).Single());Check(f.SpeedEpoch==17&&f.MoveSpeed==4&&f.TotalCostSeconds==.125f&&f.Fragments.Single().Position==new Vector3f(10.5f,0,10));s.EndRenderFrame();Check(Drain(s).Length==0);
s.Advance(a,.125);var packets=Drain(s);Check(packets.Select(x=>x.Opcode).SequenceEqual(new ushort[]{54,49}));Check(MobileWorldCodec.DecodeMovementProof(packets[0]).Fragments.Single().Position==new Vector3f(11,0,10));
s=New(true);a=s.TryWalk(new(10.2f,0,10))!;Drain(s);s.Advance(a,.125);packets=Drain(s);Check(packets.Select(x=>x.Opcode).SequenceEqual(new ushort[]{54,49}));Check(Math.Abs(MobileWorldCodec.DecodeMovementProof(packets[0]).TotalCostSeconds-.05f)<1e-6);
s=New(true);a=s.TryWalk(new(20,0,10))!;Drain(s);s.Advance(a,.125);s.TryWalk(new(21,0,10));Check(Drain(s).Select(x=>x.Opcode).SequenceEqual(new ushort[]{54,47}));s.Advance(s.ActiveOperation!,.125);s.RequestStop();Check(Drain(s).Select(x=>x.Opcode).SequenceEqual(new ushort[]{54,49}));
s=New(true);a=s.TryWalk(new(20,0,10))!;Drain(s);s.Advance(a,.1);s.Retire();s.EndRenderFrame();Check(Drain(s).Length==0);
var c=new MobileMovementProofCollector();Check(c.Flush() is null);Check(c.SyncMoveSpeed(1,4) is null);c.Append(new(1,0,2),new(1,0,0),.1f);c.Append(new(2,0,2),new(1,0,0),0);var old=MobileWorldCodec.DecodeMovementProof(c.SyncMoveSpeed(2,8)!);Check(old.SpeedEpoch==1&&old.MoveSpeed==4&&old.Fragments.Count==2&&old.TotalCostSeconds==.1f);c.Append(new(3,0,2),new(1,0,0),.2f);var next=MobileWorldCodec.DecodeMovementProof(c.Flush()!);Check(next.SpeedEpoch==2&&next.MoveSpeed==8);c.Retire();bool rejected=false;try{c.Flush();}catch(InvalidOperationException){rejected=true;}Check(rejected);
Console.WriteLine($"PASS {checks} collector and actual repeated-state checks; no live facade or server enabled");
