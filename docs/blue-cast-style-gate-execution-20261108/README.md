# Reached common style and weapon-bit gate

Restores only6a143c..6a1694. It requires the real earlier association/type-specific path to have returned. It is not a continuation adapter from frozen701, alternate lookup or any other reached helper. No production entry, freeze condition, old stop or Host code changed.

## Original control flow boundary

After6a0ad6 association lookup, the caller dispatches using the ORIGINAL definition'sType. Fixed27-entry relative table13b400c sends types5/11/12/15/16/21/24/27/31 to specialized paths; the others in5..31 reach6a143c directly. The unsigned(type-5)>26 branch also reaches the common section. Those specialized paths are NOT treated as no-ops, implemented here or invoked by this helper. Source-pins.json records the table as evidence only, not runtime admission.

At the common section the captured alternate definition, if present, replaces the original definition. The type is cached once, and the following exact checks run:

- Read attributeAD, then definition.Style1(+20); use x86 low5-bit shift count, signed shift and low-bit test. Set bit rejects except cached type6/7.
- Read attributeAC separately for bit1, bit4 and bit2, in order. Bit1 rejects CastInLeftKey(+48)==0 except6/7; bit4 rejects nonzero except6/7. Bit2 rejects type7. Definition+48 is read before the type exception when its corresponding attribute bit is set.
- Read attributeAE; only positive first value causes a second AE read and required5d764a call. A nonzero returned BYTE causes the WeaponLimit(+34) bit400 read. Set bit rejects unless cached type is0,3,6,7,25. The second AE value can differ or be negative; no invented positivity recheck is added.

False represents the source's0-return branch. True means continue6a1694, NOT successful whole-caller return. Unknown dependency behavior is explicit; this component does not implement5d764a or infer an equipment state.

## Source bindings and evidence

Reuse existing unchanged NativeSkill701/Recovered_Skill701Bindings: Type→18 at6a5af5, Style1→20 at6a5b92, WeaponLimit→34 at6a5ca5, CastInLeftKey→48 at6a6131. Names here describe those proven column bindings, not new interpretations of attributeAD/AC/AE or5d764a. No loader rerun, arbitrary source-row activation or frozen701 changes.

Fixed ELF SHA and full previously pinned6a0776 caller hash verified;600-byte common slice and108-byte dispatch table are recorded. Native code was never executed.314 nonquarantined published snapshot heads/2095 unique relevant C# blobs had no exact address hits. Renamed/unpublished code is outside this bounded scan.

## Validation and resource floor

80644 checks passed under unchanged120s/1024MiB group/768MiB process guard plus shared runtime lock. Cases cover style negative/large shift counts, sign bits, cached-type exceptions, all low AC combinations, positive/nonpositive AE and raw BYTE predicate results, alternate selection without original reads, exact repeated reads and live mutations. Synthetic inputs do not prove a playable actor, original equipment or complete admission.

Predicted incremental disk usage<0.4MiB. Measured fixture including build output220991bytes plus small docs; before run2407141376bytes available, after2406797312bytes, above2GiB. No large copies, staging trees or cleanup. No Host/Client/VM test, source binary execution or publication. All new pushes remain paused.
