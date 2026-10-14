using System;

public class Player : Unit
{
	public uint m_guildId;

	public string m_guildName;

	public sbyte m_guildTitle;

	public string m_guildNickName;

	public readonly Item[] m_allEquipItems = new Item[42];

	public string Slogan;

	public uint CfgId;

	public uint m_euqipTitleId;

	public bool m_isTitleUsedNickName;

	public string m_titleNickName;

	public bool isOffLine;

	public int ShapeShiftId;

	public NetworkTransform m_lastNps = new NetworkTransform();

	public InteractiveData m_interactiveData = new InteractiveData();

	public JX_Create_role RoleCreateData { get; private set; }

	public int m_vipLv => GetS32Value(28u);

	public ulong m_Fighting => (uint)GetS64Value(26u);

	public ulong OfficialCareerScore => (ulong)GetS64Value(ObjectDef.S64CURRENCY(ObjectDef.CHEQUE2CURRENCY(ChequeType.OfficialCareerScore)));

	public PlayerSect Sect => (PlayerSect)GetS32Value(24u);

	public PlayerCareer Career => (PlayerCareer)GetS32Value(25u);

	public PlayerGender Gender => (PlayerGender)GetS32Value(26u);

	public BodyType BodyType => (BodyType)RoleCreateData.sizeId;

	public long QiHaiLevel => GetS64Value(79u);

	public int MountID => GetS32Value(32u);

	public long Exp => GetS64Value(22u);

	public Player(ObjectDef.OBJECT_TYPE objType = ObjectDef.OBJECT_TYPE.TYPE_PLAYER)
		: base(objType)
	{
	}

	public override void ReadFromCreatePacket(NetPacket recvPacket)
	{
		base.ReadFromCreatePacket(recvPacket);
		recvPacket.Read(out Slogan);
		recvPacket.Read(out m_NM);
		recvPacket.Read(out CfgId);
		RoleCreateData = DBMgr.Instance.tblJXCreateRole.GetEntry(CfgId);
		recvPacket.Read(out m_guildId);
		recvPacket.Read(out m_guildName);
		recvPacket.Read(out m_guildTitle);
		recvPacket.Read(out m_guildNickName);
		recvPacket.Read(out bool value);
		if (value)
		{
			GetPathMoveComponent().StartMoveFromNavPath4Player(recvPacket);
		}
		LoadAllEquipItems(recvPacket);
		m_interactiveData.Load(recvPacket);
		recvPacket.Read(out m_euqipTitleId);
		recvPacket.Read(out m_isTitleUsedNickName);
		m_titleNickName = string.Empty;
		if (m_isTitleUsedNickName)
		{
			recvPacket.Read(out m_titleNickName);
		}
	}

	public void LoadAllEquipItems(NetPacket recvPacket)
	{
		Array.Clear(m_allEquipItems, 0, m_allEquipItems.Length);
		recvPacket.Read(out ushort value);
		for (ushort num = 0; num < value; num++)
		{
			recvPacket.Read(out uint value2);
			inst_item_prop obj = new inst_item_prop();
			obj.Load(recvPacket);
			Item.FakeFromItemProp(obj, out var pItem);
			pItem.SetItemSlot(ItemSlotType.ItemSlotEquipType, value2);
			m_allEquipItems[value2] = pItem;
		}
	}

	public Item GetEquipment(ItemEquipAttachType attachType)
	{
		if ((int)attachType >= m_allEquipItems.Length)
		{
			return null;
		}
		if (this is Hero)
		{
			return Hero.Instance.GetItemStorage().GetItem(ItemSlotType.ItemSlotEquipType, (uint)(attachType - 1));
		}
		return m_allEquipItems[(int)(attachType - 1)];
	}

	public ItemDef.EquipWeaponType GetCurWeaponType()
	{
		return GetEquipment(ItemEquipAttachType.Weapon)?.GetItemWeaponType() ?? ItemDef.EquipWeaponType.none;
	}

	public string GetTitleStr()
	{
		if (m_isTitleUsedNickName)
		{
			return m_titleNickName;
		}
		int s32Value = GetS32Value(27u);
		if (s32Value != 0)
		{
			return TextMgr.GetText((uint)s32Value);
		}
		return TextMgr.GetItemTitleName(m_euqipTitleId);
	}

	public virtual void Reset()
	{
	}

	public bool IsInGuild()
	{
		return m_guildId != 0;
	}

	public ulong GetGuildGuid()
	{
		if (m_guildId == 0)
		{
			return 0uL;
		}
		return ((ulong)base.Guid.SID << 32) + m_guildId;
	}

	public string GetGuildNickName()
	{
		if (string.IsNullOrEmpty(m_guildNickName))
		{
			return TextMgr.GetGuildTitleName((GUILD_TITLE)m_guildTitle);
		}
		return m_guildNickName;
	}

	public long GetCheque(uint chequeType)
	{
		return GetCheque((ChequeType)chequeType);
	}

	public long GetCheque(ChequeType chequeType)
	{
		return GetMoney((uint)ObjectDef.CHEQUE2CURRENCY(chequeType));
	}

	public long GetMoney(uint moneyType)
	{
		return GetMoney((CurrencyType)moneyType);
	}

	public long GetMoney(CurrencyType moneyType)
	{
		return GetS64Value(ObjectDef.S64CURRENCY(moneyType));
	}

	public bool GetIsMoneyEnough(ChequeType moneyType, long targetCount)
	{
		return GetCheque(moneyType) >= targetCount;
	}
}
