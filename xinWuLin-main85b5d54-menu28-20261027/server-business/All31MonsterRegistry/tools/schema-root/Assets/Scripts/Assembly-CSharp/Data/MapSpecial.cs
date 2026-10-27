using System.Collections.Generic;

public class MapSpecial : BinaryHelper.ISerializable
{
	public uint id;

	public uint type;

	public uint subtype;

	public string name;

	public uint map_id;

	public uint time_prepare;

	public uint time_duration;

	public uint time_auto_revive;

	public uint time_wait_revive;

	public List<uint> allow_revive_place;

	public List<uint> allow_revive_type;

	public List<uint> rune_type_revive;

	public List<uint> rune_num_revive;

	public bool allow_recovery;

	public bool allow_pet;

	public bool allow_ride;

	public bool allow_medicine;

	public bool allow_leave;

	public bool allow_active_leave;

	public bool allow_revive_leave;

	public bool allow_back_leave;

	public bool allow_func_ui;

	public bool allow_hero_ui;

	public bool allow_minimap_ui;

	public bool allow_activity_ui;

	public bool allow_quest_ui;

	public bool allow_chat_ui;

	public bool allow_auto_combat;

	public bool allow_use_teleportitem;

	public bool allow_slaughter_raise;

	public bool allow_pvp_death_loss;

	public bool allow_pve_death_loss;

	public bool allow_create_team;

	public bool allow_leave_team;

	public bool allow_recruit_players;

	public bool allow_kick_players;

	public bool allow_share_buff;

	public bool allow_duel;

	public uint ban_apply_attribute;

	public bool allow_use_item;

	public bool allow_switch_pkmode;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "auto_map_special";
	}

	public ulong GetTableKeyValue()
	{
		return id;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out id, buffer);
		BinaryHelper.ReadFromBuffer(out type, buffer);
		BinaryHelper.ReadFromBuffer(out subtype, buffer);
		BinaryHelper.ReadFromBuffer(out name, buffer);
		BinaryHelper.ReadFromBuffer(out map_id, buffer);
		BinaryHelper.ReadFromBuffer(out time_prepare, buffer);
		BinaryHelper.ReadFromBuffer(out time_duration, buffer);
		BinaryHelper.ReadFromBuffer(out time_auto_revive, buffer);
		BinaryHelper.ReadFromBuffer(out time_wait_revive, buffer);
		BinaryHelper.SequenceReadFromBuffer(out allow_revive_place, buffer);
		BinaryHelper.SequenceReadFromBuffer(out allow_revive_type, buffer);
		BinaryHelper.SequenceReadFromBuffer(out rune_type_revive, buffer);
		BinaryHelper.SequenceReadFromBuffer(out rune_num_revive, buffer);
		BinaryHelper.ReadFromBuffer(out allow_recovery, buffer);
		BinaryHelper.ReadFromBuffer(out allow_pet, buffer);
		BinaryHelper.ReadFromBuffer(out allow_ride, buffer);
		BinaryHelper.ReadFromBuffer(out allow_medicine, buffer);
		BinaryHelper.ReadFromBuffer(out allow_leave, buffer);
		BinaryHelper.ReadFromBuffer(out allow_active_leave, buffer);
		BinaryHelper.ReadFromBuffer(out allow_revive_leave, buffer);
		BinaryHelper.ReadFromBuffer(out allow_back_leave, buffer);
		BinaryHelper.ReadFromBuffer(out allow_func_ui, buffer);
		BinaryHelper.ReadFromBuffer(out allow_hero_ui, buffer);
		BinaryHelper.ReadFromBuffer(out allow_minimap_ui, buffer);
		BinaryHelper.ReadFromBuffer(out allow_activity_ui, buffer);
		BinaryHelper.ReadFromBuffer(out allow_quest_ui, buffer);
		BinaryHelper.ReadFromBuffer(out allow_chat_ui, buffer);
		BinaryHelper.ReadFromBuffer(out allow_auto_combat, buffer);
		BinaryHelper.ReadFromBuffer(out allow_use_teleportitem, buffer);
		BinaryHelper.ReadFromBuffer(out allow_slaughter_raise, buffer);
		BinaryHelper.ReadFromBuffer(out allow_pvp_death_loss, buffer);
		BinaryHelper.ReadFromBuffer(out allow_pve_death_loss, buffer);
		BinaryHelper.ReadFromBuffer(out allow_create_team, buffer);
		BinaryHelper.ReadFromBuffer(out allow_leave_team, buffer);
		BinaryHelper.ReadFromBuffer(out allow_recruit_players, buffer);
		BinaryHelper.ReadFromBuffer(out allow_kick_players, buffer);
		BinaryHelper.ReadFromBuffer(out allow_share_buff, buffer);
		BinaryHelper.ReadFromBuffer(out allow_duel, buffer);
		BinaryHelper.ReadFromBuffer(out ban_apply_attribute, buffer);
		BinaryHelper.ReadFromBuffer(out allow_use_item, buffer);
		BinaryHelper.ReadFromBuffer(out allow_switch_pkmode, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(id, buffer);
		BinaryHelper.WriteToBuffer(type, buffer);
		BinaryHelper.WriteToBuffer(subtype, buffer);
		BinaryHelper.WriteToBuffer(name, buffer);
		BinaryHelper.WriteToBuffer(map_id, buffer);
		BinaryHelper.WriteToBuffer(time_prepare, buffer);
		BinaryHelper.WriteToBuffer(time_duration, buffer);
		BinaryHelper.WriteToBuffer(time_auto_revive, buffer);
		BinaryHelper.WriteToBuffer(time_wait_revive, buffer);
		BinaryHelper.SequenceWriteToBuffer(allow_revive_place, buffer);
		BinaryHelper.SequenceWriteToBuffer(allow_revive_type, buffer);
		BinaryHelper.SequenceWriteToBuffer(rune_type_revive, buffer);
		BinaryHelper.SequenceWriteToBuffer(rune_num_revive, buffer);
		BinaryHelper.WriteToBuffer(allow_recovery, buffer);
		BinaryHelper.WriteToBuffer(allow_pet, buffer);
		BinaryHelper.WriteToBuffer(allow_ride, buffer);
		BinaryHelper.WriteToBuffer(allow_medicine, buffer);
		BinaryHelper.WriteToBuffer(allow_leave, buffer);
		BinaryHelper.WriteToBuffer(allow_active_leave, buffer);
		BinaryHelper.WriteToBuffer(allow_revive_leave, buffer);
		BinaryHelper.WriteToBuffer(allow_back_leave, buffer);
		BinaryHelper.WriteToBuffer(allow_func_ui, buffer);
		BinaryHelper.WriteToBuffer(allow_hero_ui, buffer);
		BinaryHelper.WriteToBuffer(allow_minimap_ui, buffer);
		BinaryHelper.WriteToBuffer(allow_activity_ui, buffer);
		BinaryHelper.WriteToBuffer(allow_quest_ui, buffer);
		BinaryHelper.WriteToBuffer(allow_chat_ui, buffer);
		BinaryHelper.WriteToBuffer(allow_auto_combat, buffer);
		BinaryHelper.WriteToBuffer(allow_use_teleportitem, buffer);
		BinaryHelper.WriteToBuffer(allow_slaughter_raise, buffer);
		BinaryHelper.WriteToBuffer(allow_pvp_death_loss, buffer);
		BinaryHelper.WriteToBuffer(allow_pve_death_loss, buffer);
		BinaryHelper.WriteToBuffer(allow_create_team, buffer);
		BinaryHelper.WriteToBuffer(allow_leave_team, buffer);
		BinaryHelper.WriteToBuffer(allow_recruit_players, buffer);
		BinaryHelper.WriteToBuffer(allow_kick_players, buffer);
		BinaryHelper.WriteToBuffer(allow_share_buff, buffer);
		BinaryHelper.WriteToBuffer(allow_duel, buffer);
		BinaryHelper.WriteToBuffer(ban_apply_attribute, buffer);
		BinaryHelper.WriteToBuffer(allow_use_item, buffer);
		BinaryHelper.WriteToBuffer(allow_switch_pkmode, buffer);
	}
}
