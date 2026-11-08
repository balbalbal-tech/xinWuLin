using Jianxia2.Client.UI;
long checks=0,queries=0;
void Check(bool value,string context){checks++;if(!value)throw new Exception(context);}
// Independent oracle: enumerate every simple directed path with recursive DFS.
// No production adjacency index, priority queue, best-map cache or route helper.
(int Hops,int Unknown)? Oracle(WorldMapCatalogPortal[] rows,uint from,uint target,HashSet<uint> allowed)
{
    if(!allowed.Contains(from)||!allowed.Contains(target))return null;
    (int Hops,int Unknown)? best=null;
    var visited=new HashSet<uint>{from};
    void Visit(uint here,int hops,int unknown)
    {
        if(here==target)
        {if(best is null||hops<best.Value.Hops||hops==best.Value.Hops&&unknown<best.Value.Unknown)best=(hops,unknown);return;}
        foreach(var edge in rows)
        {
            if(edge.SourceMapId!=here||!allowed.Contains(edge.TargetMapId)||visited.Contains(edge.TargetMapId)||
                (!edge.Available&&edge.AvailabilityKnown)||hops==0&&!edge.Available)continue;
            visited.Add(edge.TargetMapId);Visit(edge.TargetMapId,hops+1,unknown+(edge.AvailabilityKnown?0:1));visited.Remove(edge.TargetMapId);
        }
    }
    Visit(from,0,0);return best;
}
void Compare(WorldMapCatalog catalog,WorldMapCatalogPortal[] rows,uint from,uint to,uint[] allowed,string context,bool repeat)
{
    queries++;
    var allowedSet=allowed.ToHashSet();var expected=Oracle(rows,from,to,allowedSet);
    var actual=catalog.PreviewPortalRoute(from,to,allowed);
    Check((actual is null)==(expected is null),context+" reachability");
    if(actual is null)return;
    Check(actual.Count==expected!.Value.Hops&&actual.Count(p=>!p.AvailabilityKnown)==expected.Value.Unknown,context+" optimal lexicographic cost");
    uint here=from;var visited=new HashSet<uint>{from};
    foreach(var row in actual)
    {
        Check(rows.Any(original=>ReferenceEquals(original,row)),context+" original row identity");
        Check(row.SourceMapId==here&&allowedSet.Contains(row.TargetMapId)&&visited.Add(row.TargetMapId),context+" directed allowed acyclic chain");
        Check(row.Available||!row.AvailabilityKnown,context+" no known blocked leg");here=row.TargetMapId;
    }
    Check(here==to&&(actual.Count==0||actual[0].Available),context+" destination and observed first leg");
    if(repeat)
    {
        var again=catalog.PreviewPortalRoute(from,to,allowed);
        var shuffled=new WorldMapCatalog("reverse-input",catalog.Maps.Reverse(),rows.Reverse(),[]).PreviewPortalRoute(from,to,allowed);
        Check(again is not null&&actual.SequenceEqual(again,ReferenceEqualityComparer.Instance),context+" repeat determinism");
        Check(shuffled is not null&&actual.SequenceEqual(shuffled,ReferenceEqualityComparer.Instance),context+" input order determinism");
    }
}
var maps=new[]{new WorldMapCatalogMap(1,"one"),new WorldMapCatalogMap(2,"two"),new WorldMapCatalogMap(3,"three")};
var pairs=(from a in maps from b in maps where a.Id!=b.Id select(a.Id,b.Id)).ToArray();
// Six directed edges, four states each: absent / known blocked / known available /
// unknown future. Exhaust all 4^6 graphs, all 8 allowlists and all 9 endpoint pairs.
for(int mask=0;mask<4096;mask++)
{
    int bits=mask;var list=new List<WorldMapCatalogPortal>();
    for(int i=0;i<pairs.Length;i++)
    {
        int state=bits%4;bits/=4;if(state==0)continue;var(a,b)=pairs[i];
        list.Add(new($"edge-{i}",a,(uint)i+1,$"portal-{i}",0,0,b,"oracle fixture",state==2){AvailabilityKnown=state!=3});
    }
    var rows=list.ToArray();var catalog=new WorldMapCatalog("exhaustive",maps,rows,[]);
    for(int allowMask=0;allowMask<8;allowMask++)
    {
        var allowed=maps.Where(m=>(allowMask&(1<<(int)(m.Id-1)))!=0).Select(m=>m.Id).ToArray();
        foreach(var from in maps)foreach(var to in maps)
            Compare(catalog,rows,from.Id,to.Id,allowed,$"graph={mask} allow={allowMask} {from.Id}->{to.Id}",mask%127==0);
    }
    Check(catalog.Portals.Count==rows.Length&&catalog.Portals.All(p=>rows.Any(r=>ReferenceEquals(p,r))),$"graph={mask} catalog unchanged");
}
// Parallel edges and equal-cost ties share a spawn (as multi-destination NPCs do).
var parallel=new[]{new WorldMapCatalogPortal("z",1,10,"z",0,0,2),new WorldMapCatalogPortal("a",1,10,"a",0,0,2),new WorldMapCatalogPortal("end",2,11,"end",0,0,3)};
var pc=new WorldMapCatalog("parallel",maps,parallel,[]);
Compare(pc,parallel,1,3,[1,2,3],"parallel",true);
Check(ReferenceEquals(pc.PreviewPortalRoute(1,3)![0],parallel[1]),"equal-target/spawn ties use ordinal key");
Check(pc.PreviewPortalRoute(0,3) is null&&pc.PreviewPortalRoute(1,99) is null,"unknown endpoint rejected");
Console.WriteLine($"PASS {checks} assertions; {queries} oracle comparisons; 4096 complete three-map state graphs, all allowlists/endpoints plus parallel ties");
Console.WriteLine("Production route source only. No navigation, Host, TCP, Client or Godot acceptance; no new gameplay.");
