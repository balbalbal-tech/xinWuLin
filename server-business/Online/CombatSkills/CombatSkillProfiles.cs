using System.Buffers.Binary;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.PassiveAdmission1228;
using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.BusinessHost.CombatSkills;

internal static class CombatSkillProfiles
{
    internal static Known<T> Fixture<T>(T value,string evidence)=>new(value,InputOrigin.OracleFixture,evidence);
    internal static Known<T> Host<T>(T value,string evidence)=>new(value,InputOrigin.ExistingHostInvariant,evidence);
    internal static OwnerInputs Ownership(uint id,int generation)=>new(
        Host(true,"BusinessServer._gate holds exclusive actor and shared-world operation"),
        Host(true,$"Owned StoredAdventurePlayer character {id} generation {generation}; validated server-selected peer"),
        Fixture(true,"Isolated QA contact dispatch; actual teacher rules and learned-list capacity checked separately"),
        Fixture(true,"NEW explicit managed creation/load/QA lifecycle; original relogin trigger remains unproved"));

    // Trusted test/preparation seam only. No opcode/import accepts native slots
    // or a profile marker. Call only for freshly created isolated test saves.
    internal static StoredCombatSkills CreateIsolated(OnlineState state,uint id,Pinned1228Catalog catalog)
    {
        if(!state.AdventurePlayers.TryGetValue(id,out var p)||!state.Gameplay.Actors.TryGetValue(id,out var a)||
            state.CombatSkills.ContainsKey(id)||p.Sect!=10||p.Route!=30||p.Inventory.Equipment.Count!=0)
            throw new InvalidDataException("combat_qa_profile_preconditions");
        // This is a real call to the already-reviewed source construction/reset
        // producer, held for this one fresh attribute owner. Values are copied
        // into its NEW checkpoint and subsequent writers are explicit below.
        var fresh=Recovered_FreshAttributeReset.Recovered_ConstructAt60633cThenResetAt606ee2();
        Known<int> Scalar(int slot)
        {
            Span<byte> bytes=stackalloc byte[4];
            for(int n=0;n<4;n++)bytes[n]=fresh.Recovered_ReadUncontainedByte(slot*4+n)??throw new InvalidDataException("unknown_fresh_attribute");
            return new(BinaryPrimitives.ReadInt32LittleEndian(bytes),InputOrigin.OriginalSourceEstablished,
                $"Actual Recovered_ConstructAt60633cThenResetAt606ee2 instance for character {id}/{a.Generation}; source6070b3 slot{slot:x}; fresh-only retained value");
        }
        bool enabled=fresh.Recovered_ReadUncontainedByte(0xcd4)==1;
        var point=Scalar(0x62);var percent=Scalar(0x64);
        var owner=New_Passive1228Owner.CreateEmpty(new(new(point.Value,percent.Value),InputOrigin.OriginalSourceEstablished,point.Evidence+"; "+percent.Evidence),
            new(enabled,InputOrigin.OriginalSourceEstablished,"Actual same fresh reset source6072d2 enabled byte1"),Ownership(id,a.Generation),ExecutionPurpose.OracleFixture);
        Known<int> Q(int value,string name)=>Fixture(value,"Explicit isolated native QA profile: "+name+"; not a real loaded original character");
        var profile=new NativeSelfProfile
        {
            SourceCatalogBinding=new(catalog.Binding,InputOrigin.OriginalSourceEstablished,"Five SHA256-verified original1228 catalog resources"),
            CurrentHpSlot2=Host(p.Hp,"Actual StoredAdventurePlayer.Hp"),ActorIndex=Q(checked((int)id),"actor index"),
            ActorPoolCapacity=Q(1001,"actor pool capacity"),ActorUniqueId=Q(checked((int)id),"source unique ID"),
            PlayerIndex=Q(checked((int)id),"player index"),RegionAt74=Q(0,"region0"),
            SameActorPlayerBinding=Fixture(true,"Isolated actor/player native binding; real host character/generation separately verified"),
            KindAt15c=Q(1,"ordinary player kind1"),ActionAt140=Q(0,"action0"),Flags1448=Q(0,"flags1448=0"),
            DenyGroupSlot1e6=Scalar(0x1e6),AllowGroupSlot1e7=Scalar(0x1e7),
            EquippedItemType2=Q(0,"no native type2 weapon; actual inventory separately required empty"),
            EquippedItemType11=Q(0,"no native type11 equipped callback"),TriggerRecordCount52d8=Q(0,"empty trigger collection"),
            StateModifierEntryCount1228=Q(0,"empty skill1228 state modifier collection"),StackingHistoryCountB20=Q(0,"empty stacking history"),
            SkillComboCountB84=Q(0,"empty combo collection"),AttackLowerSlot1e=Scalar(0x1e),AttackUpperSlot1f=Scalar(0x1f),
            SkillLevelModifier1228=Fixture(NativeIntLookup.Missing(),"Explicit isolated observed empty modifier lookup; no native runtime producer is claimed")
        };
        return new(){CharacterId=id,Generation=a.Generation,Owner=owner.Capture(),Native=profile,CantRestoreLife=Scalar(0xc6),
            Slot188=Scalar(0x188),Slot189=Scalar(0x189),DeadFlag80=Fixture(false,"Explicit alive QA flag, independent from actual HP"),
            DeathQueueResolved=Fixture(true,"Isolated no-death-queue scenario; full original death processing remains unclosed"),
            EarlierHeartbeatResolved=Fixture(true,"Isolated no-earlier-effect scenario; full original heartbeat remains unclosed")};
    }
}
