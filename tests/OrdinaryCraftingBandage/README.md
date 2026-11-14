# NEW finite two-recipe crafting, new saves only

Source baseline: `c80ae8de`. Recipe 1 窝头 remains the default. Recipe 2 绷带
is added as a separate single-item production option in the same family.
New policy/version 2 intentionally rejects prior/unknown crafting policies;
there is no old-save migration or compatibility adapter.

## Precisely bounded behavior

- Recipe 1 costs 2 stamina; recipe 2 costs 10. Both use the explicitly NEW
  3000 ms duration, not a conversion from original MakeTime 54 (unit unknown).
- Two exact runtime offers carry their own eligibility. Selection changes local
  intent and retires unsent queued work; it does not cancel an already started
  craft. Pending, receipt and queue feedback carry the recipe identity.
- Both produce one new item instance per completion. No healing/use, stacking,
  materials system, random secondary product, new inventory space or increased
  receipt capacity is introduced. Capacity and all other admission gates remain.
- Receipt RecipeId is mandatory on JSON input, even though constructors retain
  a default for source call sites. Missing wire identity is rejected.
- Reservation, refund and retained stamina history use the receipt's exact recipe
  cost. Completion metadata and provenance must match that exact recipe and its
  unique completed receipt. The old IsOwnedProduct surface remains loaf-only,
  preserving warehouse/quest eligibility. Headgear inventory conservation uses
  the separate exact two-recipe provenance predicate; no headgear action is added.
- The ordinary inventory's existing read-only name/count/detail presentation can
  display the new singleton. No medicine action is enabled. The recipe 2 page
  does not borrow the loaf icon; its product icon stays hidden pending a separate
  verified image integration.

## Source identity and limits

Existing repository paths under
`server-business/Online/OrdinaryCrafting/Resources/` were checked without a new
download. GBK original bytes match:

| Table | Git blob | SHA256 |
| --- | --- | --- |
| recipe.txt | 311971930306e6724e35691c7bba45e02b30c749 | fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812 |
| usable.txt | 55597aab9f4d748a925bdc056cccb6c22c6d3dcb | 3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7 |
| skills_compose.txt | f010f5d92b716d1efec98235939e7c3d055702c1 | 9c846c5c9ba6836932f68b96fa81bd8a03a1444d874f92bbf1534bc77d56ea25 |

Recipe row 3: ID 2, 绷带, family 1, output 1/0/1, required level 1,
stamina 10, experience 0, MakeTime 54. Four material/tool tuples are zero and
quantity fields empty, NeedMore is 0, secondary output has no rate. The NEW
finite adapter interprets this as no explicit material requirement; it does not
prove that original GS scripts impose no other conditions. Of 1113 rows, this
is the only next same-family, level-1 candidate with these empty dependencies.
Usable row 53 verifies 绷带, tuple 1/0/1, weight 0, level 1 and source stack
limit 999. Its healing/timing fields are not implemented. Family row 2 is
ID 1 家传技艺. Source stack 999 does not grant current stacking.

The finite catalog now validates SHA256 on the exact once-read bytes before
any decoding. Changed encoding, line endings or even one byte are intentionally
a different source and rejected. Global resource decoding is unchanged; the
existing byte-budget/empty-file checks remain. No normalized alias or second
read is used to satisfy source identity.

## Verification and remaining acceptance

2026-11-14, revised candidate after independent review:

1. 179 frozen inputs: full UI partial narrow official GodotSharp 4.6.3 API
   compilation; separate pure executable with actual protocol/queue/models and
   exact extracted product/source predicates. API compile, pure compile and run
   passed. The pure checks cover both costs, mixed completed/pending/cancelled
   stamina history, serializer identities, old policy/duplicate offer rejection,
   insufficient stamina, pending and completed bandage, duplicate and cross-recipe
   receipts, retained loaf flow, exact product provenance and warehouse exclusion.
   Explicit recipe 1/2 pending/receipt JSON passes; missing RecipeId fails. Three
   original tables pass hashing; changing one byte of each fails.
2. 178 frozen inputs: complete changed Service, Catalog and Models plus Protocol,
   against explicit external type/operation facades checked against pinned fresh
   source signatures. Compile-only passed with warnings-as-errors and no
   diagnostics. The first earlier facade attempt omitted CharacterId and failed;
   only that evidenced facade member was repaired. No production check was removed.
3. 173 frozen inputs: both complete crafting controllers, Envelope, Queue, UI and
   Protocol compiled together against official Godot API and explicit outer
   seams. Passed; warnings are outer unassigned fields and the existing unused
   UI event in this narrow graph. The one Headgear provenance-call replacement
   was statically reviewed, not compiled as a complete Headgear file. These are
   not complete client/host builds.

The final three-stage window completed in about 3.4 seconds under a 90-second
outer bound, 512 MiB heap and direct csc `/noconfig`; each process leader was
reaped and no process-group members remained. Both API artifacts were never
loaded. No Main/Auth/Store/host flow, native scene, real server or disk-commit
transaction was executed. Native selection/scroll layout, new-save integrated
creation, durable completion/refund and live reconnect remain integration gates;
this evidence does not claim those have passed.

`Program.cs` is the controlled test program, not a standalone test project. Its
isolated compilation uses the actual protocol, queue and models; exact source
extraction of IsOwnedProduct/IsOwnedRecipeProduct and ValidateSourceBytes; inert
AdventurePosition/player/item/Versioned seams; and the three verified resource
files as its sole path argument. It never includes or calls Store/Main/Auth.
