using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.RegionTopology;
int checks=0;
void Check(bool value) { if (!value) throw new Exception("topology assertion"); checks++; }
void Reject(Action action) { try { action(); } catch (ArgumentException) { checks++; return; } catch (InvalidOperationException) { checks++; return; } throw new Exception("expected refusal"); }
object world=new(); object[] slots=Enumerable.Range(0,9).Select(_=>new object()).ToArray();
var t=new Recovered_RectangularRegionTopology(world,new(85,87,87,89),slots);
object array=t.ReadRegionArray(world);
Check(t.Count==9 && ReferenceEquals(t.ResolveRegion(array,4),slots[4]));
Check(Enumerable.Range(0,8).Select(n=>t.ReadNeighborIndexAt128(slots[4],n)).SequenceEqual(new[]{7,6,3,0,1,2,5,8}));
Check(Enumerable.Range(0,8).Select(n=>t.ReadNeighborIndexAt128(slots[0],n)).SequenceEqual(new[]{3,-1,-1,-1,-1,-1,1,4}));
Reject(()=>t.ReadRegionArray(new object())); Reject(()=>t.ResolveRegion(new object(),0));
Reject(()=>t.ResolveRegion(array,9)); Reject(()=>t.ReadNeighborIndexAt128(new object(),0));
Reject(()=>t.ReadNeighborIndexAt128(slots[0],8));
Reject(()=>new Recovered_RectangularRegionTopology(world,new(85,87,87,89),slots.Take(8).ToArray()));
Reject(()=>new Recovered_RectangularRegionTopology(world,new(85,87,87,89),Enumerable.Repeat(slots[0],9).ToArray()));
Reject(()=>new Recovered_RectangularRegionTopology(world,new(0,0,0,0),new[]{new object()}));
// GS105 has 255 rectangular slots regardless of the observed 171 PAK members.
var all=Enumerable.Range(0,255).Select(_=>new object()).ToArray();
var gs105=new Recovered_RectangularRegionTopology(world,new(85,87,101,101),all);
Check(gs105.Count==255 && ReferenceEquals(gs105.ResolveRegion(gs105.ReadRegionArray(world),254),all[254]));
Console.WriteLine($"PASS {checks} topology checks");
