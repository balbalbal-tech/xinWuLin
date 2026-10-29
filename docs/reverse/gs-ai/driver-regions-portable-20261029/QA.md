# Independent verification — 2026-10-29

**Subsequent independent fresh-copy execution: PASS14scenarios/87checks.** See independent-evidence/result.json and full DriverRegionsCheck-result.json. Entire JSON and SHA256 exactly equal author expected. Frozen upstream pending statements are historical.

.NET8.0.415 build0warnings/0errors. Ancestor poison excluded; separate fresh copy with missing explicit required source rejected CS2001. Frozen payloads unchanged;5.365seconds/486071privatebytes; cleanupErrors empty, both locks released and owned child ended.

Only two disconnected internal regions are represented: entry86B and scheduler/consumer callsite56B, plus a28B flags leaf. Entry never auto-connects through the unrecovered middle. Consumer always remains required in the fixture, including after actual scheduler side effects. This does not recover the complete3633B driver, its actor eligibility/lifecycle, a production scheduler or gameplay. Original GS was never executed/emulated. Historical original-ELF/upstream verification scripts require external layout and were not independently rerun here; portable C# tests do not need them. No binary/build outputs published.
