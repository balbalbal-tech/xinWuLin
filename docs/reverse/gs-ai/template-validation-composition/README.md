# Actual template lookup in the same-backing type14 validation composition

10 scenarios /31 checks PASS.20 exact frozen sources reused;2 previous manifests
/65 files unchanged. Normal and poisoned-ancestor copied builds are identical,
0 warnings/errors. No new original function is claimed in this composition.

ValidationCore now reads actual template classification from **recovered unsigned
TemplateLookup**, instead of an explicit callback returning a TemplateByte fixture.
The test root reads GOT1E8CFB0 and captures its manager address; Lookup5F816A reads
the same BYTE-backed template tree as all other raw/typed views. Its returned inline
node+24 or embedded manager+60 address is bound to a cached view whose ReadU8(44)
reads that byte from the same backing. No supplied lookup answer or copied field
snapshot participates. Missing bytes fail; no template contents are defaulted.

## Newly covered

- Inline template byte14 stops before Position/Direction/Navigation.
- Inline byte0 proceeds through recovered Position/Direction/offset arithmetic to
  the REQUIRED navigation boundary. Explicit test navigation returns0 rejection.
- Missing key uses the real embedded fallback: fallback byte14 rejects, while
  fallback byte0 proceeds to the same required navigation boundary.
- Negative-bit template ID−1 is found under the unsigned original comparison.
- Byte mutation after tree find is seen by the template view. Manager root mutation
  after target template-ID capture affects the subsequent lookup root.
- Inline template is not incorrectly dereferenced as a pointer. Missing fallback
  byte does not become a fabricated default template or successful lookup.

The composed source path is now original SkillQuery/Find → RegionUid → target pool
→ unsigned TemplateLookup → Position → Direction → validation offset → navigation.
This describes local ALGORITHMS, **not live original engine storage**. All tree,
actor, region, template and direction-table data are explicit artificial test data.
Real manager roots, constructors/population, resource/ID identity joins and lifetime
locking remain outside this package. No original table contents are claimed.

Navigate5EA968 remains REQUIRED. Every supplied navigation callback returns0;
missing callback throws. No positive navigation, cast, movement or producer effect
is invented. Type50 notification/invocation/sending and other engine services also
remain required, not covered by claiming this type14 composition is complete AI.

Run tests/TemplateValidationCheck.csproj and verify_inputs.py. Source evidence is
in exact reused frozen packages; this is author validation pending independent
root review. No GS/Lua execution/emulation, production/Store/Host edits or Git writes.
