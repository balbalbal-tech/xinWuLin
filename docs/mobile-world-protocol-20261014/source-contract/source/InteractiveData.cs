using System.Collections.Generic;
using CodeShare;

public class InteractiveData
{
	public bool m_isInteracting;

	public bool m_isFollower;

	public uint m_actionId;

	public ObjGUID m_otherGuid;

	public uint m_cfgId;

	public ulong m_lastInteractingTime;

	public Dictionary<ItemEquipAttachType, Item> m_equipment;

	public JX_Create_role RoleCreateData { get; private set; }

	public void Load(NetPacket recvPacket)
	{
		ClearData();
		recvPacket.Read(out bool value);
		recvPacket.Read(out m_lastInteractingTime);
		if (value)
		{
			LoadActionShowInfo(recvPacket, uint.MaxValue);
		}
	}

	public void LoadActionShowInfo(NetPacket recvPacket, uint selfid)
	{
		m_isInteracting = true;
		recvPacket.Read(out m_actionId);
		if (selfid != uint.MaxValue)
		{
			m_actionId = selfid;
		}
		recvPacket.Read(out m_isFollower);
		recvPacket.Read(out m_otherGuid);
		recvPacket.Read(out string value);
		TextUnpacker textUnpacker = new TextUnpacker(value);
		textUnpacker.Read(out m_cfgId);
		RoleCreateData = DBMgr.Instance.tblJXCreateRole.GetEntry(m_cfgId);
		m_equipment = GameTools.ReadEquipmentAppearances(textUnpacker);
	}

	public void ClearData()
	{
		m_isInteracting = false;
		m_isFollower = false;
		m_actionId = 0u;
		m_cfgId = 0u;
		m_equipment = null;
		RoleCreateData = null;
		m_otherGuid = ObjGUID.ObjGUID_NULL;
	}
}
