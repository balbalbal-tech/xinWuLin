public class SpellModifierInfo
{
	public long castCostHP;

	public float castCostHPPct;

	public long castCostMP;

	public float castCostMPPct;

	public float castDist;

	public float castDistPct;

	public float missileSpeed;

	public float castSpeed;

	public float[] effectRange = new float[2];

	public int effectLevel;

	public void Load(NetPacket pck)
	{
		pck.Read(out castCostHP);
		pck.Read(out castCostHPPct);
		pck.Read(out castCostMP);
		pck.Read(out castCostMPPct);
		pck.Read(out castDist);
		pck.Read(out castDistPct);
		pck.Read(out missileSpeed);
		pck.Read(out castSpeed);
		pck.Read(out effectRange[0]);
		pck.Read(out effectRange[1]);
		pck.Read(out effectLevel);
	}
}
