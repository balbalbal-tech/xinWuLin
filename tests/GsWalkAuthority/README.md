# Independent finite walk authority tests

These tests run actual existing `KCoreServerShell.Breathe` acceptance and then the explicitly attested lower command boundary. They never manufacture a `CoreBreatheResult(true, ...)`. They verify that Apply changes the supplied `WalkState`, not only a planner's copied FinalRoot, and the same owner's authoritative occupancy backing, using post-Apply captures.

The primary literal fixture is original-source direction48, x31/y64, one raw command2 target100/64 speed2, establishment probe10, then movement x33/cell1/off1024, count[0,2]1→0 and count[1,2]0→1. This is a managed synthetic world with explicit observed planes, not evidence of native memory or a production map.

SOURCE-labelled cases verify recovered finite semantics. NEW-labelled cases verify adapter serialization, ownership, invalidation, atomic refusal, and defensive copying. Reflection occurs only in explicitly labelled fault-injection tests, to exercise otherwise inaccessible stale-state, exhaustion and malformed-effect branches. It is not a supported mutation API or a security claim against hostile code in-process. Resolver seam tests use deliberately synthetic responses to verify the source caller ignores the numeric result; only the primary owned resolver proves actual clear probe computation.

Same-frame coverage is only the lower API's absence of invented numeric-frame deduplication. It does not claim that a same-NPC native heartbeat legitimately reaches the boundary twice.

`fixtures.json` contains independently hand-derived literals from the attached static-source contracts, pinned by SHA256 in Program.cs. They are not candidate-generated expected results. All test project references resolve relative to the restored repository by default. NuGet.Config clears package feeds; there are no third-party test packages. Run the ordinary net8.0 console test project only after the owning task opens the SDK gate.

This suite does not claim full heartbeat recovery, actor admission, mobile protocol wiring, multi-region walking, original GS execution, or a currently live game.
