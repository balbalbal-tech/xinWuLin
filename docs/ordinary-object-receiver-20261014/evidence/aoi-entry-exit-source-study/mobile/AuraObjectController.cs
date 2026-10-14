using UnityEngine;

public class AuraObjectController : LocatableController
{
	private SpellEffect m_spellEffect;

	public override void ConfigComponent()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		base.ConfigComponent();
		PlayEffect();
		AuraObject auraObject = GetLocatable<AuraObject>();
		if (auraObject.IsTrap() && IsTrapVisible() == -1)
		{
			base.gameObject.SetActive(false);
		}
		if (auraObject.IsGear())
		{
			GameObject obj = Object.Instantiate<GameObject>(AppGame.Instance.mCreaturecollider);
			obj.gameObject.layer = LayerMask.NameToLayer("CreatureLayer");
			obj.transform.SetParent(base.transform);
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
		}
	}

	public override void LoadFormPacket(NetPacket recvPacket)
	{
		m_locatable = new AuraObject();
		m_locatable.ReadFromCreatePacket(recvPacket);
	}

	public void PlayEffect()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		AuraObject auraObject = GetLocatable<AuraObject>();
		SpellLevelEffectInfo proto = auraObject.GetProto();
		if (proto.spellEffectSfx != null)
		{
			if (auraObject.IsRotateModel() && (Object)(object)m_MeshObject == (Object)null)
			{
				m_MeshObject = new GameObject("MeshGo");
				m_MeshObject.layer = base.gameObject.layer;
				m_MeshObject.transform.parent = base.transform;
				m_MeshObject.transform.rotation = LocatableController.AmendQuat * base.RotationReal * LocatableController.AmendQuat_inverse;
				m_MeshObject.transform.localPosition = Vector3.zero;
				m_MeshObject.transform.localScale = Vector3.one;
			}
			int currentKey = SpellEffectMgr.Instance.GetCurrentKey();
			ParserCache.SfxCfg[] array = ParserCache.Instance.Parse_SfxCfg(proto.spellEffectSfx);
			for (int i = 0; i < array.Length; i++)
			{
				m_spellEffect = new SpellEffect(base.Guid, array[i], 1, currentKey, 0, ObjGUID.ObjGUID_NULL);
				m_spellEffect.Init();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (m_spellEffect != null)
		{
			m_spellEffect.Destroy();
			m_spellEffect = null;
		}
	}

	public int IsTrapVisible()
	{
		AuraObject auraObject = GetLocatable<AuraObject>();
		if (auraObject.m_ownerGuid == Hero.Instance.Guid)
		{
			return 1;
		}
		if (gVars.trapVisibleRoutine == null)
		{
			return -1;
		}
		if (gVars.trapVisibleIds.Count > 0 && gVars.trapVisibleIds.IndexOf(auraObject.GetSpellID()) < 0)
		{
			return -1;
		}
		float distance = Hero.Instance.Controller.GetDistance((LocatableController)this);
		if (distance > gVars.trapVisibleRange + 0.1f)
		{
			return -1;
		}
		if (distance < gVars.trapVisibleRange)
		{
			return 1;
		}
		return 0;
	}
}
