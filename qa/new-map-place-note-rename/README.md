# NEW session place-note rename

Adds an inline name input and explicit Rename button to each saved window-local place note. Names use the existing save rule: trim, 1–24 characters, no control characters. Blank or invalid input leaves the saved note unchanged and shows the reason. This is NEW convenience behavior, not a claim of original-client equivalence.

Only the display name changes. The existing ID, map ID, coordinates, list position and eight-note limit remain unchanged. No service request, automatic map selection, locator marker, travel intent or new permission is introduced. Existing close/catalog/owner/current-map clearing rules are unchanged.

Rename requires the current catalog/owner/current-map and exact live note reference. Success replaces the immutable record, including same-name success, so callbacks retaining the old row cannot rename or delete its replacement. UI callbacks also retain the existing generation/tree/visibility/ancestor checks. Rename text fields join the existing deferred-resize focus rule; drafts are otherwise not persistent.

Verification is source review and fresh compile-only checking of the complete map view class against the official Godot API, with the existing single throw-only SourcePrefabView.Descendants outer boundary. No engine or compiled output is executed. Native text entry, keyboard focus, resize and rendering still require the later native acceptance pass.

## Fresh-main integration verification (2026-11-15)

The historical evidence above describes its original source/graph, not the new merged build. At main0f0a4e43, loading-notice source was narrowly merged with the published timeout checks (after blob560f5d3e); all three rename production files remained byte-for-byte equal to the original candidate. All subsequent published main changes were retained, and the held294 budget candidate was excluded.

A single complete combined Client type compilation covered these two independent batches: 2026-11-15 04:35:33.986661 UTC, 67.658 seconds, 1,661 sources, 1,834 pinned inputs. csc and wrapper returned0; no warnings/errors, 12 existing CS9258 infos; inputs unchanged, compiler group empty. Input manifest SHA256 c7be1342ac7c003890f81390d023ff2247ef36b92cd645e383a9850f030b5597. Output SHA2565798e49599aa349594f67c684471e2d2c6b935eaf83593f171ac49fbd163a5d8 was not executed. No Host, Store, engine or native interaction was run.

This package retains only its original file scope. Loading-stage text still uses exact-text ownership, not a unique notice token, and final-stage repaint timing is unverified. Rename input/focus/resize behavior and native appearance remain unverified.
