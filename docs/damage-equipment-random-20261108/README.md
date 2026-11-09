# Continuous equipment adjustment and random amount changes

DamageCountedScaling now preserves the effect identity and continues from its completed difference stage through 5ca5fe..5ca8d1 using the same amount. Effect11 skips equipment attribute/owner queries. Other effects save E2/90 first, then conditionally resolve owner, selector2 via76997c, and item. Selector2 is NOT treated as a direct item index: the original grid/container dependency stays explicit.

Item type is read twice, with targetE1 and source33 reads between. Type1 first adds savedE2 then subtracts E1. The later signed mask shift uses x86 low-five-bit count semantics; a matching bit reads91, substitutes100 only for zero, and adds wrap32(saved90*factor)/100. Original byte item type is not NPC kind.

Both probability calls consume Rand100 unconditionally. First threshold is max(0,wrap32(targetDF-sourceE0)); success divides signed amount by2 toward zero. Then target18B is queried and a second successful roll doubles with QWORD wrap. These are not inverse operations on odd values. The resulting positive/effect-ID gate reports the exact next boundary, either5ca8d1 or5cb2f0.

NEW one-shot/fault poison retains earlier amount writes and prevents retry. Tests run actual counted and difference stages first, preserve callbacks and test skip domains, high byte shift counts, roll extremes and partial failure. Actors, equipment lookup results and RNG samples are explicit synthetic dependencies, not production NPCs or recovered random-state owners. Original723 bytes were freshly compared with static GS; GS was never executed.

No gap is skipped between these implemented phases. Earlier raw/split-to-counted conversion and later positive-effect/terminal/HP stages are still unclosed. No Host integration, network delivery or frozen-code change is claimed.

Validation: 7,014 checks passed in3.01seconds, original120s/1024-MiB aggregate/768-MiB process guard, exit0 without guard activation.
