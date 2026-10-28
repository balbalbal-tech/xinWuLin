using GsAiStaticRecovery.RegionUid;
using GsAiStaticRecovery.RecursivePredicate;
sealed class Script
{
 readonly Queue<(string Name,object? Value)> q=new();public readonly List<string> Trace=new();public int Remaining=>q.Count;
 public void E(string n,object? v)=>q.Enqueue((n,v));
 public T Call<T>(string n)
 {
  if(q.Count==0)throw new Exception("Unexpected "+n);var x=q.Dequeue();if(x.Name!=n)throw new Exception($"Expected {x.Name}, got {n}");
  string value=x.Value is null?"null":x.Value is IName named?named.Name:x.Value.ToString()!;Trace.Add(n+" => "+value);return (T)x.Value!;
 }
}
interface IName{string Name{get;}}
sealed class Node(Script s,string name):IUidNodeImage,IName
{
 public string Name=>name;public IUidNodeImage? ReadNext08()=>s.Call<IUidNodeImage?>($"{name}.Next08");
 public int ReadI32(int o)=>s.Call<int>($"{name}.R32+{o:x}");
}
sealed class Actor(Script s,string name):IPredicateActorImage,IName
{public string Name=>name;public int ReadI32(long o)=>s.Call<int>($"{name}.R32+{o:x}");}
sealed class Roots(Script s):IUidRoots
{
 public IUidWorldTable ReadWorldTable641436()=>s.Call<IUidWorldTable>("Root.Worlds");
 public IPredicatePoolImage? ReadActorPool641938()=>s.Call<IPredicatePoolImage?>("Root.ActorPool");
 public IPredicatePoolImage? ReadRelatedPool64199C()=>s.Call<IPredicatePoolImage?>("Root.RelatedPool");
}
sealed class Pool(Script s):IPredicatePoolImage,IName
{
 public string Name=>"Pool";public int ReadCapacity08()=>s.Call<int>("Pool.Capacity");
 public IPredicatePointerArrayImage? ReadArray00()=>s.Call<IPredicatePointerArrayImage?>("Pool.Array");
}
sealed class ArrayImage(Script s):IPredicatePointerArrayImage,IName
{public string Name=>"Array";public IPredicateActorImage? ReadActorAtByteOffset(long o)=>s.Call<IPredicateActorImage?>($"Array@{o}");}
sealed class Worlds(Script s):IUidWorldTable,IName
{public string Name=>"Worlds";public IUidWorldImage AtByteOffset(long o)=>s.Call<IUidWorldImage>($"Worlds@{o}");}
sealed class World(Script s):IUidWorldImage,IName
{public string Name=>"World";public IUidRegionTable ReadRegions18()=>s.Call<IUidRegionTable>("World.Regions");}
sealed class Regions(Script s,string name):IUidRegionTable,IName
{public string Name=>name;public IUidRegionImage AtByteOffset(long o)=>s.Call<IUidRegionImage>($"{name}@{o}");}
sealed class Region(Script s,string name):IUidRegionImage,IName
{
 public string Name=>name;public int ReadI32(int o)=>s.Call<int>($"{name}.R32+{o:x}");
 public IUidNodeImage ListAddressAt(int o)=>s.Call<IUidNodeImage>($"{name}.List@{o:x}");
}
