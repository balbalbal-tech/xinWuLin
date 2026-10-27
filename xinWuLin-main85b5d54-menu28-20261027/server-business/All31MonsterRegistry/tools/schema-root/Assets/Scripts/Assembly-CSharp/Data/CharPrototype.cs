using System.Collections.Generic;

public class CharPrototype : BinaryHelper.ISerializable
{
	public class Flags : BinaryHelper.ISerializable
	{
		public bool isUndead;

		public bool isLossless;

		public bool isJoinCombat;

		public bool isFastTurn;

		public bool isKeepDir;

		public bool isActivity;

		public bool isDeadEffect;

		public bool isClientInvisible;

		public bool isIgnoreInvisible;

		public bool isOutCombatRevive;

		public bool isShowUIAlways;

		public bool isShowMinimap;

		public bool isSenseCreature;

		public bool isSensePlayer;

		public bool isTeamLoot;

		public bool isNoLootExp;

		public bool is2DModel;

		public bool isHideName;

		public bool isHideHPBar;

		public bool isTransfer;

		public bool isSuperArmor;

		public bool isGanJinShaJue;

		public virtual void LoadFromBuffer(NetBuffer buffer)
		{
			BinaryHelper.ReadFromBuffer(out isUndead, buffer);
			BinaryHelper.ReadFromBuffer(out isLossless, buffer);
			BinaryHelper.ReadFromBuffer(out isJoinCombat, buffer);
			BinaryHelper.ReadFromBuffer(out isFastTurn, buffer);
			BinaryHelper.ReadFromBuffer(out isKeepDir, buffer);
			BinaryHelper.ReadFromBuffer(out isActivity, buffer);
			BinaryHelper.ReadFromBuffer(out isDeadEffect, buffer);
			BinaryHelper.ReadFromBuffer(out isClientInvisible, buffer);
			BinaryHelper.ReadFromBuffer(out isIgnoreInvisible, buffer);
			BinaryHelper.ReadFromBuffer(out isOutCombatRevive, buffer);
			BinaryHelper.ReadFromBuffer(out isShowUIAlways, buffer);
			BinaryHelper.ReadFromBuffer(out isShowMinimap, buffer);
			BinaryHelper.ReadFromBuffer(out isSenseCreature, buffer);
			BinaryHelper.ReadFromBuffer(out isSensePlayer, buffer);
			BinaryHelper.ReadFromBuffer(out isTeamLoot, buffer);
			BinaryHelper.ReadFromBuffer(out isNoLootExp, buffer);
			BinaryHelper.ReadFromBuffer(out is2DModel, buffer);
			BinaryHelper.ReadFromBuffer(out isHideName, buffer);
			BinaryHelper.ReadFromBuffer(out isHideHPBar, buffer);
			BinaryHelper.ReadFromBuffer(out isTransfer, buffer);
			BinaryHelper.ReadFromBuffer(out isSuperArmor, buffer);
			BinaryHelper.ReadFromBuffer(out isGanJinShaJue, buffer);
		}

		public virtual void SaveToBuffer(NetBuffer buffer)
		{
			BinaryHelper.WriteToBuffer(isUndead, buffer);
			BinaryHelper.WriteToBuffer(isLossless, buffer);
			BinaryHelper.WriteToBuffer(isJoinCombat, buffer);
			BinaryHelper.WriteToBuffer(isFastTurn, buffer);
			BinaryHelper.WriteToBuffer(isKeepDir, buffer);
			BinaryHelper.WriteToBuffer(isActivity, buffer);
			BinaryHelper.WriteToBuffer(isDeadEffect, buffer);
			BinaryHelper.WriteToBuffer(isClientInvisible, buffer);
			BinaryHelper.WriteToBuffer(isIgnoreInvisible, buffer);
			BinaryHelper.WriteToBuffer(isOutCombatRevive, buffer);
			BinaryHelper.WriteToBuffer(isShowUIAlways, buffer);
			BinaryHelper.WriteToBuffer(isShowMinimap, buffer);
			BinaryHelper.WriteToBuffer(isSenseCreature, buffer);
			BinaryHelper.WriteToBuffer(isSensePlayer, buffer);
			BinaryHelper.WriteToBuffer(isTeamLoot, buffer);
			BinaryHelper.WriteToBuffer(isNoLootExp, buffer);
			BinaryHelper.WriteToBuffer(is2DModel, buffer);
			BinaryHelper.WriteToBuffer(isHideName, buffer);
			BinaryHelper.WriteToBuffer(isHideHPBar, buffer);
			BinaryHelper.WriteToBuffer(isTransfer, buffer);
			BinaryHelper.WriteToBuffer(isSuperArmor, buffer);
			BinaryHelper.WriteToBuffer(isGanJinShaJue, buffer);
		}
	}

	public uint charTypeId;

	public Flags charFlags;

	public uint charRace;

	public uint charCamp;

	public uint charElite;

	public uint charForce;

	public uint charLoot;

	public uint charSpecial;

	public uint level;

	public int elemType;

	public uint idleType;

	public uint favorType;

	public uint modelId;

	public uint weaponLModelId;

	public uint weaponRModelId;

	public string modelSfx;

	public float modelScale;

	public uint iconId;

	public uint minimapIconId;

	public uint minimapFontSize;

	public uint titleColor;

	public float speedWalk;

	public float speedRun;

	public float speedWalkTurn;

	public float speedRunTurn;

	public float patrolRange;

	public float boundRadius;

	public float senseRadius;

	public float combatRadius;

	public float interactiveBestDist;

	public float combatBestDist;

	public float combatRangeMin;

	public float combatRangeMax;

	public uint minPatrolTime;

	public uint maxPatrolTime;

	public uint minRespawnTime;

	public uint maxRespawnTime;

	public uint deadDisappearTime;

	public List<uint> lootSetIDs;

	public float defeatFactor;

	public uint aiScriptId;

	public List<uint> spawnScriptIds;

	public List<string> spawnScriptArgs;

	public List<uint> deadScriptIds;

	public List<string> deadScriptArgs;

	public List<uint> playScriptIds;

	public List<string> playScriptArgs;

	public string charRemark;

	public uint spellElemType;

	public float NameOffsetVar;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "char_prototype";
	}

	public ulong GetTableKeyValue()
	{
		return charTypeId;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out charTypeId, buffer);
		BinaryHelper.LoadFromBuffer<Flags>(out charFlags, buffer);
		BinaryHelper.ReadFromBuffer(out charRace, buffer);
		BinaryHelper.ReadFromBuffer(out charCamp, buffer);
		BinaryHelper.ReadFromBuffer(out charElite, buffer);
		BinaryHelper.ReadFromBuffer(out charForce, buffer);
		BinaryHelper.ReadFromBuffer(out charLoot, buffer);
		BinaryHelper.ReadFromBuffer(out charSpecial, buffer);
		BinaryHelper.ReadFromBuffer(out level, buffer);
		BinaryHelper.ReadFromBuffer(out elemType, buffer);
		BinaryHelper.ReadFromBuffer(out idleType, buffer);
		BinaryHelper.ReadFromBuffer(out favorType, buffer);
		BinaryHelper.ReadFromBuffer(out modelId, buffer);
		BinaryHelper.ReadFromBuffer(out weaponLModelId, buffer);
		BinaryHelper.ReadFromBuffer(out weaponRModelId, buffer);
		BinaryHelper.ReadFromBuffer(out modelSfx, buffer);
		BinaryHelper.ReadFromBuffer(out modelScale, buffer);
		BinaryHelper.ReadFromBuffer(out iconId, buffer);
		BinaryHelper.ReadFromBuffer(out minimapIconId, buffer);
		BinaryHelper.ReadFromBuffer(out minimapFontSize, buffer);
		BinaryHelper.ReadFromBuffer(out titleColor, buffer);
		BinaryHelper.ReadFromBuffer(out speedWalk, buffer);
		BinaryHelper.ReadFromBuffer(out speedRun, buffer);
		BinaryHelper.ReadFromBuffer(out speedWalkTurn, buffer);
		BinaryHelper.ReadFromBuffer(out speedRunTurn, buffer);
		BinaryHelper.ReadFromBuffer(out patrolRange, buffer);
		BinaryHelper.ReadFromBuffer(out boundRadius, buffer);
		BinaryHelper.ReadFromBuffer(out senseRadius, buffer);
		BinaryHelper.ReadFromBuffer(out combatRadius, buffer);
		BinaryHelper.ReadFromBuffer(out interactiveBestDist, buffer);
		BinaryHelper.ReadFromBuffer(out combatBestDist, buffer);
		BinaryHelper.ReadFromBuffer(out combatRangeMin, buffer);
		BinaryHelper.ReadFromBuffer(out combatRangeMax, buffer);
		BinaryHelper.ReadFromBuffer(out minPatrolTime, buffer);
		BinaryHelper.ReadFromBuffer(out maxPatrolTime, buffer);
		BinaryHelper.ReadFromBuffer(out minRespawnTime, buffer);
		BinaryHelper.ReadFromBuffer(out maxRespawnTime, buffer);
		BinaryHelper.ReadFromBuffer(out deadDisappearTime, buffer);
		BinaryHelper.SequenceReadFromBuffer(out lootSetIDs, buffer);
		BinaryHelper.ReadFromBuffer(out defeatFactor, buffer);
		BinaryHelper.ReadFromBuffer(out aiScriptId, buffer);
		BinaryHelper.SequenceReadFromBuffer(out spawnScriptIds, buffer);
		BinaryHelper.SequenceReadFromBuffer(out spawnScriptArgs, buffer);
		BinaryHelper.SequenceReadFromBuffer(out deadScriptIds, buffer);
		BinaryHelper.SequenceReadFromBuffer(out deadScriptArgs, buffer);
		BinaryHelper.SequenceReadFromBuffer(out playScriptIds, buffer);
		BinaryHelper.SequenceReadFromBuffer(out playScriptArgs, buffer);
		BinaryHelper.ReadFromBuffer(out charRemark, buffer);
		BinaryHelper.ReadFromBuffer(out spellElemType, buffer);
		BinaryHelper.ReadFromBuffer(out NameOffsetVar, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(charTypeId, buffer);
		BinaryHelper.SaveToBuffer(charFlags, buffer);
		BinaryHelper.WriteToBuffer(charRace, buffer);
		BinaryHelper.WriteToBuffer(charCamp, buffer);
		BinaryHelper.WriteToBuffer(charElite, buffer);
		BinaryHelper.WriteToBuffer(charForce, buffer);
		BinaryHelper.WriteToBuffer(charLoot, buffer);
		BinaryHelper.WriteToBuffer(charSpecial, buffer);
		BinaryHelper.WriteToBuffer(level, buffer);
		BinaryHelper.WriteToBuffer(elemType, buffer);
		BinaryHelper.WriteToBuffer(idleType, buffer);
		BinaryHelper.WriteToBuffer(favorType, buffer);
		BinaryHelper.WriteToBuffer(modelId, buffer);
		BinaryHelper.WriteToBuffer(weaponLModelId, buffer);
		BinaryHelper.WriteToBuffer(weaponRModelId, buffer);
		BinaryHelper.WriteToBuffer(modelSfx, buffer);
		BinaryHelper.WriteToBuffer(modelScale, buffer);
		BinaryHelper.WriteToBuffer(iconId, buffer);
		BinaryHelper.WriteToBuffer(minimapIconId, buffer);
		BinaryHelper.WriteToBuffer(minimapFontSize, buffer);
		BinaryHelper.WriteToBuffer(titleColor, buffer);
		BinaryHelper.WriteToBuffer(speedWalk, buffer);
		BinaryHelper.WriteToBuffer(speedRun, buffer);
		BinaryHelper.WriteToBuffer(speedWalkTurn, buffer);
		BinaryHelper.WriteToBuffer(speedRunTurn, buffer);
		BinaryHelper.WriteToBuffer(patrolRange, buffer);
		BinaryHelper.WriteToBuffer(boundRadius, buffer);
		BinaryHelper.WriteToBuffer(senseRadius, buffer);
		BinaryHelper.WriteToBuffer(combatRadius, buffer);
		BinaryHelper.WriteToBuffer(interactiveBestDist, buffer);
		BinaryHelper.WriteToBuffer(combatBestDist, buffer);
		BinaryHelper.WriteToBuffer(combatRangeMin, buffer);
		BinaryHelper.WriteToBuffer(combatRangeMax, buffer);
		BinaryHelper.WriteToBuffer(minPatrolTime, buffer);
		BinaryHelper.WriteToBuffer(maxPatrolTime, buffer);
		BinaryHelper.WriteToBuffer(minRespawnTime, buffer);
		BinaryHelper.WriteToBuffer(maxRespawnTime, buffer);
		BinaryHelper.WriteToBuffer(deadDisappearTime, buffer);
		BinaryHelper.SequenceWriteToBuffer(lootSetIDs, buffer);
		BinaryHelper.WriteToBuffer(defeatFactor, buffer);
		BinaryHelper.WriteToBuffer(aiScriptId, buffer);
		BinaryHelper.SequenceWriteToBuffer(spawnScriptIds, buffer);
		BinaryHelper.SequenceWriteToBuffer(spawnScriptArgs, buffer);
		BinaryHelper.SequenceWriteToBuffer(deadScriptIds, buffer);
		BinaryHelper.SequenceWriteToBuffer(deadScriptArgs, buffer);
		BinaryHelper.SequenceWriteToBuffer(playScriptIds, buffer);
		BinaryHelper.SequenceWriteToBuffer(playScriptArgs, buffer);
		BinaryHelper.WriteToBuffer(charRemark, buffer);
		BinaryHelper.WriteToBuffer(spellElemType, buffer);
		BinaryHelper.WriteToBuffer(NameOffsetVar, buffer);
	}
}
