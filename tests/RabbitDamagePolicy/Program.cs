using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.StarterTown;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args.Length != 2) throw new ArgumentException("usage: RabbitDamagePolicy ROOT FRESH_REPORT.json");
string root = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[1]);
if (File.Exists(report)) throw new InvalidOperationException("fresh report required");
int assertions = 0; var scenarios = new List<string>();
void Check(bool value, string label) { assertions++; if (!value) throw new InvalidOperationException("FAIL " + label); }
void Reject(Action action, string label)
{
    bool rejected = false;
    try { action(); } catch (Exception e) when (e is InvalidDataException or ArgumentException or InvalidOperationException or OverflowException) { rejected = true; }
    Check(rejected, label);
}
string Json<T>(T value) => JsonSerializer.Serialize(value, BusinessStore.Json);
T Copy<T>(T value) => JsonSerializer.Deserialize<T>(Json(value), BusinessStore.Json)!;
string Id() => Guid.NewGuid().ToString("N");
Fixture New(int hits = 0, uint seed = 1, long experience = 100) => new(hits, seed, experience);
RabbitDamageReceipt Basic(Fixture f, long at, int target = 1) => RabbitCombatPolicy.PrepareBasic(f.Player, f.Actor, f.Owner,
    f.Prefix, f.History, f.Target(target), at, Id());
void Apply(Fixture f, RabbitDamageReceipt receipt)
{
    var before = Copy(f.Player); var actor = Copy(f.Actor); var owner = Copy(f.Owner);
    // TEST-ONLY detached composition. No runtime Stage/Apply method, BusinessStore
    // write, inventory creation, scheduler or host route exists for this policy.
    var r = f.Player.NoviceHunting!.Rabbits.Single(r => r.Id == receipt.Target.LocalId);
    r.Hp = receipt.HpAfter; f.Player.Revision = receipt.Revisions.PlayerAfter;
    f.Actor.Revision = receipt.Revisions.ActorAfter; f.Owner.Revision = receipt.Revisions.ActiveAfter;
    f.Player.Experience = receipt.ExperienceAfter; f.Player.NoviceHunting.NextAttackUnixMs = receipt.NextBasicAfter;
    if (receipt.Death is { } death) { r.DeathRevision = death.Revision; r.ExperienceBefore = death.ExperienceBefore; r.ExperienceAfter = death.ExperienceAfter; }
    if (receipt.Source is { } source)
    {
        f.Owner.Whole!.ProbabilitySeed = source.Impact.SeedAfter;
        if (source.Selection is { } selection) f.Owner.Whole.ByteSeed = selection.SeedAfter;
        var slot = f.Owner.Whole.Casts.Single(c => c.CastId == source.Cast.CastId).Slots.Single(s => s.Slot == source.Slot);
        slot.Status = "resolved"; slot.Source = source.Row; slot.Impact = source.Impact; slot.Sub = source.Selection;
        slot.StageSkill = source.Row.SkillId; slot.DispatchLevel = 1; slot.ResolvedMs = receipt.UnixMs;
    }
    RabbitCombatPolicy.ValidateComposition(before, actor, f.Player, f.Actor, owner, f.Owner, f.Prefix, f.History, receipt);
    f.History.Add(receipt);
    if (receipt.Source is { Slot: 3 } || receipt.Death is not null) f.Cancel();
    f.Validate();
    Check(f.Player.Inventory.Items.Count == 0, "proposal never creates loot");
}
RabbitDamageReceipt Skill(Fixture f, RabbitCastAuthorization authorization, int slot, long now)
{
    var cast = f.Owner.Whole!.Casts.Single(c => c.CastId == authorization.CastId); var actual = cast.Slots.Single(s => s.Slot == slot);
    var context = RabbitCombatPolicy.CaptureCanonicalStage(f.Player, f.Actor, f.Owner, f.Prefix, f.History, authorization, cast, actual);
    return RabbitCombatPolicy.PrepareSkill(f.Player, f.Actor, f.Owner, f.Prefix, f.History, authorization, cast, actual, context, now, Id());
}

// Pin evaluator rows independently, not merely evaluator/fixture agreement.
string manifestPath = Path.Combine(root, "docs/active-skill/gs35-source/source-manifest.json");
Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(manifestPath))).Equals("84b86cf3928a8b46a8948c7e8dd1e14230cafd03b4e136c30482ca91746d1d65", StringComparison.OrdinalIgnoreCase), "manifest pin");
byte[] vectors = File.ReadAllBytes(Path.Combine(root, "tests/ActiveSkillHost/SourceEvidence/skill35-level-vectors.json"));
Check(Convert.ToHexString(SHA256.HashData(vectors)).Equals("7a937cc022599c5775c4b9c6fcf07fcc91ec8d6281ccf2f6e59c3ab44fb4c259", StringComparison.OrdinalIgnoreCase), "vector pin");
using (var document = JsonDocument.Parse(vectors))
foreach (int skill in new[] { 35, 177, 178 })
{
    var pinned = document.RootElement.EnumerateArray().Single(r => r.GetProperty("skill_id").GetInt32() == skill && r.GetProperty("level").GetInt32() == 1);
    var actual = LuohanSource.Row(skill, 1);
    Check(actual.DamageVector == pinned.GetProperty("damage")[0].GetProperty("serialized_source_result").GetString(), "source row damage pin");
    Check(actual.StateVector == pinned.GetProperty("state")[0].GetProperty("serialized_source_result").GetString(), "source row state pin");
}

// Verify source files retained in this candidate, without executing any old GS.
using (var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "docs/active-skill/gs35-source/source-manifest.json"))))
foreach (var row in manifest.RootElement.EnumerateArray())
{
    string path = Path.Combine(root, "docs/active-skill/gs35-source/original", row.GetProperty("path").GetString()!);
    Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).Equals(row.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "pinned source file hash");
}
Check(RabbitCombatPolicy.Profile.TargetMaxHp == 50 && RabbitCombatPolicy.Profile.Attack == OrdinaryCombatTrainingPolicy.Profile.Attack &&
    (RabbitCombatPolicy.Profile with { Policy = OrdinaryCombatTrainingPolicy.Id, TargetMaxHp = 120 }) == OrdinaryCombatTrainingPolicy.Profile,
    "new rabbit profile only changes explicitly named policy/maxHP");
Check(RabbitCombatPolicy.Profile.Clock.ChildOneMainMs - RabbitCombatPolicy.Profile.Clock.FirstImpactMs == 500 &&
    NovicePolicy.CooldownMs == 700 && NovicePolicy.AttackDamage == 10, "separate500ms skill and700ms basic clocks");
Check(RabbitCombatPolicy.MaximumReceipts == 114 && RabbitCombatPolicy.MaximumSkillImpacts == 64, "finite32 cast/two slot and50 basic bound");

using (var f = New())
{
    string before = f.Snapshot(); var target = f.Target(1);
    Check(target.Kind == RabbitTargetKind.OwnedNoviceRabbit && target.TargetGeneration == 1 && target.GsMap == 100 && target.ClientMap == 10025,
        "typed rabbit identity and exact maps");
    foreach (var invalid in new[] { target with { Kind = RabbitTargetKind.Practice }, target with { Kind = RabbitTargetKind.TownNpc },
        target with { Kind = RabbitTargetKind.Player }, target with { ActorId = 2 }, target with { ActorGeneration = 2 },
        target with { CharacterId = 2 }, target with { CharacterGeneration = 2 }, target with { Admission279Revision = 4 },
        target with { TargetGeneration = 2 }, target with { GsMap = 101 }, target with { ClientMap = 100 },
        target with { Scope = "unknown" }, target with { Version = 2 }, target with { LocalId = 10025 } })
        Reject(() => RabbitCombatPolicy.PrepareBasic(f.Player, f.Actor, f.Owner, f.Prefix, f.History, invalid, 10000, Id()), "foreign typed target rejected");
    var receipt = Basic(f, 10000);
    Check(before == f.Snapshot() && receipt.HpBefore == 50 && receipt.HpAfter == 40 && receipt.Death is null, "prepare is side-effect free canonical50 basic10");
    Apply(f, receipt);
    Reject(() => Basic(f, 10699), "basic700ms boundary");
    Apply(f, Basic(f, 10700));
    Reject(() => RabbitCombatPolicy.PrepareBasic(f.Player, f.Actor, f.Owner, f.Prefix, f.History, f.Target(1), 11400, receipt.TransitionId), "duplicate transition ID rejected");
    Check(f.Player.NoviceHunting!.Hits.Count == 0 && f.Player.NoviceHunting.Version == 1, "existing runtime schema and old prefix never promoted in place");
}
scenarios.Add("typed target owner/generation/map/kind negatives, preparation immutability, exact basic cooldown");

using (var f = New())
{
    var cast = f.Accept(10000); string before = f.Snapshot();
    Reject(() => Skill(f, cast, 1, 10399), "root early boundary");
    Reject(() => Skill(f, cast, 3, 10900), "child cannot precede root");
    Reject(() => Basic(f, 10400), "basic blocked by pending whole cast");
    var main = Skill(f, cast, 1, 10400);
    Check(main.Damage == 49 && main.HpAfter == 1 && main.Death is null && main.Source!.Row.SkillId == 35 && before == f.Snapshot(), "real LuohanSource root49 leaves canonical1");
    Apply(f, main);
    Reject(() => Skill(f, cast, 1, 10400), "same slot cannot execute twice");
    Reject(() => Skill(f, cast, 3, 10899), "child500ms separate from basic700ms");
    var child = Skill(f, cast, 3, 10900);
    Check(child.Damage == 1 && child.HpAfter == 0 && child.Death is { ExperienceBefore: 100, ExperienceAfter: 102 } && child.Source!.Row.SkillId == 177,
        "root49 plus real child1 yields one +2EXP death proposal");
    Apply(f, child);
    Check(f.Player.NoviceHunting!.Rabbits[0].DeathRevision == child.Revisions.PlayerAfter && f.Player.Experience == 102 &&
        f.History.Count(r => r.Death is not null) == 1 && f.Player.NoviceHunting.NextAttackUnixMs == 0, "exactly one death and no basic clock advance");
    Reject(() => Basic(f, 12000), "dead target cannot be killed again");
    f.History.Add(child); Reject(f.Validate, "duplicate replay death rejected"); f.History.RemoveAt(f.History.Count - 1);
    Check(f.Player.NoviceHunting.Rabbits[0].PickupRevision == 0 && f.Player.NoviceHunting.Rabbits[0].ItemInstance == 0, "death proposal has no pickup settlement");
}
scenarios.Add("actual source root49/child1, strict root400/child900 due times, separate player revision+1, exact-once death/+2EXP");

using (var f = New(0, 1, StarterStoryPolicy.ExperienceCap - 1))
{
    var cast = f.Accept(10000); Apply(f, Skill(f, cast, 1, 10400)); f.Cancel();
    var last = Basic(f, 10401); Check(last.Damage == 1 && last.ExperienceAfter == StarterStoryPolicy.ExperienceCap, "after saved root49 and cancellation basic caps to1 and EXP cap");
    Apply(f, last);
}
using (var f = New())
{
    Apply(f, Basic(f, 10000)); var cast = f.Accept(10100); var hit = Skill(f, cast, 1, 10500);
    Check(hit.Damage == 40 && hit.HpAfter == 0 && hit.NextBasicAfter == 10700, "basic first then skill caps actual40HP without touching basic clock"); Apply(f, hit);
}
using (var f = New(4))
{
    string oldHits = Json(f.Player.NoviceHunting!.Hits); Apply(f, Basic(f, 10000, 2));
    Check(f.Player.NoviceHunting.Rabbits[1].Hp == 0 && Json(f.Player.NoviceHunting.Hits) == oldHits, "immutable four-hit v1 prefix plus typed v2 death");
    f.Player.NoviceHunting.Hits[0] = f.Player.NoviceHunting.Hits[0] with { After = 41 };
    Reject(f.Validate, "v1 history rewrite cannot be hidden by v2");
}
using (var f = New())
{
    f.Player.NoviceHunting!.Hits.Add(new(1, 4, 1000, 50, 49)); f.Player.NoviceHunting.Rabbits[0].Hp = 49; f.Player.NoviceHunting.NextAttackUnixMs = 1700;
    Reject(() => RabbitCombatPolicy.PreparePromotionFromValidatedOwners(f.Player, f.Actor, f.Owner), "old v1 remains fixed10, never accepts capped arbitrary damage");
}
scenarios.Add("root49/cancel/basic1, basic10/root40, immutable mixed legacy prefix, original fixed10 history cannot be rewritten, EXP saturation");

using (var f = New(0, 12))
{
    var cast = f.Accept(10000); var miss = Skill(f, cast, 1, 10400);
    Check(miss.Damage == 0 && miss.HpBefore == miss.HpAfter && miss.Death is null && miss.Source!.Impact.Outcome == "miss", "known source seed12 miss uses actual trace");
    Apply(f, miss); var child = Skill(f, cast, 3, 10900); Apply(f, child);
    Check(f.Player.Experience == (f.Player.NoviceHunting!.Rabbits[0].Hp == 0 ? 102 : 100), "miss/child respects canonical death threshold");
}
foreach (uint seed in Enumerable.Range(0, 64).Select(i => (uint)i))
using (var f = New(0, seed))
{
    var cast = f.Accept(10000); Apply(f, Skill(f, cast, 1, 12000));
    if (f.Owner.PendingCastId.Length > 0) Apply(f, Skill(f, cast, 3, 12000));
    Check(f.Player.NoviceHunting!.Rabbits[0].Hp is >= 0 and <= 50 && f.History.Select(r => r.Revisions.PlayerAfter).Distinct().Count() == f.History.Count,
        "late root/child remain separate+1 proposals across seed vector");
}
scenarios.Add("source-linked miss and64 RNG vectors, late due stages remain separate+1 receipts");

using (var f = New())
{
    var cast = f.Accept(10000); Apply(f, Skill(f, cast, 1, 10400)); var good = f.History[0];
    foreach (var bad in new[] { good with { Damage = 50 }, good with { HpAfter = 0 }, good with { ExperienceAfter = 102 },
        good with { Revisions = good.Revisions with { PlayerAfter = good.Revisions.PlayerAfter + 1 } },
        good with { Revisions = good.Revisions with { ActorAfter = good.Revisions.ActorAfter + 1 } },
        good with { Source = good.Source! with { Row = good.Source.Row with { DamageX = 100 } } },
        good with { Source = good.Source! with { Impact = good.Source.Impact with { SeedAfter = good.Source.Impact.SeedAfter + 1 } } },
        good with { Source = good.Source! with { Cast = good.Source.Cast with { Target = good.Target with { LocalId = 2 } } } },
        good with { Source = good.Source! with { DueMs = 10399 } }, good with { NextBasicAfter = 11100 },
        good with { Death = new(good.Revisions.PlayerAfter, 100, 102, true) } })
    { f.History[0] = bad; Reject(f.Validate, "source/receipt/canonical tamper rejected"); }
    f.History[0] = good;
    foreach (Action<StoredAdventurePlayer> tamper in new Action<StoredAdventurePlayer>[] {
        p => p.NoviceHunting!.Rabbits[0].Hp++, p => p.NoviceHunting!.Rabbits[0].DeathRevision = p.Revision,
        p => p.NoviceHunting!.Rabbits[0].DropsTail = false, p => p.NoviceHunting!.Rabbits[0].PickupRevision = p.Revision,
        p => p.NoviceHunting!.Rabbits[0].ItemInstance = 1, p => p.Experience++, p => p.Tasks[2968] = 0,
        p => p.Inventory.NextInstanceId++, p => p.NoviceHunting!.NextAttackUnixMs = 1 })
    { var before = Copy(f.Player); tamper(f.Player); Reject(f.Validate, "actual canonical tamper rejected"); f.Player = before; }
    f.Owner.Whole!.ProbabilitySeed++; Reject(f.Validate, "actual active RNG stream mismatch rejected");
}
using (var f = New())
{
    f.Player.Position = NoviceContacts.RabbitPosition(6); f.Actor.X = f.Player.Position.ScriptX; f.Actor.Y = f.Player.Position.ScriptY;
    var cast = f.Accept(10000, 6); Apply(f, Skill(f, cast, 1, 10400)); var child = Skill(f, cast, 3, 10900);
    Check(child.Death is { TailCardPresent: false }, "frozen no-tail card yields no loot availability proposal"); Apply(f, child);
}
using (var f = New())
{
    var receipt = Basic(f, 10000); var p = Copy(f.Player); var a = Copy(f.Actor);
    p.Revision = receipt.Revisions.PlayerAfter; a.Revision = receipt.Revisions.ActorAfter; p.NoviceHunting!.Rabbits[0].Hp = 40;
    p.NoviceHunting.NextAttackUnixMs = receipt.NextBasicAfter; p.Hp--;
    Reject(() => RabbitCombatPolicy.ValidateComposition(f.Player, f.Actor, p, a, f.Owner, f.Owner, f.Prefix, f.History, receipt), "composition rejects unrelated actual player mutation");
    Reject(() => RabbitCombatPolicy.PreparePromotion(new OnlineState(), 1), "production promotion route rejects unvalidated/missing full owner");
}
scenarios.Add("forged source/RNG/damage/identity/death receipts and actual canonical state rejected; no-tail quota preserved; no unexpected composition fields");

using (var f = New())
{
    var authorization = f.Accept(10000); var cast = f.Owner.Whole!.Casts.Single(); var slot = cast.Slots[0];
    var context = RabbitCombatPolicy.CaptureCanonicalStage(f.Player, f.Actor, f.Owner, f.Prefix, f.History, authorization, cast, slot);
    Reject(() => RabbitCombatPolicy.PrepareSkill(f.Player, f.Actor, f.Owner, f.Prefix, f.History, authorization, cast, slot, null!, 10400, Id()), "missing issuer context rejected");
    Reject(() => RabbitCombatPolicy.PrepareSkill(f.Player, f.Actor, f.Owner, f.Prefix, f.History, authorization, cast, slot, new(new object(), context.Fingerprint), 10400, Id()), "foreign issuer context rejected");
    f.Actor.Revision++;
    Reject(() => RabbitCombatPolicy.PrepareSkill(f.Player, f.Actor, f.Owner, f.Prefix, f.History, authorization, cast, slot, context, 10400, Id()), "stale actor context rejected");
    f.Actor.Revision--;
    Reject(() => Skill(f, authorization, 1, TimeProvider.System.GetUtcNow().ToUnixTimeMilliseconds() + 100000), "future forged time rejected");
    Apply(f, Skill(f, authorization, 1, 10400));
    var saved = Copy(f.Owner.Whole.Casts);
    f.Owner.Whole.Casts.Clear(); Reject(f.Validate, "receipt cannot replace missing canonical cast provenance"); f.Owner.Whole.Casts = Copy(saved);
    f.Owner.Whole.Casts[0].CasterPosition = f.Owner.Whole.Casts[0].CasterPosition with { Map = 101 }; Reject(f.Validate, "retained cast wrong map rejected"); f.Owner.Whole.Casts = Copy(saved);
    f.Owner.Whole.Casts[0].CasterPosition = f.Owner.Whole.Casts[0].CasterPosition with { XQ16 = 1000 * AdventurePosition.Scale }; Reject(f.Validate, "retained cast far position rejected"); f.Owner.Whole.Casts = Copy(saved);
    f.Owner.Whole.Casts[0].Slots[0].Impact = null; Reject(f.Validate, "actual missing impact rejected"); f.Owner.Whole.Casts = Copy(saved);
    f.Owner.Whole.Casts[0].Slots[0].DispatchLevel = 2; Reject(f.Validate, "wrong actual source level rejected"); f.Owner.Whole.Casts = Copy(saved);
    f.Owner.Whole.Casts[0].Intent = f.Owner.Whole.Casts[0].Intent with { TargetId = 2 }; Reject(f.Validate, "canonical cast target switch rejected"); f.Owner.Whole.Casts = Copy(saved);
    f.Cancel(); Reject(() => Basic(f, 10399), "typed history time cannot regress");
    var prefixOwner = f.Prefix.CopyOwner(); prefixOwner.Whole!.ProbabilitySeed++;
    var prefixPlayer = f.Prefix.CopyPlayer(); prefixPlayer.NoviceHunting!.Hits.Clear();
    Check(f.Prefix.Promotion == RabbitCombatPolicy.DescribePromotion(f.Prefix.CopyPlayer(), f.Prefix.CopyActor(), f.Prefix.CopyOwner()), "prefix copies cannot change promotion budget/revisions/seeds/lesson");
}
using (var f = New())
{
    var receipt = Basic(f, 10000); var p = Copy(f.Player); var actor = Copy(f.Actor); var owner = Copy(f.Owner);
    p.Revision = receipt.Revisions.PlayerAfter; actor.Revision = receipt.Revisions.ActorAfter; p.NoviceHunting!.Rabbits[0].Hp = 40;
    p.NoviceHunting.NextAttackUnixMs = receipt.NextBasicAfter;
    foreach (Action<StoredActiveSkillOwner> change in new Action<StoredActiveSkillOwner>[] {
        o => o.Revision++, o => o.Target.Hp--, o => o.CooldownUntilMs++, o => o.LastCastSequence++,
        o => o.InitialGas++, o => o.PendingCastId = "forged", o => o.LastEventId++, o => o.Whole!.TargetPresent = false })
    {
        var bad = Copy(owner); change(bad);
        Reject(() => RabbitCombatPolicy.ValidateComposition(f.Player, f.Actor, p, actor, f.Owner, bad, f.Prefix, f.History, receipt), "unrelated actual active owner mutation rejected");
    }
}
using (var one = New()) using (var two = new Fixture(0, 1, 100, 2))
{
    Apply(one, Basic(one, 10000)); Apply(two, Basic(two, 10000)); Apply(one, Basic(one, 10700));
    Check(one.Player.NoviceHunting!.Rabbits[0].Hp == 30 && two.Player.NoviceHunting!.Rabbits[0].Hp == 40, "interleaved owners preserve independent canonical local-ID HP");
    Check(one.Target(1).LocalId == two.Target(1).LocalId && one.Target(1) != two.Target(1), "same local rabbit ID has distinct character authority");
    Reject(() => RabbitCombatPolicy.PrepareBasic(one.Player, one.Actor, one.Owner, one.Prefix, one.History, two.Target(1), 10000, Id()), "foreign character local ID collision rejected");
}
scenarios.Add("issuer context missing/foreign/stale, trusted time fence, retained canonical cast/slot/level/target provenance, sealed promotion inputs, unrelated active owner mutation, local ID collision");

using (var f = New())
{
    var receipt = Basic(f, 10000); var p = Copy(f.Player); var actor = Copy(f.Actor);
    p.Revision = receipt.Revisions.PlayerAfter; actor.Revision = receipt.Revisions.ActorAfter;
    p.NoviceHunting!.Rabbits[0].Hp = 40; p.NoviceHunting.NextAttackUnixMs = receipt.NextBasicAfter;
    f.Owner.PendingCastId = "forged-pending";
    Reject(() => RabbitCombatPolicy.ValidateComposition(f.Player, f.Actor, p, actor, f.Owner, f.Owner, f.Prefix, f.History, receipt), "hand-built basic cannot bypass pending gate through composition");
    f.Owner.PendingCastId = "";
    Apply(f, receipt); Apply(f, Basic(f, 10700));
    f.History.Reverse(); Reject(f.Validate, "reordered typed receipts rejected"); f.History.Reverse();
}
using (var f = New())
{
    var authorization = f.Accept(10000); var receipt = Skill(f, authorization, 1, 10400);
    var before = Copy(f.Player); var actor = Copy(f.Actor); var owner = Copy(f.Owner);
    Apply(f, receipt);
    foreach (Action<StoredActiveSkillOwner> alter in new Action<StoredActiveSkillOwner>[] {
        o => o.PendingCastId = "", o => o.Whole!.Casts[0].Status = "completed" })
    {
        var invalid = Copy(owner); alter(invalid);
        Reject(() => RabbitCombatPolicy.ValidateComposition(before, actor, f.Player, f.Actor, invalid, f.Owner, f.Prefix, Array.Empty<RabbitDamageReceipt>(), receipt), "hand-built skill cannot bypass actual pending cast gate");
    }
    before.Position = before.Position with { XQ16 = before.Position.XQ16 + 10 * AdventurePosition.Scale }; actor.X = before.Position.ScriptX;
    owner.Whole!.Casts[0].CasterPosition = before.Position;
    Reject(() => RabbitCombatPolicy.ValidateComposition(before, actor, f.Player, f.Actor, owner, f.Owner, f.Prefix, Array.Empty<RabbitDamageReceipt>(), receipt), "hand-built skill cannot bypass actual range gate");
    Check(receipt.Source!.ImpactId == authorization.CastId + ":1", "typed computed ImpactId binds cast/slot");
}
scenarios.Add("composition regenerates prepare gates against actual before: pending-basic, completed/non-current skill, out-of-range skill; ordering and exact ImpactId");

using (var f = New())
{
    foreach (Action<Fixture> set in new Action<Fixture>[] {
        x => x.Player.Revision = AdventureInitialPolicy.MaximumRevision,
        x => x.Actor.Revision = AdventureInitialPolicy.MaximumRevision,
        x => x.Owner.Revision = AdventureInitialPolicy.MaximumRevision })
    {
        long p = f.Player.Revision, a = f.Actor.Revision, o = f.Owner.Revision; set(f);
        Reject(() => Basic(f, 10000), "maximum revision rejected before overflow");
        f.Player.Revision = p; f.Actor.Revision = a; f.Owner.Revision = o;
    }
    Reject(() => Basic(f, long.MaxValue), "extreme time rejected without mutation");
    var cast = f.Accept(10000); f.Player.CombatResources!.Gas++;
    Reject(() => Skill(f, cast, 1, 10400), "actual canonical gas cannot refill behind cast history");
}
scenarios.Add("interleaved same-ID owners remain independent; revision/time capacity and actual saved gas chain reject overflow/refill");

using (var f = New())
{
    var cast = f.Accept(10000); Apply(f, Skill(f, cast, 1, 10400));
    var actual = f.Owner.Whole!.Casts[0].Slots[0]; actual.Status = "cancelled";
    Reject(f.Validate, "actual impact cannot hide in cancelled slot"); actual.Status = "resolved";
    f.History.Clear(); f.Player.NoviceHunting!.Rabbits[0].Hp = 50;
    f.Owner.Whole.ProbabilitySeed = f.Prefix.Promotion.ProbabilitySeed; f.Owner.Whole.ByteSeed = f.Prefix.Promotion.ByteSeed;
    Reject(f.Validate, "resolved actual slot requires exactly one receipt even when HP/RNG rolled back");
}
scenarios.Add("bidirectional actual resolved-slot/typed-receipt coverage rejects omitted history and impacts on cancelled slots");

using (var f = New())
{
    f.Player.Revision--; Reject(f.Validate, "empty-history player rollback below promotion rejected"); f.Player.Revision++;
    f.Actor.Revision--; Reject(f.Validate, "empty-history actor rollback below promotion rejected"); f.Actor.Revision++;
    f.Owner.Revision--; Reject(f.Validate, "empty-history active rollback below promotion rejected"); f.Owner.Revision++;
    f.Accept(-1); f.Cancel(); Reject(f.Validate, "cancelled pre-birth admission rejected even with empty damage history");
}
scenarios.Add("empty-history promotion revision rollback and pre-birth cancelled admission rejected");

Directory.CreateDirectory(Path.GetDirectoryName(report)!);
File.WriteAllText(report, JsonSerializer.Serialize(new { passed = true, assertions, scope = "dormant C# canonical rabbit damage policy and detached composition tests", scenarios,
    productionActivated = false, hostTcpTested = false, existingSaveMigrationImplemented = false, durableDeathPublicationImplemented = false,
    fixtureBoundary = "Focused synthetic owner fixtures exercise the unchanged novice v1 validator. Full normal-player lesson/admission provenance, navigation, store durability and host integration are not claimed by these fixtures." }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"PASS {assertions} assertions; dormant canonical policy only");

sealed class Fixture : IDisposable
{
    internal StoredAdventurePlayer Player; internal LearningActor Actor; internal StoredActiveSkillOwner Owner;
    internal readonly RabbitV1Prefix Prefix; internal readonly List<RabbitDamageReceipt> History = [];
    internal Fixture(int oldHits, uint seed, long experience, uint characterId = 1)
    {
        Player = new() { CharacterId = characterId, CharacterGeneration = 1, Revision = 20, Gender = "male", AppearanceId = AdventureInitialPolicy.AppearanceId,
            CreatedUtc = DateTimeOffset.UnixEpoch, Hp = 100, MaxHp = 100, Experience = experience, PolicySha256 = new string('a', 64),
            Position = NoviceContacts.RabbitPosition(1), Tasks = Enumerable.Range(2968, 10).ToDictionary(i => i, _ => 0L),
            CombatResources = new() { Policy = OrdinaryCombatTrainingPolicy.Id, Gas = 10, MaxGas = 10 },
            StarterTown = new() { Completions = new() { [278] = new(278, characterId, 1, 2, 0, 0, 0, 0, "", null) } },
            NoviceHunting = new() { CharacterId = characterId, Generation = 1, Acceptances = new() { [279] = 3 },
                Rabbits = Enumerable.Range(1, 10).Select(i => new StoredRabbit { Id = i, DropsTail = i <= 5 }).ToList() } };
        Player.Tasks[2968] = 279;
        for (int i = 0; i < oldHits; i++) Player.NoviceHunting.Hits.Add(new(2, 4 + i, 1000 + i * 700, 50 - i * 10, 40 - i * 10));
        if (oldHits > 0) { Player.NoviceHunting.Rabbits[1].Hp = 50 - oldHits * 10; Player.NoviceHunting.NextAttackUnixMs = 1000 + oldHits * 700; }
        Actor = new() { Id = characterId, Generation = 1, Revision = 20, Map = 100, X = Player.Position.ScriptX, Y = Player.Position.ScriptY };
        Owner = new() { CharacterId = characterId, Generation = 1, Revision = 10, Policy = OrdinaryCombatTrainingPolicy.Id,
            Learned = new() { [35] = new(35, 1, 1) }, Whole = new() { Profile = OrdinaryCombatTrainingPolicy.Profile,
                InitialProbabilitySeed = seed, ProbabilitySeed = seed, InitialByteSeed = 0x010d07, ByteSeed = 0x010d07 },
            OrdinaryTraining = new() { CharacterId = characterId, Generation = 1, CreationSha256 = Player.PolicySha256,
                RequestSha256 = new string('b', 64), ExpectedPlayerRevision = 5, ExpectedActorRevision = 5 } };
        Prefix = RabbitCombatPolicy.PreparePromotionFromValidatedOwners(Player, Actor, Owner); Validate();
    }
    internal RabbitTargetReference Target(int id) => RabbitCombatPolicy.AuthorizeTarget(Player, Actor, Owner, id);
    internal RabbitCastAuthorization Accept(long now, int target = 1)
    {
        Player.Revision++; Actor.Revision++; Owner.Revision++; Owner.LastCastSequence++;
        string id = $"35-{Player.CharacterId}-1-{Owner.LastCastSequence}"; Owner.PendingCastId = id;
        int gas = Player.CombatResources!.Gas; Player.CombatResources.Gas--; Owner.CooldownUntilMs = now + 2000;
        Owner.Whole!.Casts.Add(new() { CastId = id, AcceptedMs = now, CasterPosition = Player.Position, GasBefore = gas, GasAfter = gas - 1, GasCost = 1,
            Intent = new() { SkillId = 35, SkillLevel = 1, CastSequence = Owner.LastCastSequence, ExpectedRevision = Owner.Revision - 1, PositionRevision = Player.Revision - 1, CasterGeneration = 1, TargetId = target, TargetGeneration = 1 },
            Slots = [new() { Slot = 1, RequestedSkill = 35, StageSkill = 35, DispatchLevel = 1, Source = LuohanSource.Row(35, 1), DueMs = now + 400 }, new() { Slot = 3, RequestedSkill = 177, DueMs = now + 900 }] });
        return new(Target(target), id, Owner.LastCastSequence, now, Player.Revision, Actor.Revision, Owner.Revision);
    }
    internal void Cancel()
    {
        if (Owner.PendingCastId == "") return;
        var cast = Owner.Whole!.Casts.Single(c => c.CastId == Owner.PendingCastId); cast.Status = "completed";
        foreach (var slot in cast.Slots.Where(s => s.Status == "pending")) slot.Status = "cancelled";
        Owner.PendingCastId = "";
    }
    internal void Validate() => RabbitCombatPolicy.ValidateCanonical(Player, Actor, Owner, Prefix, History);
    internal string Snapshot() => JsonSerializer.Serialize(new { Player, Actor, Owner, History }, BusinessStore.Json);
    public void Dispose() { }
}
