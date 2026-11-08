# Original skill-manager metadata snapshot and conditional lookup

This adds an executable, read-only C# component that connects original table
inputs to the recovered mode-0 admission leaf. Earlier work either supplied
explicit maximum observations or tested the narrower 701-only cache guard.
This component derives the manager ID/index and maximum values from actual
plaintext input through the existing production `KTabFile` implementation.

It is not a live manager, skill cache, AI controller or cast capability. No
existing runtime entrypoint uses it and no existing 701 restriction is changed.

## Recovered input slice

Evidence: [loader-type-map.asm](../queued-walk-catalog/loader-type-map.asm) and
the existing `server/GS/NativeSkill701/Recovered_Skill701ManagerInputs.cs`.

- Traverse physical rows 2 through the final row (`6bef53`, `6bfb50`).
- Read ID with default -1 and Type with default -2; preserve signed `% 100`.
- Accept only ID 1..65535 and normalized type -1..50 (`6bf01f..6bf04a`).
- Accepted indices start at 1 and advance only for accepted rows.
- Read MaxLevel with default 20 into +0x2c (`6bf259`). Read MaxExpandLevel with
  that row's resolved MaxLevel as default into +0x30 (`6bf2a8`). Empty and missing
  cell statuses remain distinct in the snapshot.
- Normalize stored type -1 to 0 (`6bf3a8`).
- Preserve accepted-record order and retain duplicate records. Later accepted
  duplicate IDs replace the ID-to-record mapping (`6bfa16`, `6bfa28`). This is
  the original manager-map behavior, not the separate imported-catalog policy
  that rejects duplicate IDs.

`Recovered_Mode0ManagerMetadata.Read` requires the existing explicit input-form
contract. Unknown or transformed data is rejected, not guessed plaintext.
Inherited KTabFile byte/cell/defined-integer safety bounds remain **NEW limits**,
not recovered native rejection rules. Other manager fields, category maps,
scripts, native memory layout and unrelated loader side effects are not modeled.

Rows are immutable values exposed through a detached read-only collection.
Caller byte mutation after construction cannot alter the snapshot. A private
managed dictionary is the NEW representation of the original ordered map's
relevant lookup/replace semantics; no native container identity is asserted.

## Composed admission remains conditional

`EvaluateUnchangedSnapshot` defaults to `Mode0EntryUnavailable`. The caller must
explicitly supply the mode-0-entry observation to evaluate this unchanged
snapshot's index and +0x30 value through the previously recovered signed gate.
Nothing proves a live original manager has remained equal to this snapshot.

`CacheLookupBoundary` still means only that a cache query would follow. It does
not prove valid pointer ownership, successful allocation/initialization, skill
registration, AI selection or damage. Every snapshot and result grants no runtime
authority. There are no callbacks, writes, timers or cache objects in this API.

## Actual source results

The pinned original `skills.txt` loads as 2,896 physical rows and 2,895 accepted
records/unique IDs. MaxExpandLevel is absent, so each record's +0x30 defaults to
its own resolved MaxLevel. The independent existing 701 cache owner agrees on
physical row 663, accepted index 662, type 0, maximum 20, expansion 20 and absent
expansion-column status 0. That comparison creates no skill object.

Combining the **source pairs** of all 19,808 NPC skill slots with this unchanged
snapshot gives:

- 13,723 null results at the index gate: 13,704 nonpositive IDs plus 19 missing
  positive references.
- Four null results at the nonpositive-level gate.
- 108 null results because requested level exceeds actual loaded +0x30.
- 5,973 results reach the cache-query boundary only.

The 108 rows are enumerated in `result.json`. This strengthens the earlier
cross-table observation: with these exact loader inputs and unchanged manager
metadata, the original mode-0 level gate would reject those requested pairs.
It still does **not** prove those pairs are selected or reach that query in live
AI, nor rule out overrides, alternative modes or later manager mutations. No
source level is clamped or fixed.

## Targeted verification

39,747 checks PASS using actual KTabFile, original source files and the new
component. Synthetic cases additionally exercise explicit MaxExpand greater than
MaxLevel, equality, rejection above expansion, missing versus empty columns,
duplicate-ID replacement, invalid IDs/types, signed negative type modulo,
zero/negative maxima, byte alias isolation and read-only records. Unknown and
transformed input forms are both rejected.

The affected mode-0 leaf's prior 2,690 checks also pass after rebuilding against
the changed project. Both builds finish with zero warnings and errors. Exact
source and final binary hashes are recorded in `validation.json`.

```sh
dotnet build tests/SkillManagerMetadata/SkillManagerMetadata.csproj \
  -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/SkillManagerMetadata/bin/Release/net8.0/SkillManagerMetadata.dll .
dotnet build tests/SkillLookupAdmission/SkillLookupAdmission.csproj \
  -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/SkillLookupAdmission/bin/Release/net8.0/SkillLookupAdmission.dll
```

No original binary, cache loading, Lua, NPC installation, live AI, full Host,
client, Windows or gameplay was executed. This is a reusable execution-chain
building block, not new playable skills or general original AI integration.
