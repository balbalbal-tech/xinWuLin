# NEW Prepared response watchdog

One production line changes the explicit older NEW Prepared branch's response wait from 30 ms to 30,000 ms. The clock is milliseconds: FieldAiNow = timestamp * 1000 / frequency, and SendPrepared stores that same value. Busy covers Open, Prepare and Cancel responses. The protocol's 300 ms preparation duration is unchanged. This is not original 701 parity or the separate ObservedPrepared branch.

The branch is disabled by default. Production options explicitly enable it only with the existing lobby/manual/All31 compatibility conditions. The controlled facade defaults its option to true for these cases; its disabled case explicitly sets false. It does not run real launch parsing.

## Verified evidence

- Historical controlled comparison: 387 pinned inputs, 7 actual source files per variant, 163 BCL references plus fixed Shared. Four stages passed in 2.706 s. Before-change expected gaps: 4. Candidate assertions: 17. Open/Prepare/Cancel boundaries 29, 30, 29,999 and 30,000 ms, queued terminal receipt before watchdog, progress response, changed owner, already completed and explicitly disabled case. Compiler logs are empty.
- Separate API-only compilation: fixed published 4a58e6a3 known graph (1841 source/project files, including 1535 Client/component C# plus one wrapper) with only this line changed. One csc passed in 37.106 s total, csc 36.803 s. There are 12 preserved CS9258 informational diagnostics, zero warnings/errors, 2480 generated C# files, and the three Prepared generated method bridges.
- API summaries bind the private original plan, full input/source inventories, output identities and generated inventory by hashes. The package carries only the relevant generated excerpts and compact graph evidence, not every source or generated file. The public reader validates this recorded evidence, not a new full-graph/PDB reconstruction.
- The earlier API a1 was never compiled: a Python empty-output gate incorrectly counted precreated dotted directory names. It remains preserved; a2 corrected only that file gate and output paths. Do not describe a1 as a failed csc run.

## Boundaries

The fixture uses real whole Prepared partial/state/dispatcher, whole _Process and clock property. Queue/lease/sender/All31 reservation/UI/life fields and unrelated ticks are explicit doubles. Fail records only; it proves neither disconnect nor cleanup. No Host, network, original 701, native input, actual Main instantiation, resources, Auth or Store ran. The API window executed compiler and the existing Godot generator, not its output DLL or engine. Known source compilation is not exhaustive assets/textures or resource validation. No change to skill39 L1/42 permissions, settlement or protocols.

## Read or reproduce

Run only the read-only consumer:
```
python3 -B tests/PreparedResponseTimeout.Checks/validate_recorded.py --repo . --models
```

The source check is version-bound to this exact candidate plus its fixed 4a58 collaborators. It does not silently adapt later changes. Complete fixture sources, old/new RSP templates, original 387-input record, projected original calls/receipt and logs are included. Logical path tokens replace private paths; execution-policy fields are omitted. These projections are not byte-identical raw calls, and raw identities are separately retained.

To prepare a fresh controlled reproduction using existing matching SDK 8.0.428 and Shared DLL/PDB:
```
python3 -B tests/PreparedResponseTimeout.Checks/prepare_reproduction.py --sdk /path/to/existing/dotnet --shared-dir /path/to/existing/shared --out /path/to/fresh/window --repo .
```

This only checks inputs and writes a new plan. It never downloads or starts anything. Its smaller operational pin set is not the historical 387-pin audit window. Running it later requires separate authorization; no portable execution or API reproduction is claimed. SDK, PE/PDB binaries, full canonical graph and engine resources are not distributed here.

## Historical archive after Prepared feedback fix

The default reader and prepare-only recipe now bind fixture/RecordedPrepared.cs (4249 bytes, SHA-256 867f4d5fc81e57d41d2eca5a1fcc04a5b544e620b028e4a64440a128c976583b, original production Git blob 44f5764ab0b5baa6f85aacc4d5b2145d102b6ffd). This is byte-for-byte the source originally compiled, not a claim that the historical compiler read this new archive path. SOURCE-BINDINGS retains historical_path and all original hashes. Program, assertions, logs and receipt are unchanged. The old reader rejects the newer null-feedback candidate; the updated default validates the archived same record. Explicit --repo still requires the historical exact production identities and is expected to reject that newer candidate. Use the default command without --repo to inspect or prepare the historical 4+17 reproduction. This migration does not rerun those C# tests or prove their behavior on the newer candidate.
