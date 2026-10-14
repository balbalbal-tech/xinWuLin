# Pre-checker scalar and task-counter leaves

## Result and source boundary

New isolated `PlayerPreCheckerLeaves` module recovers three bounded operations:

- `GetChatController4ba3c7`: one QWORD read of GOT slot `0x1e8bc38`, returning the static `KChatCtrl::ms_inst` object's address. There is no second pointer dereference, key read, guard, lazy initialization or allocation.
- `IncrementConfiguredTask9e6a6a`: three independent live manager DWORD observations, two formations of task member `savedPlayer + 0x68f8`, the genuine published task getter and setter, wrapping32 increment, and ignored normal setter result.
- `StoreElapsedRawCounter4e22ae`: one global GOT read, one raw DWORD +24 read, one original Player +300 read, then a wrapping32 difference written to original Player +8717c.

The unchanged source study is `SOURCE_STUDY.md`, SHA256 `873b1671800defbf5671f12aef64cc76b35cbdb32a1dc153c293a133342d2259`. `PINS.json` SHA256 is `5ac762b169f9bd733fc1f9d9aaadd74f5d7a2fa13d9184efbaad208ca87b0e6d`. Six narrow ASM ranges contain 338 contiguous instruction bytes and are compared with the pinned original ELF. The original GS was never executed.

## Exact task behavior

K1 tests equality with zero. Negative nonzero K1 still reaches a fresh K2 read. K2 is passed to the real `GetSaveVal7e61e2`; invalid signed K2 naturally returns zero without reading task storage. Key zero is valid. A captured value V of zero returns before K3. Every other V forms low32(V+1), including -1 to zero and INT_MAX to INT_MIN.

K3 is then freshly read and passed to the real `SetSaveVal7e6212`, with `needSync=0`, `accessCode=0`. Invalid signed K3 uses that setter's normal rejection; it is not a new exception or a manager-level guard. K3 can be zero. The setter's destination old value is independently loaded from K3's slot; it is not the value captured from K2. The original saved Player determines both task-member addresses. Neither the current task owner nor a pool/current selection replaces it.

The constructor builds the genuine `Recovered_PlayerTaskSetter` with the exact same `IExternal_PlayerCallbackMemory` instance used by these leaves and all mandatory providers. This is NEW binding plumbing preventing split backing stores. It contains no replacement dictionary, copied setter logic or alternative access policy. Setter source/project and transitive pre-checker/intrusive dependencies remain byte-identical to fixed main `48b0558e107ff5dc37b63e76cad5bd821e56f7ce`.

Consequently, protected access mismatch still runs the setter's two diagnostics and returns normally without store. needSync zero still performs the raw store, eligible mission callbacks and later reached owner/null/link loads; it skips change-event/native-send behavior. Normal return zero does not create a new caller abort or retry. Exceptions preserve all already committed stores and callback effects; nothing is caught, replayed or rolled back.

## Scalar and manager precision

Global +24 has unresolved units and epoch. It is not accepted-frame +1c, a host clock or a Region time argument. No clamping, sign eligibility, division, seconds/frame conversion or conditional store is introduced. The scalar's global identity and counter value are captured once; callbacks on later reads do not cause resampling.

The manager GOT relocation is evidence for an object address, not a pointer-to-pointer. Live manager key storage remains mandatory. An observed zero GOT value is returned unchanged by the leaf, whereas an unavailable GOT read throws. There is no BSS-zero assumption, initialization inference or fabricated manager state.

## Managed boundary and remaining integration

All external providers and the same live memory backing are mandatory. Null provider references are rejected at construction; external methods are called only on reached paths. Missing bytes, configuration, mission mappings or diagnostics throw instead of producing invented zero/success values. Checked opaque-address formation is a NEW managed safety domain. Arithmetic on source DWORD values is explicitly unchecked low32. Caller serialization is required; synchronous provider callbacks may mutate live storage.

These small methods expose no complete WorkA/WorkB segment or visit authorization. The inspected WorkA callsite places local queue processing before manager getter/wrapper, and WorkB places its conditional callback before scalar sampling. Tests demonstrate caller-composed sequencing and late observation without claiming to implement those earlier callbacks or whole segments. Real global/manager/Player storage, owner binding, other segment operations and visit qualification remain integration responsibilities. No Host, network, scheduler, chat lifecycle, database completion or mobile mapping is supplied.

## Evidence

`TEST_EVIDENCE.md` and logs describe 71 final Debug/Release tests and 18 independently compiled, test-rejected mutations. `BUILD_INPUTS.json` seals 11 non-generated inputs; `FIXED_MAIN_DEPENDENCIES.json` records six unchanged fixed-main source/project blobs. `PDB_CLOSURE.json` binds ten actual DLL/PDB pairs and their retained source documents. `ARTIFACTS.json` identifies binary and runtime files retained outside the Git overlay.

The final restored source is rebuilt in both configurations after mutation tests, with input hashes sealed before and compared after the builds. SDK 8.0.425 is used serially with `-m:1 -nr:false -p:UseSharedCompilation=false`, no external packages and explicit build-server shutdown. The separate localqueue candidate and its frozen 63-file overlay are untouched.
