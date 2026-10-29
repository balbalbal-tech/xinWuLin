# GS damage/death synchronization: static boundaries

Original GS was never executed. Independent review recomputed all 12 PT_LOAD spans and disassembly hashes; **semantic review has not exhaustively covered all branches/callees**. This is not production AI, protocol compatibility, a full serializer, or a runtime test. Existing finite death/region/AI controls are referenced, not duplicated.

# Original GS successful-command / death presentation notification boundary

Static-only reading of original ELF `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original execution or emulation; no new runtime serializer, opcode registration, client or production change.

## Strongest confirmed chain

The ordinary consumer tail calls `64935A` at `5AFB01`, after successful command dispatch, with current command `actor+12F0` and operands `+12F4/+12F8/+12FC/+1300/+1304`. The player-related branch calls the same builder at `5AFA98` only after its additional owner checks. This is a **successful command notification**, not an unconditional damage/HP broadcast.

The existing `FiniteOrdinaryDeath.cs` already admits a narrowly bounded ordinary domain: queued command8 installs action5/callback `5BF086`, commits the dead flag and HP attribute value1, then reports at `5AFB01`. It must not be duplicated or advertised as complete death/revival AI. HP1 in that admitted dead state illustrates why native death cannot be inferred from HP==0 alone. The source callback `5BF086` has further flag/type/current-command branches: one completed branch directly calls `5BA0E0` (the existing finite domain's action6 transition); other branches call `5BA460` or `5B6276`. This note does not generalize a single transition to every entity.

## Exact writes in builder 64935A

Normalization uses input virtual+10 first; otherwise virtual+8 and owner index+178 with current global NPC pool. The normalized actor's UID comes from `4B9ECA`. No substitute identity may be invented when this native domain fails.

| Buffer offset | Native store |
|---|---|
| 0 | byte 0x26 |
| 1 | DWORD 0x1e for commands3/25; otherwise0x16 |
| 5 | DWORD normalized actor UID |
| 9 | byte command |
| 0xa / 0xe / 0x12 | DWORD operands1/2/3 |
| 0x17 / 0x1b | DWORD operands4/5, only commands3/25 |

`6494A0` passes this buffer and `(length DWORD + 1)` to `64844A`: 23 or31 bytes respectively, plus literal budget100. **Offset0x16 is not visibly initialized by this builder.** Do not synthesize zero or claim a deterministic whole packet serializer. The shown constructor zeroes the modifier table and installs only opcode0x25 and0x6d members; opcode0x26 is initially null. The runtime dispatcher `650380` does allow non-null dynamically observed members, so this source alone does not prove the table can never be changed later. No assertion of exploitation or final transport bytes is made.

## Region send boundary, not every observer

`64844A` checks normalized actor region and sends through `6D1478` to current region then up to eight valid neighboring regions, sharing its local budget across calls. The ordinary recipient list is at region+0xc8. Each encountered node consumes budget even if rejected. Its native gate is `(player link+2fc >=0 && !predicate4) || recipient actor pointer == source actor pointer`. Before send, it calls the per-opcode modifier dispatcher and then global send callback. An auxiliary list at region+0xf8 follows, with its own link+150 / value+198 gate and the same budget. Existing `Recovered_StableRegionSampling` models only its explicitly admitted no-neighbor/no-auxiliary stable domain, not this complete live topology.

## Protocol distinctions and remaining work

The recovered inbound protocol catalog also has numeric0x26, but that row is **C2S_Notify** at6648F8. It cannot identify this outbound0x26 layout. Nor may native0x26 be equated with Unity `UnitHurt`, `UnitStrike`, `ObjectFace63`, or current reconstructed630xx messages. A separate cross-generation source bridge would be required.

This establishes successful command/death-state presentation provenance and exact local stores only. It does not recover the hurt amount packet, complete attack animation selection, all death callers, recipient callbacks/lifecycle, respawn policy, or Unity protocol translation. Existing pure/static artifacts remain their own evidence; no new C# test claims are introduced here.


---

# Original named DamageLifeDirectly: damage sync before conditional AI notification

Static original ELF only; no execution, runtime implementation, packet registration or numeric-combat transplant. Function has actual exported symbol `KSpecialAttribute::DamageLifeDirectly(int, KNpc*, int)` at7297B4..729988 (end-exclusive). This is one special-attribute path, **not proof that all ordinary attacks use it**.

## Exact order

1. If final integer parameter is nonzero, return without this body.
2. Store original supplied amount at target+1248. Read target attribute2 through4D483A; signed comparison clamps a local amount down to current attribute if smaller. The clamp branch re-reads attribute2 rather than reusing the first read.
3. If resulting local amount <=0, return. Otherwise call60ABE0(target+1C0, attribute2, negatedAmount, literal1). Its complete side effects are not recovered by this note.
4. Build a fully assigned local10-byte notification, then call64844A with target as source, length10 and shared receiver budget100. This is before the later pool/UID checks and AI notification.
5. Continue only if target+184C is signed nonnegative and differs from4D48BC(target) (getter of target+0C). Fresh current global NPC pool resolves index+184C. Require nonnull and resolved actor UID4B9ECA equals target+1878.
6. Invoke5E0A46(target+1240, fresh target+184C, clampedAmount, literal0); then invoke58BA7E(target+EF8, previously resolved actor). The first call's return is not tested. Both underlying bodies are existing separate recovery evidence, not reimplemented here. This caller performs no fresh UID check between those calls; don't silently strengthen the claimed original ordering.

## Exact local notification stores

|Offset|Write|
|---|---|
|0|byte0x35|
|1|DWORD target UID from4B9ECA|
|5|DWORD positive clamped amount|
|9|byte0 if target kind+15C ==5, otherwise2|

This packet does **not** include attacker UID or final HP in these10 bytes. It therefore cannot simply be called the Unity UnitHurt/UnitStrike structure, nor copied as the current reconstructed protocol. The actor kind byte is left numeric: no unproved semantic name is assigned. The shared region broadcaster and modifier dispatch remain native required dependencies, referenced in `gs-command-death-sync-static-r1-20261029` rather than copied.

## What this supports

A concrete native damage path synchronizes a positive life decrement before conditionally notifying AI of the resolved source. A receiver can be told about damage even if the later source-reference check fails. There is no heading setter or direct+94 assignment in this selected function. This reinforces separation of damage presentation, AI notification/target choice, and later attack/chase facing; it does not prove callees never alter heading or that every damage type shares these gates.

No new tests or production claims. Full attribute2 meaning/side effects, source+184C/+1878 writers/lifetime, caller registration and default ordinary-attack reachability are still separate evidence requirements. Existing source refs in evidence.json are context and are not claimed as implementations of this special-attribute function.


---

# Direct-life damage member registration and source reference

Static addendum to `gs-direct-life-damage-sync-static-r1-20261029`; no original execution and no production integration.

* ELF dynamic relocation at GOT1E8A708 is `R_X86_64_GLOB_DAT` to actual exported `KSpecialAttribute::DamageLifeDirectly(int,KNpc*,int)` address7297B4. At70ECEE the constructor loads that GOT and writes member token at receiver+2738, adjustment0 at+2740.
* Actual dispatch at71079A..7108B6 uses member token offset **(signed16 attribute type+1)*16+8**, and adjustment offset(type+1)*16+16. Thus that registered function corresponds to type **0x272**, not0x273. Negative/invalid types require the surrounding original admission; this addendum is not a safe parser or blanket member execution authorization.
* The preceding source-reference branch at70FF0A recognizes0x272,0x273,0x257,0x249, or0x243 with target attribute9B equal6. It uses the caller's stack source pointer: nonnull writes source getter4D48BC (+0C) to target+184C and UID4B9ECA to target+1878. Null source writes-1 and0. These are writes in the enclosing70F8AE..710B81 function; the entire function's previous gates are not recovered here.
* After that branch,71076E loads the row's DWORD value (row stride8, value+4) to the eventual amount argument. At7108B6 it calls the observed direct/virtual member with target pointer and final integer0. Fresh member/adjustment reads are preserved by the evidence, not collapsed into an assumed immutable callback.

This supports a concrete registration→source index/UID context→DamageLifeDirectly path. It does not prove an arbitrary skill or default ordinary attack has type0x272, does not determine durations/tick cadence, and does not authorize applying this damage rule to the reconstructed game. The original damage function's packet/conditional AI ordering is documented separately. Getter/builder/AI controls are referenced, not copied into a new runtime.


## Layout and verification

The named source-artifact folders above identify research provenance, not runtime prerequisites. `original-evidence.json` contains all spans and original source-reference hashes; `original.asm` concatenates the corresponding disassembly. `relocation.txt` records the Directly GOT symbol. No C# or runnable project is added; no new tests were run for this packaging.
