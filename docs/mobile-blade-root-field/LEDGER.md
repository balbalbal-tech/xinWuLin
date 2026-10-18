# RootField29 accepted-target ledger

## Scope

This is the independent fresh/default-off `new-mobile-blade-root-field-25-8-v1` world. It extends the already accepted single-target RootCombat test to the existing 29 map-8 source entries with prototype 1183/model 4058. It does not add a second spawn list. The shared Field contract derives and sorts that existing directory; its exact identity/coordinates/heading/weapons digest enters the new world marker.

The old menu-23 single-target RootCombat world remains version 3 and target 28732. The no-damage action demo remains version 2. Field uses world/cast/RNG-owner version 4 and an independent fresh-save error. No old marker, item, source instance, receipt or seed is migrated. The same two source/display definitions and action catalog version 3 are reused, since their arithmetic has not changed.

## Ownership and identity

Only two existing Store leaves change. Nullable `StoredMobileTumoCast.TargetUid` preserves the exact older JSON shape. It is mandatory and directory-bounded for every accepted Field cast, including cancelled casts without impact. Non-Field worlds reject a non-null value. Each accepted cast freezes UID, Host world epoch and source creation generation. An operation replay with a different UID/epoch or (Field only) creation is rejected before proposal mutation.

`StageImpact` accepts the actual current target UID as its final optional argument. In Field it must equal the frozen accepted UID; in old worlds the argument remains null. The impact identity is written from the accepted cast, never from a later selection. Stored impact UID/epoch/creation must all match the accepted receipt. The Host still owns scope/known/held-object identity, real health lease and whole-save publication; these Store checks do not substitute for that authority.

The one existing blade inventory/source receipt and item seed/time/serial are unchanged. The same per-owner RNG stream, actual random draws, arithmetic, MP1 acceptance, source health/death/540 replacement and HP maximum 144 are retained. The proposed 1440-HP endurance option is not implemented here.

## Cold validation

Cold validation replays recorded arithmetic only to verify the private seed/draw/revision chain and accepted/impact identity. It does not invoke a runtime NPC, apply HP, emit 176, or replay an effect. Old RootCombat v3 hash construction is unchanged. The new Field marker includes its directory digest plus that prior rule/configuration hash, keeping population identity separate from unchanged damage definitions.

## Joint interfaces

- `MobileTumoDemoPolicy.Open(state, enabled, fileExisted, rootCombat, rootField=false)`: the last flag requires the shared internal root executor flag, not the old peer capability. Host passes rootCombatEnabled OR rootFieldEnabled as the executor argument.
- `MobileBladeRootCombatPolicy.Open(state, fileExisted, field=false)` selects exactly one marker; wrong-mode saved data receives the corresponding separate-fresh error.
- `SingleWorldEnabled`, `FieldWorldEnabled`, `WorldEnabled`, and `LedgerVersion` select v3/v4; they do not authorize a peer.
- `StageAccept(..., definition, targetSessionEpoch=null, targetUid=null)` requires the actual Field UID.
- `StageImpact(..., hpBefore, targetUid=null)` verifies that same UID.
- `TargetUidFor(state, acceptedCast)` supplies the strict accepted identity to Host replacement/retirement checks.

Host/shared contracts and lifecycle are owned by the Host author. Arithmetic, equipment Store and the accepted single-target fixture remain byte-identical dependencies.

## Limited validation

`tests/MobileBladeRootField/BladeRootFieldReceiptChecks.cs` is linked into the one real Field TCP project, called after completed impacts on two distinct targets. It supplies eight grouped private-clone checks: v4 roundtrip/one blade, exact source directory/no guide, required bounded accepted UID, accepted/impact and replay identity, epoch/creation, wrong actual impact target without mutation, separate marker rejection without migration, and deterministic RNG/max-HP/live-state preservation. The marker rejection check substitutes only an old marker to prove early mode rejection; it does not claim a complete old-world migration test.

The fourth joint build and first actual TCP run completed naturally with exit 0. Build reported 0 warnings / 0 errors. The TCP reported 82 checks, including these eight grouped private-clone checks; they are not eight additional TCP runs. Its evaluated lock contains 1,247 actual inputs across 69 projects, including both Store leaves and this helper as real Compile items. All five candidate leaves and all 1,247 locked inputs were independently read back without drift. The ledger production/helper sources needed no runtime revision.

Two different targets, UID 28782 and 28783, each received one actual normal root (1038 and 11027 respectively): natural hit 144, committed HP 144→0, exact MP1 acceptance and 85 update, ordered witness/176, source death, source delay 540 and 83/new 82 with a new creation. After the source death continuation, the old dead creation legitimately held HP1; that later source state was verified separately from the impact receipt's HP0. The actual known directory reached 29 rows and every row matched its current source creation. Cold reopening preserved the exact blade, casts and private RNG state; no historical 176 or health replay was emitted/applied.

Both actual hits succeeded; this run does not claim to have observed a live miss. The preserved HP144 is the existing NEW test baseline, not an original source maximum-HP claim. The earlier fixture log label `original144` is retained as run evidence only and must not be used as original-balance evidence. The wait also allows existing idle MP regeneration: each acceptance proves its own MP1 delta, not a cumulative subtraction from the first login's MP.

Three earlier joint build failures are retained: Host CLI local-name collision, test observer missing PacketReader import, and the subsequent broad-import Packet ambiguity. No TCP ran in those three attempts. Exact Host/test fixes belong to their separate revision receipts; none altered these five candidate leaves. Whole-field GUI, 29 individual combat runs, a live miss, and high-HP practice remain unclaimed.

### Exact evidence

- Joint run directory: `mobile-blade-root-field-host/validation/fourth/` (build/TCP logs and natural `.exit` files).
- Evaluated lock: `BUILD_INPUTS.json`, SHA-256 `5edb9a4a78474deca03566694fb3e2adf5a9d692482464c769d05eeaf6d954b1`.
- Host post-readback: `POST_READBACK.json`, SHA-256 `e427421a64407333a22fa50541947104e3040e40237e9b669fec8276e2f2196a`.
- This ledger's `FINAL_DOC_RECEIPT.json` pins the five actual leaves, all run/failed-build log identities and the independently repeated input hash check. It changes only this result document; original candidate, source pins and run inputs stay archived.
