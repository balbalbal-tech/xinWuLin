using UnityEngine;

public class EffectObjectController : LocatableController
{
	private SpellEffect m_spellEffect;

	public override void ConfigComponent()
	{
		base.ConfigComponent();
		base.gameObject.tag = "NPC";
		base.gameObject.layer = LayerMask.NameToLayer("NpcLayer");
	}

	protected override void Start()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		base.Start();
		string effectArgs = GetLocatable<EffectObject>().effectArgs;
		if (effectArgs != null)
		{
			int currentKey = SpellEffectMgr.Instance.GetCurrentKey();
			ParserCache.SfxCfg[] array = ParserCache.Instance.Parse_SfxCfg(effectArgs);
			m_spellEffect = new SpellEffect(base.Guid, array[0], 1, currentKey, 0, ObjGUID.ObjGUID_NULL);
			m_spellEffect.Init();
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

	public override void LoadFormPacket(NetPacket recvPacket)
	{
		m_locatable = new EffectObject();
		m_locatable.ReadFromCreatePacket(recvPacket);
	}
}
