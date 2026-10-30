public class MapInfo : BinaryHelper.ISerializable
{
	public enum Type
	{
		VoidSpace,
		WorldMap,
		Story,
		GuildHome,
		ZiGuangGe,
		GuildWar,
		HuaShanZhiDian,
		WeeklyActivity,
		LiaoDiYiYun,
		XueShanHuanJing,
		TaiXuHuanJing,
		LiangShan,
		ShiMenMiShi,
		DiXuanGong,
		XlxfBattle,
		TongTianDing,
		CangJianShanZhuang,
		ShiMenBattlePrepare,
		ShiMenBattle,
		BiWuDaHuiMatch,
		BiWuDaHuiPrepare,
		BiWuDaHui,
		FanTianLin,
		ShanHeHuanJing,
		JianDangYanYun,
		TongXinZhen,
		LiDaoMiJing,
		TianMenZhenMatch,
		TianMenZhen,
		GongChengZhanWait,
		GongChengZhan,
		Count
	}

	public class Flags : BinaryHelper.ISerializable
	{
		public bool isDungeon;

		public bool isMainCity;

		public bool isFastTeleport;

		public bool isCampHostileMap;

		public bool cantUseItemExceptMedicine;

		public bool cantShiTuChuanSong;

		public bool cantFuQiChuanSong;

		public bool cantUseJiNengShi;

		public bool cantUseZhuXieSkill;

		public bool cantUseZhenPaiSkill;

		public virtual void LoadFromBuffer(NetBuffer buffer)
		{
			BinaryHelper.ReadFromBuffer(out isDungeon, buffer);
			BinaryHelper.ReadFromBuffer(out isMainCity, buffer);
			BinaryHelper.ReadFromBuffer(out isFastTeleport, buffer);
			BinaryHelper.ReadFromBuffer(out isCampHostileMap, buffer);
			BinaryHelper.ReadFromBuffer(out cantUseItemExceptMedicine, buffer);
			BinaryHelper.ReadFromBuffer(out cantShiTuChuanSong, buffer);
			BinaryHelper.ReadFromBuffer(out cantFuQiChuanSong, buffer);
			BinaryHelper.ReadFromBuffer(out cantUseJiNengShi, buffer);
			BinaryHelper.ReadFromBuffer(out cantUseZhuXieSkill, buffer);
			BinaryHelper.ReadFromBuffer(out cantUseZhenPaiSkill, buffer);
		}

		public virtual void SaveToBuffer(NetBuffer buffer)
		{
			BinaryHelper.WriteToBuffer(isDungeon, buffer);
			BinaryHelper.WriteToBuffer(isMainCity, buffer);
			BinaryHelper.WriteToBuffer(isFastTeleport, buffer);
			BinaryHelper.WriteToBuffer(isCampHostileMap, buffer);
			BinaryHelper.WriteToBuffer(cantUseItemExceptMedicine, buffer);
			BinaryHelper.WriteToBuffer(cantShiTuChuanSong, buffer);
			BinaryHelper.WriteToBuffer(cantFuQiChuanSong, buffer);
			BinaryHelper.WriteToBuffer(cantUseJiNengShi, buffer);
			BinaryHelper.WriteToBuffer(cantUseZhuXieSkill, buffer);
			BinaryHelper.WriteToBuffer(cantUseZhenPaiSkill, buffer);
		}
	}

	public uint Id;

	public uint type;

	public uint subType;

	public uint pkFlags;

	public Flags flags;

	public string strName;

	public uint sceneId;

	public float viewing_distance;

	public uint line_init_num;

	public uint min_level;

	public uint max_level;

	public uint min_player;

	public uint max_player;

	public uint pop_map_type;

	public uint pop_map_id;

	public float pop_pos_x;

	public float pop_pos_y;

	public float pop_pos_z;

	public float pop_o;

	public float pop_r;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "map_info";
	}

	public ulong GetTableKeyValue()
	{
		return Id;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out Id, buffer);
		BinaryHelper.ReadFromBuffer(out type, buffer);
		BinaryHelper.ReadFromBuffer(out subType, buffer);
		BinaryHelper.ReadFromBuffer(out pkFlags, buffer);
		BinaryHelper.LoadFromBuffer<Flags>(out flags, buffer);
		BinaryHelper.ReadFromBuffer(out strName, buffer);
		BinaryHelper.ReadFromBuffer(out sceneId, buffer);
		BinaryHelper.ReadFromBuffer(out viewing_distance, buffer);
		BinaryHelper.ReadFromBuffer(out line_init_num, buffer);
		BinaryHelper.ReadFromBuffer(out min_level, buffer);
		BinaryHelper.ReadFromBuffer(out max_level, buffer);
		BinaryHelper.ReadFromBuffer(out min_player, buffer);
		BinaryHelper.ReadFromBuffer(out max_player, buffer);
		BinaryHelper.ReadFromBuffer(out pop_map_type, buffer);
		BinaryHelper.ReadFromBuffer(out pop_map_id, buffer);
		BinaryHelper.ReadFromBuffer(out pop_pos_x, buffer);
		BinaryHelper.ReadFromBuffer(out pop_pos_y, buffer);
		BinaryHelper.ReadFromBuffer(out pop_pos_z, buffer);
		BinaryHelper.ReadFromBuffer(out pop_o, buffer);
		BinaryHelper.ReadFromBuffer(out pop_r, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(Id, buffer);
		BinaryHelper.WriteToBuffer(type, buffer);
		BinaryHelper.WriteToBuffer(subType, buffer);
		BinaryHelper.WriteToBuffer(pkFlags, buffer);
		BinaryHelper.SaveToBuffer(flags, buffer);
		BinaryHelper.WriteToBuffer(strName, buffer);
		BinaryHelper.WriteToBuffer(sceneId, buffer);
		BinaryHelper.WriteToBuffer(viewing_distance, buffer);
		BinaryHelper.WriteToBuffer(line_init_num, buffer);
		BinaryHelper.WriteToBuffer(min_level, buffer);
		BinaryHelper.WriteToBuffer(max_level, buffer);
		BinaryHelper.WriteToBuffer(min_player, buffer);
		BinaryHelper.WriteToBuffer(max_player, buffer);
		BinaryHelper.WriteToBuffer(pop_map_type, buffer);
		BinaryHelper.WriteToBuffer(pop_map_id, buffer);
		BinaryHelper.WriteToBuffer(pop_pos_x, buffer);
		BinaryHelper.WriteToBuffer(pop_pos_y, buffer);
		BinaryHelper.WriteToBuffer(pop_pos_z, buffer);
		BinaryHelper.WriteToBuffer(pop_o, buffer);
		BinaryHelper.WriteToBuffer(pop_r, buffer);
	}
}
