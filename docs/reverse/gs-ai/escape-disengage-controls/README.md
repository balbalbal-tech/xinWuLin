# Original escape request and delayed-reset control boundaries

Actual controlled tests: **16 cases / 33 assertions PASS**, 3.506s, build 0 warnings/errors. This does not execute original GS, Host, navigation, skill casting or production AI. Position, command request, child1240 full reset, original strategy binding and heartbeat admission/cadence remain required dependencies.

Two new controls preserve side-effect order; previously published EscapeAxis and IActorImage/Point32/CommandRequest are linked from the adjacent mode0-frame-skill-portable package, not duplicated. Escape reads other then self, computes the original wrapped axes, reads mode late, requests command2, and returns1 without assuming acceptance. Disengage implements ONLY F24==1 fresh counter/write/read and wrapped exact equality; attribute5/6 short circuit and required reset precede flag2. Other states explicitly require implementation. Exceptions do not roll back previous native writes. No healing or home-arrival policy is invented.

The tests cover null actor admission, read order/late mode, equal and overflow coordinates, missing position/request, unsupported state2, equality not >=, both attribute rejection branches, full-reset order, counter overflow, changed backing after write, and failures before final flag write. Fakes witness required boundaries; they do not replace original runtime authority.

## Reproduce from the repository

```sh
dotnet run --project docs/reverse/gs-ai/escape-disengage-controls/EscapeDisengageCheck.csproj -c Release
```

No external packages. The project disables inherited Directory.Build props/targets/packages before Sdk.props. Actual verification compiled these exact four C# source files in an isolated private stage; this final csproj only changes their source paths to the real existing repo-relative dependency layout. That layout was statically reconciled, not redundantly rebuilt. verification.json makes this distinction explicit.

Original address/byte evidence and limitations are in ../../gs-chase-disengage-boundaries-20261029. Those static files received original-byte/asm verification and narrow boundary review, not exhaustive strategy/callee semantics. Escape9 is not return-home; Area10 anchor request may continue into another member; anchor coordinates can be reset; delayed disengage is not immediate healing.
