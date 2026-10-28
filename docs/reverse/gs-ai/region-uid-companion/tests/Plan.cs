// Every scripted observation is checked; these are hypothetical source-control
// cases, NOT a fabricated original map/list instance or original execution trace.
static class Plan
{
 public static Node List(Script s,string name,ListSpec c,uint uid,int mode,Node? existing=null)
 {
  var list=existing??new Node(s,name);
  if(c.Path=="empty"){s.E(name+".Next08",null);return list;}
  var first=new Node(s,name+".N1");var tail=new Node(s,name+".Tail");
  s.E(name+".Next08",first);s.E(name+".Next08",first);s.E(first.Name+".Next08",tail);s.E(name+".Next08",first);
  AddActor(s,first,c.InitialIndex,c.ActualUid??uid,mode,c.Path);
  if(c.Path.EndsWith("fault"))return list;
  if(c.Path=="miss-null") {s.E(first.Name+".Next08",null);return list;}
  if(c.Path=="miss-tail") {s.E(first.Name+".Next08",tail);s.E(first.Name+".Next08",tail);s.E(tail.Name+".Next08",null);return list;}
  if(c.Path=="miss-then-match")
  {
   var second=new Node(s,name+".N2");s.E(first.Name+".Next08",second);s.E(first.Name+".Next08",second);s.E(second.Name+".Next08",tail);s.E(first.Name+".Next08",second);
   AddActor(s,second,c.SecondIndex,uid,mode,"match");s.E(second.Name+".R32+18",c.ReturnIndex);return list;
  }
  s.E(first.Name+".R32+18",c.ReturnIndex);return list;
 }
 static void AddActor(Script s,Node node,int index,uint actual,int mode,string path)
 {
  s.E(node.Name+".R32+18",index);s.E(mode==0?"Root.RelatedPool":"Root.ActorPool",new Pool(s));
  if(path=="negative-index-fault")return;
  s.E("Pool.Capacity",path=="capacity-equality-fault"?index:16);if(path=="capacity-equality-fault")return;
  s.E("Pool.Array",new ArrayImage(s));var actor=new Actor(s,node.Name+".Actor");s.E($"Array@{(long)index*8}",path=="null-actor-fault"?null:actor);
  if(path=="null-actor-fault")return;
  s.E(actor.Name+".R32+8",unchecked((int)actual));
 }
 public static void Region(Script s,RegionSpec c)
 {
  if(c.World<0||c.Region<0)return;
  s.E("Root.Worlds",new Worlds(s));s.E($"Worlds@{(long)c.World*0xc70}",new World(s));long own=(long)c.Region*0x1f88;
  void Local(int offset,ListSpec list)
  {
   var table=new Regions(s,"LocalBase"+offset);var region=new Region(s,"Own"+offset);
   s.E("World.Regions",table);s.E($"{table.Name}@{own}",region);
   // Prepare list after its address expectation, so pointer reads cannot hoist.
   var header=new Node(s,"L"+offset);s.E($"{region.Name}.List@{offset:x}",header);
   List(s,header.Name,list,c.Uid,1,header);
  }
  Local(8,c.Own08);if(c.Own08.Result>0)return;
  Local(0x38,c.Own38);if(c.Own38.Result>0)return;
  for(int i=0;i<8;i++)
  {
   NeighborSpec n=c.Neighbors[i];var checkTable=new Regions(s,"CheckBase"+i);var checkRegion=new Region(s,"CheckOwn"+i);
   s.E("World.Regions",checkTable);s.E($"{checkTable.Name}@{own}",checkRegion);s.E($"{checkRegion.Name}.R32+{0x128+i*4:x}",n.Check);
   if(n.Check<0)continue;
   void Neighbor(int offset,int freshIndex,ListSpec list)
   {
    string prefix=$"N{i}-{offset:x}";var destination=new Regions(s,prefix+"Dest");var indices=new Regions(s,prefix+"Indices");var indexRegion=new Region(s,prefix+"Own");var target=new Region(s,prefix+"Target");
    s.E("World.Regions",destination);s.E("World.Regions",indices);s.E($"{indices.Name}@{own}",indexRegion);s.E($"{indexRegion.Name}.R32+{0x128+i*4:x}",freshIndex);
    s.E($"{destination.Name}@{(long)freshIndex*0x1f88}",target);var header=new Node(s,prefix+"List");s.E($"{target.Name}.List@{offset:x}",header);List(s,header.Name,list,c.Uid,1,header);
   }
   Neighbor(8,n.Index08,n.List08);if(n.List08.Result>0)return;
   Neighbor(0x38,n.Index38,n.List38);if(n.List38.Result>0)return;
  }
 }
}
sealed record ListSpec(string Path="empty",int ReturnIndex=0)
{
 public int InitialIndex=5,SecondIndex=6;public uint? ActualUid;
 public int Result=>Path is "match" or "miss-then-match"?ReturnIndex:0;
}
sealed record NeighborSpec
{
 public int Check=-1,Index08=3,Index38=3;public ListSpec List08=new(),List38=new();
}
sealed record RegionSpec(string Name,int Expected)
{
 public int World=1,Region=2;public uint Uid=0xffffffff;public ListSpec Own08=new(),Own38=new();
 public NeighborSpec[] Neighbors=Enumerable.Range(0,8).Select(_=>new NeighborSpec()).ToArray();
 public string Domain="valid-access-scripted-observations-not-original-map";
}
