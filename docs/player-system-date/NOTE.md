# Actual Player local-date provider

Implements existing IExternal_PlayerSegmentDate and authoritative outside-memory
interfaces in New_PlayerSystemDate; use this same object as the external store
passed to New_PlayerSegmentMemory/New_PlayerBusinessMemory and as the date argument
of the existing segment/business/script composition. The task/config owners stay
the same. New_PlayerSegmentMemory rejects tm-address overlap with those owners.
Caller reserves the opaque tm range disjoint from all other authoritative memory.
No direct Player tick, checker call or network producer is introduced.

Original WorkB4dc4aa..4dc57d uses the already saved Region time, localtime44b868,
then reads tm+0c/+10/+14 and calls snprintf44b588(capacity9), then atoi44b298.
ELF136351d bytes are 25 64 25 30 32 64 25 30 32 64 00 (%d%02d%02d followed by NUL).
Year is not forcibly padded to four digits. Format truncation returns the full
required length, writes at most8 bytes plus NUL, and preserves subsequent bytes.
The original segment's branch/read/write order is unchanged.

TimeZoneInfo.Local is the default actual host zone. An explicit TimeZoneInfo may
be supplied. This provider-lifetime zone snapshot is NEW host policy, and does
not dynamically follow later TZ/environment changes. No environment is changed.
The current Linux test environment has TZ unset and /etc/localtime pointing to
America/Los_Angeles; that is not evidence of the historical GS server timezone.
Existing Wanted script fixed-offset snapshots are not this provider.

The represented local calendar uses .NET's Unix-time/calendar domain and the
selected host timezone rules. Out-of-range timestamps/offset arithmetic fail
without supplying date0. Only the twelve consumed tm date bytes become readable;
other tm bytes remain unknown. The next successful localtime overwrites the same
owned date fields, matching the serialized static-buffer use here. Native leap
second/timezone-database ABI equivalence is not claimed.

atoi supports ASCII whitespace/sign/decimal-prefix and finite signed32 results.
Unsupported overflow or unterminated finite input is a NEW refusal, not a claim
about libc's overflow result. The source-produced normal YYYYMMDD values fit.
The source formatting is decimal ASCII and uses no locale-sensitive separator.
GNU libc references:
[integer conversion](https://sourceware.org/glibc/manual/latest/html_node/Parsing-of-Integers.html),
[formatted output](https://sourceware.org/glibc/manual/latest/html_node/Formatted-Output-Functions.html),
[local time and tm](https://sourceware.org/glibc/manual/2.41/html_node/Broken_002ddown-Time.html),
and the managed [host local timezone](https://learn.microsoft.com/en-us/dotnet/api/system.timezoneinfo.local).

Remaining Player prerequisites remain mandatory: task/config/mission/event state,
queue membership, raw24 inputs, save callback, tail and slot0 initial sweep. This
provider does not declare them reached or default missing state to zero.

Validation: Debug compilation, 0 warnings/errors; 31 focused checks passed using
this actual provider and New_PlayerSegmentMemory. Session21055 ended naturally0.
The first build failed only because the new Write64 interface required an explicit
existing PlayerCallbackBinding project reference; that reference is now included.
No full Player tick or network send was executed by these checks.
