using GsAiStaticRecovery.Position;
using GsAiStaticRecovery.RegionUid;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Search;
// TEST-ONLY address projections: one byte store and canonical view cache.
// No production world topology, object initialization or ID join is supplied.
sealed class UidStorage(Backing m):IUidRoots {
 Backing Memory=>m;
 readonly Dictionary<(Type,ulong),object> views=new();
 T View<T>(ulong address,Func<ulong,T> make) where T:class {var k=(typeof(T),address);if(!views.TryGetValue(k,out var v)){v=make(address);views.Add(k,v);}return (T)v;}
 static ulong Add(ulong a,long b)=>unchecked(a+(ulong)b);
 public IUidWorldTable ReadWorldTable641436(){ulong root=m.ReadU64(0x1e8df68);return View(m.ReadU64(root),a=>new Worlds(this,a));}
 public IPositionWorldTable PositionWorlds()=>(IPositionWorldTable)ReadWorldTable641436();
 public IPredicatePoolImage? ReadActorPool641938()=>PoolAtRoot(0x12a9e8);
 public IPredicatePoolImage? ReadRelatedPool64199C()=>PoolAtRoot(0x12a9e0);
 IPredicatePoolImage? PoolAtRoot(ulong offset){ulong root=m.ReadU64(0x1e8e4c8);ulong address=m.ReadU64(unchecked(root+offset));return address==0?null:View(address,a=>new Pool(this,a));}
 Node NodeAt(ulong address)=>View(address,a=>new Node(this,a));
 sealed class Worlds(UidStorage s,ulong a):IUidWorldTable,IPositionWorldTable,ISearchWorldTable {public ISearchWorldImage AtStrideC70(int i)=>(ISearchWorldImage)AtByteOffset((long)i*0xc70);public IUidWorldImage AtByteOffset(long o)=>s.View(Add(a,o),x=>new World(s,x));IPositionWorldImage IPositionWorldTable.AtByteOffset(long o)=>(IPositionWorldImage)AtByteOffset(o);}
 sealed class World(UidStorage s,ulong a):IUidWorldImage,IPositionWorldImage,ISearchWorldImage {ISearchRegionTable ISearchWorldImage.ReadRegions18()=>(ISearchRegionTable)ReadRegions18();public int ReadI32(int o)=>s.Memory.ReadI32(Add(a,o));public IUidRegionTable ReadRegions18()=>s.View(s.Memory.ReadU64(unchecked(a+0x18)),x=>new Regions(s,x));IPositionRegionTable IPositionWorldImage.ReadRegions18()=>(IPositionRegionTable)ReadRegions18();}
 sealed class Regions(UidStorage s,ulong a):IUidRegionTable,IPositionRegionTable,ISearchRegionTable {public ISearchRegionImage AtStride1F88(int i)=>(ISearchRegionImage)AtByteOffset((long)i*0x1f88);public IUidRegionImage AtByteOffset(long o)=>s.View(Add(a,o),x=>new Region(s,x));IPositionRegionImage IPositionRegionTable.AtByteOffset(long o)=>(IPositionRegionImage)AtByteOffset(o);}
 sealed class Region(UidStorage s,ulong a):IUidRegionImage,IPositionRegionImage,ISearchRegionImage {public ISearchListImage ListAddressAt08()=>(ISearchListImage)ListAddressAt(8);public int ReadI32(int o)=>s.Memory.ReadI32(Add(a,o));public IUidNodeImage ListAddressAt(int o)=>s.NodeAt(Add(a,o));}
 sealed class Node(UidStorage s,ulong a):IUidNodeImage,ISearchNodeImage,ISearchListImage {public int ReadI32(int o)=>s.Memory.ReadI32(Add(a,o));public IUidNodeImage? ReadNext08(){ulong n=s.Memory.ReadU64(unchecked(a+8));return n==0?null:s.NodeAt(n);}}
 sealed class Pool(UidStorage s,ulong a):IPredicatePoolImage {public int ReadCapacity08()=>s.Memory.ReadI32(unchecked(a+8));public IPredicatePointerArrayImage? ReadArray00(){ulong p=s.Memory.ReadU64(a);return p==0?null:s.View(p,x=>new Pointers(s,x));}}
 sealed class Pointers(UidStorage s,ulong a):IPredicatePointerArrayImage {public IPredicateActorImage? ReadActorAtByteOffset(long o){ulong p=s.Memory.ReadU64(Add(a,o));return p==0?null:s.Memory.RequireLiveActor(p);}}
}
