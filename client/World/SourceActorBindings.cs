using Jianxia2.Shared;
namespace Jianxia2.Client.World;

/// <summary>Strict presentation mapping only; original runtime IDs never select arbitrary demo art.</summary>
public static class SourceActorBindings
{
    public static bool IsNative(WorldSnapshot snapshot)=>snapshot.RuntimeMode=="unity-source";
    public static void ValidateIds(WorldSnapshot snapshot)
    {
        var ids=new HashSet<uint>();
        foreach(uint id in snapshot.Players.Select(x=>x.Id).Concat(snapshot.Monsters.Select(x=>x.Id)).Concat(snapshot.Npcs.Select(x=>x.Id)))
            if(id==0||!ids.Add(id))throw new InvalidDataException("Repeated/zero actor ID in snapshot");
    }
    public static void ValidateModel(NativeModelState model)
    {
        if(model.ModelId==0||string.IsNullOrEmpty(model.ResourceName)||model.ModelPath!=SourceModelLoader.AssetRoot+model.ResourceName+".gltf")
            throw new InvalidDataException("Native model ID/resource/path mismatch");
    }
    public static string PlayerPath(PlayerState player)
    {
        if(player.NativeRoleId!=1011||player.BodyType!=1||player.BodyModels.Count!=4)throw new InvalidDataException("Native role/body not restored");
        for(int i=0;i<4;i++)
        {
            var part=player.BodyModels[i];ValidateModel(part);
            if(part.ModelId!=1135+i||part.ResourceName!="mod_m1_1010_"+i)throw new InvalidDataException("Native role body-part mismatch");
        }
        return SourceModelLoader.AssetRoot+"player_unity_1011.gltf";
    }
    public static string NpcPath(NpcState npc)
    {
        ValidateModel(new NativeModelState{ModelId=npc.ModelId,ResourceName=npc.ModelResource,ModelPath=npc.ModelPath});
        if(npc.Id!=npc.SourceSpawnId||npc.SourceMapId==0)throw new InvalidDataException("Native NPC spawn provenance missing");
        return npc.ModelPath;
    }
}
