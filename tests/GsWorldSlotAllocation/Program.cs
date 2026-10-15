using System.Text;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.WorldSlotAllocation;

int checks = 0;
void Check(bool x) { if (!x) throw new Exception($"check {checks+1}"); checks++; }
void Throws(Action action) { try { action(); } catch (InvalidOperationException) { checks++; return; } throw new Exception("expected refusal"); }
byte[] list = "[List]\n100=map100\n105=map105\n"u8.ToArray(); // Explicit NEW finite test deployment paths.
byte[] wor100 = Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50Pciq1t0NCnJlY3Q9NzYsODUsMTA1LDEwMg0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAyMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] wor105 = Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50PdW9trfXqrrNxr0NCnJlY3Q9ODUsODcsMTAxLDEwMQ0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAwMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] config = "[WorldList]\nWorld_105=2\nWorld_100=1\nWorld_105=1,1\n"u8.ToArray();
Recovered_MapDescriptor Describe(int map, byte[] configuration, int count) => Recovered_MapInputs.DescribeMap(
    map, list, configuration, map == 100 ? wor100 : wor105, count, [1]);
var first = new object(); var second = new object();
var owner = new Recovered_WorldSlotAllocation<object>(2);
List<Recovered_WorldLoadRequest> calls = [];
owner.Load(config, 2, [1], request => {
    calls.Add(request);
    return new(Describe(request.MapId, config, 2), request.MapId == 105 ? first : second);
});
Check(calls.Select(x=>x.MapId).SequenceEqual(new[]{105,100}));
Check(calls.Count == 2); // successful duplicate assignments do not produce duplicate slots
Check(owner.FindWorldIndex(105) == 0 && owner.FindWorldIndex(100) == 1);
Check(ReferenceEquals(owner.Slots[0].Owner, first) && ReferenceEquals(owner.Slots[1].Owner, second));
Check(owner.Slots[0].Descriptor.Rect == new Recovered_RegionRect(85,87,101,101));
Check(owner.Slots[1].Descriptor.Rect == new Recovered_RegionRect(76,85,105,102));
Check(owner.Slots[0].Descriptor.Rect.Count == 255 && owner.Slots[1].Descriptor.Rect.Count == 540);
Check(owner.FindWorldIndex(999) == -1);
Throws(()=>owner.Load(config,2,[1],_=>null));
var failed = new Recovered_WorldSlotAllocation<object>(2);
var retryConfig = "[WorldList]\nWorld_100=1,1\nWorld_105=1\n"u8.ToArray();
calls.Clear();
failed.Load(retryConfig,2,[1], r=> {calls.Add(r); return calls.Count==1 ? null : new(Describe(r.MapId,retryConfig,2),new object());});
Check(calls.Select(x=>x.Slot).SequenceEqual(new[]{0,0,1}));
Check(failed.FindWorldIndex(100)==0 && failed.FindWorldIndex(105)==1);
var filtered = new Recovered_WorldSlotAllocation<object>(1);
var filterConfig = "[WorldList]\nWorld_100=2\nWorld_105=1\n"u8.ToArray();
calls.Clear();
filtered.Load(filterConfig,2,[1], r=> {calls.Add(r);return new(Describe(r.MapId,filterConfig,2),new object());});
Check(calls.Count==1 && calls[0].MapId==105 && filtered.FindWorldIndex(100)==-1);
var capacity = new Recovered_WorldSlotAllocation<object>(1);
calls.Clear();
capacity.Load(config,2,[1],r=>{calls.Add(r);return new(Describe(r.MapId,config,2),new object());});
Check(calls.Count==1 && capacity.Slots.Count==1);
var incomplete = new Recovered_WorldSlotAllocation<object>(2);
Throws(()=>incomplete.FindWorldIndex(100));
Throws(()=>incomplete.Load(config,2,[1],r=>throw new InvalidOperationException("actual load failure")));
Throws(()=>incomplete.FindWorldIndex(100));
Console.WriteLine($"PASS {checks} world-slot checks; actual WOR rectangles, explicit NEW deployment, no Host/AOI.");
