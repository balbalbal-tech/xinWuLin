# Actual GetRealmType configuration binding

`New_ServerRealmConfiguration.Load(path)` reads actual startup configuration bytes. Its `GetRealmType()` returns `(int RealmType, int IsMatchRealm)`; a Lua bridge must push both signed-I32 numbers in this order and return two values. This batch does not install a Lua callback or execute oldSys login/initialization.

Original source: GS fixed commit 5988037fa7f800370581c30c23d3b12a37655a9c. GetRealmType at E4E575 reads g_GlobalVariable+0/+4. Startup 4B00E6 calls F56B28(servercfg.ini,0,1); file-open/parse failure creates an empty INI at F56BD8. Startup does not abort there. RealmType at 4B013A uses integer getter F57E12 with default zero. The second field is cleared at 4B0143, then 4B017F uses Boolean getter F59138, not the integer getter.

The new recovered Boolean leaf reads at most 15 data bytes and recognizes ASCII-case-insensitive true/false/1/0/yes/no. A missing or invalid value preserves the caller's output and returns zero. The integer leaf is the existing KIniFile implementation, including its explicit supported atoi range. NEW safe-subset parser/overflow exceptions remain exceptions; they are not converted into invented successful original parsing.

The provider owns an immutable loaded startup snapshot, records the exact source SHA256, and allows a later explicit Load to obtain a new snapshot. An actual file-read failure produces the original empty-INI defaults with FileLoaded=false, null source hash, and the failure type recorded. It never labels unavailable data as successfully loaded. No process-global timezone/configuration is modified.

The fixed original servercfg.ini is 424 bytes, Git blob a8507773f55d0ee9de33b3a6931e5787b150df3e, SHA256 8546c40e0c831407ad6cf0cb3d680c33ddce038189a0898d936160b12f34a40e. Its [Server] section lacks both keys, so its actual lookup returns (0,0) by the documented original defaults. The test fixture retains those exact original bytes. Runtime consumers must pass their actual configuration path rather than replacing this provider with constant values.

MkTime and no-current-Player GetTask/SetTask are separate contracts and are not supplied by this owner. Completing this configuration binding alone does not complete playerloginin construction or any event handler.

Validation: one Debug build completed with zero warnings/errors; 16 targeted configuration checks passed (original bytes/defaults, actual missing file, six Boolean forms, invalid output preservation, signed numeric prefix, and explicit reload versus immutable snapshot). No Lua execution or Windows runtime claim.
