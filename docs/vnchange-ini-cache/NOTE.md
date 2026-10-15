# Actual VnChangeMain IniFile cache

Original globalfunctions lines 2358–2360 construct and Open this exact resource through ff_GetIniFileObj. The original KIni Lua Open first closes existing references; failed Load remains failure and the caller's real log branch must execute.

Native Load E8602E calls F56BE7(path,0,0) on a miss: a missing file does not create an empty INI. Exact-key cache hits increment references. Unload E86226 decrements, releases/removes at zero, and returns one for that final removal; the following absent call returns zero. GetData E56F9A returns empty for absent cache or missing arguments; present records use the real KIniFile parser/getter, empty default, and 1024-byte buffer. The bridge must return raw bytes and implement the missing-argument branch before calling this typed provider.

NEW finite domain accepts only \script\online_activites\ini\VnChangeMain.ini, backed by original 26876 bytes, Git blob 20bffb850b36ab61b51d4eb0e5ee4eea546890e3 from GS 5988037fa7f800370581c30c23d3b12a37655a9c. Exact source identity is checked; case and slashes are not normalized. Safe existing parser limits remain explicit refusals. Shared-owner Dispose belongs to the final VM group lifetime; closing one VM must not drain unrelated references.

This provider does not install Lua callbacks, run business handlers or claim complete globalfunctions/playerloginin construction. RealmType startup's distinct empty-on-missing policy is not used here.

Validation: Debug build completed with zero warnings/errors; 14 actual original-INI/cache checks passed, including non-ASCII raw cell bytes, shared references, final removal then zero, absent file and disposal. No Lua business handler was executed.
