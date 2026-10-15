# Optional local-calendar MkTime

Original GS E5CCCA accepts3 or6 Lua arguments, otherwise returns no values. It reads year/month/day, then optional hour/minute/second, converting each Lua number with CVTTSD2SI to I32. F8569A returns the number, attempts original Lua string-to-number conversion, or produces0 on failure. The new managed helper accepts already-converted numbers; it does not implement or install Lua conversion/callbacks. It models truncation and the masked x86 invalid-conversion indefinite I32 value. Original process floating-exception configuration and arbitrary Lua4 numeric-string lexical compatibility are not claimed.

E5CDBB clears56 bytes of original Linux tm; E5CDC6/E5CDCF write year-1900/month-1 with32-bit wrap, then day/hour/minute/second. tm_isdst remains0. E5CDF1 calls mktime; E5CDF6 converts signed64 time_t to double. Return-1 remains a value. NEW scalar ABI uses six signed32 tm fields and signed64 result; each C compiler owns its own struct tm. Local glibc header has nine int fields plus long gmtoff and pointer zone (56 bytes x64). No struct is marshalled from .NET.

Windows builds explicitly call _mktime64 from time.h, never the configurable mktime alias or _mktime32. Microsoft documents normalization, local timezone/isdst0, and1970..3000 UTC range; _mktime32 ends in2038. These host-range/timezone differences are retained and are not claimed identical to old Linux for every date. The installed Windows header supplies its own tm layout; Windows compilation/execution was not performed here. No runtime TZ setting is changed. Tests use an explicit child-process UTC0 environment and the actual current date.

Official reference: https://learn.microsoft.com/en-us/cpp/c-runtime-library/reference/mktime-mktime32-mktime64?view=msvc-170

The helper exports are optional in business_lua. Older DLLs continue to work until this explicit API is invoked; absent capability then fails clearly. The Windows build includes local_calendar.c and probes only its no-argument API version; the six-argument function is resolved but never invoked as a probe. No default Host/script wiring or fixed timestamp is introduced. A Linux build must add this C translation unit to its existing native bridge link.

Validation: Linux native -Werror and one .NET Debug build0warnings/errors;12checks PASS including actual current date under explicit test-process TZ=UTC0. Windows command/optional-export rules checked in Python; version called once, parameterized conversion never called; absent optional group remains accepted. No Windows execution.
