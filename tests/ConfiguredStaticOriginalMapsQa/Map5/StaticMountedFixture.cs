using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;

namespace StaticCompositionQa;
// COLD, not compiled or run. Uses actual published roster and product Mount;
// no terrain is loaded and no TCP/server health claim is made.
internal sealed class StaticMountedFixture : IDisposable
{
    public readonly MapLoader Map;
    public readonly NewConfiguredWorldPresentation View;
    public readonly NewAll31ClientMapRegistry Registry;
    public readonly NewConfiguredEntityPresentation[] Rows;
    public readonly object? FieldPolicy;
    public long CurrentEpoch=1;
    private static readonly BindingFlags Internal=BindingFlags.Instance|BindingFlags.NonPublic;
    public StaticMountedFixture(Node parent,string project,uint mapId,int expectedActors,string? fixtureFieldPolicyFile=null)
    {
        var source=All31Registry.LoadFile(Path.Combine(project,"all31-monster-registry.v1.json"));
        if(fixtureFieldPolicyFile is null)Registry=new NewAll31ClientMapRegistry(source,mapId);
        else
        {
            var type=typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.FieldAi.NewMapScopedFieldPolicyBundle")!;
            var bytes=new ReadOnlyMemory<byte>(File.ReadAllBytes(fixtureFieldPolicyFile));
            var bundle=type.GetMethod("Parse",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{bytes,source})!;
            FieldPolicy=type.GetMethod("RequireMap",Internal)!.Invoke(bundle,new object[]{mapId})!;
            Registry=(NewAll31ClientMapRegistry)typeof(NewAll31ClientMapRegistry).GetMethod("ForMapScopedFieldV4",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{source,Jianxia2.Shared.ConfiguredWorld.NewConfiguredMapScopedFieldPresentation.Mode,FieldPolicy})!;
        }
        if(Registry.Candidates.Count!=expectedActors||Registry.ReadOnly.Count!=0)throw new InvalidDataException("exact_source_map_registry_count");
        Rows=Registry.Candidates.Values.OrderBy(x=>x.EntityId).Select(s=>
        {
            string? resource=NewConfiguredPresentationPolicy.KnownResource(s.PrototypeId,s.ModelId);
            return new NewConfiguredEntityPresentation(s.EntityId,s.MapId,s.PrototypeId,s.ModelId,"fixture_source_"+s.SpawnId,"Monster",s.X,s.Y,s.Z,s.Heading,resource??"",resource is not null,false,s.SpawnId,1,true);
        }).ToArray();
        Map=new MapLoader();parent.AddChild(Map); // projection fallback only; deliberately no Load
        View=new NewConfiguredWorldPresentation();parent.AddChild(View);
        View.Mount(Map,mapId,1,Rows,Array.Empty<NewConfiguredPortalPresentation>(),epoch=>epoch==CurrentEpoch);
        View.AdmitAll31Combat(Registry);
        if(!View.Current||View.EntityCount!=expectedActors)throw new InvalidDataException("actual_full_mount_count");
    }
    public ActorView? ResolveStatic(uint entity,long? epoch=null)=>(ActorView?)typeof(NewConfiguredWorldPresentation).GetMethod("ResolveStaticFieldTarget",Internal)!.Invoke(View,new object[]{epoch??CurrentEpoch,entity});
    public ActorView? ResolveReceipt(uint entity,long? epoch=null)=>(ActorView?)typeof(NewConfiguredWorldPresentation).GetMethod("ResolveAll31ReceiptTarget",Internal)!.Invoke(View,new object[]{epoch??CurrentEpoch,entity});
    public NewConfiguredEntityPresentation Source(uint entity)=>Rows.Single(x=>x.EntityId==entity) with{CombatEnabled=true};
    public void Dispose(){CurrentEpoch=0;View.Clear();View.Free();Map.Free();}
}
