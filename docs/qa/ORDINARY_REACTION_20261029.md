# Default ordinary monster reactive facing — NEW, 2026-10-29

This increment is automatic in the existing ordinary manual/all-map server and client entry. It adds no launch flag or BAT. It is **reactive target/facing only**: not active sensing, pursuit, retaliation, player damage, multi-player threat reconstruction, or recovered original GS AI.

After the existing authoritative combat journal commits positive damage to a still-living monster, the single authenticated character in that world is selected. Direction is computed from actual server coordinates. Complete committed health and current state precede the reaction packet (63053). Replayed/rejected/zero-damage/lethal hits do not produce it. Field test modes retain their independent owner and never double-send ordinary reactions. No persistent schema migration is introduced.

## Source-derived capability, not a map admission list

The table projects all 3,376 original Unity prototypes (model, combat/undead/keep-direction flags and run speed). NPCs/noncombat/dead/locked/immobile sources do not react. In addition, a source whose ResourceModel resolves to an exported zero-skin, zero-animation prefab is known static and excluded. This catches 13 source prototypes with static woodstake resources but nonzero movement flags without hard-coding their IDs. No map/spawn/prototype whitelist is used. The rules are explicitly NEW and do not interpret Unity aiScriptId as a PC GS policy number.

Source inputs: original worlddb SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`; decoded CharPrototype SHA256 `774974775d62334cf163322eea719c9ba6195ed73fe713e3c2d3f7313fc9c9ae`. Source/config provenance is offline evidence, not another runtime file hash/length startup gate.

## Actual server validation

- Source eligibility/direction pure: 16 checks passed, including original mobile-flag/static-body counterexample, wrong model/role, unknown prototype, zero/nonfinite vector, and duplicate source rows. Prior 15-check intermediate is retained, not substituted for the final 16.
- Final full Host compilation: 17.525 seconds, 787 compiler inputs / 248 references / 59 resources / 8 analyzers, zero warnings/errors. Shared compilation: 5.523 seconds, 214 inputs.
- Real loopback Host + TCP: 18.584 seconds, fresh ordinary save, original map navigation and normal movement to entity 100013186. Four legal attacks yielded three living, correctly scoped server-direction events and one lethal suppression. Replay was rejected without mutation or event; a real readonly response was the stream barrier. Host and probe exited zero, 86 runtime assembly identities/references were checked, all owned groups and locks released cleanly. 117 ordered checks include repeated movement observations, **not 117 gameplay features**.

Probe source is the actual executed source. The repository-relative project wrappers are supplied for developer reproduction but have not themselves been separately rebuilt; no absolute scratch HintPath or compiled DLL is published. The production Shared assembly is supplied to the wire project through `ProductBin`; the wire probe accepts port, fresh-save directory, result JSON path, and repository root. Runtime token is read locally and never written to QA output. Normal players still use only server.bat/client.bat.

Client full/native/main evidence is a separate joined report. Server TCP PASS alone does not prove visible turning, Windows rendering or full all-map AI.
