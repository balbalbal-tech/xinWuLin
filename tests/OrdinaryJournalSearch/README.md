# Local journal title / exact-ID search

NEW local-only filtering of the already confirmed task snapshot. Empty text restores the current phase-filtered lists. A trimmed query of at most 64 characters matches displayed task titles using ordinal case-insensitive containment. A query beginning with # must contain only ASCII digits and fit a nonnegative Int32, and matches the exact task ID. No transliteration or network query is introduced.

Original business tasks and independent continuation history retain separate selections and phase filters. Continuation history has no sourced original title in its DTO, so its search text is the actual `历史·ID` marker, or an exact #ID; no title is guessed. The existing separate 283 business row uses its real displayed title and still invokes only its original action when explicitly clicked. History rows never invoke that event.

TaskJournalRowCount and TaskJournalHistoryRowCount retain their original phase-filtered domain meanings, including the existing 283 business count. Dedicated visible-result counts describe search results. An original selection hidden by search has no displayed selection or active navigation binding; render epoch retires old callbacks. Clearing the search can restore the original filter's remembered selection, without automatically acting on it.

Owner/generation reset and actual modal/local journal close clear the query. Internal rendering refresh preserves it. The search delegate is detached during retirement before rebuilding controls; its callback checks epoch, owner, generation, revision and control identity. Focus/caret restoration checks the new control after reentrant focus changes. No server permission, acceptance, completion, reward, saved state or current-contact qualification changes.

Source/template/native boundaries: the existing known source row aliases are reused and one local text entry is added. Actual original form geometry is unavailable in the authorized local material, so layout, clipping and native keyboard/focus behavior are unverified. No new resources or held inputs were retrieved. Full Client type compilation and the real local helper check passed as recorded below; there is no native, Host, Store or API run in this batch.

The final joint graph starts from the e402 source combination, now published at main 9cf5d601, preserving storage swap, non-Quanzhou HUD wording and map note deletion. The independent search and map-marker candidates are the only new overlays in that graph.

## Actual checks

The included helper sources are exactly those executed; compile them with the production OrdinaryJournalSearch source. They do not instantiate UI or test owner/session behavior. Full Client graph has 1655 sources and includes separately packaged map markers, not contained in this package.

```json
{
  "helper": {
    "started_utc": "2026-11-15T02:48:03.057958+00:00",
    "elapsed_seconds": 0.9374223970007733,
    "stages": [
      {
        "stage": "compile",
        "exit_code": 0,
        "timeout": false,
        "group_remaining": [],
        "leader_reaped": true
      },
      {
        "stage": "pure",
        "exit_code": 0,
        "timeout": false,
        "group_remaining": [],
        "leader_reaped": true
      }
    ],
    "inputs_unchanged": true,
    "scope": "Real OrdinaryJournalSearch helper plus tiny assertions; no UI, server, Host, Store or API execution"
  },
  "client": {
    "started_utc": "2026-11-15T02:49:24.033902+00:00",
    "exit_code": 0,
    "timeout": false,
    "elapsed": 61.29782179599715,
    "pid": 5,
    "remaining": [],
    "inputs_unchanged": true,
    "output_sha256": "9febc4695909b34b5371cd1e8b1a5d89e023bcb1ea51a41da016f95c14547f90",
    "scope": "client type compile only; output never executed"
  },
  "pins": {
    "helper": "3ddd4d2fc4d157747a84b3935f5d87e0e6d4b24e6df5a61afb7d948dd2be7662",
    "client": "4861bd081c3456d21c56930a460e46b9413f19dcfb1d42fbb3f7db5c9abe7353"
  }
}
```
