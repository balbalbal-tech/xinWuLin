using System;
using System.Collections.Generic;
using CodeShare;
using UnityEngine;

public class UICharacter3DModel : MonoSimpleAdapter
{
	public UIWidget m_backTarget;

	public float m_DisplayModelHeight;

	public Vector3 modelRotation;

	[SerializeField]
	private bool m_bIsHero;

	public bool m_isShowFootSfx;

	public bool m_bPlayEnterAnim;

	private GameObject m_fashionObj;

	private SetRenderQueue m_SetRenderQueue;

	private bool m_needResetLayer;

	private PanelWithMouse m_PanelWithMouse;

	private FashionComponet m_FashionComponet;

	private AnimationComponent m_AnimationComponent;

	private UIWidget m_Widget;

	private Dictionary<string, float> mCliptime;

	public float widgetSize;

	public bool IsHero
	{
		get
		{
			return m_bIsHero;
		}
		set
		{
			if (m_bIsHero != value)
			{
				m_bIsHero = value;
			}
		}
	}

	private void Awake()
	{
		if ((Object)(object)m_SetRenderQueue == (Object)null)
		{
			m_SetRenderQueue = base.gameObject.AddComponent<SetRenderQueue>();
			m_SetRenderQueue.m_type = SetRenderQueue.RenderType.MESHES_AND_PARTICLES;
			m_SetRenderQueue.Target = m_backTarget;
		}
		if ((Object)(object)m_PanelWithMouse == (Object)null)
		{
			m_PanelWithMouse = base.gameObject.AddComponent<PanelWithMouse>();
			m_PanelWithMouse.target = null;
		}
		m_FashionComponet = MonoSimpleAdapter.New<FashionComponet>(base.gameObject);
		m_FashionComponet.ConfigureComponent(null);
		m_FashionComponet.m_CallbackAll = OnLoadComplete;
		m_AnimationComponent = MonoSimpleAdapter.New<AnimationComponent>(base.gameObject);
		m_AnimationComponent.ConfigComponent(null, m_FashionComponet.MeshParent);
	}

	public void LoadAnim(string[] strs, Action cb)
	{
		foreach (string text in strs)
		{
			AnimationClip val = m_AnimationComponent.AddClip(text);
			if (mCliptime.ContainsKey(text))
			{
				mCliptime[text] = val.length;
			}
			else
			{
				mCliptime.Add(text, val.length);
			}
		}
		cb?.Invoke();
	}

	public void PlayAnim(string str, string resetAnim = "")
	{
		StopAllCoroutines();
		if (!mCliptime.TryGetValue(str, out var value))
		{
			return;
		}
		StopAllCoroutines();
		m_AnimationComponent.PlayAnim(str, (WrapMode)1);
		if (resetAnim != string.Empty)
		{
			Invoke(delegate
			{
				m_AnimationComponent.PlayAnim(resetAnim, (WrapMode)1);
			}, value);
		}
	}

	public void LoadModle(UIWidget backTarget, uint cfgId, string ipcEffectItems)
	{
		m_SetRenderQueue.Target = backTarget;
		List<uint> list = new List<uint>();
		if (ipcEffectItems != null && ipcEffectItems != "" && ipcEffectItems != string.Empty)
		{
			string[] array = ipcEffectItems.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2.Length == 2)
				{
					list.Add(uint.Parse(array2[0]));
					list.Add(uint.Parse(array2[1]));
				}
			}
		}
		int num = 1;
		JX_Create_role entry = DBMgr.Instance.tblJXCreateRole.GetEntry(cfgId);
		int num2 = list.IndexOf(17u);
		if (num2 == -1)
		{
			num2 = list.IndexOf(0u);
		}
		if (num2 != -1)
		{
			m_FashionComponet.SetModlePart(ModleParts.Hair, Item.GetItemModelID(list[num2 + 1]));
		}
		else
		{
			m_FashionComponet.SetModlePart(ModleParts.Hair, entry.modHr[num]);
			m_FashionComponet.SetModlePart(ModleParts.Face, entry.modHd[num]);
		}
		num2 = list.IndexOf(19u);
		if (num2 == -1)
		{
			num2 = list.IndexOf(2u);
		}
		m_FashionComponet.SetModlePart(ModleParts.Upper_Body, (num2 != -1) ? Item.GetItemModelID(list[num2 + 1]) : entry.modBd[num]);
		num2 = list.IndexOf(21u);
		if (num2 == -1)
		{
			num2 = list.IndexOf(4u);
		}
		m_FashionComponet.SetModlePart(ModleParts.Lower_Body, (num2 != -1) ? Item.GetItemModelID(list[num2 + 1]) : entry.modLe[num]);
		LoadModleParts(entry, num);
	}

	public void LoadModle(UIWidget backTarget, uint cfgId, uint helmModle, uint armorModle, uint trousersModle, uint helmPendant, uint armorPendant, uint trousersPendant, Item wp = null)
	{
		m_SetRenderQueue.Target = backTarget;
		int num = 1;
		JX_Create_role entry = DBMgr.Instance.tblJXCreateRole.GetEntry(cfgId);
		if (helmModle != 0)
		{
			m_FashionComponet.SetModlePart(ModleParts.Hair, helmModle);
		}
		else
		{
			m_FashionComponet.SetModlePart(ModleParts.Hair, entry.modHr[num]);
			m_FashionComponet.SetModlePart(ModleParts.Face, entry.modHd[num]);
		}
		m_FashionComponet.SetModlePart(ModleParts.Upper_Body, (armorModle != 0) ? armorModle : entry.modBd[num]);
		m_FashionComponet.SetModlePart(ModleParts.Lower_Body, (trousersModle != 0) ? trousersModle : entry.modLe[num]);
		m_FashionComponet.SetModlePart(ModleParts.HelmPendant, helmPendant);
		m_FashionComponet.SetModlePart(ModleParts.ArmorPendant, armorPendant);
		m_FashionComponet.SetModlePart(ModleParts.RTrousersPendant, trousersPendant);
		m_FashionComponet.SetModlePart(ModleParts.LTrousersPendant, trousersPendant);
		if (wp != null)
		{
			uint loadID = 0u;
			uint loadID2 = 0u;
			ItemEquipPrototype equipProto = wp.GetEquipProto();
			if (equipProto.handType == 1)
			{
				loadID2 = wp.GetItemModelID();
			}
			else if (equipProto.handType == 2)
			{
				loadID = wp.GetItemModelID();
			}
			else if (equipProto.handType == 3)
			{
				loadID2 = (loadID = wp.GetItemModelID());
			}
			m_FashionComponet.SetModlePart(ModleParts.NeedMerge, loadID);
			m_FashionComponet.SetModlePart(ModleParts.Lweapon, loadID2);
			int weaponType = (int)wp.Get3rdClass();
			LoadModleParts(entry, 3, weaponType);
		}
		else
		{
			LoadModleParts(entry, num);
		}
	}

	public void LoadModle(UIWidget backTarget, uint cfgId)
	{
		m_SetRenderQueue.Target = backTarget;
		LoadBaseParts(DBMgr.Instance.tblJXCreateRole.GetEntry(cfgId), 1);
	}

	public void LoadModle(UIWidget backTarget, int menpai, int liupai, int tixing)
	{
		m_SetRenderQueue.Target = backTarget;
		JX_Create_role entry = DBMgr.Instance.tblJXCreateRole.GetEntry((ulong)(menpai * 1000 + liupai * 10 + tixing));
		m_FashionComponet.SetModlePart(ModleParts.Lweapon, entry.modWeapon[0]);
		m_FashionComponet.SetModlePart(ModleParts.NeedMerge, entry.modWeapon[1]);
		m_FashionComponet.SetModlePart(ModleParts.Mount, (entry.sectId == 2) ? 2001u : 0u);
		m_FashionComponet.mMergeTexture = false;
		m_needResetLayer = entry.sectId == 2;
		LoadBaseParts(entry, 0);
	}

	private void LoadBaseParts(JX_Create_role createRoleData, int index)
	{
		m_FashionComponet.SetModlePart(ModleParts.Hair, createRoleData.modHr[index]);
		m_FashionComponet.SetModlePart(ModleParts.Face, createRoleData.modHd[index]);
		m_FashionComponet.SetModlePart(ModleParts.Upper_Body, createRoleData.modBd[index]);
		m_FashionComponet.SetModlePart(ModleParts.Lower_Body, createRoleData.modLe[index]);
		LoadModleParts(createRoleData, index);
	}

	private void LoadModleParts(JX_Create_role cfg, int idx, int weaponType = 0)
	{
		m_FashionComponet.SetBodyType((BodyType)cfg.sizeId);
		FashionComponet fashionComponet = m_FashionComponet;
		fashionComponet.m_CallbackAll = (FashionComponet.LoadFinishedCallback)Delegate.Combine(fashionComponet.m_CallbackAll, (FashionComponet.LoadFinishedCallback)delegate
		{
			if (idx == 0)
			{
				LoadAnim(cfg.actionId1.ToArray(), delegate
				{
					PlayAnim(cfg.actionId1[0], cfg.actionId1[1]);
				});
			}
			else if (idx == 3)
			{
				basic_actions entry = DBMgr.Instance.tblBasicActions.GetEntry((ulong)(cfg.sizeId * 10000 + weaponType * 100));
				string[] arr = new string[1] { entry.name };
				LoadAnim(arr, delegate
				{
					PlayAnim(arr[0]);
				});
			}
			else
			{
				LoadAnim(cfg.actionId2.ToArray(), delegate
				{
					PlayAnim(cfg.actionId2[0], cfg.actionId2[1]);
				});
			}
			m_AnimationComponent.PlayMountAnim(STATE_ID.Normal_Stand);
		});
		m_FashionComponet.LoadModleParts();
	}

	private void OnLoadComplete()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		m_fashionObj = m_FashionComponet.MeshParent;
		m_PanelWithMouse.target = m_fashionObj.transform;
		m_AnimationComponent.ReInit();
		m_AnimationComponent.BreakPrimAnm();
		ResetLayer(LayerMask.NameToLayer(m_needResetLayer ? "ModelLayer" : "GUILayer"));
		base.transform.localEulerAngles = modelRotation;
		m_fashionObj.transform.localScale = Vector3.one * widgetSize / m_DisplayModelHeight;
		m_FashionComponet.m_CallbackAll = OnLoadComplete;
		Tools.DelayToInvokeDo(delegate
		{
			if (!m_needResetLayer)
			{
				ResetModelObj();
			}
		}, 0.2f);
	}

	private void ResetModelObj()
	{
		if (!((Object)(object)m_fashionObj == (Object)null) && (Object)(object)m_SetRenderQueue != (Object)null)
		{
			m_SetRenderQueue.RefreahLayer();
			m_SetRenderQueue.RefreshRenderQueue();
		}
	}

	private void ResetLayer(int layer)
	{
		NGUITools.SetLayer(m_FashionComponet.gameObject, layer);
	}

	public UICharacter3DModel()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		m_DisplayModelHeight = 1f;
		modelRotation = new Vector3(0f, 180f, 0f);
		mCliptime = new Dictionary<string, float>();
		widgetSize = 540f;
		base._002Ector();
	}
}
