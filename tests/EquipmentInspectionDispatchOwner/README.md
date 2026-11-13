# Equipment inspection dispatch ownership

The existing explicit read-only property request now holds a local dispatch latch while its callback runs. A same-window synchronous reentry cannot send another request. After the callback, the original tip/bag/equipment owner must still be current and the equipment revision unchanged before recording waiting/unsent feedback. Closing or rebuilding the tip therefore cannot receive an old callback's waiting state. Exceptions still propagate, but release only this closure's latch so a later explicit attempt is not permanently blocked.

This does not change the request protocol, service admission, equipment mutation, automatic retry, or the original Current/text-focus/waiting gates. It does not cancel an already queued request.

`prepare.py --output <new-directory>` extracts the actual production Request closure into `Checks.cs`, together with a deliberately synthetic UI/state/event facade. It does not launch an SDK. A C# 12 / .NET 8 compile and run of that file checks replacement, synchronous reentry, revision changes, exception cleanup and existing gates. These are controlled boundary checks, not full View/Main, native resource construction or server acceptance. Actual execution evidence must be reported separately; preparation is not a test pass.

Actual controlled validation: the extracted production closure compiled and ran successfully in a fresh .NET 8 direct-csc window (1.752 seconds). All five named boundary groups passed, with no compiler diagnostics or stderr. Both process groups closed. This does not turn the synthetic facade into a native UI or live-server test. Full-client API compilation is recorded separately.

Actual joint source-overlay client API compilation also passed on the same production bytes (35.01 seconds; 0 warnings/errors, 12 informational diagnostics). Inputs were unchanged and the compiler process group closed. This was not a complete MSBuild/resource build: ten project embedded resources were omitted. Native layout/input, real resource construction, script registration completeness and live-server acceptance remain unverified.
