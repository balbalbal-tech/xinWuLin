using System;
using UnityEngine;

public class StaticObjectController : LocatableController
{
	private long playerEffectId;

	private bool IsPlayEfx;

	private uint UpdateTime;

	private uint UpdateIntervalTime = 2u;

	private uint mDropItemId;

	public override void ConfigComponent()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		base.ConfigComponent();
		mDropItemId = 0u;
		base.gameObject.tag = "NPC";
		base.gameObject.layer = LayerMask.NameToLayer("NpcLayer");
		LoadModle();
		StaticObject staticObject = GetLocatable<StaticObject>();
		SetLogicActive(staticObject.isActive);
		if (staticObject.GetProto().sobjFlags.isShowUIAlways)
		{
			UnitIcon2DManager.Instance.ShowUnitIconByOp(this, 30f);
		}
		RefreshLootPrizes(staticObject.GetLootPrizesId());
		uint modelId = staticObject.GetProto().modelId;
		if (modelId != 0)
		{
			float defaultScale = DBMgr.Instance.tblResourceModel.GetEntry(modelId).defaultScale;
			defaultScale = ((defaultScale != 0f) ? defaultScale : 1f);
			base.gameObject.transform.localScale = new Vector3(defaultScale, defaultScale, defaultScale);
		}
	}

	public void LoadModle()
	{
		uint modelId = GetLocatable<StaticObject>().GetProto().modelId;
		if (modelId != 0)
		{
			LoadResPathId(modelId, isNpc: false, isAddShadow: false);
		}
	}

	public void RefreshLootPrizes(uint lootPrizes2ItemTypeID)
	{
		if (lootPrizes2ItemTypeID != 0)
		{
			mDropItemId = lootPrizes2ItemTypeID;
			if (mDropItemId < 100)
			{
				mDropItemId = DataManager.GetChequeItemTypeID((ChequeType)mDropItemId);
			}
			ItemPrototype itemPrototype = DataManager.GetItemPrototype(mDropItemId);
			if (itemPrototype != null)
			{
				LoadResPathId(itemPrototype.itemLootModelId, isNpc: false, isAddShadow: false);
			}
			else if (!AppGame.Instance.m_StaticDir.ContainsKey(base.Guid))
			{
				AppGame.Instance.m_StaticDir.Add(base.Guid, this);
			}
		}
	}

	protected override void Start()
	{
		base.Start();
		Hero.Instance.AddAttrEventHandlerOfObj(this, MyOnAttrDataChanged);
		MPEventManager.Instance.AddEventHandlerOfObj(this, OnMPEventHandler);
		RefreshInteractiveState();
	}

	protected override void OnDestroy()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.OnMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.OnMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		Hero instance2 = Hero.Instance;
		instance2.onAttrDataChanged = (ObjectProperty.OnAttrDataChanged)Delegate.Remove(instance2.onAttrDataChanged, new ObjectProperty.OnAttrDataChanged(MyOnAttrDataChanged));
		if (playerEffectId != 0L)
		{
			EffectManager.Instance.RemoveEffect(playerEffectId);
			playerEffectId = 0L;
		}
		base.OnDestroy();
	}

	public override void OnClick()
	{
		if (mDropItemId != 0)
		{
			GameSession.Instance.SendPickupItem(GetLocatable<StaticObject>().Guid);
			if (GetLocatable<StaticObject>() != null)
			{
				inst_item_prop itemProp = GetLocatable<StaticObject>().GetItemProp();
				if (itemProp != null)
				{
					Item.FakeFromItemProp(itemProp, out var _);
				}
			}
		}
		else if (CanTouch() && Hero.Instance.CanSyncPosition2Server())
		{
			GameSession.Instance.SendObjectInteractive(GetLocatable<StaticObject>().Guid);
		}
	}

	public override void LoadComplete(Object obj, LoadFinishedProcessor _customParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		base.LoadComplete(obj, _customParams);
		int num = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("RefractLayer"));
		RaycastHit val = default(RaycastHit);
		if (Physics.Raycast(new Ray(base.PositionReal + new Vector3(0f, 1f, 0f) * 2.5f, new Vector3(0f, -1f, 0f)), ref val, float.PositiveInfinity, num))
		{
			base.PositionReal = ((RaycastHit)(ref val)).point;
		}
		StaticObject staticObject = GetLocatable<StaticObject>();
		Object obj2 = ((obj is GameObject) ? obj : null);
		Vector3 localScale = ((GameObject)obj2).transform.localScale;
		((GameObject)obj2).transform.localScale = localScale * staticObject.GetProto().modelScale;
		if (mDropItemId != 0 && !AppGame.Instance.m_StaticDir.ContainsKey(base.Guid))
		{
			AppGame.Instance.m_StaticDir.Add(base.Guid, this);
		}
	}

	protected override bool CanTouch()
	{
		if (GetLocatable<StaticObject>().GetProto().triggerSpellID == 0)
		{
			return false;
		}
		return true;
	}

	public void SetState(StaticObject.MINE_STATE state)
	{
	}

	private void RefreshInteractiveState()
	{
		if (CanTouch())
		{
			ShowSelf(m_bShowSelfMesh);
			return;
		}
		if (playerEffectId != 0L)
		{
			EffectManager.Instance.RemoveEffect(playerEffectId);
			playerEffectId = 0L;
		}
		ShowMiniIcon();
	}

	protected void OnMPEventHandler(MPEventArgs args)
	{
		MPETypes type = args.Type;
		if (type == MPETypes.QUEST_ADD_OBJECTIVE && GetLocatable<StaticObject>().GetEntry() == (uint)args.UID)
		{
			RefreshInteractiveState();
		}
		else if (type == MPETypes.QUEST_REMOVE_OBJECTIVE && GetLocatable<StaticObject>().GetEntry() == (uint)args.UID)
		{
			RefreshInteractiveState();
		}
	}

	private void MyOnAttrDataChanged(uint attrId)
	{
		if (attrId == 4)
		{
			RefreshInteractiveState();
		}
	}

	public override void Update()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		base.Update();
		if (Hero.Instance != null && GetLocatable<StaticObject>() != null && (Object)(object)m_MeshObject != (Object)null && GetLocatable<StaticObject>().GetDropItemData() != null)
		{
			m_MeshObject.transform.Rotate(Vector3.up, 45f * Time.deltaTime, (Space)1);
		}
		if (Hero.Instance == null || AppTime.Instance.RealServerTime - UpdateTime < UpdateIntervalTime)
		{
			return;
		}
		UpdateTime = (uint)AppTime.Instance.RealServerTime;
		Vector3 val;
		if (IsPlayEfx)
		{
			val = base.transform.position - Hero.Instance.Controller.transform.position;
			if (((Vector3)(ref val)).sqrMagnitude >= 100f)
			{
				IsPlayEfx = false;
			}
			if (!IsPlayEfx && playerEffectId != 0L)
			{
				EffectManager.Instance.RemoveEffect(playerEffectId);
				playerEffectId = 0L;
			}
		}
		else if (CanTouch())
		{
			val = base.transform.position - Hero.Instance.Controller.transform.position;
			if (((Vector3)(ref val)).sqrMagnitude < 100f)
			{
				IsPlayEfx = true;
			}
		}
	}

	public override void LoadFormPacket(NetPacket recvPacket)
	{
		m_locatable = new StaticObject();
		m_locatable.ReadFromCreatePacket(recvPacket);
	}

	public uint GetDropItemId()
	{
		return mDropItemId;
	}
}
