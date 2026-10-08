# NEW fixed-base headgear host verification

Run `tests/HeadgearUseHost/run.sh <fresh-report-directory> male` or `female`.
Run branches sequentially while holding the heavy-build/host lease. The runner
uses the workspace dotnet toolchain, the verified ordinary-growth Lua adapter,
and SHA256-pinned maps. This is actual loopback TCP host verification, not GUI
or original GS execution.

Each branch creates a fresh account and character, earns 261–282 through normal
movement, interaction, ten rabbit deaths/five tail pickups and a real completed
loaf recipe, and cold-reopens its own newly committed test save. The male branch
performs nine real manual upgrades; the female branch stays at level 1. No
historical user save, imported item, completed-task grant or fabricated positive
inventory is used.

Coverage:

- Real 281 bag storage, refusal while stored, actual withdrawal and same-cell use
- Ownership, item generation, stale actor/session, pending craft/growth, save
  rollback, duplicate/conflicting operation IDs, second use and cold replay
- Real additional crafting before and after use; actual city reward and crafted
  product deposit/withdraw after adoption; caps remain bag-only and unequipped
- Fresh pre-domain serialization/deserialization and omission of HeadgearUse
  when null; old absent-domain acceptance semantics unchanged on read-only
  corruption clones, never persisted as positive state
- Refusal to adopt the new domain when a city reward or completed craft product
  retains its issued ID but has a retyped tuple and catalog hash; staged refusal
  preserves the committed bytes and does not issue or consume
- Post-adoption full validation rejects both retained retyping regressions with
  `headgear_issuance_metadata`, before storage history can mask the issue
- 60 independent metadata mutations per gender across retained city/craft items
  and consumed craft/tail/headgear objects. Each is checked through full save
  validation and the headgear domain directly, proving consumed binding even
  where an older validator also rejects it
- City medicine quantities 1, 19 and 20 remain admissible on read-only clones;
  these are compatibility checks, not an invented medicine-use transaction

`headgear-conservation-<gender>.json` records the two focused regressions.
`headgear-issuance-metadata-<gender>.json` records each negative field and both
rejection codes. `report.json` counts the entire journey, not distinct headgear
cases. The original pre-fix female run is retained separately as an expected
failure: both focused corruptions were admitted before the fix.

Limits: the suite does not run the inherited full storage-capacity/history
helper. It does not claim full64 bag, exact1000 carrying-weight, concurrent
connection stress, rendered Godot/Windows interaction, original GetBody or
AddItem argument interpretation. In this finite gameplay domain, reaching281
consumes all five tails and at most50 loaves can be crafted with100 stamina, so
at most55 live instances exist before282 (54 after its loaf consumption). Even
unequipping the starter item cannot fill64 cells. Fixed retained weight is at
most42 after cap use, far below1000. No fake positive capacity state is admitted.

The opt-in JX2_HEADGEAR_EARNED_FIXTURE_DIR exporter accepts a fresh private
directory directly under /tmp and exits before the headgear journey. It runs
male/female setup sequentially, verifies each real unconsumed281 reward and
normal gender-specific growth, and copies exact committed bytes after host
disposal. Its headgear-earned-fixture-v1 manifest is setup proof, not headgear
acceptance. The graphical runner verifies that hash before starting the client. Keep any exported credentials private
and ephemeral. Default tests remove their isolated temporary save directories.
