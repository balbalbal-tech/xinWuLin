# Exact wanted inventory rows and new host policy

The six `.row` files are byte-for-byte slices, including CRLF, from original
`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`. `row-manifest.json`
records their original location and SHA256. `reward-item-records.json` and
`warrant-record.json` are unchanged evidence records from the finite item API
and turn-in dependency audits. The catalog verifies each bounded row through
the same file handle before interpreting original columns 1–7 and preserving
every later column as raw text. It never substitutes an unknown/default item.

The full-source identities independently verified by the upstream extraction are:

| Original source | Git blob | Bytes |
| --- | --- | ---: |
| settings/item/other.txt | 9e3571b29c42198aedd71b76e5984ca1b6be45d5 | 1917130 |
| settings/item/usable.txt | 55597aab9f4d748a925bdc056cccb6c22c6d3dcb | 115583 |
| settings/item/quest.txt | 04ae9189bc726ac5a0d04ada3de9f90a7f1fa7db | 334979 |

The five rewards have weight 0 and stack maximum 9999. The warrant GDP
`(2,0,338)` has weight 1 and stack maximum 1. The source's separate requirement
for 100 spare weight still applies and is not replaced by the reward's weight.

`StoredTurnInInventory` is an explicitly complete trusted inventory snapshot,
including every grid cell and instance, explicit dimensions, explicit maximum
weight, and the next unused item index. A partial snapshot, unsupported template,
unresolved occupied cell, duplicate ID, unplaced item, or over-cap stack is
rejected. There is no unknown-item weight default. Current weight is calculated
from all actual instances in this complete bounded inventory. A complete
snapshot that is already overweight retains its real current/max values.
Ownership and provenance are provided by the enclosing authenticated service's
trusted import. This DTO must never be admitted from a player request.

These are **NEW host rules**, not recovered native inventory algorithms:

- Dimensions are 1–64 on each axis, at most 4096 cells and 4096 instances
- Imported positive grid cells reference stable item IDs; an imported instance
  can occupy multiple cells. A nonpositive cell is free, matching the recovered
  query's signed-cell test
- Every new reward occupies the lowest free cell and creates a new instance.
  Existing stacks are not merged, even when their source maximum allows merging
- IDs increase monotonically through signed-int maximum. The explicit exhausted
  cursor is 2147483648. Deletion does not recycle IDs
- Creation refuses a full grid or exceeded maximum weight with `(0,0)` and
  returns `(1, actualItemIndex)` only after actual in-memory creation/read-back.
  Exhausted IDs or malformed calls throw before mutation. These result pairs do
  not claim native failure equivalence or durable completion
- Only the five exact reward call vectors are effectful: three retain 13 actual
  arguments with nils 6–13; two retain 4 arguments. Omitted argument 5 normalizes
  to 1, while supplied nil normalizes to 0 and is rejected for this source path
- `RawStatus` stores argument 5 without assigning an unproved name to flag 1.
  The normalization helper rejects non-integral/out-of-range numbers instead
  of extending the finite proof to arbitrary native conversions
- Warrant count reads actual quantities at the original call. Deletion accepts
  the source `(2,0,338,1,1)` only and removes the warrant with the lowest occupied
  cell, clearing its entire imported footprint. The last literal 1 is checked
  without inventing its native meaning. An absent warrant returns 0
- All operations revalidate mutable stored state; prospective replacement lists
  and numeric values are prepared before an in-memory mutation

The owning service serializes access and durably checkpoints the changed state
and invocation prefix. This library itself makes no claims about native item
callbacks, item use, ground drops, attribute generation, networking, persistence,
or complete turn-in success. No original GS executable is run.

Focused standalone verification (no native Lua or host build needed):

```
dotnet build tests/WantedTurnInInventory/WantedTurnInInventory.Tests.csproj -m:1
dotnet tests/WantedTurnInInventory/bin/Debug/net8.0/WantedTurnInInventory.Tests.dll
```
