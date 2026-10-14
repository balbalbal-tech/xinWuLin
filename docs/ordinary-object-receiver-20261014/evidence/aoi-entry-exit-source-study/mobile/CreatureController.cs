using System;
using System.Collections;
using System.Collections.Generic;
using CodeShare;
using UnityEngine;

public class CreatureController : UnitController
{
	public Creature m_Creature;

	private GameObject prototGo;

	private bool _lockDirection;

	private GameObject m_sfxobjself;

	public int mCurIndex = -1;

	private GameObject mCurSfx;

	private string[] mTaskSfx = new string[3] { "sfx_ty1004", "sfx_ty1005", "sfx_ty1006" };

	protected override void Awake()
	{
		base.Awake();
	}

	public void LockDirection(Vector3 dir, uint duration)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_lockDirection = true;
		SetDirection(dir, isImmi: true);
		StartCoroutine(UnlockDirection((float)duration / 1000f));
	}

	private IEnumerator UnlockDirection(float duration)
	{
		yield return (object)new WaitForSeconds(duration);
		_lockDirection = false;
	}

	public override void FaceToTarget(GameObject go)
	{
		if (!_lockDirection && !IsDead())
		{
			base.FaceToTarget(go);
		}
	}

	public override void ConfigComponent()
	{
		base.ConfigComponent();
		base.gameObject.layer = LayerMask.NameToLayer("CreatureLayer");
		m_Creature = m_locatable as Creature;
		if (m_Creature != null)
		{
			bool isNpc = m_Creature.IsNeutral();
			CharPrototype proto = m_Creature.GetProto();
			if (proto.charFlags.isShowUIAlways && !m_Creature.IsDead())
			{
				UnitIcon2DManager.Instance.ShowUnitIconByOp(this, 30f);
			}
			LoadResPathId(proto.modelId, isNpc);
			RefreshTaskState();
			SetLogicActive(m_locatable.isActive);
			SetSfxByBorn(proto);
			m_Creature.AddAttrEventHandlerOfObj(this, OnAttrDataChanged);
		}
	}

	private void SetSfxByBorn(CharPrototype pr)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(pr.modelSfx))
		{
			return;
		}
		ParserCache.SfxCfg[] array = ParserCache.Instance.Parse_SfxCfg(pr.modelSfx);
		for (int i = 0; i < array.Length; i++)
		{
			int j = 0;
			for (int num = array[i].sfxNames.Length; j < num; j++)
			{
				loadSFX(array[i].sfxNames[j], array[i].offset, array[i].isNoRotation);
			}
		}
	}

	public override void Update()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.Update();
		if ((Object)(object)m_sfxobjself != (Object)null)
		{
			m_sfxobjself.transform.rotation = base.RotationReal;
		}
	}

	private void loadSFX(string name, Vector3 offset, bool isNoRotate)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AddressableManager.Instance.Instantiate(name, base.gameObject, delegate(GameObject sfxobjself)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			Transform obj = sfxobjself.transform;
			obj.position += offset;
			EffectInstance component = sfxobjself.GetComponent<EffectInstance>();
			if (Object.op_Implicit((Object)(object)component))
			{
				component.m_bLoop = true;
			}
			ParticleSystem[] componentsInChildren = sfxobjself.GetComponentsInChildren<ParticleSystem>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				ParticleSystemRenderer component2 = ((Component)componentsInChildren[i]).GetComponent<ParticleSystemRenderer>();
				if ((Object)(object)component2 != (Object)null)
				{
					((Renderer)component2).sortingLayerName = "modle";
					((Renderer)component2).sortingOrder = 32767;
				}
			}
			if (isNoRotate)
			{
				sfxobjself.transform.rotation = base.RotationReal;
				m_sfxobjself = sfxobjself;
			}
		});
	}

	public void RefreshTaskState()
	{
		int num = -1;
		switch (m_Creature.GetTaskState())
		{
		case TaskState.Daily_Watch:
		case TaskState.Main_Watch:
			num = 0;
			break;
		case TaskState.Daily_Ing:
		case TaskState.Main_Ing:
			num = 1;
			break;
		case TaskState.Main_Finish:
		case TaskState.Daily_Finish:
			num = 2;
			break;
		}
		if (mCurIndex == num)
		{
			return;
		}
		if (Utils.BIT_ISSET(m_Creature.GetProto().charSpecial, 0))
		{
			if ((Object)(object)mCurSfx != (Object)null)
			{
				AddressableManager.Destroy(mCurSfx);
			}
			return;
		}
		mCurIndex = num;
		if ((Object)(object)mCurSfx != (Object)null)
		{
			AddressableManager.Destroy(mCurSfx);
		}
		if (mCurIndex == -1)
		{
			return;
		}
		AddressableManager.Instance.Instantiate(mTaskSfx[num], base.gameObject, delegate(GameObject obj)
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			mCurSfx = obj;
			if (m_Creature.m_spawnId == 18906)
			{
				mCurSfx.transform.localPosition = new Vector3(0f, 0f, 1.6f);
			}
			else
			{
				mCurSfx.transform.localPosition = new Vector3(0f, 1f, 1.1f);
			}
		});
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	public override void LoadComplete(Object obj, LoadFinishedProcessor _customParams)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		prototGo = (GameObject)(object)((obj is GameObject) ? obj : null);
		m_AnimationComponent.ReInit();
		m_AnimationComponent.InitAnimClips();
		if (!m_Creature.IsDead())
		{
			m_AnimationComponent.EnterState(m_AnimationComponent.GetCurState());
		}
		else
		{
			m_AnimationComponent.EnterStateOneframet();
		}
		Tools.WaitOneFarmeDo(delegate
		{
			SetColider(IsDead());
		});
		base.allGOs.Clear();
		FormUtils.CollectGameObjects((GameObject)(object)((obj is GameObject) ? obj : null), base.allGOs);
		LoadCreatureWeapon();
		((GameObject)((obj is GameObject) ? obj : null)).transform.localScale = Vector3.one * m_Creature.GetProto().modelScale;
		base.LoadComplete(obj, _customParams);
	}

	public override void LoadFormPacket(NetPacket recvPacket)
	{
		m_locatable = new Creature();
		m_locatable.ReadFromCreatePacket(recvPacket);
	}

	public override void OnClick()
	{
		Creature creature = GetLocatable<Creature>();
		if (creature.HasFlag(22u, 2u))
		{
			NetPacket netPacket = NetPacket.New(164);
			netPacket.Write(creature.Guid);
			GameSession.Instance.SendAndDropNetPacket(netPacket);
		}
		OnClickFunction();
		base.OnClick();
	}

	private void OnClickFunction()
	{
		Creature creature = GetLocatable<Creature>();
		if (creature.CanInteractive() && !NpcFunctionTools.ClickExcuteNpcQuest(creature) && !NpcMainWindow.RunNpcQuest(creature))
		{
			NpcMainWindow.RunFunc(creature);
		}
		if (creature.IsNPC())
		{
			AudioController.Play("sound_i022");
		}
	}

	public bool ExecuteQuest(QuestLog questLog, int index)
	{
		QuestCondition questCondition = questLog.GetQuestProto().questConditions[index];
		_ = questLog.GetQuestProp().questConditions[index];
		switch ((QuestConditionType)questCondition.conditionType)
		{
		case QuestConditionType.TalkNPC:
		{
			for (int i = 0; i < questLog.GetQuestProto().questConditions.Count; i++)
			{
				QuestCondition questCondition2 = questLog.GetQuestProto().questConditions[i];
				if (questCondition2.conditionType == 1 && questLog.GetQuestProp().questConditions[i].progress != 1 && questCondition2.conditionIds != null)
				{
					DialogueForm.StartQuestDialogue(m_Creature, questCondition2.conditionArgs[1], OnFinished);
					return true;
				}
			}
			return true;
		}
		case QuestConditionType.SubmitItem:
		{
			uint num = (uint)questCondition.conditionNum;
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			foreach (uint conditionId in questCondition.conditionIds)
			{
				if (num == 0)
				{
					break;
				}
				uint itemAmount = Hero.Instance.GetItemStorage().GetItemAmount(conditionId);
				itemAmount = Math.Min(itemAmount, num);
				if (itemAmount != 0)
				{
					num -= itemAmount;
					dictionary.Add(conditionId, itemAmount);
				}
			}
			if (num != 0)
			{
				return false;
			}
			foreach (KeyValuePair<uint, uint> item in dictionary)
			{
				GameSession.Instance.SendSubmitItem(item.Key, item.Value, base.Guid);
			}
			return true;
		}
		default:
			return false;
		}
		void OnFinished()
		{
			if (questLog.IsStatusProcessing())
			{
				GameSession.Instance.SendQuestDialogueFinished(base.Guid, questLog.GetQuestTypeID());
				if (questLog.GetQuestProto().questVerifier.objID == m_Creature.GetQuestConditionId((QuestObjType)questLog.GetQuestProto().questVerifier.objType) && !questLog.IsCoceralQust())
				{
					UIMainLayer.Instance.PushForm("TaskForm", new FormParamter(questLog.GetQuestTypeID(), m_Creature), isRepeat: false, iScheckCanclose: false);
				}
			}
			else if (!questLog.IsCoceralQust())
			{
				UIMainLayer.Instance.PushForm("TaskForm", new FormParamter(questLog.GetQuestTypeID(), m_Creature), isRepeat: false, iScheckCanclose: false);
			}
		}
	}

	private void LoadCreatureWeapon()
	{
		int num = m_Creature.GetS32Value(23u);
		int num2 = m_Creature.GetS32Value(24u);
		if (num == 0 || num2 == 0)
		{
			CharPrototype entry = DBMgr.Instance.tblCharPrototype.GetEntry(m_Creature.GetEntry());
			if (num == 0)
			{
				num = (int)entry.weaponLModelId;
			}
			if (num2 == 0)
			{
				num2 = (int)entry.weaponRModelId;
			}
		}
		if (num != 0)
		{
			LoadWeaponL((uint)num);
		}
		if (num2 != 0)
		{
			LoadWeaponR((uint)num2);
		}
	}

	private void LoadWeaponL(uint weaponId)
	{
		if (base.allGOs.TryGetValue("$zuoshou", out var value))
		{
			string resourceDBPath = DataManager.GetResourceDBPath(weaponId);
			AddressableManager.Instance.Instantiate(resourceDBPath, value.gameObject, delegate(GameObject obj)
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				obj.transform.localPosition = Vector3.zero;
				obj.transform.localRotation = Quaternion.identity;
			});
		}
		else
		{
			Debug.LogErrorFormat("{0} $zuoshou not found.", new object[1] { locatable().Name });
		}
	}

	private void LoadWeaponR(uint weaponId)
	{
		if (base.allGOs.TryGetValue("$youshou", out var value))
		{
			string resourceDBPath = DataManager.GetResourceDBPath(weaponId);
			AddressableManager.Instance.Instantiate(resourceDBPath, value.gameObject, delegate(GameObject obj)
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				obj.transform.localPosition = Vector3.zero;
				obj.transform.localRotation = Quaternion.identity;
			});
		}
		else
		{
			Debug.LogErrorFormat("{0} $youshou not found.", new object[1] { locatable().Name });
		}
	}

	public void SetColider(bool isDeadShow = false)
	{
		if (isDeadShow)
		{
			GameObject val = UnityHelper.Find(base.gameObject, "creaturecollider(Clone)");
			if ((Object)(object)val != (Object)null)
			{
				val.gameObject.SetActive(false);
			}
		}
		if (!((Object)(object)prototGo != (Object)null))
		{
			return;
		}
		GameObject val2 = UnityHelper.Find(prototGo, "Bip001");
		if (!((Object)(object)val2 != (Object)null))
		{
			return;
		}
		if ((Object)(object)val2.gameObject.GetComponent<CapsuleCollider>() == (Object)null)
		{
			CapsuleCollider val3 = val2.gameObject.AddComponent<CapsuleCollider>();
			if ((Object)(object)val3 != (Object)null)
			{
				((Collider)val3).enabled = isDeadShow;
				((Collider)val3).isTrigger = true;
				val3.radius = 0.5f;
				val3.height = 0.5f;
			}
			return;
		}
		Object.DestroyImmediate((Object)(object)val2.gameObject.GetComponent<CapsuleCollider>(), true);
		CapsuleCollider val4 = val2.gameObject.AddComponent<CapsuleCollider>();
		if ((Object)(object)val4 != (Object)null)
		{
			((Collider)val4).enabled = isDeadShow;
			((Collider)val4).isTrigger = true;
			val4.radius = 0.5f;
			val4.height = 0.5f;
		}
	}
}
