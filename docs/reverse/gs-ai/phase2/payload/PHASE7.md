# Same-commit701/199 resources and native factor binding

This cut establishes a stronger source chain than names or approximate Unity
levels, **not** a live GS/Unity identity join or a final damage value.
Read `RECOVERED_CONFIG_BINDING.pseudo.cpp`, `verify_phase7.py` and
`verify_phase7_config.py`. Prior phases remain historical cuts; this addendum
resolves some earlier explicit unknowns without changing frozen Phase1.

## Exact resource provenance

Read-only GitHub trees at fixed revision
`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c` contain the packed
GS blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc` and these resources:

| Repository path | Exact Git blob |
|---|---|
| settings/skill/skills.txt | 965d2b04a914b5aa486dfa7ddb920beb4487b56d |
| settings/npcs.txt | 5e5d855977571fe3d577b615a24ab88ab1d15c57 |
| script/skill/skillfunctions.lua | 2df0ce373692db6a3e2b807351070e50c304bce7 |
| script/skill/普通攻击/npc普通攻击.lua | 4960409a88bb3f69334567ae7d5e0c1b6547aec7 |
| settings/skill/missles.txt | d25c89285a1a86bfbe222ca75333d10b6f28d59d |

Settings subtree is `e812d8b278d1877bd6653133e1e1a97da4bcfc7d`; script subtree
is `5319ec7381b0392c9d400caf8fd8d064961db646`. Both recursive responses were
untruncated. `evidence/phase6-same-commit-resources.json` retains only relevant
metadata, not unrelated configuration or a full tree dump. All five local files
independently match their exact Git blobs. This proves same-commit co-presence,
not a deployed version, successful load, runtime state, or current Unity build.

### Transport caveat

Generic github_fetch rejected the two previously missing texts as non-UTF-8.
The documented github_fetch_file `encoding=base64` route succeeded but returned
base64 of **UTF-8-transcoded** text, not the original bytes. Direct decoded sizes
1106/25814 and Git hashes did not match. UTF-8 decode then GBK re-encode preserved
CRLF and produced exactly936/23463 bytes with the expected Git blobs above.
This match, not an encoding assumption, verifies the recovered bytes. Exact
SHA256s are in `evidence/phase7-config-map.json`. No permission denial was retried.
Raw transports and original files are separate inputs, excluded from publication.

## What the original701 script actually specifies

The exact level script defines one `damage_life` entry with factor-X control
points `(1,50),(20,1000)`. Its base/cost/missile/state/immediate lists are empty.
The same-commit helper defaults missing interpolation functions to `Line`,
serializes `floor(Link(...))`, defaults missing damage factors to0, and defaults
probability factorsD/X to100 (A/B/C to0). Static rational arithmetic therefore
gives X=`50*level` for integer levels1..20, including conditional level2 X=100.
This calculation does not run the original script or prove the actual actor's
loaded level. The prior NPC table rows declare skill701 level2, not actor level2.

## Native bindings, not copied comments

- `6a6200` uses the original strings `GetSkillLevelData`, `sdd`, and the six
  category names; category3 returned text goes through `6a6f5d→6a7396`.
- `6a7396` uses verified libc strtok/strcmp/atoi. Category3 stores at
  `skill+1dd8 + level*5a0 + count*72`, increments the count before reading
  factors, and leaves missing-token fields unchanged. It does not reject an
  unknown magic name here. Do not silently invent a validating/zeroing parser.
- The original name table at13b5c60 has slot10=`damage_life` and
  slot30=`damage_add_enmity_p`. This resolves the earlier ledger modifier's
  **data name**: case30 at5cc5a5 assigns its value before5e0a46. No DWARF enum
  declaration has been recovered.
- The serialized factor order A/B/C/D/E/F/M/X/Y/Z maps to record+14..38,
  hence **X is record+30**, not computed value+44. Probability factors map
  to+0..10. Getter5d6fac returns the same72-byte layout to the receiver.
- At5c5fd4, the source actor, source values from5c372a, level and target data
  go to1932-byte5b5670. Its bounded initial expression computes
  `wrap32(X * sampledFirst) / 100`, includes separately truncated stat terms,
  double level scaling, second-source contribution and Z, then uses x86
  CVTTSD2SI to write+44. It is not final HP loss.

### Bounded local adjustment now recovered

The next call `cc214e` is only128 bytes. Its269-byte lookup `cc2040` checks
mode0..2 and native two-level containers keyed by skill ID and effect type.
Missing lookup returns the input value; a match computes:

```
wrap32(addend + trunc(wrap32(value * wrap32(percent + 100)) / 100))
```

The addend/percent are matched-entry+4/+8; actual container contents and
population remain unknown. Positive factorM is adjusted through the same
function, then40-byte5d816b applies signed minimum (ties select the first
pointer). This is the bounded local-callee stopping point, not a claim to have
recovered every mitigation/callback in the32KiB ordinary-effect function.

**X=100 does not mean100 damage.** Even the pre-adjustment expression need not
equal sampledFirst for extreme values: original32-bit multiplication wraps.
Actual source attributes, matched modifiers, later case10 processing, defense,
callbacks and live level initialization still prevent a real701 final-damage
claim. The pure harness tests arithmetic/overflow only.

## Missile199 conditional binding

The exact missile table has ID199 at physical line164: Type0, LifeTime2,
Height1, Speed0, collision/damage width/height1, MoveKind0. These are source
fields, not inferred seconds/meters. Loader68ed54 uses the literal
`\settings\skill\missles.txt`, validates explicit ID1..65535, maps ID to a
92-byte-record index and places Type at+20. Getter69ba20 uses that ID map, not
the physical row. Thus701's MissleID199 has an authenticated same-commit
definition and a native loader path; no live activation is asserted.

## Verification, publication, and remaining boundary

- Native byte evidence:198 bounded complete FDE spans /157301 code bytes;
  this counts disassembly coverage, **not198 fully recovered semantic bodies**.
- Large-function evidence:13 small instruction-aligned slices,3348 code bytes
  including overlap; no full32KiB ordinary-effect dump retained.
- Latest isolated self-written pure tests:558258 assertions PASS. No original
  GS/Lua/APK, Host, engine, native RNG, debugger or emulator ran.
- `verify_phase7_config.py` takes explicit `--npc-script`, `--missles`,
  `--skills`, `--skill-functions`, `--npcs` input paths outside the default
  scratch layout. It only reads/hashes/parses text and checks constant rational
  arithmetic. It never executes Lua or fetches input.
- Native verifiers require the four prior pinned files via GS_AI_INPUT_DIR.
  Run verifiers/tests on a temporary materialized copy: they write result maps
  and normal build artifacts, not on a frozen publication package.

The current game's AI is still self-written. GS701→Unity11971, NPC native
name-hash→Unity2006–2009, AI registry→Unity scripts567–570 and matching deployed
builds remain unestablished. Exact same-commit tables do not supply those joins.
No production code is wired to this recovery. The follow-on frozen publication
is an incremental analysis/source package relative to immutable Phase1.
