# Explicit source-runtime map bindings

This checkpoint contains ten production paths over `b761e6f320a68d0e44b9b3f3cc6c5291931d9bec`, three independent test programs, and small reproduction helpers. It does not include original GS payloads, PAK files, native binaries, authentication, saves, or raw execution logs.

## Scope and identity

- The definition library retains 693 GS IDs, 255 shared stems and 318 server-1 selections. These are source-data observations, not live maps. Its four witnesses are three original GS inputs and one derived catalog. No all-region decoding or original GS execution is asserted.
- The strict NEW configuration explicitly relates mobile 8/25 to GS 105/100 and resource 10008/10025. Only the existing west display projection is admitted; city remains identity-only. Original projection and resource closure stay Unknown, and no additional maps are activated.
- Four actual Host components consume the binding. Schema 2 is required; missing bindings and downgrade attempts fail before payload/save creation instead of reverting to constants.
- `tests/SourceMapDefinitions/Program.cs`, `tests/SourceRuntimeMapBindings/Program.cs` and `tests/SourceRuntimeBindingStartup/Program.cs` retain the exact already-executed test bytes. The definition and binding projects use repository-relative links. The startup project accepts an explicit `HostBin`, defaulting to the normal repository Host output directory.
- The ten production paths are byte-identical to the independently compiled and identity-audited Host composition. Four original Shared inputs are linked, not copied into this checkpoint or replaced by stubs.
- The single added `.gitattributes` rule preserves the exact binding JSON. This is not a broad checkout policy change. Use a byte-exact checkout for hash-pinned reproduction, for example disable automatic newline conversion when creating that checkout.

`REPOSITORY-REQUIREMENTS.json` records production before/after identities and parent dependencies. `INPUT-REQUIREMENTS.json` identifies external witnesses and historical TCP inputs. `PACKAGE_FILES.json` verifies the declared repository leaves, excluding itself; the Git commit is the independent publication identity. None of these files is a runtime service authorization.

## Recorded validation, separated by layer

The prior definition test passed 5,231 checks, including 46 required rejections. The prior standalone binding test passed 2,862 checks, including 758 rejections. Neither substitutes for the other.

The prior complete Host build had zero warnings/errors. Its 71 product and two test DLL/PDB pairs were audited against actual compiler inputs. Startup passed 29 checks, including nine rejections, without opening a Host listener. Separate real TCP validation passed 376 checks, observed 303 live entries/five templates, and traversed 8→25→8→25 with exactly one opcode 47 and one opcode 49 on each segment. The public source-world contract remained byte-identical to the clean baseline.

The relocated helper has now been executed independently: all seven steps exited zero, and the three small builds had zero warnings/errors. New results were 5,231 checks (46 rejection cases), 2,862 (758), and 29 (nine), plus eleven Python migration checks. Rejections are subsets, not additional totals. All 397 independently checked input pins stayed identical; the private repository retained exactly 30 files with no additions, deletions or byte changes. The helper separately tracked 360 input files. It reused the 71 audited Host product assemblies without rebuilding Host or repeating TCP.

After execution, only this README, the small result summary and its derived package hash list were updated; production, test programs, projects and runner bytes remain those actually tested. Godot portal UI/prediction, Client Business repair, other-map activation and original GS execution are not covered. `VERIFIED-RESULTS.json` keeps those boundaries explicit.

## Reproduce the three small tests

Run the helper on Linux (including WSL), using Python 3 and the official .NET SDK 8.0.426. Other operating-system runner behavior is not claimed. Supply:

1. A byte-exact checkout of this checkpoint and the four original Shared inputs from its parent.
2. The four definition witnesses from the existing GS source-catalog checkpoint identified in `INPUT-REQUIREMENTS.json`.
3. An original, valid schema-1 source launch file and the original loose-table/visual files it references. These are read only and are not included here.
4. The existing maps PAK and map-8 navigation file, matching the listed pins.
5. A previously built, independently audited Host output for these exact ten production sources. Supply its product file manifest (`path`, `bytes`, `sha256`) and its actual PE/PDB identity audit (`success`, `errors`, `assemblies`, and each assembly's name/DLL/PDB SHA). The manifest must contain exactly 71 product DLLs and their PDBs, not old test DLLs. Different rebuild paths/SDKs can produce different binary hashes: each run records and checks its supplied actual build identities, rather than requiring the historical build's hashes globally.

The runner does not build the Host, fetch assets, start a network listener, or repeat the TCP test. It copies only declared source inputs and the audited Host product closure into a new private work directory, builds three small test projects serially, and records the supplied dependencies' before/after hashes. All small build outputs go to a separate artifacts directory. The copied repository must gain no new files; the copied Host may gain only the new startup test DLL/PDB. The supplied checkout and external inputs must stay byte-identical.

From the tool directory, with paths chosen for your machine:

```sh
python3 verify_package.py --checkout "$CHECKOUT" --definition-inputs "$DEFINITIONS"
python3 verify_package.py --execute --checkout "$CHECKOUT" --definition-inputs "$DEFINITIONS" \
  --original-launch "$ORIGINAL_LAUNCH" --dotnet "$DOTNET" \
  --host-bin "$HOST_BIN" --host-manifest "$HOST_PRODUCTS" --host-identity "$HOST_IDENTITY" \
  --maps "$MAPS_PAK" --navigation "$MAP8_NAVIGATION" --work-dir "$FRESH_PRIVATE_OUTPUT"
```

The work directory must not exist and must be outside the checkout/witness tree. Do not reuse a live save directory. Original launch fields are preserved; `prepare_launch.py` creates a new schema-2 file using exclusive creation, checks witness/binding hashes, and rejects duplicate JSON keys. The runner separately tests duplicate keys (including nested/case variants), existing output, wrong profile/schema, wrong pins and missing inputs before the managed tests. Its three managed summaries must independently show 5,231/46, 2,862/758 and 29/9. Detailed private outputs may contain local paths and must be reviewed before sharing.

For migration-only Python checks, use `--migration-tests-only` with checkout, definition-inputs, original-launch and a fresh work-dir; this does not compile or validate Host behavior. To rebuild the Host elsewhere, build the actual repository `server-business/Online/Jianxia2.BusinessHost.csproj` normally and produce new full compiler/PE/PDB identity evidence before using the fast test path. The historical full-Host/TCP record is not a substitute for that new build's identity.
