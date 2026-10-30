# NEW named ordinary character, trusted fresh creation

Not recovered original naming rules. No Career3, arbitrary XP/level/inventory or existing-save mutation API.

`OrdinaryGenericFreshCreationPolicy.CreateNamed(name, career=1)` validates before Store creates any directory. `Name`, `Named`, and `NamePolicyId` are readonly. `Create(career)` remains the original `新侠客` unnamed/default path.

NEW name v1: 1–16 Unicode scalar values, valid UTF-16, NFC **already normalized**, Unicode letters or decimal digits, with optional single internal ASCII spaces. No leading/trailing/repeated space, other whitespace, combining marks (including otherwise valid decomposed spellings), control/format characters, emoji, punctuation or unpaired surrogates. The validator returns the exact input; non-NFC is an explicit `fresh_character_name_requires_nfc_no_automatic_rename` error, never an automatic rewrite. Letter categories include supplementary-plane letters; limit is not UTF-16 code units. These choices are temporary NEW product boundaries, not claims about the original game.

Named creation writes the exact Name into Quest Genesis and aggregate Name, and writes `ordinaryCreatedName` + `ordinaryNamePolicyId=NEW-ordinary-named-character-v1` into its fresh marker. Open requires the matching named policy/name/career; decode verifies marker against actual immutable Genesis and existing initial-level/XP/inventory constraints. A marker edit cannot rename the existing root. Only ordinary schema12 permits named markers. The directory product must use a new deployment/version and `CreateNamed`; no field is backfilled or migrated into existing saves. Default `Create` continues omitting both named fields.

Test plan: actual Store fresh and cold open, Unicode boundaries, rejected names/careers leave no directory, duplicate open lease rejection, legitimate original1201 Career1 acceptance/Career2 rejection as pure source model evaluation, unchanged default behavior, and negative mismatched marker/Genesis. Tests use a bounded canonical source deployment directly and are not Host/UI proof. Filesystem I/O failure after validation can still leave a recoverable/orphan staging directory; directory-owner atomic publication is server lane responsibility, not a promise that arbitrary hardware failures never create files.

## Current evidence and integration note

Store-only build2 completed0warnings/0errors; actual Store run2 passed91 checks. Run1 failed before any root creation because the fixture supplied a relative registry path; corrected absolute invocation retained alongside failure, no production change was needed. This test directly loads the source Talk/Kill deployment; it does not claim full Host/GUI account creation.

WorldSave previously serialized the whole creation policy object. New readonly getters would have changed the unnamed wrapper identity despite unchanged Store marker. Server lane therefore explicitly preserves unnamed version2 with `creation={Career}`, and selects named wrapper version3 with `creation={Career,Name,NamePolicyId}`. Do not remove this distinction or automatically convert old roots to named roots.
