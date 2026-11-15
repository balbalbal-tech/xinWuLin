# Non-Quanzhou task HUD wording correction

The existing branch covered every map pair except GS100/client10025, yet always named the location Shaolin and declared later tasks unopened. The actual AdventureMapProfiles table also contains GS105/client10008 (泉州府西·战斗测试), and finite NEW 293–295 contact flows already exist. That unconditional statement was misleading.

This one-source change uses only the existing profile name for a known exact GS/client pair; an unknown pair is labelled current map plus its GS ID, not guessed as Shaolin. Shaolin text states that continuation flows depend on configured enablement and explicit live interaction, not that this player currently qualifies. Other maps state only that Quanzhou tracking is not shown. Display text, public HUD summary and tooltip are updated together.

No enabled flag, quest eligibility, map mapping, request, tracking, interaction or navigation behavior changes. No automatic state read, gate bypass or held four-NPC fix is included. Source basis is the existing finite map table and published 293–295 contact guards. Native line wrapping, visibility and clipping remain unverified. This copy correction does not make 294/295 playable while their separate decoding restriction remains unresolved.

The non-Quanzhou branch captures the current HUD epoch, owner and label references before control property changes. After signal-capable setters it abandons obsolete work; after body text it checks lifetime again before writing the tooltip. Final joint type compilation passed; no artifact was executed.

## Actual validation

1653 Client sources, 1824 pins `e402694fd5a5307007bc717338f27448bc977251782cfd6eebd638bf9cc59d77`; final production SHA256 `76b7c5824fa19ca56b1fdae3a7afc7dc89b0461c2e4a772cff77060ccb0f74e3` matched the actual graph and all pins independently rehashed unchanged. Joint graph also includes independent storage swap and map deletion candidates, not shipped in this package or represented as natively accepted.

```json
{
  "started_utc": "2026-11-15T02:37:07.152454+00:00",
  "exit_code": 0,
  "timeout": false,
  "elapsed": 60.40370422900014,
  "pid": 5,
  "remaining": [],
  "inputs_unchanged": true,
  "output_sha256": "e62da8cef5e255ccb5eaf923298477ff3ae40cb06e41e71722d0b16ed34ae710",
  "scope": "client type compile only; output never executed"
}
```
