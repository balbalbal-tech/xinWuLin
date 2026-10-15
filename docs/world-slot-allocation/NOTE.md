# World-slot allocation precursor

Original GS (ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf):
- F57192 plain INI parser calls F578D6 at F5727E. First hash-key insertion appends
  at F57B84..98; rewriting a hash replaces the value, retaining first key/name/order.
- F5889C enumerates first/next linked keys in WorldList, not numeric map order.
- 6E7430 initializes slot=0 (6E74E1), filters each assignment against local server
  indices, assigns World+8=slot and invokes 6DA5A6 with map ID. Failed load retains
  the slot and can try the next matching assignment. Success increments slot at
  6E7B42 and goes directly to the next key. Capacity ends traversal.
- 6E6FB8 scans World+0xC for map ID and returns first matching array index, else -1.
  Map ID, array index, region-array index and region+4 identity are distinct.
- Transition 640832..640850 compares the resolved destination array index to 1.
  It must not be driven by assuming map ID 1 or assigning undocumented indices.

This module supplies that allocation mechanism, with mandatory caller loading and
actual loaded-owner object/descriptor return. It does not implement KSubWorld's
full load, alter Host, or enable AOI. Null callback result means failure; exceptions
propagate. An interrupted allocation is single-use and lookup refuses incomplete
state. Slots remain available for inspecting already completed loads; no rollback
of actual external loading is invented. Successful objects retain reference identity.

Deployment is explicit NEW configuration. Historic deployed indices cannot be
asserted without its server selection and actual map-load results. A current
limited deployment can compute its own indices by this same mechanism. A callback
must not claim success for a full KSubWorld when it has only parsed a descriptor.
The small test uses isolated object identities to verify this mechanism, not live
KSubWorld instances or AOI integration.

Two real maps_s.pak members provide the rectangle input to the existing Maps reader:
- \\maps\\江南区\\泉州.wor, ID100: rect 76,85,105,102, 540 slots; 113B;
  SHA256 565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3.
- \\maps\\江南区\\泉州府西.wor, ID105: rect 85,87,101,101, 255 slots; 119B;
  SHA256 94fdc9b047f3f1c6b66c84a59009f487727d76c128ca3c93b1b58878c35f7681.
Archive SHA256 97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585.
Tests embed these exact bytes as base64 and use explicit NEW fixture map-list paths.
Unity navigation bounds are not original GS region rectangles or coordinate calibration.

NEW safety/support domain: capacity 1..4096, at most 4096 distinct WorldList keys,
NUL-free plain INI at most 1 MiB, ASCII key length 1..79, strict nonnegative decimal
World_ suffix; local server list 1..16 entries with values 1..ServerCount, original
ServerCount 1..16. Existing Maps decimal-list and Configuration byte guards apply.
Malformed prefix is skipped (original logs it); malformed numeric suffix fails
rather than reproducing permissive native atoi or unsafe buffers. No native code
is executed. Raw binary/encrypted INI and dynamic reload are outside this module.

The existing DescribeMap comment suggesting duplicate assignments may load the
same map twice is too broad: original retry occurs on failure; the successful path
breaks to the next key. Its returned assignment list itself remains useful and is
unchanged here.

Validation: one isolated .NET 8 Debug build completed with 0 warnings/errors;
16 targeted console checks passed. No Host, original GS execution, network AOI,
or historical deployment-index claim is included.
