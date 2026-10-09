# Task273 objective navigation

The existing task journal sends an accepted, unfinished273「牛刀小试」to 武师, even while its three practice targets remain alive. This small client-only overlay instead navigates to a living target from the currently verified server training snapshot. Once the server marks the objective3/3, the existing teacher navigation resumes.

Original source: GS `5988037fa7f800370581c30c23d3b12a37655a9c`; task273 accepts after272, condition825 requires three 新手练功木桩 defeats, and rewards248/252 are80EXP then500Money. Exact full-file identities and selected rows are in SOURCE_CONTRACT.json. Existing server conditions, counters, kill credit, rewards and all GS35/36/storage code stay unchanged.

NEW convenience rule: choose the closest living practice target by Euclidean distance, then the lower target ID for exact ties. The existing modern server target policy, positions and navigation remain NEW managed replacements; this does not establish original GS auto-navigation.

The click requires the exact displayed story, owner, generation, revision, saved movement/session and matching world/training snapshots. Existing envelope validation rejects missing/despawned, foreign-map, malformed or replaced targets. Dead targets are excluded. If snapshots disagree, only read-only refresh is requested; the player must click again. There is no deferred move, automatic attack, pickup, dialogue or turn-in.

Scope: task273 only. Other quest navigation is unchanged. Modified files are the journal model, journal controller and retained journal UI binding; no original prefab, asset, protocol or persistence schema changes.

Validation commands (baseline can be `.` after integration):

```sh
python3 scripts/verify-task273-navigation-source.py <baseline-root>
bash scripts/check-task273-navigation-model.sh <baseline-root> --lease-granted
```

The standalone test compiles read-only shared/envelope sources from the baseline into its own small test assembly. It never builds baseline projects or modifies their build outputs. Source-wiring checks and model tests are not controller/Godot/runtime acceptance. The final complete client build passed with zero warnings/errors. Model173 and source-wiring47 checks passed. Native retained-UI pointer/TCP checks passed31 assertions in the normal window and31 after an explicit programmatic resize to1100×740. Actual close-button and unrelated-description checks passed. The same final DLL passed old journal52, GS36 presentation693 and old35 UI18 checks. See VALIDATION.json for qualifications and preserved warning/timeout evidence.

Native test contexts are synthetic, bound to the stable target shape of a prior genuinely earned273 checkpoint (nine hits, three deaths). Outbound TCP is real, with exactly three explicit Move requests and one read-only StateRequest per pointer run; the fixture peer does not execute gameplay movement. No new full earned273 journey is claimed. Actual Windows runtime remains untested.

For a previously built client and an existing desktop, set GODOT to the verified Godot .NET executable, then run one bounded mode:

```sh
bash scripts/check-task273-navigation-native.sh . <fresh-output> pointer --lease-granted
bash scripts/check-task273-navigation-native.sh . <fresh-output> resize --lease-granted
bash scripts/check-task273-navigation-native.sh . <fresh-output> close --lease-granted
bash scripts/check-task273-navigation-native.sh . <fresh-output> regress --lease-granted
```

Pointer/resize modes wait for actual clicks on the original task-status text. The close mode waits for the original X button. No synthetic pointer injection or automated attack is performed by these added harnesses. The pre-existing regression scenes use their existing engine-injected UI actions. All production source/preimage identities are recorded in BASE_PREIMAGES.json.

The initial capped build's analyzer-memory warning and a pointer-input timeout are retained locally. GS36's693-check exit0 smoke still logged ObjectDB instances leaked at exit; it is not represented as warning-free or fixed. Shared OOM/kill counters increased in an earlier interval with unknown attribution and remained unchanged across the final native checks. Frozen baseline files were never modified.

## Input-binding scope qualification

The final ordinary pointer run used4988 bound inputs. The programmatic-resize run used a4990-input verified union, adding only the two resize-harness files; all earlier hashes stayed unchanged. The later close-button and old journal/GS36/old35 regressions used4992 inputs, adding only the two close-probe files. Its4992-entry before/after snapshots are exactly equal. This is not a claim that4992 inputs were present in the earlier runs. The exact closures and additive records are in INPUT_BINDING_QUALIFICATION.json.

Packet revision2 corrects ZIP executable modes for the two shell runners and clarifies these evidence scopes. Production code, tests, original warnings/timeouts and the tested client binary are unchanged; no build or runtime rerun was performed for this packaging/documentation correction.
