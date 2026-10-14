# Independent mobile movement codec review

## Result

PASS after one consumer-safety correction. No direction-specific packet layout or field-value mismatch was found. Reviewer independently parsed all29 frozen fixtures using direct source-derived reads, then compared complete decoded objects against Debug and Release actual JSON:424 scalar fields per configuration, all equal. The uint path-index boundary issue discovered during review was repaired in the separate NEW delivery guard and retested; the codec still preserves the full wire uint domain.

## Source and byte checks

- All29 retained fresh source files from `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` recompute to their recorded SHA-256 and Git blob SHA-1.
- Independently implemented `review_movement.py` reads existing payload bytes only. It does not import the author fixture generator, contract generator or C# codec. It reconstructs all fields/nested lists and validates exact payload EOF and the separate synthetic plain-frame bytes.
- Fixture SHA-256 `68a5bea8d890612227769f95a36a1070003c89f7fcc8150921f3712eb1b2c5c3` is fixed by the reviewer and now by the actual C# harness before parsing. Harness also asserts29 cases, so deletion/reorder/changed fixtures cannot silently reduce the approved corpus.
- Independent expected JSON SHA-256 `be62fdf8b3699d0c0b6f581e8f2c98b6f58cfe05478e39cf62ab0532766ea38e`.
- Debug and Release actual SHA-256 are both `33e393c4485d6d7e8adce6a9a2d972e347b7fec1ecebd6fb9d5fdc159843dc74`. Complete object key sets, case/list order, values and bool distinction compare equal to independently derived expected; integral JSON representations are permitted for exactly equal fixture floats.
- Eight independent comparator negative probes reject missing/extra/reordered cases, position/direction swap, missing identity prefix, inner/outer bool mismatch, speed-instance/ack-key swap and path count change. These are comparator mutations, not compiled production mutants.

Key original correspondences were read directly: GameSession.cs1791–1874; GameSessionHandler.cs366–372,615–660,1436–1540,3310–3435; PathMoveComponent.cs100–178,398–418,540–551; NetworkTransform.FromNetPacket/ToNetPacket; NetworkPosition.FromNetPacket/ToNetPacket; MoveProver.cs74–98,122–155 and GameSession.cs1964.

Verified distinctions include: C2S47–53 omit objectGUID while S2C adds all64 bits; only C2S49 has keepServerMoving;50 has no speed instance;51 is one angle float;52 contains both inner and outer bools plus signed path count;53 has compact NetworkPosition;54 has no fragment count and is12+28n bytes;56/57 carry distinct instance/key and only56 speed;6/7 direction-specific clocks;215 has face vector before its path;218 has exactly two closed discriminants;219 appends target direction. No owner acknowledgement or movement correction meaning is inferred from observer payloads.

## Found and fixed: maximum global path index

The initial InstalledPathWindow accepted `(first=maxUint,count=1,index=maxUint)` and start guards only rejected zero points. Original SmoothMoveComponent.cs168 indexes `path[index-start]`, line171 tests `1 + index >= path.Count + start`, and line188 may index the next point. For one point at the transmitted network position, distance is zero, so the line178 early return is unavailable.

A real managed arithmetic probe from the implementation worker establishes a non-obvious C# distinction:

- `uint x=max; 1+x` has result type UInt32; unchecked result is0.
- `int n=1; n+x` has result type Int64; result is4294967296.
- Explicit checked `1+x` throws OverflowException.

Thus the source last-point test can fail at maxUint and continue to local index1 with only one point. This is a source-derived witness plus a small managed arithmetic probe, not execution of the original Unity client. The language's operator-resolution and constant-conversion rules explain the distinction; the simplified numeric-promotion summary alone is insufficient. [Microsoft C# operator-resolution specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/expressions#1245-binary-operator-overload-resolution).

Post-fix NEW guard requires a nonempty count representable as int and `(ulong)FirstIndex + PointCount <= uint.MaxValue`, so the highest accepted actual index is at most maxUint−1. Player and Unit starts use the same interval check; sync checks require an installed safe window. Invalid MovementObjectKind enum values now reject rather than falling through a Unit check. Full wire maxUint remains decodable/encodable; maxUint−1 with one point is accepted by the guard.

Reviewer checked corrected source and independently verified149 boundary combinations and the index/possible-next-index invariant. `GUARD_BOUNDARY_REVIEW.json` includes the concrete witness and actual arithmetic receipt SHA-256 `1a14d9b605d0e136b49c0a84eb80092d8db170ef217899aa1cf8cf8b7a770a74`. Corrected guard SHA-256 `ad8f04a6ddffd0997f8c120a2831510db305b77187a348ac09d876724766ed70`.

## Tests and remaining boundary

Author's final standard Debug/Release logs:29 fixtures,1,071 truncated-prefix rejections and1,278 assertions each, zero warnings/errors. Whole-fragment54 prefixes correctly remain valid. Typed JSON and independent expected bytes are checked separately. Other tests cover wrong directions/identities, unsupported55, S2C49 extra bool, malformed path counts, unknown218, bool canonicalization, f32 special bits, custom bounds,4,096-point default boundary, object existence/kind/GUID, remote component requirements, owner-policy exclusion and shared type identity.

Reviewer never launched SDK or executed any PE/GS/Unity. `CANDIDATE_PINS.json` records final code/harness/PE/evidence bytes. Movement references the one reviewed MobileWorldProtocol project; it does not duplicate common primitives. This candidate uses the sibling world dependency via project override during standalone tests and does not claim to be a full standalone repository restoration.

The codec is a pure source-shaped packet reader/writer, not a physics or anti-cheat validator. New strict EOF, finite collection/frame limits, negative path-count and unknown-discriminant rejection differ from original permissive reads. Noncanonical true bytes canonicalize on output. Source handler missing-target/partial-read behavior, Unity movement mutations, prediction, speed authorization, world timing, relevance, reconnect and native LZ4 are outside it.

The delivery guard assumes successful S2C decoding and truthful resolved-object/path context. Its initial observer-only47/48/49 restriction is an explicit adaptation policy, not historical GS server behavior. SourceConsumerCompatibility means the reviewed component/index prerequisites are present, not a full scene/controller/physics safety proof. S2C50/52/53 require a non-Hero RemotePlayer consumer; owner47/48/49 can alter local paths, so initial policy excludes their owner echo. GS mechanism selection and Host integration remain separate work.
