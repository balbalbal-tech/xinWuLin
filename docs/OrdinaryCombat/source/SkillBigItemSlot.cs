using CodeMain;
using CodeShare;
using UnityEngine;

public class SkillBigItemSlot : CodeShare.UIItemSlot
{
	public UISprite mIcon;

	public GameObject mGrey;

	public UISprite m_SpellCD;

	public UILabel m_CDTime;

	public GameObject m_add;

	public UILabel m_level;

	private SkillGroupSlotData slotData;

	private SpellPrototype spellPro;

	public Vector3 startpos;

	public TweenPosition tp;

	public TweenAlpha ta;

	public SpellJoyStick m_SpellJoyStick;

	private CodeShare.SfxUILoader sfxBtnObj;

	public CodeMain.SfxUILoader sfxBtnUILoader;

	public override void InitComponent(GameObject obj)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		base.InitComponent(obj);
		mIcon = UnityUtils.GetGameObjectInDescendants(obj, "$Icon").GetComponent<UISprite>();
		mGrey = UnityUtils.GetGameObjectInDescendants(obj, "BackGround");
		sfxBtnUILoader = UnityUtils.GetGameObjectInDescendants(obj, "$OnClicksfx").GetComponent<CodeMain.SfxUILoader>();
		startpos = base.gameObject.transform.localPosition;
		tp = base.gameObject.GetComponent<TweenPosition>();
		if ((Object)(object)tp != (Object)null)
		{
			tp.SetOnFinished(delegate
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				base.gameObject.transform.localPosition = startpos;
			});
		}
		ta = base.gameObject.GetComponent<TweenAlpha>();
		if ((Object)(object)ta != (Object)null)
		{
			ta.SetOnFinished(delegate
			{
				ta.ResetToBeginning();
			});
		}
	}

	public void BeginTween(float x, float y)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)tp != (Object)null)
		{
			Vector3 pos = default(Vector3);
			((Vector3)(ref pos))._002Ector(x, y, base.gameObject.transform.localPosition.z);
			TweenPosition.Begin(((Component)tp).gameObject, 0.07f, pos);
		}
		if ((Object)(object)ta != (Object)null)
		{
			ta.PlayForward();
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		int index = -1;
		slotData = GetItemData<SkillGroupSlotData>();
		if (slotData != null && (slotData.spellId != 0 || slotData.pItemProto != null))
		{
			if ((Object)(object)mGrey != (Object)null)
			{
				AppGame.SetActiveSafe(mGrey, !slotData.canCast);
			}
			if (!((Component)mIcon).gameObject.activeSelf)
			{
				((Component)mIcon).gameObject.SetActive(true);
			}
			spellPro = SpellMgr.Instance.GetSpellPrototype(slotData.spellId);
			if (spellPro != null)
			{
				((Behaviour)mIcon).enabled = true;
				uint num = spellPro.siInfo.spellIconId;
				if (slotData.slot == 0)
				{
					num = ((GameState.Instance.MapInfo.type == 6) ? SpellMgr.Instance.GetSpellPrototype(11426u).siInfo.spellIconId : ((GameState.Instance.MapInfo.type == 9) ? spellPro.siInfo.spellIconId : ((Hero.Instance.Controller.GetWeapon() == null) ? SpellMgr.Instance.GetSpellPrototype(Hero.Instance.RoleCreateData.actionId4[0]).siInfo.spellIconId : SpellMgr.Instance.GetSpellPrototype(Hero.Instance.RoleCreateData.actionId5[0]).siInfo.spellIconId)));
				}
				if ((Object)(object)m_level != (Object)null)
				{
					m_level.text = slotData.spellLevel.ToString();
				}
				DataManager.GetIconPath(num, mIcon);
				if (DBMgr.Instance.tblResourceTexture.GetEntry(num, out var value))
				{
					((Component)mIcon).GetComponent<UIButton>().normalSprite = value.strFile;
					((Component)mIcon).GetComponent<UIButton>().pressedSprite = value.strFile;
				}
				if (nIndex != 0)
				{
					mIcon.width = 100;
					mIcon.height = 100;
				}
				if (spellPro.siInfo.spellFlags.isTargetNullable)
				{
					index = nIndex;
				}
			}
			else if (slotData.pItemProto != null)
			{
				uint itemTypeID = slotData.pItemProto.itemTypeID;
				uint itemAmount = Hero.Instance.GetItemStorage().GetItemAmount(itemTypeID);
				if (slotData.pItemProto.itemClass == 1 && slotData.pItemProto.itemFlags.canUse && slotData.pItemProto.itemFlags.isShortcutField)
				{
					itemAmount = Hero.Instance.GetItemStorage().GetItemAmount(itemTypeID, 1u);
				}
				m_level.text = StringBuilderManager.Concat("x", itemAmount.ToString());
				((Behaviour)mIcon).enabled = true;
				uint itemIconId = slotData.pItemProto.itemIconId;
				DataManager.GetIconPath(itemIconId, mIcon);
				if (DBMgr.Instance.tblResourceTexture.GetEntry(itemIconId, out var value2))
				{
					((Component)mIcon).GetComponent<UIButton>().normalSprite = value2.strFile;
					((Component)mIcon).GetComponent<UIButton>().pressedSprite = value2.strFile;
				}
				if (nIndex != 0 || slotData.slot != 0)
				{
					mIcon.width = 100;
					mIcon.height = 100;
				}
			}
			else
			{
				InitSetIconSize();
			}
		}
		else
		{
			InitSetIconSize();
			((Behaviour)mIcon).enabled = false;
		}
		UIButton component = base.gameObject.GetComponent<UIButton>();
		if (!MainWindow.Instance.mTargetState)
		{
			if ((Object)(object)component != (Object)null)
			{
				component.isEnabled = false;
			}
			SpellJoyStick spellJoyStick = m_SpellJoyStick;
			if (spellJoyStick != null)
			{
				((Component)spellJoyStick).gameObject.SetActive(true);
			}
			m_SpellJoyStick?.SetSpellIndex(index, spellPro);
		}
		else
		{
			if ((Object)(object)component != (Object)null)
			{
				component.isEnabled = true;
			}
			SpellJoyStick spellJoyStick2 = m_SpellJoyStick;
			if (spellJoyStick2 != null)
			{
				((Component)spellJoyStick2).gameObject.SetActive(false);
			}
		}
	}

	private void InitSetIconSize()
	{
		if ((Object)(object)m_level != (Object)null)
		{
			m_level.text = string.Empty;
		}
		if (nIndex != 0)
		{
			((Component)mIcon).gameObject.SetActive(false);
			mIcon.width = 46;
			mIcon.height = 46;
		}
	}

	private void OnClick_Icon()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxBtnUILoader).gameObject.SetActive(true);
		if (sfxBtnObj == null)
		{
			if (nIndex == 0 && slotData.slot == 0)
			{
				sfxBtnObj = new CodeShare.SfxUILoader(sfxBtnUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(350f, 350f, 350f), null, sfxBtnUILoader.Target);
			}
			else
			{
				sfxBtnObj = new CodeShare.SfxUILoader(sfxBtnUILoader, "sfx_ui_dianjiyuan_huang", new Vector3(175f, 175f, 175f), null, sfxBtnUILoader.Target);
			}
		}
		else if (nIndex == 0 && slotData.slot == 0)
		{
			sfxBtnObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		else
		{
			sfxBtnObj.SetSfxName("sfx_ui_dianjiyuan_huang");
		}
		OnClickItem();
	}

	public override void Update()
	{
		base.Update();
		_ = (Object)(object)m_add != (Object)null;
		if (CoolDownMgr.Instance == null)
		{
			return;
		}
		if (slotData == null)
		{
			m_SpellCD.fillAmount = 0f;
			m_CDTime.text = string.Empty;
			return;
		}
		bool coolDownSpell = CoolDownMgr.Instance.GetCoolDownSpell(slotData.spellId, out var pCoolDown);
		if (!coolDownSpell && slotData.pItemProto != null)
		{
			coolDownSpell = CoolDownMgr.Instance.GetCoolDownSpell(slotData.pItemProto.itemSpellId, out pCoolDown);
		}
		if (coolDownSpell)
		{
			if ((Object)(object)m_SpellCD != (Object)null)
			{
				if (pCoolDown.CanCast())
				{
					m_SpellCD.fillAmount = 0f;
					m_CDTime.text = string.Empty;
				}
				else
				{
					m_SpellCD.fillAmount = (float)pCoolDown.GetRemainder() / (float)((int)pCoolDown.RecoveryTime + pCoolDown.CDTime);
					m_CDTime.text = (pCoolDown.GetRemainder() / 1000 + "." + pCoolDown.GetRemainder() % 1000 / 100).ToString();
				}
			}
		}
		else if ((Object)(object)m_SpellCD != (Object)null)
		{
			m_SpellCD.fillAmount = 0f;
		}
		if (m_SpellCD.fillAmount == 0f)
		{
			m_CDTime.text = string.Empty;
		}
	}
}
