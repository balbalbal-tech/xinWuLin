# Original player five-base-attribute prefix

This independent pure module restores the kind5 prefix of original function
60737e, from60746e through607f53. It returns attribute keys18–22 (owner byte
48/4c/50/54/58): Strength, Dexterity, Energy, Vitalty and Observe. It does not
execute the remaining HP/MP calculations in60737e, full60877c Attack production,
callbacks, pet slot12, a current-host transaction or a damage profile.

Every input is explicitly Known original data. default means unknown and is
rejected; explicit original zero is valid. Values are not inferred from the
current NEW Attack100 profile, current HP100 or weapon pair averages. The caller
must establish original NPC base values, route, level and modifier ownership.
No current mobile actor producer has been claimed or connected in this batch.

## Exact table and domain

Original source: balbalbal-tech/gs at5988037fa7f800370581c30c23d3b12a37655a9c,
settings/player/faction_bounce.txt, blob e92d3c7f122568fb96eef0818c448bea1a610e5a,
47833 exact GBK bytes, SHA256
9f4b0a154670fc08d3869c1f2a51730e182804bcacb5062b24354cd86d059223.
The connector decoded this text; re-encoding to GBK reproduced the exact Git
blob. The temporary decoded form is not shipped as original bytes.

The file contains120 data rows, but the original4c77e8 loader reads exactly99
rows, physical rows2..100. Column1 supplies the level key; the next165 integers
are truncated to bytes. Consumer60737e reads signed bytes at
GlobalVariable+0x64040 +level*165 +route*5 +stat. The loader's this pointer is
GlobalVariable+0x28, explaining its local+0x64018 write address.

The managed module restricts its restored domain to actually loaded levels1..99,
routes0..32 and stat indices0..4. It rejects row100 even though the source file
has it. This explicit safe managed boundary is not a claim that the original
native caller performed these checks. Pin checking covers the complete file,
including the unused trailing rows. Numeric cells are ASCII, so the reader
preserves pinned GBK bytes without interpreting headings as Latin1 prose.

## Arithmetic and source slots

Each operation wraps at its original signed32 instruction boundary; /100 and
/12000 truncate toward zero. For attribute004 at owner+10, the bucket is
T(wrap(value+11999)/12000);003 at+0c has the same independent calculation.
Strength, Dexterity and Vitalty use factor100−10*bucket004. Energy uses003.
Observe has no bucket multiplier in this prefix.

For each stat: cap=min(wrap(rawCap+999),10000); initial is the bucket-adjusted
raw base (or raw Observe), plus the signed table bonus and flat modifier. Add
T(wrap(initial*percent)/100) to initial; this is NOT algebraically folded into
initial*(100+percent)/100, which would change signed truncation. If
wrap(value−tableBonus)>cap, replace with wrap(cap+tableBonus); finally clamp>=0.

- Strength18: NPC1814 signed32, cap182c, flat owner1b0, percent1c4.
- Dexterity19: NPC1818 signed16, cap1830, flat1b4, percent1c8.
- Energy20: NPC181c signed32, cap1834, flat1c0, percent1d4.
- Vitalty21: NPC1820 signed16, cap1838, flat1b8, percent1cc.
- Observe22: NPC1822 signed16, cap183c, flat1bc, percent1d0.

NATIVE_EVIDENCE.md and SOURCE_PINS.json pin the exact functions and instruction
owners. Names come from retained original special-attribute symbols and table
headings, rather than nearest objdump labels for stripped functions.

## Verification results, 2026-10-17 UTC

The exact complete integrated tree passed the one focused project build with
0 warnings/0 errors and its first actual consumer run with42 checks, natural
exit0. The consumer received that full tree as its root argument. The source
module and original GBK table were unchanged through the run.

The first build had successfully compiled the pure module but found nine
CS0103 errors in the test: named arguments had been written with equals rather
than C# colons. Only that test syntax was corrected. Original expectations and
all production source stayed unchanged. The failed first log is retained;
no successful first build is claimed.

Checks cover exact source hash, original level/route/stat indexing,99-row
loader restriction despite the120-row file, explicit Known vs unknown fields,
independent12000-unit source buckets, signed division, separate percent
truncation, signed16 field boundaries,32-bit wrapping, cap/clamp behavior and
unchanged input snapshots. The consumer is synthetic source-fixture testing;
it is not original native execution or a current actor's stat-production test.

Original logs, with SHA256 in the validation delivery receipt:
`equipment-base-attack-focused-build-first.log`,
`equipment-base-attack-focused-build-second.log`,
`equipment-base-attack-focused-first.log`.
No Host, Godot, visual or TCP run is claimed for this independent source batch.
No current-host damage profile, role/save or inventory owner was changed.
