using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet = Jianxia2.MobileWorldProtocol.Packet;
// Synthetic ordered receipt/death batch. No TCP, model, renderer or damage formula.
int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
var hero = ObjGuid.Create(42, 11); var npc = ObjGuid.Create(28732, 10); var map = InstGuid.Create(1, 8, 1);
New_OrdinaryRenderScope Scope() => new(hero, map, 2, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true);
Packet Create()
{
    var d = MobileOrdinaryDefinitions.ForMap(8, true, includeCombatNpc: true).Single(d => d.SpawnId == npc.Uid);
    var b = new CreatureCreateBody {
        Locatable = new() { InstanceGuidConsumedDiscarded = map, Position = new(d.X, d.Y, d.Z), Direction = new(-1, 0, 0), ModelId = d.ModelId, LifeTimeMilliseconds = -1 },
        Unit = new() { CharPrototypeId = d.PrototypeId }, Creature = new() { SpawnId = npc.Uid, NameOverride = d.Name }
    }; b.Values32[4] = 1; b.Values64[3] = b.Values64[4] = 144;
    return MobileWorldCodec.EncodeCreateObject(new(npc, b), hero);
}
var scope = Scope(); scope.Receive(Create()); var old = scope.Registry.FindController(npc)!;
var cast = new MobileCombatPracticeEvent(1, MobileCombatPracticeEventKind.Cast, 7, hero, old, old.CreationIdentity, 11046, 0, 144, new(0, 0, 1), default, 9, 23);
bool Admit(MobileCombatPracticeEvent r, New_OrdinaryRenderScope? s = null, bool dead = false, long epoch = 7, long sequence = 1)
    => MobileFuhuConfirmedCastAdmission.IsCurrent(s ?? scope, r, hero.Uid, epoch, sequence, sequence, dead);
Check(Admit(cast), "confirmed_alive_creation_admitted");
// Project the later lethal state before draining the retained cast receipt.
scope.ApplyHealth64(npc, 1, null); scope.ApplyDead(npc, true);
Check(scope.Project(old).Dead && old.Snapshot().Body.Values64[3] == 1, "later_death_and_corpse_hp_already_projected");
Check(Admit(cast), "same_batch_confirmed_cast_remains_admitted_after_target_death");
Check(scope.Project(old).Dead && old.Snapshot().Body.Values64[3] == 1 && ReferenceEquals(cast.TargetCreation, old.CreationIdentity), "admission_does_not_mutate_hp_death_or_creation");
Check(!Admit(cast, dead: true), "dead_caster_rejected");
Check(!Admit(cast with { Kind = MobileCombatPracticeEventKind.Hurt }), "impact_cannot_invent_cast");
Check(!Admit(cast with { SkillId = 11069 }), "other_skill_cannot_enter_fuhu_path");
Check(!Admit(cast with { CastInstance = 0 }) && !Admit(cast with { CastSerial = 0 }), "missing_cast_response_or_serial_rejected");
Check(!Admit(cast with { FinalHp = 0 }), "cast_without_positive_hp_observation_rejected");
Check(!Admit(cast, epoch: 8), "retired_scope_epoch_rejected");
Check(!Admit(cast, sequence: 2), "old_receipt_cannot_replace_current_sequence");
Check(!Admit(cast with { CasterGuid = ObjGuid.Create(43, 11) }), "wrong_caster_rejected");
Check(!Admit(cast with { TargetCreation = new object() }), "wrong_creation_token_rejected");
var foreign = Scope(); foreign.Receive(Create()); Check(!Admit(cast, foreign), "same_guid_foreign_scope_rejected"); foreign.Retire();
var east = new New_OrdinaryRenderScope(hero, InstGuid.Create(1, 25, 1), 3, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true);
Check(!Admit(cast, east), "cross_map_scope_rejected"); east.Retire();
scope.Receive(MobileWorldCodec.EncodeRemoveObject(npc)); scope.Receive(Create()); var next = scope.Registry.FindController(npc)!;
Check(!ReferenceEquals(old.CreationIdentity, next.CreationIdentity) && !scope.Current(old), "real83_new82_retires_old_creation");
Check(!Admit(cast), "confirmed_old_root_cannot_play_on_replacement");
var current = cast with { Target = next, TargetCreation = next.CreationIdentity, Sequence = 2, CastSerial = 10, CastInstance = 24 };
Check(Admit(current, sequence: 2), "new_confirmed_creation_can_be_admitted"); scope.Retire();
Check(!Admit(current, sequence: 2), "retired_registry_rejected");
Console.WriteLine($"FINALPASS {checks} resource-free Fuhu confirmed-cast admission");
