# Historical equipment 262 Host evidence runner

This project preserves the isolated catalog 45 / world 53 source and evidence.
It is NOT a current default acceptance test, and must not be run as if it verifies
catalog 46 / world 56. The runner refuses by default and also refuses any linked
current catalog other than 45. Explicit historical reproduction requires
`EQUIPMENT262_HISTORICAL_EVIDENCE=1` with the matching isolated 45 binaries.
This is an evidence guard, not a product old-save/client compatibility feature.

The source recipe deliberately retains its original synthetic 53 fixture.
Do not update production code or relax current guards to make this runner pass.
The user has removed old-save compatibility from development requirements.

Current integration uses the separate RootCurrent test prepared by root's
cross-current work. At this handoff it is prepared, not yet compiled or verified;
root will choose its repository location. This project is excluded from that
current default acceptance set. No production credentials or save is included.

Reusable support classes may be linked by the current test explicitly:
- SourceOfferChecks.cs and create_source_variant.py in the Tcp directory.
- SourceRegistryChecks.cs in the Host directory.
- TestClock.cs and BladeRootWireProbe.cs are transport/test support only.

The earlier measured 34 Host / 62 original TCP / 64 variant TCP assertions remain
historical evidence tied to their recorded 45/53 binary hashes, not current46 proof.
