# Optional combined-profile management TCP entry

NewCombinedLobbySelection is a typed schema16 management gateway. It uses the
existing lobby request/result framing and real directory authentication,
creation receipts, listing and selection. It is not registered by the default
Host. A successful selection returns the actual root and an authorization bound
to that stream, directory lease, character and one-time selection. It does not
send a gameplay Join or enable schema15 equipment packets. The caller still
owns the stream and must serialize directory sessions and implement a distinct
schema16 gameplay capability before presenting this as an entered world.

NewNamedLobbyStreamClaims shares weak stream ownership across the old15 and
new16 gateways, preventing profile switching from adding a second reader. A
claim lasts for the transport lifetime, including failed or cancelled sessions.
Existing authentication timeout, bounded request count, sequence/session pins,
exact creation replay and cold-reopen-on-uncertain-write rules are preserved.

Fixed dependencies: previous factory 907a8f5ba9283321ce5e020e4390b63575cdeca5
and NPC Store beeaad33b282ca2f94f9af6c54fed10e0cf6bc71. No Store source is
changed by this slice. This does not enable or test reward submission over TCP.

GatewayChecks uses real loopback frames, factory, directory and source Store.
It checks pre-auth and wrong-credential rejection, old gateway profile rejection,
cross-profile duplicate readers, career3 creation, unknown career rejection,
exact replay, changed payload rejection, Outcome, cold receipts, actual selection
and one-shot same-stream root authorization. An injected real directory failure
after root publication must report Unknown, latch the directory, and cold-open
as Pending instead of fabricating a success. No fake owner/host/Join is used.

## Verified

56 PASS lines: 41 factory/lifecycle checks, 10 combined gateway scenarios and
5 unchanged schema15 creation/uncertain-write regression scenarios. The old
regression source is linked unchanged, not copied into a weakened test.
The unchanged guard reports exit0, 12.05 seconds, group peak750952KiB and process
peak573520KiB. Both gateways and all affected source compile in the test closure.
See gateway-verified.log and gateway-guard-result.json.

The first run stopped before gateway I/O because its new test parent directory
had not been created. The actual directory correctly rejected it. Only test
setup was corrected, then the entire component was rerun against fresh data;
no guard was triggered or relaxed. Full Host/Client, UI and schema16 gameplay
Join are not tested or enabled by this management slice.
