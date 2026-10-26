using System.Security.Cryptography;
using Jianxia2.Experimental.Map168;

namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Pure point navigation. Does not implement/replace NavigationMesh or confer runtime authority by itself.</summary>
public sealed class NewConfiguredWorldRoadNavigationAdapter
{
    private readonly NewSourceRoadNavigation navigation;
    private NewConfiguredWorldRoadNavigationAdapter(NewSourceRoadNavigation value){navigation=value;}
    public bool RuntimeAdmitted=>false;
    public bool IsOriginalNativeNavigation=>false;
    public string Rule=>NewConfiguredWorldNavigationPolicy.RoadRule;
    public NewSourceRoadNavigation.RoadPoint EntryCandidate=>navigation.EntryCandidate;

    public static NewConfiguredWorldRoadNavigationAdapter Compile(NewConfiguredMap row,string profile,string revision,ReadOnlyMemory<byte> bytes)
    {
        NewConfiguredWorldNavigationPolicy.ValidateSelection(row,profile,revision);
        if(row.ExperimentalNavigation is null)throw NewConfiguredWorldNavigationPolicy.Bad("explicit_road_selection_required");
        if(bytes.Length is <1 or >2*1024*1024)throw NewConfiguredWorldNavigationPolicy.Bad("road_budget");
        byte[] snapshot=bytes.ToArray();
        if(Convert.ToHexString(SHA256.HashData(snapshot)).ToLowerInvariant()!=row.ExperimentalNavigation.ArtifactSha256)
            throw NewConfiguredWorldNavigationPolicy.Bad("road_artifact_pin");
        var road=NewSourceRoadNavigation.LoadMap168Candidate(snapshot.AsMemory());
        if(road.EntryCandidate.X!=row.ExperimentalNavigation.EntryX||road.EntryCandidate.Y!=row.ExperimentalNavigation.EntryY||road.EntryCandidate.Z!=row.ExperimentalNavigation.EntryZ)
            throw NewConfiguredWorldNavigationPolicy.Bad("road_entry_pin");
        return new(road);
    }

    public bool TryGetHeight(double x,double z,out double y)=>navigation.TryGetHeight(x,z,out y);
    public bool Contains(double x,double z,double agentRadius=0,bool requireHeightClearance=false)=>navigation.Contains(x,z,agentRadius,requireHeightClearance);
    public bool ContainsSegment(double fromX,double fromZ,double toX,double toZ,double agentRadius=0,bool requireHeightClearance=false)=>
        navigation.ContainsSegment(fromX,fromZ,toX,toZ,agentRadius,requireHeightClearance);
    public IReadOnlyList<NewSourceRoadNavigation.RoadPoint>? FindPath(double fromX,double fromZ,double toX,double toZ,double agentRadius=0,bool requireHeightClearance=false)
    {
        var path=navigation.FindPath(fromX,fromZ,toX,toZ,agentRadius,requireHeightClearance);
        if(path is null||path.Length is <1 or >NewConfiguredWorldContract.MaximumPathPoints)return null;
        double length=0,x=fromX,z=fromZ;
        foreach(var p in path)
        {
            if(!navigation.ContainsSegment(x,z,p.X,p.Z))return null;
            length+=Math.Sqrt((p.X-x)*(p.X-x)+(p.Z-z)*(p.Z-z));
            if(length>NewConfiguredWorldContract.MaximumPathLength)return null;x=p.X;z=p.Z;
        }
        return Array.AsReadOnly(path);
    }
    public bool TryResolvePointStep(double fromX,double fromZ,double toX,double toZ,out NewSourceRoadNavigation.RoadPoint resolved,
        double agentRadius=0,bool requireHeightClearance=false)=>navigation.TryResolvePointStep(fromX,fromZ,toX,toZ,out resolved,agentRadius,requireHeightClearance);

    /// <summary>Future float consumers must revalidate the quantized XZ, not relax road tolerance.</summary>
    public bool TryResolveFloatPointStep(double fromX,double fromZ,double toX,double toZ,out NewSourceRoadNavigation.RoadPoint resolved)
    {
        resolved=default;
        if(!double.IsFinite(toX)||!double.IsFinite(toZ))return false;
        return navigation.TryResolvePointStep(fromX,fromZ,(float)toX,(float)toZ,out resolved);
    }
}
