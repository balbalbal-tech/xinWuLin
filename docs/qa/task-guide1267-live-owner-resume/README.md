# 1267 real owner connection resume

Parent:`aef3904dc1068f3e1de5aa7451324fe186621dac`.

Adds an explicit Guide1267-only Core restoration method and a separate fresh single-RootResume journal. The original visit journal is cold-replayed against real committed historical source roots. A concrete real WorldSave and newly entered MapJournal must own the live character/connection/map/epoch before any resume directory is created. The new connection must be greater than the historical one; level/role/character scope is preserved. Core emits its normal zero-XP RootResume transaction, with unchanged quests, original GuideVisit receipt and reward/death ledgers. Publication uses flush, no-replace and directory sync; unknown publication faults latch the adapter.

The resume journal holds an exact source-root CAS. Repeated restoration on that owner and reuse of its published directory are rejected. Retired MapJournal or source-root drift invalidates the adapter. This is a single server-owned receipt directory, not a globally deduplicated reward service. Main Host must serialize lifecycle and task calls under its existing gate and choose the canonical directory; no network caller chooses paths.

The adapter deliberately offers no Submit contact or reward authority. The real source ledger remains70 earned/30 spent, and the restored independent Core remains Ready with0 earned.650 must eventually be committed into the actual source reward ledger with its own exact-once recovery contract, not merely inserted into a sidecar. That work, resumed receipt cold reopening and main UI/TCP routing remain unfinished.

Tests use full production Core/Store source and changed adapters, with formal verified remaining dependencies. They create another new fixture, complete the real timed navigation/original1207/manual-level/1267 landmark flow, close and cold-open the source, then enter a real new MapJournal at its persisted location. No fabricated position, grant or old-save migration is used. The old protected TCP timeout is not retried.

Validation:69 checks passed, real-flow runtime34.33 seconds, peak546480KiB, original120s/1024MiB group/768MiB process guard not triggered. Complete production Core/Store and adapter build succeeded with0 warnings/errors (`build-corrected.log`,3.76 seconds). The initial ordinary compilation failure was a test-local variable name collision; its original log is retained. No protection was relaxed or bypassed.
