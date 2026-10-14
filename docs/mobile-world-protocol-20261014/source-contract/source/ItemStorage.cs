using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CodeShare;
using UnityEngine;

public class ItemStorage
{
	private readonly Hero m_pOwner;

	private readonly Item[] m_equipItems;

	private readonly Item[] m_bagItems;

	private readonly Item[] m_bankItems;

	private readonly Item[] m_lifeBagItems;

	private readonly Item[] m_seaPearlBagItems;

	private readonly Item[] m_elementSealBagItems;

	private readonly Item[] m_wardrobeBagItems;

	private uint m_bagCapacity;

	private uint m_bankCapacity;

	private uint m_lifeBagCapacity;

	private uint m_seaPearlBagCapacity;

	private uint m_elementSealBagCapacity;

	private bool m_isAmuletBestSlot;

	private uint m_lastUsedTreasureMapId;

	private long m_lastUseHpMedicineTime;

	private long m_lastUseMpMedicineTime;

	private long m_lastUseFoodTime;

	private long m_lastUsePracticePearlTime;

	public ItemStorage(Hero pOwner)
	{
		m_pOwner = pOwner;
		m_equipItems = new Item[42];
		m_bagItems = new Item[128];
		m_bankItems = new Item[350];
		m_lifeBagItems = new Item[300];
		m_seaPearlBagItems = new Item[300];
		m_elementSealBagItems = new Item[300];
		m_wardrobeBagItems = new Item[128];
	}

	public uint GetBagCapacity()
	{
		return m_bagCapacity;
	}

	public void SetBagCapacityNow(uint count)
	{
		m_bagCapacity = count;
	}

	public uint GetBankCapacity()
	{
		return m_bankCapacity;
	}

	public uint GetLifeBagCapacity()
	{
		return m_lifeBagCapacity;
	}

	public uint GetSeaPearlCapacity()
	{
		return m_seaPearlBagCapacity;
	}

	public uint GetelementSealCapacity()
	{
		return m_elementSealBagCapacity;
	}

	public void SetBagCapacity(uint capacity)
	{
		m_bagCapacity = capacity;
		MPEventManager.Instance.AddNewEvent(MPETypes.ITEMSTORAGE_UPGRADE);
	}

	public void SetBankCapacity(uint capacity)
	{
		m_bankCapacity = capacity;
		MPEventManager.Instance.AddNewEvent(MPETypes.ITEMSTORAGE_UPGRADE);
	}

	public void SetLifeBagCapacity(uint capacity)
	{
		m_lifeBagCapacity = capacity;
		MPEventManager.Instance.AddNewEvent(MPETypes.ITEMSTORAGE_UPGRADE);
	}

	public void SetElementSealBagCapacity(uint capacity)
	{
		m_elementSealBagCapacity = capacity;
		MPEventManager.Instance.AddNewEvent(MPETypes.ITEMSTORAGE_UPGRADE);
	}

	public void SetSeaPearCapacity(uint capacity)
	{
		m_seaPearlBagCapacity = capacity;
		MPEventManager.Instance.AddNewEvent(MPETypes.ITEMSTORAGE_UPGRADE);
	}

	public bool GetIsAmuletBestSlot()
	{
		return m_isAmuletBestSlot;
	}

	public void SetIsAmuletBestSlot(bool isOpen)
	{
		m_isAmuletBestSlot = isOpen;
	}

	public uint GetBagItemCount()
	{
		uint num = 0u;
		ItemStorage itemStorage = Hero.Instance.GetItemStorage();
		for (uint num2 = 0u; num2 < itemStorage.GetBagCapacity(); num2++)
		{
			if (itemStorage.GetItem(ItemSlotType.ItemSlotBagType, num2) != null)
			{
				num++;
			}
		}
		return num;
	}

	public void ForeachAllBagItems(Action<Item> cb)
	{
		for (uint num = 0u; num < m_bagCapacity; num++)
		{
			Item item = m_bagItems[num];
			if (item != null)
			{
				cb(item);
			}
		}
	}

	public void LoadFromCreatePacket(NetPacket recvPack)
	{
		recvPack.Read(out m_bagCapacity);
		recvPack.Read(out m_bankCapacity);
		recvPack.Read(out m_lifeBagCapacity);
		recvPack.Read(out m_seaPearlBagCapacity);
		recvPack.Read(out m_elementSealBagCapacity);
		LoadItems(recvPack, m_equipItems, ItemSlotType.ItemSlotEquipType);
		LoadItems(recvPack, m_bagItems, ItemSlotType.ItemSlotBagType);
		LoadItems(recvPack, m_bankItems, ItemSlotType.ItemSlotBankType);
		LoadItems(recvPack, m_lifeBagItems, ItemSlotType.ItemSlotLifeBagType);
		LoadItems(recvPack, m_seaPearlBagItems, ItemSlotType.ItemSlotSeaPearlBagType);
		LoadItems(recvPack, m_elementSealBagItems, ItemSlotType.ItemSlotElementSealBagType);
		LoadItems(recvPack, m_wardrobeBagItems, ItemSlotType.ItemSlotWardrobeBagType);
		MPEventManager.Instance.AddNewEvent(MPETypes.ITEMSTORAGE_UPGRADE);
	}

	public static void LoadItems(NetPacket recvPack, Item[] pItems, ItemSlotType type)
	{
		Array.Clear(pItems, 0, pItems.Length);
		recvPack.Read(out ushort value);
		for (ushort num = 0; num < value; num++)
		{
			Item item = CreateItemByPacket(recvPack, type);
			pItems[item.GetItemSlot()] = item;
		}
	}

	private static Item CreateItemByPacket(NetPacket recvPack, ItemSlotType type)
	{
		Item item = new Item();
		recvPack.Read(out uint value);
		item.SetItemSlot(type, value);
		inst_item_prop inst_item_prop2 = new inst_item_prop();
		inst_item_prop2.Load(recvPack);
		item.Load(null, inst_item_prop2);
		return item;
	}

	public Item[] GetItems(ItemSlotType type, out uint capacity)
	{
		switch (type)
		{
		case ItemSlotType.ItemSlotEquipType:
			capacity = 42u;
			return m_equipItems;
		case ItemSlotType.ItemSlotBagType:
			capacity = m_bagCapacity;
			return m_bagItems;
		case ItemSlotType.ItemSlotBankType:
			capacity = m_bankCapacity;
			return m_bankItems;
		case ItemSlotType.ItemSlotLifeBagType:
			capacity = m_lifeBagCapacity;
			return m_lifeBagItems;
		case ItemSlotType.ItemSlotSeaPearlBagType:
			capacity = m_seaPearlBagCapacity;
			return m_seaPearlBagItems;
		case ItemSlotType.ItemSlotElementSealBagType:
			capacity = m_elementSealBagCapacity;
			return m_elementSealBagItems;
		case ItemSlotType.ItemSlotWardrobeBagType:
			capacity = 128u;
			return m_wardrobeBagItems;
		default:
			capacity = 0u;
			return null;
		}
	}

	public Item[] GetItems(ItemSlotType type)
	{
		uint capacity;
		return GetItems(type, out capacity);
	}

	public Item GetItemByGuid(ItemSlotType type, uint itemGuid)
	{
		Item[] items = GetItems(type, out var capacity);
		for (uint num = 0u; num < capacity; num++)
		{
			Item item = items[num];
			if (item != null && item.GetItemGuid() == itemGuid)
			{
				return item;
			}
		}
		return null;
	}

	public Item GetBagItemByGuid(uint itemGuid)
	{
		return GetItemByGuid(ItemSlotType.ItemSlotBagType, itemGuid);
	}

	public Item GetItem(ItemSlotType type, uint slot)
	{
		return GetItems(type)[slot];
	}

	public Item GetBagItem(uint iSlot)
	{
		return GetItem(ItemSlotType.ItemSlotBagType, iSlot);
	}

	public List<Item> GetItemsByTypeId(ItemSlotType slotType, uint itemTypeID)
	{
		List<Item> list = new List<Item>();
		Item[] items = GetItems(slotType, out var capacity);
		for (uint num = 0u; num < capacity; num++)
		{
			Item item = items[num];
			if (item != null && itemTypeID == item.GetItemTypeID())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<Item> GetBagItemsByTypeId(uint itemTypeID)
	{
		return GetItemsByTypeId(ItemSlotType.ItemSlotBagType, itemTypeID);
	}

	public List<Item> GetItemsByClass(params ItemClass[] nClass)
	{
		List<Item> list = new List<Item>();
		uint num = 0u;
		for (uint bagCapacity = m_bagCapacity; num < bagCapacity; num++)
		{
			Item item = m_bagItems[num];
			if (item != null && nClass.Contains((ItemClass)item.GetItemClass()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<Item> GetItemsBySubClass(ItemClass itemClass, params ItemSubClass[] nSubClass)
	{
		List<Item> list = new List<Item>();
		uint num = 0u;
		for (uint bagCapacity = m_bagCapacity; num < bagCapacity; num++)
		{
			Item item = m_bagItems[num];
			if (item != null && itemClass == (ItemClass)item.GetItemClass() && nSubClass.Contains((ItemSubClass)item.GetSubClass()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public Item GetItem4ItemGuid(uint itemGuid, int flags = 0)
	{
		Func<Item[], uint, Item> func = delegate(Item[] pItems, uint slotCapacity)
		{
			for (uint num = 0u; num < slotCapacity; num++)
			{
				Item item5 = pItems[num];
				if (item5 != null && item5.GetItemGuid() == itemGuid)
				{
					return item5;
				}
			}
			return (Item)null;
		};
		if (((ulong)flags & 0x200uL) == 0L)
		{
			Item item = func(m_bagItems, m_bagCapacity);
			if (item != null)
			{
				return item;
			}
		}
		if (((ulong)flags & 4uL) != 0L)
		{
			Item item2 = func(m_bankItems, m_bankCapacity);
			if (item2 != null)
			{
				return item2;
			}
		}
		if (((ulong)flags & 1uL) != 0L)
		{
			Item item3 = func(m_equipItems, 42u);
			if (item3 != null)
			{
				return item3;
			}
		}
		if (((ulong)flags & 0x40uL) != 0L)
		{
			Item item4 = func(m_lifeBagItems, m_lifeBagCapacity);
			if (item4 != null)
			{
				return item4;
			}
		}
		return null;
	}

	public Item GetItem4ItemTypeID(uint itemTypeID, int flags = 0)
	{
		Func<Item[], uint, bool, Item> GetItem4Cluster = delegate(Item[] pItems, uint slotCapacity, bool isBinding)
		{
			for (uint num = 0u; num < slotCapacity; num++)
			{
				Item item3 = pItems[num];
				if (item3 != null && (isBinding || !item3.IsItemBinding()) && (!isBinding || item3.IsItemBinding()) && item3.GetItemTypeID() == itemTypeID)
				{
					return item3;
				}
			}
			return (Item)null;
		};
		Func<bool, Item> func = delegate(bool isBinding)
		{
			if (((ulong)flags & 0x200uL) == 0L)
			{
				Item item3 = GetItem4Cluster(m_bagItems, m_bagCapacity, isBinding);
				if (item3 != null)
				{
					return item3;
				}
			}
			if (((ulong)flags & 4uL) != 0L)
			{
				Item item4 = GetItem4Cluster(m_bankItems, m_bankCapacity, isBinding);
				if (item4 != null)
				{
					return item4;
				}
			}
			if (((ulong)flags & 1uL) != 0L)
			{
				Item item5 = GetItem4Cluster(m_equipItems, 42u, isBinding);
				if (item5 != null)
				{
					return item5;
				}
			}
			if (((ulong)flags & 0x40uL) != 0L)
			{
				Item item6 = GetItem4Cluster(m_lifeBagItems, m_lifeBagCapacity, isBinding);
				if (item6 != null)
				{
					return item6;
				}
			}
			return (Item)null;
		};
		if (((ulong)flags & 0x1000uL) == 0L)
		{
			Item item = func(arg: true);
			if (item != null)
			{
				return item;
			}
		}
		if (((ulong)flags & 0x2000uL) == 0L)
		{
			Item item2 = func(arg: false);
			if (item2 != null)
			{
				return item2;
			}
		}
		return null;
	}

	public Item GetItem4ItemFilter(Func<Item, bool> filter, int flags = 0)
	{
		Func<Item[], uint, bool, Item> GetItem4Cluster = delegate(Item[] pItems, uint slotCapacity, bool isBinding)
		{
			for (uint num = 0u; num < slotCapacity; num++)
			{
				Item item3 = pItems[num];
				if (item3 != null && (isBinding || !item3.IsItemBinding()) && (!isBinding || item3.IsItemBinding()) && filter(item3))
				{
					return item3;
				}
			}
			return (Item)null;
		};
		Func<bool, Item> func = delegate(bool isBinding)
		{
			if (((ulong)flags & 0x200uL) == 0L)
			{
				Item item3 = GetItem4Cluster(m_bagItems, m_bagCapacity, isBinding);
				if (item3 != null)
				{
					return item3;
				}
			}
			if (((ulong)flags & 4uL) != 0L)
			{
				Item item4 = GetItem4Cluster(m_bankItems, m_bankCapacity, isBinding);
				if (item4 != null)
				{
					return item4;
				}
			}
			if (((ulong)flags & 1uL) != 0L)
			{
				Item item5 = GetItem4Cluster(m_equipItems, 42u, isBinding);
				if (item5 != null)
				{
					return item5;
				}
			}
			if (((ulong)flags & 0x40uL) != 0L)
			{
				Item item6 = GetItem4Cluster(m_lifeBagItems, m_lifeBagCapacity, isBinding);
				if (item6 != null)
				{
					return item6;
				}
			}
			return (Item)null;
		};
		if (((ulong)flags & 0x1000uL) == 0L)
		{
			Item item = func(arg: true);
			if (item != null)
			{
				return item;
			}
		}
		if (((ulong)flags & 0x2000uL) == 0L)
		{
			Item item2 = func(arg: false);
			if (item2 != null)
			{
				return item2;
			}
		}
		return null;
	}

	public List<Item> GetItems4ItemTypeID(uint itemTypeID, int flags = 0)
	{
		List<Item> itemList = new List<Item>();
		bool isAllowBinding = ((ulong)flags & 0x1000uL) == 0;
		bool isAllowNonBinding = ((ulong)flags & 0x2000uL) == 0;
		Action<Item[], uint> action = delegate(Item[] pItems, uint slotCapacity)
		{
			for (uint num = 0u; num < slotCapacity; num++)
			{
				Item item = pItems[num];
				if (item != null && (isAllowBinding || !item.IsItemBinding()) && (isAllowNonBinding || item.IsItemBinding()) && item.GetItemTypeID() == itemTypeID)
				{
					itemList.Add(item);
				}
			}
		};
		if (((ulong)flags & 0x200uL) == 0L)
		{
			action(m_bagItems, m_bagCapacity);
		}
		if (((ulong)flags & 4uL) != 0L)
		{
			action(m_bankItems, m_bankCapacity);
		}
		if (((ulong)flags & 1uL) != 0L)
		{
			action(m_equipItems, 42u);
		}
		if (((ulong)flags & 0x40uL) != 0L)
		{
			action(m_lifeBagItems, m_lifeBagCapacity);
		}
		return itemList;
	}

	public List<Item> GetItems4ItemFilter(Func<Item, bool> filter, int flags = 0)
	{
		List<Item> itemList = new List<Item>();
		bool isAllowBinding = ((ulong)flags & 0x1000uL) == 0;
		bool isAllowNonBinding = ((ulong)flags & 0x2000uL) == 0;
		Action<Item[], uint> action = delegate(Item[] pItems, uint slotCapacity)
		{
			for (uint num = 0u; num < slotCapacity; num++)
			{
				Item item = pItems[num];
				if (item != null && (isAllowBinding || !item.IsItemBinding()) && (isAllowNonBinding || item.IsItemBinding()) && filter(item))
				{
					itemList.Add(item);
				}
			}
		};
		if (((ulong)flags & 0x200uL) == 0L)
		{
			action(m_bagItems, m_bagCapacity);
		}
		if (((ulong)flags & 4uL) != 0L)
		{
			action(m_bankItems, m_bankCapacity);
		}
		if (((ulong)flags & 1uL) != 0L)
		{
			action(m_equipItems, 42u);
		}
		if (((ulong)flags & 0x40uL) != 0L)
		{
			action(m_lifeBagItems, m_lifeBagCapacity);
		}
		return itemList;
	}

	public bool IsItemEnough(uint itemTypeID, uint itemCount, uint flags = 0u)
	{
		return GetItemAmount(itemTypeID, flags, itemCount) >= itemCount;
	}

	public uint GetItemAmount(uint itemTypeID, uint flags = 0u, uint hints = uint.MaxValue)
	{
		uint itemCnt = 0u;
		bool isAllowBinding = (flags & 0x1000) == 0;
		bool isAllowNonBinding = (flags & 0x2000) == 0;
		bool isEnableConsumable = (flags & 0x10000) != 0;
		Action<Item[], uint> action = delegate(Item[] pItems, uint slotCapacity)
		{
			for (uint num = 0u; num < slotCapacity; num++)
			{
				if (itemCnt >= hints)
				{
					break;
				}
				Item item = pItems[num];
				if (item != null && (isAllowBinding || !item.IsItemBinding()) && (isAllowNonBinding || item.IsItemBinding()) && item.GetItemTypeID() == itemTypeID)
				{
					if (isEnableConsumable && item.IsItemConsumable())
					{
						itemCnt += item.GetItemConsumableCount();
					}
					else
					{
						itemCnt += item.GetItemCount();
					}
				}
			}
		};
		if ((flags & 0x200) == 0)
		{
			action(m_bagItems, m_bagCapacity);
		}
		if ((flags & 4) != 0)
		{
			action(m_bankItems, m_bankCapacity);
		}
		if ((flags & 1) != 0)
		{
			action(m_equipItems, 42u);
		}
		if ((flags & 0x40) != 0)
		{
			action(m_lifeBagItems, m_lifeBagCapacity);
		}
		return itemCnt;
	}

	public bool IsItemEnough(Func<Item, bool> filter, uint itemCount, uint flags = 0u)
	{
		return GetItemAmount(filter, flags, itemCount) >= itemCount;
	}

	public uint GetItemAmount(Func<Item, bool> filter, uint flags = 0u, uint hints = uint.MaxValue)
	{
		uint itemCnt = 0u;
		bool isAllowBinding = (flags & 0x1000) == 0;
		bool isAllowNonBinding = (flags & 0x2000) == 0;
		bool isEnableConsumable = (flags & 0x10000) != 0;
		Action<Item[], uint> action = delegate(Item[] pItems, uint slotCapacity)
		{
			for (uint num = 0u; num < slotCapacity; num++)
			{
				if (itemCnt >= hints)
				{
					break;
				}
				Item item = pItems[num];
				if (item != null && (isAllowBinding || !item.IsItemBinding()) && (isAllowNonBinding || item.IsItemBinding()) && filter(item))
				{
					if (isEnableConsumable && item.IsItemConsumable())
					{
						itemCnt += item.GetItemConsumableCount();
					}
					else
					{
						itemCnt += item.GetItemCount();
					}
				}
			}
		};
		if ((flags & 0x200) == 0)
		{
			action(m_bagItems, m_bagCapacity);
		}
		if ((flags & 4) != 0)
		{
			action(m_bankItems, m_bankCapacity);
		}
		if ((flags & 1) != 0)
		{
			action(m_equipItems, 42u);
		}
		if ((flags & 0x40) != 0)
		{
			action(m_lifeBagItems, m_lifeBagCapacity);
		}
		return itemCnt;
	}

	public ItemInfos JudgeIsHaveItem(uint itemId)
	{
		Item[] items = GetItems(ItemSlotType.ItemSlotBagType);
		foreach (Item item in items)
		{
			if (item != null && item.GetItemTypeID() == itemId)
			{
				return new ItemInfos
				{
					item = item,
					isHave = true,
					slot = item.GetItemSlot(),
					count = item.GetOverlap(),
					type = ItemSlotType.ItemSlotBagType,
					itemGuid = item.GetItemGuid()
				};
			}
		}
		return new ItemInfos();
	}

	public InventoryError EquipItem(Item pItem, ItemEquipAttachType type = ItemEquipAttachType.None)
	{
		if (pItem == null)
		{
			return InventoryError.ErrItemNotFound;
		}
		if (type != ItemEquipAttachType.None)
		{
			GameSession.Instance.SendEquipItem(pItem.GetItemSlot(), (uint)type);
		}
		else
		{
			GameSession.Instance.SendEquipItem(pItem.GetItemSlot());
		}
		if (pItem.GetItemClass() == 2 && pItem.GetSubClass() == 5)
		{
			GameSession.Instance.SendEquipMount(isEquip: true);
		}
		return InventoryError.InvErrorOK;
	}

	public InventoryError DeEquipItem(Item pItem)
	{
		if (pItem == null)
		{
			return InventoryError.ErrItemNotFound;
		}
		GameSession.Instance.SendUnequipItem(pItem.GetItemSlot());
		return InventoryError.InvErrorOK;
	}

	public void HandleCreateItemPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		Item item = CreateItemByPacket(recvPack, (ItemSlotType)value);
		GetItems((ItemSlotType)value)[item.GetItemSlot()] = item;
		ItemSpecialTooltip.Instance.AddItemTooltip(item);
	}

	public void HandleRemoveItemPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		recvPack.Read(out uint value2);
		Item[] items = GetItems((ItemSlotType)value);
		Item pItem = items[value2];
		items[value2] = null;
		ItemSpecialTooltip.Instance.RemoveItemTooltip(pItem);
	}

	public void HandleUpdateItemPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		recvPack.Read(out uint value2);
		Item[] items = GetItems((ItemSlotType)value);
		items[value2].HandleUpdateItemPacket(recvPack);
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.OnItemPropChanged;
		e.Params.Add(items[value2]);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void HandleReplaceItemPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		recvPack.Read(out uint value2);
		GetItems((ItemSlotType)value)[value2].HandleReplaceItemPacket(recvPack);
	}

	public void HandleSwapItemPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		recvPack.Read(out uint value2);
		recvPack.Read(out int value3);
		recvPack.Read(out uint value4);
		Item[] items = GetItems((ItemSlotType)value);
		Item[] items2 = GetItems((ItemSlotType)value3);
		items[value2]?.SetItemSlot((ItemSlotType)value3, value4);
		items2[value4]?.SetItemSlot((ItemSlotType)value, value2);
		Utils.Swap(ref items[value2], ref items2[value4]);
		MPEventManager.Instance.AddNewEvent(new MPEventArgs
		{
			Type = MPETypes.EVENT_EQUIP_UPDATE
		});
	}

	public void HandleArrangeItemsPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		Item[] items = GetItems((ItemSlotType)value);
		LoadItems(recvPack, items, (ItemSlotType)value);
	}

	public void HandleAddItemCountPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		recvPack.Read(out uint value2);
		recvPack.Read(out uint value3);
		recvPack.Read(out uint value4);
		GetItems((ItemSlotType)value)[value2].HandleAddItemCountPacket(value3, value4);
		AutoUseGetGoldenGiftBag(value, value2);
	}

	public void HandleSubItemCountPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		recvPack.Read(out uint value2);
		recvPack.Read(out uint value3);
		recvPack.Read(out uint value4);
		GetItems((ItemSlotType)value)[value2].HandleSubItemCountPacket(value3, value4);
	}

	public void HandleUpdateItemStrArgsPacket(NetPacket recvPack)
	{
		recvPack.Read(out int value);
		recvPack.Read(out uint value2);
		GetItems((ItemSlotType)value)[value2].HandleUpdateItemStrArgsPacket(recvPack);
	}

	public void HandleTreasureCaveAppear()
	{
		m_lastUsedTreasureMapId = 0u;
	}

	public IEnumerator HandleTreasureMapFinish()
	{
		yield return (object)new WaitForSeconds(0.5f);
		if (m_lastUsedTreasureMapId != 0)
		{
			Item item4ItemTypeID = GetItem4ItemTypeID(m_lastUsedTreasureMapId);
			if (item4ItemTypeID != null)
			{
				UseItem(item4ItemTypeID.GetItemSlot());
			}
		}
	}

	public void AutoUseGetGoldenGiftBag(int type, uint slot)
	{
		if (AppGame.Instance.IsAutoControl && GameSetting.Instance.m_PlayerSetting.m_bAutoUseGiftBag_save)
		{
			List<uint> u32Vals = DataManager.GetGlobalValue(global_value_Id.GolednBagSpecial).u32Vals;
			Item item = GetItem((ItemSlotType)type, slot);
			if (u32Vals.Contains(item.GetItemTypeID()))
			{
				UseItem(item.GetItemSlot(), item.GetItemAmount());
			}
		}
	}

	public static void UseItemNoCheck(Item pItem, uint num = 1u, string udata = null)
	{
		GameSession.Instance.SendUseItem((uint)pItem.GetItemSlotType(), pItem.GetItemSlot(), num, udata);
	}

	public static void UseItem(uint slot, uint num = 1u, string udata = null)
	{
		Item item = Hero.Instance.GetItemStorage().GetItem(ItemSlotType.ItemSlotBagType, slot);
		if (BeforeUse(item, num, udata))
		{
			UseItemNoCheck(item, num, udata);
		}
	}

	private static bool BeforeUse(Item pItem, uint num, string udata)
	{
		if (pItem.IsItemClass(ItemClass.LingShi))
		{
			UIMainLayer.Instance.GetFormFromStack(FormType.FORM_TYPE_ROLE_BAG)?.SafeClose();
			UIMainLayer.Instance.PushForm("LingShiInlaidForm");
			return false;
		}
		if (!pItem.CanUse())
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.Item_CantUse);
			return false;
		}
		if (GameState.Instance.IsTianMenZhen() && pItem.IsItemClass(ItemClass.Function, ItemSubClass.Normal1_NonModel) && pItem.GetItemProto().itemLimitMapType != GameState.Instance.MapInfo.type)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.Item_CantUse);
			return false;
		}
		if (pItem.GetItemTypeID() == DBMgr.Instance.tblGlobalValue.GetEntry(384uL).u32Vals[0] && GameState.Instance.MapInfo.type == 14)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.Item_CantUse);
			return false;
		}
		if (GameState.Instance.IsInCopy() && pItem.GetItemTypeID() != DBMgr.Instance.tblGlobalValue.GetEntry(384uL).u32Vals[0] && DBMgr.Instance.tblGlobalValue.GetEntry(384uL).u32Vals.Contains(pItem.GetItemTypeID()))
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.Item_CantUse);
			return false;
		}
		if (Hero.Instance.Level < pItem.GetItemProto().itemReqLevel)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.ItemLevelReq);
			return false;
		}
		if (pItem.GetItemTypeID() == DataManager.GetGlobalValue(global_value_Id.LifeBagItemId).value)
		{
			UIMainLayer.Instance.GetFormFromStack(FormType.FORM_TYPE_ROLE_BAG)?.SafeClose();
			UIMainLayer.Instance.PushForm("ShenghuoCailiaoForm");
			return false;
		}
		if (GameState.Instance.MapInfo.Id == 166 && pItem.IsItemClass(ItemClass.Function, ItemSubClass.Normal1_NonModel) && pItem.GetItemProto().itemLimitMapType != GameState.Instance.MapInfo.type)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.PK_MODE_CHANGE_CAN_NOT);
			return false;
		}
		if (pItem.IsItemClass(ItemClass.JueYao, ItemSubClass.Normal1_NonModel))
		{
			Item equipment = Hero.Instance.GetEquipment(ItemEquipAttachType.Book_1);
			if (equipment == null)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MijiForm_NeedBook);
				return false;
			}
			equipment.GetItemProp().itemRareBookAddition.TryGetValue(4u, out var value);
			if (equipment.GetItemProp().itemRareBookEssentials.Count >= value)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MijiForm_NotEmpty);
				return false;
			}
			if (!Item.IsPassUseLimit(pItem.GetItemProto()))
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MijiForm_CantUse);
				return false;
			}
			MessageManager.Instance.PopMsgBoxWithConfirmCancel(TextMgr.Format(Text4UI.MijiForm_InlayHint, pItem.ItemName, equipment.ItemName) + "\n" + TextMgr.GetText4UI(Text4UI.MijiForm_MijiForm_InlayHint2), delegate
			{
				GameSession.Instance.SendInlayEssentials((uint)pItem.GetItemSlotType(), pItem.GetItemSlot());
			});
			return false;
		}
		return true;
	}

	public bool CheckCanEquip(Item pItem)
	{
		if (pItem != null && pItem.GetItemProto() != null && (pItem.GetItemProto().itemReqCareer == 0 || pItem.GetItemProto().itemReqCareer == (uint)m_pOwner.Career) && pItem.GetItemProto().itemReqLevel <= m_pOwner.Level)
		{
			return true;
		}
		return false;
	}

	public uint GetFreeBagNum()
	{
		uint num = 0u;
		for (uint num2 = 0u; num2 < m_bagCapacity; num2++)
		{
			if (GetBagItem(num2) == null)
			{
				num++;
			}
		}
		return num;
	}

	public uint GetEquipmentQiHunSumLevel()
	{
		return 0u;
	}

	public static bool IsItemClass(ItemPrototype itemProto, ItemClass targetClass)
	{
		if (itemProto == null)
		{
			return false;
		}
		return itemProto.itemClass == (uint)targetClass;
	}

	public static bool IsItemClass(ItemPrototype itemProto, ItemClass targetClass, ItemSubClass targetSubClass)
	{
		if (itemProto == null)
		{
			return false;
		}
		if (itemProto.itemClass == (uint)targetClass)
		{
			return itemProto.itemSubClass == (uint)targetSubClass;
		}
		return false;
	}

	public static bool IsItemClass(Item item, ItemClass targetClass)
	{
		return item?.IsItemClass(targetClass) ?? false;
	}

	public static bool IsItemClass(Item item, ItemClass targetClass, ItemSubClass targetSubClass)
	{
		return item?.IsItemClass(targetClass, targetSubClass) ?? false;
	}
}
