using System;
using System.Collections.Generic;

public class inst_item_prop
{
	public enum Status
	{
		Expirable,
		Consumable,
		Transaction,
		HasStrArgs,
		Equipment,
		Ring,
		Detritus,
		BreakThrough,
		RareBook,
		Armor,
		ZhenWu,
		SpecialProto,
		CanSell,
		GuMu,
		TianYi,
		Sword,
		Glyphs,
		Marten,
		BaGua,
		LingShi,
		MountEquip,
		FengShiFu,
		ElementSeal,
		SeaPearl,
		DestroyDue,
		CanTransaction
	}

	public struct ItemLingShi
	{
		public uint LingShiID;

		public string LingShiProp;

		public uint Lv;

		public List<double> ItemAttribute;

		public uint Lingqi;
	}

	public uint itemSN;

	public uint itemGuid;

	public uint itemTypeID;

	public uint itemCount;

	public uint itemOwner;

	public uint itemCreater;

	public uint itemStatus;

	public long itemExpireTime;

	public uint itemConsumableUseCount;

	public uint itemTransactionCount;

	public uint itemEquipForgeLevel;

	public uint itemEquipForgepoint;

	public uint itemDurability;

	public uint itemDurabilityMax;

	public List<ushort> itemDurableStatus;

	public List<KeyValuePair<uint, double>> itemAttribute;

	public List<KeyValuePair<uint, double>> itemRandomAttribute;

	public bool itemUnlockHole;

	public Dictionary<byte, uint> itemStarGems;

	public uint itemRareBookLevel;

	public ulong itemRareBookExp;

	public Dictionary<uint, uint> itemRareBookAddition;

	public Dictionary<uint, uint> itemRareBookQuality;

	public List<uint> itemRareBookEssentials;

	public List<uint> itemRareBookZhengWuAttribute;

	public List<byte> itemRareBookZhengWuCount;

	public List<uint> itemRareBookZhengWuExp;

	public uint itemGuMuHunger;

	public List<uint> itemGuMuRate;

	public List<uint> itemGuMuAbility;

	public string itemRareBookProp;

	public uint itemTianyiLevel;

	public uint itemTianyiFailNum;

	public List<KeyValuePair<ushort, byte>> itemTianyiAttrs;

	public uint itemSwordLevel;

	public uint itemMartenLevel;

	public uint itemMartenSpirituality;

	public uint itemMartenTrainingDegree;

	public uint itemMartenQuality;

	public uint itemMartenHunger;

	public uint itemMartenHungerTime;

	public uint itemMartenHungerTipsTime;

	public uint itemMartenSpellID;

	public uint itemGlyphsLevel;

	public uint itemGlyphsQuality;

	public List<uint> itemGlyphsAttID;

	public uint itemElementSealLevel;

	public uint itemElementSealRefineLevel;

	public uint itemElementSealRefineRate;

	public List<uint> itemElementZAttIDs;

	public List<uint> itemElementFAttIDs;

	public List<uint> itemElementFLvs;

	public uint itemSeaPearlRefineTime;

	public List<uint> itemSeaPearlIDs;

	public List<uint> itemSeaPearlIDs1;

	public List<uint> itemSeaPearlLVs1;

	public List<ItemLingShi> itemLingShislist;

	public List<double> itemLingShiAttrRatio;

	public uint itemLingQi;

	public uint itemLingShiAttrType;

	public uint itemLingLv;

	public List<Tuple<uint, uint, byte>> itemMountEquipAttrIDs;

	public uint itemFengShiFuId;

	public Dictionary<string, string> itemStrArgs;

	public void Load(IUnpacker unpacker)
	{
		unpacker.Read(out itemSN);
		unpacker.Read(out itemGuid);
		unpacker.Read(out itemTypeID);
		unpacker.Read(out itemCount);
		unpacker.Read(out itemOwner);
		unpacker.Read(out itemCreater);
		unpacker.Read(out itemStatus);
		if (Utils.BIT_ISSET(itemStatus, 0))
		{
			unpacker.Read(out itemExpireTime);
		}
		if (Utils.BIT_ISSET(itemStatus, 1))
		{
			unpacker.Read(out itemConsumableUseCount);
		}
		if (Utils.BIT_ISSET(itemStatus, 2))
		{
			unpacker.Read(out itemTransactionCount);
		}
		if (Utils.BIT_ISSET(itemStatus, 3))
		{
			unpacker.Read(out byte val);
			if (val != 0)
			{
				Utils.ReserveDictionary(ref itemStrArgs, val);
				for (byte b = 0; b < val; b++)
				{
					unpacker.Read(out string val2);
					unpacker.Read(out string val3);
					itemStrArgs.Add(val2, val3);
				}
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 4))
		{
			unpacker.Read(out itemEquipForgeLevel);
			unpacker.Read(out itemEquipForgepoint);
			unpacker.Read(out itemDurability);
			unpacker.Read(out itemDurabilityMax);
			unpacker.Read(out byte val4);
			Utils.ResizeList(ref itemDurableStatus, val4);
			for (byte b2 = 0; b2 < val4; b2++)
			{
				unpacker.Read(out ushort val5);
				itemDurableStatus[b2] = val5;
			}
			unpacker.Read(out val4);
			Utils.ResizeList(ref itemAttribute, val4);
			for (byte b3 = 0; b3 < val4; b3++)
			{
				unpacker.Read(out uint val6);
				unpacker.Read(out double val7);
				itemAttribute[b3] = new KeyValuePair<uint, double>(val6, val7);
			}
			unpacker.Read(out val4);
			Utils.ResizeList(ref itemRandomAttribute, val4);
			for (byte b4 = 0; b4 < val4; b4++)
			{
				unpacker.Read(out uint val8);
				unpacker.Read(out double val9);
				itemRandomAttribute[b4] = new KeyValuePair<uint, double>(val8, val9);
			}
			unpacker.Read(out itemUnlockHole);
			unpacker.Read(out val4);
			Utils.ReserveDictionary(ref itemStarGems, val4);
			for (byte b5 = 0; b5 < val4; b5++)
			{
				unpacker.Read(out byte val10);
				unpacker.Read(out uint val11);
				itemStarGems.Add(val10, val11);
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 8))
		{
			unpacker.Read(out itemRareBookLevel);
			unpacker.Read(out itemRareBookExp);
			unpacker.Read(out byte val12);
			Utils.ReserveDictionary(ref itemRareBookAddition, val12);
			for (byte b6 = 0; b6 < val12; b6++)
			{
				unpacker.Read(out uint val13);
				unpacker.Read(out uint val14);
				itemRareBookAddition.Add(val13, val14);
			}
			unpacker.Read(out val12);
			Utils.ReserveDictionary(ref itemRareBookQuality, val12);
			for (byte b7 = 0; b7 < val12; b7++)
			{
				unpacker.Read(out uint val15);
				unpacker.Read(out uint val16);
				itemRareBookQuality.Add(val15, val16);
			}
			unpacker.Read(out val12);
			Utils.ResizeList(ref itemRareBookEssentials, val12);
			for (byte b8 = 0; b8 < val12; b8++)
			{
				unpacker.Read(out uint val17);
				itemRareBookEssentials[b8] = val17;
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 10))
		{
			unpacker.Read(out byte val18);
			Utils.ResizeList(ref itemRareBookZhengWuAttribute, val18);
			for (byte b9 = 0; b9 < val18; b9++)
			{
				unpacker.Read(out uint val19);
				itemRareBookZhengWuAttribute[b9] = val19;
			}
			unpacker.Read(out val18);
			Utils.ResizeList(ref itemRareBookZhengWuCount, val18);
			for (byte b10 = 0; b10 < val18; b10++)
			{
				unpacker.Read(out byte val20);
				itemRareBookZhengWuCount[b10] = val20;
			}
			unpacker.Read(out val18);
			Utils.ResizeList(ref itemRareBookZhengWuExp, val18);
			for (byte b11 = 0; b11 < val18; b11++)
			{
				unpacker.Read(out uint val21);
				itemRareBookZhengWuExp[b11] = val21;
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 11))
		{
			unpacker.Read(out itemDurability);
			unpacker.Read(out itemDurabilityMax);
		}
		if (Utils.BIT_ISSET(itemStatus, 13))
		{
			unpacker.Read(out itemDurability);
			unpacker.Read(out itemDurabilityMax);
			unpacker.Read(out itemGuMuHunger);
			unpacker.Read(out byte val22);
			Utils.ResizeList(ref itemGuMuAbility, val22);
			for (byte b12 = 0; b12 < val22; b12++)
			{
				unpacker.Read(out uint val23);
				itemGuMuAbility[b12] = val23;
			}
			unpacker.Read(out val22);
			Utils.ResizeList(ref itemGuMuRate, val22);
			for (byte b13 = 0; b13 < val22; b13++)
			{
				unpacker.Read(out uint val24);
				itemGuMuRate[b13] = val24;
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 14))
		{
			unpacker.Read(out itemTianyiLevel);
			unpacker.Read(out itemTianyiFailNum);
			unpacker.Read(out byte val25);
			Utils.ResizeList(ref itemTianyiAttrs, val25);
			for (byte b14 = 0; b14 < val25; b14++)
			{
				unpacker.Read(out ushort val26);
				unpacker.Read(out byte val27);
				itemTianyiAttrs[b14] = new KeyValuePair<ushort, byte>(val26, val27);
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 15))
		{
			unpacker.Read(out itemSwordLevel);
		}
		if (Utils.BIT_ISSET(itemStatus, 17))
		{
			unpacker.Read(out itemMartenLevel);
			unpacker.Read(out itemMartenSpirituality);
			unpacker.Read(out itemMartenTrainingDegree);
			unpacker.Read(out itemMartenQuality);
			unpacker.Read(out itemMartenHunger);
			unpacker.Read(out itemMartenHungerTime);
			unpacker.Read(out itemMartenHungerTipsTime);
			unpacker.Read(out itemMartenSpellID);
		}
		if (Utils.BIT_ISSET(itemStatus, 16))
		{
			unpacker.Read(out itemGlyphsLevel);
			unpacker.Read(out itemGlyphsQuality);
			unpacker.Read(out byte val28);
			Utils.ResizeList(ref itemGlyphsAttID, val28);
			for (byte b15 = 0; b15 < val28; b15++)
			{
				unpacker.Read(out uint val29);
				itemGlyphsAttID[b15] = val29;
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 20))
		{
			unpacker.Read(out byte val30);
			Utils.ResizeList(ref itemMountEquipAttrIDs, val30);
			for (byte b16 = 0; b16 < val30; b16++)
			{
				unpacker.Read(out uint val31);
				unpacker.Read(out uint val32);
				unpacker.Read(out byte val33);
				itemMountEquipAttrIDs[b16] = new Tuple<uint, uint, byte>(val31, val32, val33);
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 21))
		{
			unpacker.Read(out itemFengShiFuId);
		}
		if (Utils.BIT_ISSET(itemStatus, 18))
		{
			unpacker.Read(out byte val34);
			Utils.ResizeList(ref itemLingShislist, val34);
			for (byte b17 = 0; b17 < val34; b17++)
			{
				unpacker.Read(out uint val35);
				unpacker.Read(out uint val36);
				unpacker.Read(out string val37);
				unpacker.Read(out uint val38);
				ItemLingShi value = new ItemLingShi
				{
					LingShiID = val35,
					Lingqi = val36,
					LingShiProp = val37,
					Lv = val38
				};
				unpacker.Read(out byte val39);
				Utils.ResizeList(ref value.ItemAttribute, val39);
				for (byte b18 = 0; b18 < val39; b18++)
				{
					unpacker.Read(out double val40);
					value.ItemAttribute[b18] = val40;
				}
				itemLingShislist[b17] = value;
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 19))
		{
			unpacker.Read(out itemLingQi);
			unpacker.Read(out itemLingShiAttrType);
			unpacker.Read(out itemLingLv);
			unpacker.Read(out byte val41);
			Utils.ResizeList(ref itemLingShiAttrRatio, val41);
			for (byte b19 = 0; b19 < val41; b19++)
			{
				unpacker.Read(out double val42);
				itemLingShiAttrRatio[b19] = val42;
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 22))
		{
			unpacker.Read(out itemElementSealLevel);
			unpacker.Read(out itemElementSealRefineLevel);
			unpacker.Read(out itemElementSealRefineRate);
			unpacker.Read(out byte val43);
			Utils.ResizeList(ref itemElementZAttIDs, val43);
			for (byte b20 = 0; b20 < val43; b20++)
			{
				unpacker.Read(out uint val44);
				itemElementZAttIDs[b20] = val44;
			}
			unpacker.Read(out val43);
			Utils.ResizeList(ref itemElementFAttIDs, val43);
			Utils.ResizeList(ref itemElementFLvs, val43);
			for (byte b21 = 0; b21 < val43; b21++)
			{
				unpacker.Read(out uint val45);
				itemElementFAttIDs[b21] = val45;
				unpacker.Read(out uint val46);
				itemElementFLvs[b21] = val46;
			}
		}
		if (Utils.BIT_ISSET(itemStatus, 23))
		{
			itemSeaPearlIDs = new List<uint>();
			itemSeaPearlIDs1 = new List<uint>();
			itemSeaPearlLVs1 = new List<uint>();
			unpacker.Read(out itemSeaPearlRefineTime);
			unpacker.Read(out byte val47);
			Utils.ResizeList(ref itemSeaPearlIDs, val47);
			for (byte b22 = 0; b22 < val47; b22++)
			{
				unpacker.Read(out uint val48);
				itemSeaPearlIDs[b22] = val48;
			}
			unpacker.Read(out val47);
			Utils.ResizeList(ref itemSeaPearlIDs1, val47);
			Utils.ResizeList(ref itemSeaPearlLVs1, val47);
			for (byte b23 = 0; b23 < val47; b23++)
			{
				unpacker.Read(out uint val49);
				itemSeaPearlIDs1[b23] = val49;
				unpacker.Read(out uint val50);
				itemSeaPearlLVs1[b23] = val50;
			}
		}
	}
}
