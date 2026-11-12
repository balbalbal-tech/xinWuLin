# All31 scope helper: actual 43 synthetic checks

Base: xinWuLin main 0aa7c4ac595858434a01b0e5e39ab063f5f8dd8e. This release adds tests and evidence, not production changes.

## What actually ran

One official direct-csc stage exited 0 with no diagnostics. The overall compilation window exited 1 because its subsequent static verifier incorrectly required the reference PE to have the DLL characteristic. The selected target was exe: the reference kept DLL=false, had entrypoint 0, the exact ReferenceAssemblyAttribute, zero resources, and 194 managed `ldnull;throw` stub methods. The implementation PE has entrypoint 0x0600001b and 318 methods. Both AssemblyDef identities match. Their MVIDs correctly differ.

The original exit 1 was retained. A separate read-only proof used a narrow console-reference rule, passed 14 negative metadata cases and rechecked all 7 source/PDB documents, 8 private source/identity resources, AssemblyRefs and the exact Shared 271-document/11-resource dependency. No recompilation was performed to fix the verifier assumption.

A new explicitly postfailure-aware admission bound that successful csc capture and independent proof while preserving the failed whole window. The separate managed run exited 0, emitted all 43 exact ordered checks and final PASS, and its independent outer verification accepted the complete exec/poll/identity/accounting chain. This does not retroactively turn the original compile window into success.

Actual implementation SHA256: 0b816b4ed6a040285f6119d907cdf0db616877ed04c2e13444a5dda2eaa79cfc.
Actual PDB SHA256: aaa42eb2a8f93ecb5a8afd2e4855f65731f7d34a6ad91e6224661047616a89fa.
Actual reference PE SHA256: b6e3ab7f389cd1f1bc628b8c7b73229431c24fdcc65ada7b32b57d4d1eecd179.
Original failed compile result SHA256: c87938b417e5cfdb90a3f97dc01002308c9b07fc872d020e9e2705383cc19cd9.
New successful run result SHA256: 48153ec1d286fb1c95ff2052de572f8a172d3dcf46b3d699a74f8f6987aea75b.
New raw outer SHA256: 4066f3c217651030c218811a8a03bd859b4b625ebf90e46b9fd8f585b6f9da4e.

Run whole-window elapsed 7.58 s, sampled group RSS 94,679,040 B and single RSS 56,475,648 B. Two final owned-process scans were empty; the shared lock was released and closed. New execution allocation 3,866,624 B includes the retained failed compile output. These are sampled/observed values, not an OS-enforced quota or safe Map25 engine budget.

## Included evidence and limits

The fixture sources exactly match the actual 7 executed inputs. Catalog, Registry and Contracts were fetched at the stated current main and confirmed identical. CASES.json remains the original plan; ACTUAL-CHECKS.log is the actual output. The portable csproj and verifier are newly prepared and only statically checked. No new build or managed run was done for packaging. The portable recipe references an existing Shared; it does not claim bit-identical reproduction of old local PDB paths/private resources.

The 43 checks prove exact-set helper behavior using real Catalog compilation/restriction with synthetic memory-only configuration and navigation. They do not validate original 29-native-plus-two-road assets, complete WorldSave/Entry compilation, pre-write directory rejection, Store transactions, character creation/selection, ordinary client startup, map loading, PNG decode, native Godot, GPU rendering or networking. Wrong/empty population diagnostic strings being accepted with a complete map set are intentional tests of the existing helper contract, not authentication bypass claims.

The proposed earlier Entry gate still needs separate production integration and complete-type verification. No historical compile guard, download plan or engine-ready claim is included in this test release.
