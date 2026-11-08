public class SceneInfo : BinaryHelper.ISerializable
{
	public uint sceneId;

	public string strSceneFile;

	public float world_min_x;

	public float world_min_y;

	public float world_min_z;

	public float world_max_x;

	public float world_max_y;

	public float world_max_z;

	public float minimap_min_x;

	public float minimap_min_y;

	public float minimap_min_z;

	public float minimap_max_x;

	public float minimap_max_y;

	public float minimap_max_z;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "scene_info";
	}

	public ulong GetTableKeyValue()
	{
		return sceneId;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out sceneId, buffer);
		BinaryHelper.ReadFromBuffer(out strSceneFile, buffer);
		BinaryHelper.ReadFromBuffer(out world_min_x, buffer);
		BinaryHelper.ReadFromBuffer(out world_min_y, buffer);
		BinaryHelper.ReadFromBuffer(out world_min_z, buffer);
		BinaryHelper.ReadFromBuffer(out world_max_x, buffer);
		BinaryHelper.ReadFromBuffer(out world_max_y, buffer);
		BinaryHelper.ReadFromBuffer(out world_max_z, buffer);
		BinaryHelper.ReadFromBuffer(out minimap_min_x, buffer);
		BinaryHelper.ReadFromBuffer(out minimap_min_y, buffer);
		BinaryHelper.ReadFromBuffer(out minimap_min_z, buffer);
		BinaryHelper.ReadFromBuffer(out minimap_max_x, buffer);
		BinaryHelper.ReadFromBuffer(out minimap_max_y, buffer);
		BinaryHelper.ReadFromBuffer(out minimap_max_z, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(sceneId, buffer);
		BinaryHelper.WriteToBuffer(strSceneFile, buffer);
		BinaryHelper.WriteToBuffer(world_min_x, buffer);
		BinaryHelper.WriteToBuffer(world_min_y, buffer);
		BinaryHelper.WriteToBuffer(world_min_z, buffer);
		BinaryHelper.WriteToBuffer(world_max_x, buffer);
		BinaryHelper.WriteToBuffer(world_max_y, buffer);
		BinaryHelper.WriteToBuffer(world_max_z, buffer);
		BinaryHelper.WriteToBuffer(minimap_min_x, buffer);
		BinaryHelper.WriteToBuffer(minimap_min_y, buffer);
		BinaryHelper.WriteToBuffer(minimap_min_z, buffer);
		BinaryHelper.WriteToBuffer(minimap_max_x, buffer);
		BinaryHelper.WriteToBuffer(minimap_max_y, buffer);
		BinaryHelper.WriteToBuffer(minimap_max_z, buffer);
	}
}
