# Fixed Li Feng Shou source-script binding

The selected bounded mobile profile now binds the verified original 38-byte script path and its native U32 hash0x4D26EA8F to the same live ordinary NPC root used by movement, discovery and dialogue proof. SourceScript is retained as one stable identity object. Every entry.SourceScript read validates the actual root's entire80-byte path region and four-byte ID through its held authority before returning that object. Existing RPC Open/Choose proof therefore consumes real binding state without changing its reference-equality or target-lifetime fences.

## Evidence and scope

GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. SetNpcScript E4AF64's reached writes are strncpy atE4B17C into NPC+1058 (80 bytes), finalNUL atE4B185/+10A7, then raw original-path F5680B hash atE4B1A0 and DWORD+10F8 atE4B1AB. The exact original autoexec literal, source blob and hash are in LIFENGSHOU_SCRIPT_ID.json. This fixed immutable input is inside the existing Pak.FilenameHash scalar domain; no Unicode/SHA/sequential replacement identity is used.

This is an explicitly NEW finite cross-version admission for the one actual24860/1449/4134 owner. Binding goes through runtime pool/liveness gates and the actual held FiniteWalkAuthority; no arbitrary path or memory-write API is exposed. It requires the fresh kind0/flags0 source domain, actual positive pool index, original empty-path/ID0 constructor facts, an unpublished projected owner and one-time binding. Native SetNpcScript's disallowed flag80000000+kind6 combination cannot pass this stricter finite domain. Existing host identity validation establishes the fixed map/template/name/source association before binding.

Only+1058..+10A7 and+10F8..+10FB are written. strncpy's zero padding is preserved; the intervening+10A8..+10F7 region is untouched, including its remaining unknown bytes. EF8, current Player scriptID, script-manager state, script loading and generic NPC event execution are not supplied. Other NPCs retain null SourceScript even though constructor empty-path/ID0 facts exist. Retired or mismatched owners cannot lend a binding; a new actual owner requires its own admission.

## Verification

Fixed official preimages were read at main0b11999dbdffa62e3bfc7e692d5e95dbc2be1360 and match the four existing-file inputs byte-for-byte. The six production postimages match the actual tested input files.

Driver93413 naturally exited0: Debug build0 warnings/0 errors and53 actual Host entry/two-peer82/profile/shared-pool checks. Added checks cover actual root ID, stable identity object, duplicate binding rejection, other NPC identities remaining null, and retired-root rejection. The test was run in an isolated copy under tests/MobileLiFengShouEntry; the same test sources/project are retained as tests/MobileNpcSourceScriptBinding. No new Godot or full dialogue RPC regression is claimed; those production files are unchanged from the separately verified RPC batch.

Driver58513 is a retained failed attempt, not a pass: the copied test tree initially excluded runtime source projects MobileMetric/MobileWorldRegions, causing90 missing-dependency compile errors. Restoring those source dependencies enabled the successful incremental run; no production candidate change was needed.
