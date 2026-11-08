# Real NPC template name key to observed lookup

4b306a is a deterministic encoded-byte hash, not an incrementing name registry. The loader5f6eec calls it with mode0. That branch uses strcpy then f64d1c to fold only ASCII A..Z bytes; the helper does not decode GBK or perform Unicode case conversion. Even an ASCII-looking trailing byte inside a multibyte encoding is processed bytewise. The hash consumes signed bytes and one-based positions, wraps int32, performs one unsigned conditional subtraction of8000000B, multiplies by-17 with wrap, and finally XORs12345678. Null/empty C strings return0 instead of the empty hash. The component restricts input to the NPC loader's63-byte domain; it does not reproduce the native unrestricted stack copy.

This corrects the earlier blocker description: a separate dynamically allocated name ID is not needed for this key calculation. The loader's map insertion and duplicate-key semantics still need explicit recovery; source row numbers must never substitute for keys.

3528 actual encoded names and numeric defense fields from the previously pinned original npcs.txt drive an independent Python modular-arithmetic oracle and the C# implementation. For each row, tests create a one-entry explicitly observed lookup, find its actual hash key (representing NPC1380), read template4C, perform the reached9B write and separately reached non-player refresh. These are real source bytes and actual component calls. They are NOT a fully loaded original manager or a live NPC. Blank defense cells remain excluded as before.

The lookup requires an explicit fallback field observation; missing keys return that value, not zero/null. Duplicate supplied keys are a NEW rejection rather than a claim about original insertion policy. Tests deliberately use one-row projections, not silently last-wins loading of the complete file. The real manager fallback initialization evidence from the preceding batch remains applicable only at its proven lifecycle point.

Source pins include the complete338-byte hash function,92-byte case-fold helper and16-byte strcpy PLT. GOT1E8E898 was verified as R_X86_64_JUMP_SLOT strcpy@GLIBC_2.2.5. Existing script-initial hash code uses related arithmetic but is not modified or treated as proof of this callsite. No frozen code changed, original GS was not executed, and no Host integration or full ChangeDefendSeries execution is claimed.

Validation: 14119 checks across 3528 real encoded names passed; original120s/1024MiB/768MiB guard unchanged, 3.26s, no guard trigger.
