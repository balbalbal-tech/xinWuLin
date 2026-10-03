# Original string hash at f8eacf

This is the complete pure hash function `f8eacf..f8eb39`: 107 original bytes with no callee, allocation or receiver-state write. It is implemented by `Recovered_StringHashAtF8eacf.Compute(ReadOnlySpan<byte>)` in its own dependency-free .NET8 module. Every input byte and the length come from the same actual span. No string interning, bucket insertion, Lua execution or VM readiness is claimed.

The original ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The complete function bytes hash to `c65f2da89d51953f41ae930a083c0e539fe3cf701fd20ec2544ca8ae147196b6`. There is no exact exported symbol at this entry; the address-qualified name does not assume the name of a modern Lua function. The original GS machine code is authoritative.

## Exact arithmetic and reads

RDI supplies the original byte pointer and RSI supplies the unsigned64 length. The managed method represents their valid observed-buffer domain with one ReadOnlySpan<byte>; it has no separate caller-controlled length.

- Initialize unsigned64 h=len and remaining=len
- Set step=(len>>5)|1, using logical right shift
- While remaining>=step (unsigned JAE), load the next byte with MOVZX, calculate h ^= (h<<5)+(h>>2)+byte in the 64-bit ring, increment the byte pointer by exactly ONE, and subtract step from remaining
- Return h; empty input reads no byte and returns0

The pointer increment at `f8eb1d` is independent of the decrement at `f8eb26`. For length64, step=3 and the source reads positions0..20 consecutively. It does not read0,3,...60. Original bytes0x80/0xff are zero-extended, never treated as signed characters. Intermediate overflow must be reduced in the 64-bit ring; retaining an unbounded hash and masking only the final answer changes later logical-right-shift results.

The intern caller supplies its actual pointer/length to this function at `f8ed84`. The separate wrapper `f8f065` first calls strlen and then the intern function. This module implements the explicit-length hash only: embedded NUL bytes are ordinary bytes, and no encoding, C-string scan or path normalization is introduced.

ReadOnlySpan has a nonnegative Int32 length and observed valid managed backing. That is the NEW representation/domain bound; this module does not claim to return values for imaginary size_t buffers exceeding that domain. The implementation allocates nothing, copies nothing and modifies no input. It supports slices from an actual larger buffer using that slice's origin and length. The accepted tests include an actual allocated1MiB input; no separate giant-length model is reported as an executed buffer hash.

## Validation and unchanged modules

C# uses an independent BigInteger model with explicit ring reduction. Fixtures cover lengths31/32/33/63/64/65, empty/single-byte inputs,0x80/0xff, embedded NUL, a nonzero-origin span slice, real arithmetic wrap, deterministic byte arrays and the actual1MiB buffer. The tests also compare against a deliberately incorrect stride-pointer algorithm and an incorrectly final-only-masked algorithm.

512 individual input-byte perturbations check both the consumed consecutive prefix and the unread suffix at eight lengths. The compiled method is inspected for unsigned byte load, actual span length/item reads, no required allocation and no external callbacks. The recorded index sequence comes from the independent model; observed production hashes under each byte perturbation and the exact original instructions jointly test the read behavior, rather than claiming a trace API exists in production.

The Python verifier independently decodes the actual Base64 bytes for201 vectors, checks length consistency, recomputes hash/ordered indices/wrapping and verifies all512 observed perturbations. It also verifies the fixed ELF,107-byte whole function, its unsigned backedge,16 key instructions and three caller edges. Limited context adds only the actual intern-call and C-string-wrapper ranges; total retained original evidence is224 bytes. Original GS/Lua/native code is never executed.

The module has no ProjectReference to the existing table/context/tag/stack/bucket modules. No existing source, assertion, strict checker or historical manifest changes. Four existing LuaFreshTable assembly source hashes are recorded in `shared-baseline.json` and rechecked at freeze. Consequently this independent project does not alter that assembly's strict four-source compatibility set. The larger string-object/lookup/insertion/resize implementation remains a separately approved stage.

## Reproduction

With the supplied .NET8 environment loaded:

```sh
GS_ELF=/absolute/path/SO2GameSvrD.decoder-verified.elf \
bash tests/GsFoundation.LuaStringHash/run-tests.sh
```

The default ProjectReference is exercised directly. Build/test/evidence-regeneration outputs are confined to repository-root runtime/gs-foundation/lua-string-hash, with SDK output paths configured before SDK.props. No input binary is copied into the payload. Exported original disassembly paths are sanitized as `<input>`; the compact acceptance summary records passed versus unimplemented scope. The repository-relative SHA256SUMS is the exact copy whitelist, plus that manifest itself.
