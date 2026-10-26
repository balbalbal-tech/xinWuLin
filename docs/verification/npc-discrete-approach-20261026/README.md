# NEW discrete approach: parent integration evidence

This is a bounded, default-off NEW policy for the existing isolated combat-test
world, **not recovered natural NPC AI or a complete gameplay acceptance**. The
fixed publication preimage is `f04fe89af461f65c95295960992dae2ad349e204`. This report records the assembled candidate;
the subsequent publication receipt establishes its remote commit.

## Final source and parent evidence

The original 21-file packet and four-file supplement form **23 explicit files**:
15 production files (13 updates and two additions), one feature document and seven
tool/fixture files. The supplement replaces one source comment and the feature
document, and adds a legal-interleave tool. It makes no production logic change.
Frozen earlier component records remain historical, not rewritten as parent runs.

- Actual full Host build: **0 warnings, 0 errors**.
- Host SHA-256: `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b`.
- Portable PDB SHA-256: `7c6caca9870729bf2fb364edb6ed9eb7075a914026c5004a568c47b0ca64f23c`; **689 documents, zero mismatches**.
- Relative to the recorded V16 Host: exactly the 13 intended existing source
  documents changed and two were added; no document was removed. All other
  recorded PDB source hashes and embedded-resource records are unchanged.
- Assembly-reference identities match. This is not a claim that every referenced
  DLL has byte-identical contents.
- The rebuilt default V16 preflight has **89 lines**, byte-identical to published
  V16: `6ed68f8272383c6bc56206c6aa068fdaf595dc99f375983b6eef0ca3b5f74e4f`. Its 84 reviewed source pins, 43 resources and 29 runtime
  sources are unchanged. No changed production path intersects those source pins.

See [the parent integrity report](parent-integrity.json) for exact source hashes,
input manifests, fixed-commit preimages and evidence hashes, and
[the dated default preflight output](2026-10-26-preflight.jsonl) for its full result.
The 13 existing production preimages were read directly at the fixed remote commit
and matched both the worker's recorded SHA-256 and the remote Git blob. They were
not reconstructed from the candidate.

## Three distinct focused evidence sets

1. **51 original no-cast fixture checks**, on component Host
   `d28fbfdf5600be27404311056a5c8af04569c4d3614da784c201bbd5d7eb3bbd`. They cover default serialization,
   fresh-only ownership, movement/replay/tamper gates, reset, stale commands and
   readiness, pre-replace failure/retry, post-replace recovery and client projection
   contracts. A fabricated death was deliberately rejected by full replay; that
   subcase is not a legal attack/death claim.
2. **17 pure policy checks**, including 289 finite navigation vectors (129 accepted,
   160 rejected). This is source-linked pure policy evidence, not gameplay.
3. **29 subsequent checks in one legal generic C# proxy scenario**, on the same
   component Host: move → three existing skill 2107 casts (rolls 82/97/68;
   HP 144→22→22→0) → due respawn → another move with the same timestamp and receipt
   cursor → full replay and exact cold-reload fingerprint. TestRevision supplies
   the strict order; a revision tie is rejected. SourcePrimary is null, equipment
   is empty and the Area branch is not used. Existing C# RNG executes; original
   skill scripts do not. This does not retroactively expand the first fixture.

## Final actual-Host focused reruns

The frozen 51-check no-cast and 29-check legal proxy fixtures were subsequently
compiled unchanged against the final actual Host and each run once in an isolated
temporary save directory. Both passed. The final Host bytes were verified in both
runtime directories; no production shadow source was compiled. The 17 pure checks
were **not** rerun. See [the actual-Host result](actual-host/RESULT.json),
[basic log](actual-host/basic-check.log), [legal log](actual-host/legal-check.log)
and [frozen manifest](actual-host/manifest.json).

The actual-Host manifest retains historical scratch-relative names. Its four
`basic/` and `legal/` source entries map to the already included tools under
`tools/CombatTestDiscreteApproach/Fixture` and `tools/CombatTestApproachLegalInterleave`;
the exact mapping is in the parent integrity report. The remaining seven files are
preserved under `actual-host/`. Commands are a historical execution record, not a
claim that temporary scratch paths ship in the repository. No bin/obj, DLL, fixture
save or resource tree is included. Earlier component records remain distinct from
these final actual-Host runs. No further builds, tests or services were executed by
the evidence assembler.

## Preserved boundaries

- Null `Approach`, world marker and move journal remain omitted from old JSON.
  The recorded 854-byte previous default serialization has SHA-256
  `37a87c25d2ce80d9f234a743d2225b0a03c92d689256c1d8787e1034186864ee`.
  Null policy retains the fixed-spawn contract. Opt-in requires a genuinely fresh
  empty world; an old unmarked world, even empty, cannot migrate. A marked world
  remains bound to the whole rules hash.
- Selection is deterministic, one direct nav segment, lowest eligible entity ID,
  finite quantized geometry and immutable birth tether. No pathfinding, attack,
  heading, animation or original speed is inferred.
- Moves join command/respawn/upgrade history by cursor and TestRevision. Replaying
  the selected policy, observation, from/to and final Position prevents arbitrary
  walkable saved positions from bypassing history validation.
- Reset leaves Epoch and its default 16-move budget intact. Travel starts a new
  Epoch but does not erase the hard 64-move owner history cap.
- `ServerObservedOwner` is an observation input, not cryptographic historical
  position authenticity. Recomputable operation digests establish consistency.
- Private proposals and ownership/readiness/fingerprint fences protect persistence.
  Definite BeforeReplace failure discards the proposal. Uncertain post-replace
  failure requires global recovery/reload before retries or stale checkpoints.
- The private attempt throttle is not durable graph atomicity. Time/dead-owner/
  budget-ineligible polls do not clone. Eligible no-segment attempts may clone once
  per interval but never commit, save or grow persistent history.
- Approach itself does not attack or draw RNG. Shared validation can replay already
  committed C# cast RNG without advancing the live state.
- Existing client source consumes the newer position/revision/hash and snaps the
  view. This is source/fixture evidence, not a network or engine rendering result.

## Not established

No original natural AI, original movement/respawn semantics, Lua/GS execution,
network gameplay, real engine/GPU/pixel behavior, walking animation, real user-save
migration, deployment, endurance or complete runtime acceptance is claimed.
Original source authority gaps and all unrelated task/item/map admission boundaries
remain open. No active V16 lock or blanket C# byte-protection changes are needed.

Only the exact-text legacy-default JSON fixture receives a narrow `-text` attribute. A recorded `core.autocrlf=true` checkout fixture had one mismatch before and zero afterward; see [the checkout result](../../combat-test-approach/checkout-byte-protection.json). No C# source receives blanket byte protection.
