# Source magic attenuation: one audited row, pure model

This isolated project models the common attenuation tail and repeat-counter bookkeeping for the pinned `state_fetter` (103) row. It is not a new skill, state installer, or runtime integration. No Host, client, NPC, collision, RNG, clock, handler, inventory or network consumer calls it in this batch.

## Configuration boundary

The strict parser accepts exactly schema 1, the full-table and row SHA-256 identities, physical line 5, operation 103, and its eight audited values: begin/stable counts 1/4, value attenuation 15/75 percent, duration attenuation 0/75 percent, repeat validity 5 source seconds, and minimum positive duration 18 source frames. Unknown fields, missing fields, duplicate fields, different values or operation identities are rejected. This is a single pinned-row capability, not an externally extensible operation dispatcher. The original 455-byte table is not embedded or submitted. The synthetic test configuration contains only this derived row's fields.

## Instruction-order behavior

Each percentage slope is signed integer division before multiplication. Value and duration calculations are separate, with explicit low-32-bit intermediate subtraction, multiplication and addition and signed truncating division by 100. Count is clamped to the stable count only after the attenuation eligibility check. A positive attenuated duration below 18 becomes 18; zero or negative output is rejected when the saved incoming duration was positive. An incoming duration at or below zero is restored unchanged and accepted, as in the original tail. Nonempty Fetter with value zero is not treated as absent state.

`Age` only clears count and expiry when expiry is positive and signed expiry <= current counter. It leaves the map-entry representation present. This is distinct from the timed-state deadline's unsigned strict < comparison, which is not implemented here. `AfterApply` returns an immutable count/deadline result only when the caller supplies the original apply flag. False preserves even a missing entry. The native validity conversion is unchecked seconds * 18 plus the supplied global counter; wraparound is preserved. No method advances the clock or mutates an NPC. `Apply` does not silently call `Age`; original tick ordering remains the caller's responsibility.

The common source path has earlier immunity RNG, integer/float modifiers and possible redirect/recursive installation. They are deliberately not implemented. `modifiedDurationFrames` and the saved `originalDurationFrames` are distinct inputs. `AfterApply` belongs after the original handler and is not an authorization or success oracle. Do not substitute this model for the complete native preprocessing/installation transaction.

## Validation and limits

Build and run `tests/SourceMagicAttenuation/SourceMagicAttenuation.csproj` with .NET 8 Release. Both projects enable checked arithmetic globally; required machine wraparound is explicit. Actual build: 0 warnings, 0 errors. Actual pure C# test result: 132141 checks. Tests include strict configuration rejection, boundary Cartesian products, 100000 deterministic synthetic samples, a separate low-register/magic-constant division oracle, signed aging boundaries and count/deadline overflow. These are finite checks, not exhaustive mathematical proof and not original GS execution.

No original ELF, disassembly, full table or game resource is included. The evidence file provides only source pins and selected address-range hashes. No NEW 2000 ms state duration, immunity policy, automatic NextSkill, or buff admission is introduced. Actual skill timing, replacement, redirect and lifecycle integration remain separate work requiring their original source behavior.
