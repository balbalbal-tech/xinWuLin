using Godot;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Weituo;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;

namespace Jianxia2.Client.QA;

// Explicitly synthetic protocol negatives, separate from the real TCP/UI probe.
// All receipts enter the production five-argument learned-context consumer.
internal static class WeituoSchedulingChecks
{
    internal static IReadOnlyList<string> Run(Node3D root)
    {
        var checks = new List<string>();
        void Check(bool yes, string label) { if (!yes) throw new InvalidDataException("weituo_schedule:" + label); checks.Add(label); GD.Print("PASS WEITUO_SCHEDULE " + label); }
        static IEnumerable<Node> Nodes(Node node) { yield return node; foreach (var child in node.GetChildren()) foreach (var n in Nodes(child)) yield return n; }
        static Vector3 V(System.Numerics.Vector3 v) => new(v.X, v.Y, v.Z);
        static Quaternion Q(System.Numerics.Quaternion q) => new(q.X, q.Y, q.Z, q.W);
        foreach (long id in new long[] { 105001, 105004 })
        {
            var f = new Fixture(root);
            try
            {
                var (q, r, b) = f.Receipt(id, lethal: true);
                var target = f.Target(id);
                var result = f.Adapter.Play(b, f.Caster, 1, target, 1); f.Apply(r.State!);
                Check(result.CastPlayed && result.FeedbackDeferred && b.SourceClientSkillId == 11072, id + "_learned_saved_source38_to11072");
                Check(Nodes(f.Scene).OfType<ActorView>().Count() == 3, id + "_uses_existing_actor_instances_no_preview_clone");
                var animation = Nodes(f.Caster).OfType<WeituoSourceAnimation>().Single(x => !x.Finished);
                var ready = Nodes(f.Adapter).OfType<WeituoReadyEffect>().Single(x => !x.Finished);
                Check(animation.BoundTrackCount == 123 && animation.Data!.Tracks.Select(t => t.Path).Distinct().Count() == 41 &&
                    ready.ParticleForInspection?.Mesh is ArrayMesh rm && rm.SurfaceGetArrayLen(0) == 48 && rm.SurfaceGetArrayIndexLen(0) == 117,
                    id + "_real123tracks41bones_ready48vertices117indices");
                Check(f.Held(id) && !target.Dead && f.State.Combat!.Monsters.Single(x => x.EntityId == id).Hp == 0, id + "_canonical_death_saved_native_pose_held");
                Check(f.Adapter.ImpactCount == 0 && f.Adapter.HitSoundCount == 0 && f.Adapter.DeathCount == 0, id + "_ready_does_not_invent_hit_or_sound");
                Check(!f.Adapter.Play(b, f.Caster, 1, target, 1).CastPlayed && f.Adapter.WeituoFeedbackPending, id + "_duplicate_does_not_retire_pending_owner");
                f.Adapter.Advance(.165);
                Check(f.Completed.Count == 0 && f.Held(id) && !target.Dead, id + "_no_feedback_before166ms");
                foreach (var tracks in animation.Data!.Tracks.GroupBy(t => t.Path))
                {
                    var pose = animation.ReadBoundPose(tracks.Key) ?? throw new InvalidDataException("weituo_pose_missing");
                    Check(pose.Position.DistanceTo(V(WeituoSourceData.Reflect(tracks.Single(t => t.Kind == "Position").Vector(.165)))) < .0001f &&
                        pose.Scale.DistanceTo(V(tracks.Single(t => t.Kind == "Scale").Vector(.165))) < .0001f &&
                        Math.Abs(pose.Rotation.Dot(Q(tracks.Single(t => t.Kind == "Rotation").Rotation(.165)))) > .9999,
                        id + "_original_hermite_pose_" + tracks.Key);
                }
                Check(ready.GlobalBasis.IsEqualApprox(Basis.Identity) && ready.ParticleVisible, id + "_ready_world_identity_before_cast");
                f.Adapter.Advance(.001);
                Check(f.Completed.Count == 1 && !f.Completed[0].FeedbackDeferred && f.Completed[0].ImpactPlayed, id + "_single_damage_hurt_at166ms");
                Check(f.Adapter.ImpactCount == 1 && f.Adapter.HitSoundCount == 1 && f.Adapter.DeathCount == 1 && target.Dead && !f.Held(id), id + "_one_hit_wtq_and_death_after_anchor_binding");
                var hit = Nodes(target).OfType<WeituoMeshImpact>().Single(x => !x.Finished);
                var socket = target.ResolveSourceSocket(WeituoHitSourceData.HitSocket)!;
                Check(hit.AllocatedParticleCount == 7 && ReferenceEquals(hit.SocketForInspection, socket) &&
                    hit.GetParent() == socket && hit.Position == Vector3.Zero && hit.GlobalBasis.IsEqualApprox(Basis.Identity) &&
                    socket.Position.DistanceTo(id == 105004 ? Vector3.Zero : new Vector3(0, .0076f, -.0255f)) < .00001f,
                    id + "_seven_real_hit_layers_exact_original_anchor_world_identity");
                Check(hit.DisplaysForInspection.All(p => p.Node.Mesh is ArrayMesh m && m.GetSurfaceCount() == 1 &&
                    new[] { 16, 24, 66 }.Contains(m.SurfaceGetArrayLen(0))) &&
                    Nodes(f.Adapter).OfType<AudioStreamPlayer>().Any(a => a.Playing && a.Stream is AudioStreamOggVorbis && a.Stream.GetLength() > 0),
                    id + "_original_hit_meshes_and_decoded_wtq_playback_node");
                f.Adapter.Advance(.2);
                Check(f.Adapter.ImpactCount == 1 && f.Adapter.HitSoundCount == 1 && f.Completed.Count == 1, id + "_no_invented200ms_second_hit");
                f.Adapter.Advance(2);
                Check(f.Adapter.ActiveVisualCount == 0 && f.Adapter.ChantCount == 1, id + "_original_visual_tail_finishes");
                Check(!f.Consumer.TryConsume(f.Binding, r with { WasReplay = true }, q, f.Context(q.SkillId), out _), id + "_saved_replay_never_replays");
            }
            finally { f.Dispose(); }
        }
        foreach (string kind in new[] { "miss", "unsaved", "replay", "unlearned", "old-generation", "wrong-source", "female", "already-dead" })
        {
            var f = new Fixture(root, female: kind == "female");
            try
            {
                var (q, r) = f.Reply(105004, miss: kind == "miss");
                var context = f.Context(38);
                if (kind == "unsaved") r = r with { Saved = false };
                if (kind == "replay") r = r with { WasReplay = true };
                if (kind == "unlearned") context = null;
                if (kind == "old-generation") q = q with { TargetGeneration = 2 };
                if (kind == "already-dead")
                {
                    f.Caster.UpdateState(Vector3.Zero, false, true, true);
                    f.Target(105004).PlayActiveSkillReaction("death");
                }
                bool admitted = f.Consumer.TryConsume(f.Binding, r, q, context, out var b);
                if (kind is "unsaved" or "replay" or "unlearned" or "old-generation")
                { Check(!admitted, kind + "_strict_receipt_rejected"); continue; }
                Check(admitted, kind + "_saved_receipt_identity_admitted");
                if (kind == "wrong-source") b = b with { SourceClientSkillId = 11073 };
                var v = f.Adapter.Play(b, f.Caster, 1, f.Target(105004), 1);
                if (kind == "miss")
                {
                    Check(v.CastPlayed && v.FeedbackDeferred, "miss_chant_ready_still_presented");
                    f.Adapter.Advance(.166);
                    Check(f.Completed.Count == 1 && !f.Completed[0].ImpactPlayed && f.Adapter.ImpactCount == 0 && f.Adapter.HitSoundCount == 0 && f.Adapter.HurtCount == 0 && f.Adapter.DeathCount == 0, "miss_never_fabricates_hit_hurt_or_wtq");
                }
                else Check(!v.CastPlayed && !v.ImpactPlayed && f.Adapter.HitSoundCount == 0, kind + "_source_visual_fails_closed");
            }
            finally { f.Dispose(); }
        }
        {
            var f = new Fixture(root);
            try
            {
                var (q, r) = f.Reply(105004, playerDeath: true);
                Check(f.Consumer.TryConsume(f.Binding, r, q, f.Context(38), out var b), "terminal_caster_strict_saved_receipt");
                var v = f.Adapter.Play(b, f.Caster, 1, f.Target(105004), 1);
                Check(v.CastPlayed && v.CasterCastRetired && !v.FeedbackDeferred && f.Adapter.CasterDeathRetireCount == 1 &&
                    !f.Adapter.WeituoFeedbackPending && f.Adapter.ActiveVisualCount == 0 && f.Adapter.HurtCount == 1,
                    "same_receipt_player_death_retires_chant_ready_and_reconciles_target");
                f.Adapter.Advance(2);
                Check(f.Adapter.ImpactCount == 0 && f.Adapter.HitSoundCount == 0, "terminal_caster_does_not_emit_late_hit");
            }
            finally { f.Dispose(); }
        }
        foreach (string kind in new[] { "new-cast", "target-generation", "post-hit-generation", "map-retirement", "caster-death", "target-exit" })
        {
            var f = new Fixture(root);
            try
            {
                var (_, r1, b1) = f.Receipt(105004, lethal: true);
                f.Adapter.Play(b1, f.Caster, 1, f.Target(105004), 1); f.Apply(r1.State!);
                Check(f.Held(105004), kind + "_pending_life_hold_started");
                if (kind == "new-cast")
                {
                    var (_, r2, b2) = f.Receipt(105001, lethal: true);
                    f.Adapter.Play(b2, f.Caster, 1, f.Target(105001), 1); f.Apply(r2.State!);
                    Check(f.Cancelled == 1 && f.Completed.Count == 0 && f.Target(105004).Dead && f.Held(105001), "supersession_reconciles_old_death_without_early_impact");
                    f.Adapter.Advance(.166);
                    Check(f.Completed.Count == 1 && f.Completed[0].Receipt.TargetId == 105001 && f.Adapter.ImpactCount == 1 && f.Adapter.HitSoundCount == 1, "only_new_owner_emits_one_actual_hit");
                }
                else
                {
                    if (kind == "post-hit-generation") f.Adapter.Advance(.166);
                    int impact = f.Adapter.ImpactCount, sound = f.Adapter.HitSoundCount;
                    if (kind is "target-generation" or "post-hit-generation") f.Adapter.RetireTarget(105004, 1);
                    else if (kind == "map-retirement") f.Adapter.Invalidate();
                    else if (kind == "caster-death") { f.Caster.PlayActiveSkillReaction("death"); f.Adapter.Advance(0); }
                    else { var target = f.Target(105004); f.Scene.RemoveChild(target); f.Scene.AddChild(target); }
                    Check(!f.Adapter.WeituoFeedbackPending && f.Adapter.ActiveVisualCount == 0, kind + "_clears_ready_hit_audio_and_pending");
                    f.Adapter.Advance(2);
                    Check(f.Adapter.ImpactCount == impact && f.Adapter.HitSoundCount == sound, kind + "_retired_owner_never_emits_late_hit");
                }
            }
            finally { f.Dispose(); }
        }
        // Independent controllers share the same actual actor, not the adapter's
        // usual Flush shortcut. Replaced sampler ownership must cancel old clocks.
        foreach (bool zhanmoFirst in new[] { true, false })
        {
            var f = new Fixture(root);
            var z = new ZhanmoUnityVisuals(); var w = new WeituoUnityVisuals();
            f.Scene.AddChild(z); f.Scene.AddChild(w);
            string prefix = zhanmoFirst ? "cross_wrapper24_to38" : "cross_wrapper38_to24";
            int oldCast = 0, retired = 0, nextCast = 0;
            try
            {
                Check(zhanmoFirst ? z.Begin(1, f.Caster, f.Target(105004), _ => oldCast++, _ => retired++) :
                    w.Begin(1, f.Caster, f.Target(105004), _ => oldCast++, _ => retired++), prefix + "_first_owner_started");
                if (zhanmoFirst) z.Advance(1, .1); else w.Advance(1, .1);
                Check(zhanmoFirst ? w.Begin(1, f.Caster, f.Target(105004), _ => nextCast++, _ => { }) :
                    z.Begin(1, f.Caster, f.Target(105004), _ => nextCast++, _ => { }), prefix + "_new_controller_takes_same_actor_lease");
                if (zhanmoFirst) { z.Advance(1, .7); z.Advance(1, 2); } else { w.Advance(1, .7); w.Advance(1, 2); }
                Check(retired == 1 && oldCast == 0 && (zhanmoFirst ? !z.Active && z.ActiveNodeCount == 0 : !w.Active && w.ActiveNodeCount == 0),
                    prefix + "_retired_once_without_old_cast_callback");
                if (zhanmoFirst) w.Advance(1, .166); else z.Advance(1, .666);
                Check(nextCast == 1 && oldCast == 0, prefix + "_only_new_controller_reaches_own_cast");
            }
            finally { z.Retire(1); w.Retire(1); f.Dispose(); }
        }
        foreach (bool zhanmo in new[] { true, false })
        {
            var f = new Fixture(root);
            var z = new ZhanmoUnityVisuals(); var w = new WeituoUnityVisuals();
            f.Scene.AddChild(z); f.Scene.AddChild(w);
            string prefix = zhanmo ? "coarse_natural24" : "coarse_natural38";
            int casts = 0, retired = 0;
            try
            {
                Check(zhanmo ? z.Begin(1, f.Caster, f.Target(105004), _ => casts++, _ => retired++) :
                    w.Begin(1, f.Caster, f.Target(105004), _ => casts++, _ => retired++), prefix + "_owner_started");
                if (zhanmo) z.Advance(1, 1.1); else w.Advance(1, 1.1);
                Check(casts == 1 && retired == 0 && (zhanmo ? z.CastDue : w.CastDue), prefix + "_crosses_cast_and_natural_clip_end_without_cancellation");
                if (zhanmo) z.Advance(1, .1); else w.Advance(1, .1);
                Check(casts == 1 && retired == 0, prefix + "_natural_tail_does_not_replay_or_retire_early");
            }
            finally { z.Retire(1); w.Retire(1); f.Dispose(); }
        }
        return checks;
    }

    private sealed class Fixture : IDisposable
    {
        internal readonly CombatTestViewBinding Binding = WenshuReceiptFixture.binding;
        internal readonly CombatTestVisualReceipts Consumer = new();
        private readonly CombatTestMonsterProjection _projection = new();
        internal readonly Node3D Scene = new();
        internal readonly CombatTestVisualAdapter Adapter = new() { AutomaticAdvance = false };
        internal readonly ActorView Caster;
        private readonly Dictionary<long, ActorView> _targets = new();
        internal readonly List<CombatTestVisualResult> Completed = [];
        internal int Cancelled;
        private int _operation;
        internal CombatTestState State;
        private readonly CombatTestLearnedExecutionSkill[] _skills = [new(38, 1, 1, true, false, "test-proxy-single-impact", 1, 11072)];
        internal Fixture(Node3D root, bool female = false)
        {
            root.AddChild(Scene);
            State = WenshuReceiptFixture.baseline with {
                EquippedWeaponType = 0, LearnedSkillCount = 1, SkillCatalogSha256 = new string('d', 64),
                LearnedSkillsSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("38:1"))).ToLowerInvariant() };
            if (!Consumer.Bind(Binding) || !Consumer.ObserveSnapshot(Binding, State) || !_projection.Bind(Binding) || !_projection.TryApply(Binding, State))
                throw new InvalidDataException("weituo_fixture_baseline");
            ActorView Actor(uint id, string model)
            { var a = new ActorView(); Scene.AddChild(a); a.Initialize(id, "", model, Colors.White, true); a.UpdateState(Vector3.Zero, false, false, true); return a; }
            Caster = Actor(Binding.CharacterId, female ? "res://assets/characters/player_unity_10212.gltf" : TrainingAssets.Model);
            foreach (var m in State.Combat!.Monsters.Where(m => m.EntityId is 105001 or 105004))
                _targets.Add(m.EntityId, Actor((uint)m.EntityId, "res://assets/characters/" + m.ModelResource + ".gltf"));
            Scene.AddChild(Adapter);
            if (!Adapter.Activate(Binding, State.Combat.Epoch)) throw new InvalidDataException("weituo_fixture_adapter");
            Adapter.DeferredPresentationCompleted += r => { if (r.Diagnostic.StartsWith("weituo_new_default_cast_point;", StringComparison.Ordinal)) Completed.Add(r); else Cancelled++; };
            Adapter.PresentationHoldChanged += () => {
                foreach (var (id, actor) in _targets)
                { var m = _projection.Frame!.Monsters.Single(x => x.EntityId == id); if (!Adapter.HoldsWeituoLife(_projection.Frame, m, actor) && actor.IsInsideTree()) actor.ReconcileActiveSkillLife(!m.Alive); }
            };
        }
        internal ActorView Target(long id) => _targets[id];
        internal bool Held(long id) => Adapter.HoldsWeituoLife(_projection.Frame!, _projection.Frame!.Monsters.Single(m => m.EntityId == id), Target(id));
        internal void Apply(CombatTestState state) { State = state; if (!_projection.TryApply(Binding, state)) throw new InvalidDataException("weituo_fixture_projection"); }
        internal CombatTestLearnedExecutionContext? Context(int id) => CombatTestLearnedExecutionContext.Capture(State, Binding.MovementSession, _skills, id);
        internal (CombatTestActionRequest, CombatTestReply, CombatTestVisualBatch) Receipt(long id, bool lethal = false)
        { var (q, r) = Reply(id, lethal: lethal); if (!Consumer.TryConsume(Binding, r, q, Context(38), out var b)) throw new InvalidDataException("weituo_fixture_receipt:" + Consumer.Diagnostic); return (q, r, b); }
        internal (CombatTestActionRequest, CombatTestReply) Reply(long id, bool lethal = false, bool miss = false, bool playerDeath = false)
        {
            var old = State; var target = old.Combat!.Monsters.Single(m => m.EntityId == id);
            string op = (++_operation).ToString("x32");
            var q = WenshuReceiptFixture.Command(38) with { RequestId = op, OperationId = op, TargetId = id,
                ExpectedActorRevision = old.ActorRevision, ExpectedPlayerRevision = old.PlayerRevision, ExpectedTestRevision = old.Revision, ExpectedTargetRevision = target.Revision };
            int hp = miss ? target.Hp : lethal ? 0 : Math.Max(1, target.Hp - 25);
            int playerHp = playerDeath ? 0 : old.Hp;
            var ev = new List<CombatTestCombatEvent>();
            void Add(string kind, int damage, int before, int after) => ev.Add(new(old.Combat.LastEventId + ev.Count + 1,
                op, kind, 38, 1, id, target.Generation, damage, before, after, old.Hp, old.Hp, old.Mana, old.Mana - 1, 1000));
            Add("Cast", 0, target.Hp, target.Hp); Add(miss ? "Miss" : "Damage", target.Hp - hp, target.Hp, hp);
            if (!miss) Add("Hurt", 0, hp, hp); if (hp == 0) Add("Death", 0, 0, 0);
            if (playerDeath) ev.Add(new(old.Combat.LastEventId + ev.Count + 1, op, "PlayerDeath", 38, 1, id, target.Generation,
                old.Hp, hp, hp, old.Hp, 0, old.Mana, old.Mana - 1, 1000));
            ev.Add(new(old.Combat.LastEventId + ev.Count + 1, op, "Completed", 38, 1, id, target.Generation,
                0, hp, hp, playerHp, playerHp, old.Mana, old.Mana - 1, 1000));
            var after = old with { Revision = old.Revision + 1, ActorRevision = old.ActorRevision + 1, PlayerRevision = old.PlayerRevision + 1, Mana = old.Mana - 1, Hp = playerHp,
                Combat = old.Combat with { Monsters = old.Combat.Monsters.Select(m => m.EntityId == id ? m with { Hp = hp, Revision = m.Revision + 1, Lifecycle = hp == 0 ? "dead" : "alive" } : m).ToArray(), Events = ev, LastEventId = ev[^1].EventId } };
            return (q, new CombatTestReply { RequestId = op, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = after });
        }
        public void Dispose() { Adapter.Invalidate(); Scene.QueueFree(); }
    }
}
