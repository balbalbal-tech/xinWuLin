# NEXT ordinary storage backend verification

Run `tests/OrdinaryStorageHost/run.sh <fresh-report-directory>`. This uses the workspace dotnet toolchain, symbol-compatible `ordinary-growth-20261007/native-r1` Lua host, and SHA256-pinned maps. It is a real loopback TCP test, with production framing, auth, selection, navigation, scheduler, policy validation, and durable file replacement. No GUI or original native GS runtime is claimed.

Each male/female fixture creates a fresh account/character and actually earns the gender-specific261–278 chain, kills all ten rabbits, picks and consumes five tails for279, completes280/281, crafts and consumes a receipt-backed loaf for282, and purchases the nine manual upgrades to level10. No completed task, item template, balance, location, or save is imported into these positive journeys. Later cold fixtures reload only that same journey's actual committed save.

Storage-specific coverage:

- Empty/unselected owner, locked279 entitlement, keeper range and session/revision/generation boundaries
- Equipped source weapon denial; source reward and actual additional crafted-item deposit/withdraw
- Wrong quantities, unknown authority fields, nonexistent items, location mismatch and request-ID conflicts
- Same account character switch, foreign account selection, owner replacement, reconnect and movement invalidation
- `BeforeReplace` failures for deposit and withdrawal with byte-identical live/disk state, then retry
- Exact metadata/provenance preservation for canonical Items, all retained quest/growth/crafting evidence, cash/EXP/HP, and equipment/team data
- Cold deposit and withdrawal replay, unchanged current canonical state, and durable conflict checks
- All24 slots filled with distinct genuinely crafted products; failed25th deposit
- Full64bag rejection via a clearly isolated, reversible negative-only slot fault. The existing crafting stamina cap cannot positively produce64 items, and this invalid arrangement is never committed
-512 real transfer receipts, no history eviction, reserved last withdrawal and successful final emptying
- Cold-schema, entitlement, duplicated-location, quantity/source, receipt, actor-revision and item birth/consumption tampering

The copied starter/novice checks intentionally retain known source fidelity assertions. Storage is explicitly `new-ordinary-storage279-24-singleton-v1`; this does not claim the unknown source7003/805 behavior was recovered.

Reports contain earned player evidence and assertions but no login passwords or opaque interaction sessions.

Fidelity fields distinguish unexecuted original GS/story Lua from the pinned growth Lua that really executes through the verified native adapter during the manual upgrades.

The final suite uses independent concurrent male/female fixtures. Male runs with storage enabled throughout and verifies atomic279 adoption. Female genuinely earns279/282 with storage disabled, then cold-loads with storage enabled; opening is read-only and the first actual transfer adopts storage without replaying quest rewards or consumption. To run one branch: `tests/OrdinaryStorageHost/run.sh <fresh-report-directory> female` (or `male`).

## Fresh earned fixture export (opt-in, private, test-only)

Set `JX2_STORAGE_EARNED_FIXTURE_DIR` to a fresh absolute directory directly under
`/tmp`, outside the repository. An existing directory must be empty, non-symlink,
mode0700; an absent directory is created with mode0700. This mode still performs
real registration, normal character creation, actual261–282 progression, all nine
manual upgrades and the final cold login checks. It additionally walks normally to the storage keeper and verifies stopped
saved movement and terminal craft/growth timers, disposes that host, obtains its
released exclusive store lease, then copies the exact committed save bytes. It
returns **before** `StorageJourney`: no storage-capacity/history exhaustion or
reversible negative slot arrangement is exported. With the variable unset, the
ordinary complete storage suite and its report are unchanged.

Example (run from the checkout):

```sh
private_fixture=$(mktemp -d /tmp/jx2-earned-storage.XXXXXXXX)
JX2_STORAGE_EARNED_FIXTURE_DIR="$private_fixture" \
  tests/OrdinaryStorageHost/run.sh /tmp/jx2-earned-storage-report-$(date -u +%Y%m%dT%H%M%SZ) male
```

Omit `male` for independent male/female exports, or use `female` for the genuine
storage-disabled279 migration case. Enable storage in the resumed host for either
case. Reports explicitly say `mode: fresh-earned-fixture-export` and
`storageTests: false`; they do not claim rendered acceptance or a full storage run.

Each `<private_fixture>/<gender>/` contains mode0600 `fixture.json`, `auth.json` and
`save/business-world.json` under mode0700 directories. The manifest schema is:

- `schema`: `ordinary-storage-earned-fixture-v1`
- `exportedAtUtc`: actual wall-clock export time; regenerate for a new acceptance run
- `gender`, `characterId`: exact fresh character identity
- `authRelativePath`: `auth.json`; its exact shape is `{username,password,characterId,gender}`, with the original generated auth credentials for normal TCP login only
- `save.relativePath`: `save/business-world.json`; `sha256` and `byteLength`: exact copied committed bytes
- `clock.epochUtc`: Unix epoch; `timestampTicks`: final test-clock ticks; `timestampFrequency`:10000000; `utcOffsetTicks`:0; `utcNow`: epoch plus ticks
- `ready`: cold login/disposal/stopped/timer flags, earned level/EXP/potential/copper, storage receipt count0, journey storage enablement and required `resumeStorageEnabled:true`
- `authority` and `fidelity`: actual execution boundary, including no original GS/story Lua execution and actual pinned growth Lua execution

Keep the entire directory private and ephemeral. Do not print the auth file or manifest, put them
in repository reports, upload it, or use credentials from any historical user save.
No reusable auth session/token is exported. The resumed client must perform the
original QA login and character selection, generating fresh connection ownership.
The export is the same current test journey's save, never a seed or actor import.
No timestamp or state is rewritten during export. A resumed test `TimeProvider`
can be anchored at `clock.utcNow` and the recorded monotonic ticks/frequency;
never reset UTC below that checkpoint. The production `TimeProvider.System` is
also valid when its current UTC is later, because all exported timers are terminal
and retained routes are absent. Monotonic sessions are freshly bound on login. Simulated player `CreatedUtc` and
receipts are near the Unix epoch, not evidence of fixture age: use `exportedAtUtc`
for freshness. This export has no pending timers and no retained routes, but any
new GUI movement/craft still requires a clock that advances normally. The current
consumer should reject unexpected schema, changed save hash, old manifests or an
incomplete export rather than quietly using a stale fixture. Delete the private
fixture after acceptance; retain only redacted evidence and screenshots.
