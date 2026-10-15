# Validation scope

MetricQueuedSuffix uses actual Registry, held NPC root, raw FIFO and NEW ledger. It verifies bound and unbound compatibility, two independent source reads (41 then 42), actual Player flag80000 clear, both failure prefixes, retained FIFO/ledger/token, frozen subsequent input, prefix refusal without clock access, full FIFO without clock access, and non-Player flag short-circuit. Both repeated and legacy MetricV1 bound-provider exceptions are covered. Test-only reflection changes actual held fields; production adds no debug setter. Previous stamps are read from actual construction, never fabricated for failure assertions.

MobileQueuedSuffix starts the real TCP Host and client with bounded equipment-map audience. It authenticates, selects, completes map load, receives the speed fence and sends real 47/49 requests. It checks actual queue tokens and NPC stamp writes against the actual core frame, then confirms the client scope remains live and movement stops. This is one bounded integration scenario, not a claim of full original admission restoration or native skill/business execution.

The existing incomplete kind2 SkillManager validation boundary remains explicitly NEW compatibility. SourceSuffixExecuted reports only the successfully executed post-store suffix, never full original admission validation.

Verified final runs: core driver91833 natural exit 0, Debug 0 warnings/0 errors, 46 checks. Host driver73414 natural exit 0, Debug 0 warnings/0 errors, 12 actual TCP checks. All eight production inputs have identical overlay/core/Host SHA256 bytes, recorded in PRODUCTION_BUILD_INPUTS.json.

Earlier Host runs ended naturally with exit134 and are not passes. The last diagnostic run identified a test-only flag80000 injection racing the ordinary finite heartbeat before asynchronous TCP47 arrived. The Host test no longer mutates that pre-admission flag; real Player flag clear, read order and failure prefixes remain exercised directly by the core test. No production logic changed for this test correction.
