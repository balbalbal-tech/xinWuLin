using UnityEngine;

public class Locatable : ObjectProperty
{
	protected string m_NM = "Unknown";

	public Vector3 m_netPosition;

	public Vector3 m_netDirection;

	public uint m_modelId;

	public Vector3 BossDeadPos;

	public uint DropItemCount;

	public bool isActive = true;

	public float? m_lastLifeTime;

	public float m_spawnTime;

	public ObjGUID m_masterGuid;

	public string m_masterName;

	public ObjGUID m_attachGuid;

	public string m_attachNode;

	public ObjGUID Guid { get; set; }

	public string Name
	{
		get
		{
			return m_NM;
		}
		set
		{
			m_NM = value;
		}
	}

	public LocatableController controller()
	{
		return AppGame.Instance.GetLocatableController(Guid);
	}

	public T GetController<T>() where T : LocatableController
	{
		return AppGame.Instance.GetController<T>(Guid);
	}

	public Locatable(ObjectDef.OBJECT_TYPE objType)
		: base(objType)
	{
	}

	public override void ReadFromCreatePacket(NetPacket recvPacket)
	{
		base.ReadFromCreatePacket(recvPacket);
		recvPacket.Read(out InstGUID _);
		recvPacket.Read(out m_netPosition);
		recvPacket.Read(out m_netDirection);
		recvPacket.Read(out m_modelId);
		recvPacket.Read(out uint value);
		recvPacket.Read(out int value2);
		recvPacket.Read(out m_masterGuid);
		if (m_masterGuid != ObjGUID.ObjGUID_NULL)
		{
			recvPacket.Read(out m_masterName);
		}
		recvPacket.Read(out m_attachGuid);
		if (m_attachGuid != ObjGUID.ObjGUID_NULL)
		{
			recvPacket.Read(out m_attachNode);
		}
		m_spawnTime = Time.realtimeSinceStartup - (float)value / 1000f;
		if (value2 != -1)
		{
			m_lastLifeTime = m_spawnTime + (float)value2 / 1000f;
		}
	}

	public virtual void ReName(string name)
	{
		m_NM = name;
	}

	public uint GetQuestConditionId(QuestObjType objType)
	{
		switch (objType)
		{
		case QuestObjType.NPC:
			if (!IsType(ObjectDef.OBJECT_TYPE.TYPE_CREATURE))
			{
				return 0u;
			}
			return (this as Creature).GetSpawnId();
		case QuestObjType.SObj:
			if (!IsType(ObjectDef.OBJECT_TYPE.TYPE_STATICOBJECT))
			{
				return 0u;
			}
			return (this as StaticObject).GetSpawnId();
		case QuestObjType.NPCPt:
			if (!IsType(ObjectDef.OBJECT_TYPE.TYPE_CREATURE))
			{
				return 0u;
			}
			return (this as Creature).GetEntry();
		case QuestObjType.SObjPt:
			if (!IsType(ObjectDef.OBJECT_TYPE.TYPE_STATICOBJECT))
			{
				return 0u;
			}
			return (this as StaticObject).GetEntry();
		default:
			return 0u;
		}
	}

	public Vector3 GetNetPosition4Ground()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Vector3 netPosition = m_netPosition;
		netPosition.y++;
		RaycastHit val = default(RaycastHit);
		if (Physics.Raycast(netPosition, Vector3.down, ref val, 10f, SceneProxyManager.GetGroundLayerMask()))
		{
			return ((RaycastHit)(ref val)).point;
		}
		return m_netPosition;
	}

	public Vector3 GetNetPosition()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return m_netPosition;
	}

	public Vector3 GetNetDirection()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return m_netDirection;
	}

	public void SetNetPosition(Vector3 pos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		m_netPosition = pos;
	}

	public void SetNetDirection(Vector3 dir)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		m_netDirection = ((Vector3)(ref dir)).normalized;
	}

	public void RelocateNetTransform(Vector3 pos, Vector3 dir)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		m_netPosition = pos;
		m_netDirection = dir;
	}

	public void ApplyNetDeltaPosition(Vector3 deltaPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		m_netPosition += deltaPos;
	}
}
