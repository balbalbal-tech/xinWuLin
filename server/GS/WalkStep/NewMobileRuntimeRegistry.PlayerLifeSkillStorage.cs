namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        private long boundedLifeSkillRevision;
        private int boundedLifeSkillLevel;
        internal int ProjectBoundedLifeSkillLevel(long actorRevision,int level)
        {
            Live();
            if(actorRevision<1||level is <0 or >255||actorRevision<boundedLifeSkillRevision||
               actorRevision==boundedLifeSkillRevision&&level!=boundedLifeSkillLevel)
                throw new InvalidOperationException("bounded_life_skill_snapshot_changed");
            // NEW authoritative snapshot projection. Original 684B94 reads this
            // exact U8 for category0/skill3; no other record bytes are invented.
            Put8(0x6094,checked((byte)level));
            boundedLifeSkillRevision=actorRevision;boundedLifeSkillLevel=level;
            Live();return checked((int)Read(0x6094,1));
        }
    }

    // The Host must supply a complete, validated persisted actor snapshot, with
    // actual token/revision checked before and after this atomic projection.
    // Zero is allowed only for snapshot-proven absence, never missing load data.
    public int ProjectBoundedPlayerLifeSkillLevel(NewMobileRuntimeHandle handle,uint character,int generation,
        long actorRevision,int category,int skill,int level)
    {
        lock(gate)
        {
            if(category!=0||skill!=3)throw new NotSupportedException("bounded_life_skill_index_domain");
            var entry=ResolvePlayerBacking(handle,true);
            if(character==0||generation<1||handle.Input.CharacterGeneration!=generation||
               !uint.TryParse(handle.Input.CharacterId,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out uint actual)||actual!=character||
               entry.Player.Read(0x178,4)!=(uint)entry.NpcPoolIndex||entry.Player.Read(0x180,8)!=entry.Topology)
                throw new InvalidOperationException("bounded_life_skill_actual_player_required");
            return entry.Player.ProjectBoundedLifeSkillLevel(actorRevision,level);
        }
    }
}
