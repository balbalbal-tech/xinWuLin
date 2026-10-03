# Bounded initialization ordering and blockers

Facts below are **at the named program point**. Unknown calls before or after them are not treated as successful no-ops. The only executable maintained operation delivered here is the complete independent Character reset helper `0x5ffada`.

## 1. Constructor chain

### Core base `0x4f3376`

Writes the KCoreObject vtable, then calls `0xd854ce(this+0x10)`. It does not directly initialize identity `+8` or index `+0xc`. Full subobject semantics remain blocked. The prior actor-pool report's refusal to assume a zero identity from the base constructor still applies.

### Character `0x5ff9f8`

Normal path:

1. `0x5ffa0e -> 0x4f3376`: Core base construction
2. Write KCharacter vtable
3. `0x5ffa32 -> 0x4f24a4(this+0xf0)`: opaque subobject construction
4. `0x5ffa44 -> 0x5e9e28(this+0x118)`: another opaque subobject
5. `0x5ffa50 -> 0x5ffada(this)`: the delivered pure reset fragment

Exception unwinding calls destructors and `_Unwind_Resume`; those calls are inventoried, not normal execution or implemented cleanup. The Character constructor remains unsupported even though its final direct reset helper is implemented independently.

### NPC `0x5a8f9c`

The normal path calls Character construction, writes the KNpc vtable and constructs subobjects at offsets `+0x1c0`, `+0xef8`, `+0x1058`, `+0x1228`, `+0x1240`, `+0x1388`, `+0x144c`, `+0x14d8`, and `+0x1928`. The queue subobject call at `0x5a9042 -> 0x5da9e8` reaches the already proved cursor-only reset. It does not initialize all six words in every queue slot.

After writing `+0x1a28=null`, `0x5a9081` calls full NPC reset `0x5a998c`. Further subobject association calls `0x58b040`/`0x5e1756` and scalar stores follow. Neither successfully returning Character reset nor finding the queue-constructor call proves the full constructor completed. No block-materialized observation is automatically produced for the actor-pool module.

## 2. NPC reset `0x5a998c`

Relevant normal-path order:

| Program point | Proven action | Boundary |
|---|---|---|
| `0x5a99a6` | Call `0x606ee2` on NPC+0x1c0 | First unresolved dependency, before Character reset |
| `0x5a99b2` | Call pure `0x5ffada` | Index/related-player index/location block reset described in README |
| `0x5a99bb..0x5a99d8` | Write action-like raw `+0x140=0`, QWORDs `+0x148/+0x150=0` | Does not execute an action |
| `0x5a99f0` | Call `0x5dab2a` at NPC+0x144c | Queue count/head clear only; stale slot words remain |
| `0x5a99f9` | `+0x15c=0` | Raw kind at this point |
| `0x5a9a15` | `+0x1448=0` | Raw NPC flags |
| `0x5a9ae3` | `+8=0` | Identity reset, after Character and queue operations |
| `0x5a9b25`, `0x5a9b36`, `0x5a9b8e` | Calls `0x58b1bc`, `0x5d6e08`, `0x6b2d76` | Opaque dependencies before subsequent blocks |
| `0x5a9b97` | `+0x1840=-1` | Do not infer its final semantic meaning |
| `0x5a9c6f` | Call `0x5d75a8` | Another unresolved boundary |
| `0x5a9d6b` | `+0x18b0=0` | Heartbeat body counter observed in prior module |
| `0x5a9dd5` | `+0x18e4=0` | Separate command/action frame field |
| `0x5a9e1b` | `+0x18e8=0` | The field read by NPC same-frame heartbeat suppression |
| `0x5a9ece`, `0x5a9f18`, `0x5aa070` | More subobject reset/destruction calls | Later effects still unresolved |

The literal zero at `+0x18e8` is stronger evidence than the previous “constructor default unknown” for this particular store site. It does **not** justify supplying stamp0 to every reconstructed actor: a complete reset must reach that site, and later calls could modify it. The source heartbeat performs raw 32-bit equality; it does not treat zero specially as “never updated.” This module does not attach the state to that heartbeat.

The executable Character fragment deliberately preserves its supplied identity, kind, stamp and queue. Calling it alone must not apply the additional NPC reset writes above.

## 3. Index setup `0x5ae3ee`

1. Store supplied index at NPC+0x0c (`0x5ae404`)
2. Store it at NPC+0x108 (`0x5ae40e`)
3. `0x5ae429 -> 0x5e9e48` on NPC+0x118 with the NPC pointer
4. Only after that return, store supplied index at NPC+0x14d8 (`0x5ae435`)

Steps 1/2 and 4 cannot be advertised as one successfully completed initialization while step3 is missing. This slice records them but adds no index-setup runtime method or synthetic completed-callback token. The separate actor-pool allocator still reserves only local index metadata.

## 4. Template entry `0x5ad3f6` and preparation `0x5a9844`

The ordinary entry checks template presence through `0x5d7a66` before storing the template key at NPC+0x1380 and looking up a record through `0x5f816a`. A separate supplied flag bypasses that first presence check in the original function; it is not implemented here. Record lookup, its fallback behavior, world-dependent restrictions and template initialization success must not be inferred from a name or record pointer alone.

After earlier template/world predicates, `0x5ad566` calls preparation `0x5a9844`. That helper writes `+0x160=0` and byte `+0x1925=0`, then **calls opaque `0x606d74` on NPC+0x1c0**. Only after that call does it:

- write `+0x1220=2`, byte `+0x1384=0`, `+0x1840=-1`
- copy the current logical frame `g_GlobalVariable+0x1c` to `+0x18d8` and separately to `+0x18e4`
- write `+0x1848=100`, then call further helpers, including `0x6005ae`, `0x58b040` and `0xcc1ff4`

There is no direct `+0x18e8` store in this preparation function. The two observed global frame loads are separate native reads, not proof of one atomic snapshot if the original caller permits concurrent mutation.

After preparation returns, template initialization checks signed NPC+0x1840<0; only then does `0x5ad588` zero-extend template byte+0x44 into NPC+0x15c. Keep this condition even though an earlier preparation store sets -1: opaque calls occur in between.

### Bounded original table mapping

Existing `docs/gs-foundation/npc-definition` already proves the `npcs.txt` loader. This slice directly rechecks `0x5f70f0..0x5f7121`:

- numeric table getter at virtual slot+0x50
- row variable, column2, default0, output-int pointer
- low byte of the returned int copied into template record offset+0x44

Thus missing column data uses that getter's default0, and narrowing preserves only the low8bits; later consumption is unsigned-byte zero extension. The full template getter/loader and source table profile must be respected in a future implementation. This module consumes no NPC table and grants no actor state from it. Other template offsets, skill/AI/stat/script effects and their defaults are unimplemented; no column names or numeric formulas are guessed for them.

### Later kind and location writes are outside reset

In outer creation, after the template call returns successfully, `0x4cab8c` tests the caller's kind override against sentinel `0x10`; a different value overwrites NPC+0x15c. Further conditional calls precede location publication:

- `0x4cac0c`: NPC+0x74 receives the caller's world index argument
- When that argument>0, `0x4cac37`: NPC+0x70 receives a field from the selected world record
- `0x4cac41`: NPC+0x7c receives the caller's region argument
- `0x4cac4b/0x4cac58`: NPC+0x80/+0x84 receive caller coordinates
- `0x4cac65/0x4cac72`: NPC+0x8c/+0x90 receive two further caller arguments

These are raw original integer values; this slice does not label their coordinate units as Unity metres or Godot pixels. Sentinel -1 is a possible explicit input in the previously proved Player-associated NPC creation path, **not a Character reset default**. Later bounds, world/region insertion and placement behavior remain unrestored. The 60-byte pure reset cannot make an actor positioned, active or attached.

## 5. Player initialization/cleanup bounded to requested fields

Player remains a separate KCoreObject-derived owner that associates with an NPC. No Player constructor, login, save import or script VM is created.

`0x4dacd6` begins by zeroing its own 72-byte block at +0x6880, then calls opaque `0x53a248` at `0x4dad14`, followed by numerous subobject operations. It directly writes byte+0xbc=1 at `0x4db102`, after earlier unknown calls. This is the exact-second latch consumed by the existing Player heartbeat entry. No direct identity+8/index+0xc/NPC association+0x178/+0x180 stores were found in this bounded function; that is not proof opaque calls preserve them. The creation caller separately sets Player index and later associates its NPC, as documented by the actor-pool slice.

`0x4db5de` cleanup begins with `0x4ba3d4` and `0xca4058`, then other subobject calls. Relevant later direct facts, in address order:

1. `0x4db754`: byte+0xbc=1
2. `0x4db90e`: associated NPC index+0x178=0
3. `0x4db91c`: associated NPC pointer+0x180=null
4. `0x4dba2b`: Player index+0x0c=0
5. `0x4dbadd -> 0x4d4878(this,0)`: identity+8=0
6. `0x4dbd18`: link index+0x2fc=-1

Unknown calls and other writes occur before, between and after these facts. This table cannot be used as a fake full Player cleanup. The earlier source order, full Player cleanup before pool release and associated NPC cleanup afterward, is unchanged.

## Where this slice stops

The new executable helper is independently pure and testable. Full initialization remains blocked by Core/Character/NPC subobject constructors, NPC attribute clear/setup, template validation/application, world membership, Player subsystem operations, identity maps and any script callbacks. Their sites and first-layer calls are retained for later finite work, without recursively expanding combat or AI now.
