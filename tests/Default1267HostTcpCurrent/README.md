# Default1267 current Host/TCP regression

This fixture runs the current `NewOrdinaryCharacterLobbyHost` and
`NewConfiguredWorldHost` over loopback TCP using a newly created schema22
Career3 character. It does not enable the profile in normal startup and does
not migrate an existing save.

## Run

From the repository root, use .NET 8 and a new absolute temporary fixture path:

```sh
dotnet run --project tests/Default1267HostTcpCurrent/Default1267HostTcpCurrent.csproj -- /tmp/default1267-host-tcp-run
```

The fixture refuses to reuse an existing directory. It creates and reopens only
the test directory and character beneath that path.

## Coverage

The run performs 106 assertions using three independent fresh schema22
characters over real loopback TCP. It exercises directory authentication,
selection, gameplay Host joins, roster acknowledgements, and current source
identities at each durable task phase across a cold directory/Host reopen:

- level 1 cannot accept 1267 at its publisher and leaves the task root unchanged;
- normal task 1207 grants the currently configured 70 XP, then the Host's
  manual-level route advances the fresh character to level 3;
- 1267 requires all four source acceptance pages in order and a separate explicit
  Accept; replayed page and Accept tokens are rejected;
- reaching the pinned Guide landmark through the Host's normal movement path
  advances the task without awarding experience;
- only the verifier can issue the explicit Submit capability; Submit creates one
  receipt, and replay or a second Submit does not change the committed root;
- Active, Ready, and Completed phases remain readable after cold reopen while
  their Host scopes are read-only;
- the pre-reconnect Accept or Submit capability cannot mutate the cold root, a
  new Submit is rejected, and task phase, progress, XP, and receipt count match
  the checkpoint; rejected requests leave the post-reconnect root revision/hash
  unchanged;
- the Completed phase still has exactly one persisted 1267 receipt after reopen.

The 650 experience behavior is the current deterministic NEW policy
`NEW-guide1267-deterministic650-once-v1-not-original-chance`. The source packet
records the task's 650 reward value, but the original reward probability and
complete original settlement semantics remain unverified. This fixture does
not claim them.

This is a Host/TCP test, not client UI or in-game acceptance. Cold reopen is
verified only as durable read-only recovery; resuming the task after cold reopen
is not supported by the current Host session. The test does not enable or
implement owner rebinding.
