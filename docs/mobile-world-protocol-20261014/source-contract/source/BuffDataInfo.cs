using System.Collections.Generic;
using CodeShare;
using UnityEngine;

public class BuffDataInfo : UIItemData
{
	public ObjGUID spellCasterGuid;

	public ulong spellInstGuid;

	public uint spellID;

	public uint spellLevel;

	public uint effectIndex;

	public bool isInAura;

	public ulong duration;

	public ulong surplustime;

	public string extraArgs;

	public ulong durationOld;

	public ObjGUID chainGuid;

	public ObjGUID chainTargetGuid = ObjGUID.ObjGUID_NULL;

	public List<ObjGUID> chainEnemys;

	public SpellPrototype pProto;

	public SpellLevelPrototype pLProto;

	public SpellLevelEffectPrototype pLEProto;

	public Vector3? pos;

	public Quaternion? dir;

	public float fAttrMultiple;

	public int nBuffCount;

	public List<double> descArgs;

	public List<double> descExtraArgs;

	public long sfxHandle = -1L;

	public List<long> sfxHandles;

	public bool isSpecial;

	public uint Specialiconid;

	public string SpecialspellName;

	public void FromPacket(NetBuffer pck)
	{
		pck.Read(out spellCasterGuid);
		pck.Read(out spellInstGuid);
		pck.Read(out spellID);
		pck.Read(out spellLevel);
		pck.Read(out effectIndex);
		pck.Read(out isInAura);
		pck.Read(out duration);
		pck.Read(out surplustime);
		pck.Read(out extraArgs);
		pProto = SpellMgr.Instance.GetSpellPrototype(spellID);
		pLProto = SpellDef.GetSpellLevelPrototype(pProto, spellLevel);
		pLEProto = pLProto.sleiList[(int)effectIndex];
		durationOld = surplustime;
	}

	public void SetDescArgs(List<double> args)
	{
		descArgs = args;
	}

	public void SetDescExtraArgs(List<double> args)
	{
		descExtraArgs = args;
	}

	public void SetSurplusTime(ulong surplus)
	{
		surplustime = (ulong)AppTime.Instance.RealServerTime + surplus / 1000;
	}
}
