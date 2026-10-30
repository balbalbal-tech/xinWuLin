# Guide1206 paired client increment (default gated off)

## Current product scope

Two new production classes only: `New_Guide1206ClientState.cs` and `New_Guide1206ClientCoordinator.cs`. They consume the frozen Guide1206 source binding and63061/63062 protocol. There is no new protocol, client Visit request, XP journal, Main registration or launcher. The coordinator implements the existing `INewSourceTaskFormAdapter`.

`Bind(source)` defaults to disabled. Enabling requires `Bind(source, explicitlyEnabled: true, pairedIdentity: source.Identity)` after a genuinely admitted paired connection. Wrong/missing identity produces no Inspect. A same-owner or missing-context rebind cannot unlock an uncertain mutation. After reconnect, enabling must wait until a positively new authenticated owner context exists; pre-authentication absence is not proof of replacement. A renderer must never own or call Bind to settle an operation.

## Exact source flow

1. Clicking original publisher spawn13421 offers a readonly Inspect only.
2. An admitted server Accept capability permits one explicit Accept click. It starts source group1206100, seven original pages. No quest state or XP is credited by displaying text.
3. Each explicit ACK includes the exact own page/source hash, delivery ID and single-use nonce. Only the seventh acknowledged reply may transition NotAccepted→Active; XP delta must be0. Closing or skipping pages does not accept.
4. Movement may approach source landmark2 on map1. The client sends no completion or Visit claim. Only subsequent server Inspect supplies Active/Ready.
5. Only original verifier spawn13548 may offer Ready→Submit. Completed acknowledgement must advance the root once and show exactly650 generic/root XP delta. Replay of the retired UI display sends nothing.
6. Unknown Execute/ACK outcome stays locked across Close/reopen and same-owner Bind. Only a genuinely new admitted connection can read durable state; no automatic retry, Submit or reward.

## UI wiring plan — not yet implemented or tested in Main

- Integrate only after the settled-selection/worldmap Main increment is frozen. Preserve current default `CreateDefaultGeneric` and existing1204/1205 behavior until paired end-to-end UI tests pass.
- In `New_ConfiguredWorldMain.DefaultGeneric.cs` (or a dedicated new partial), compile `NewGuide1206BindingInput` only under explicit paired foundation configuration. Reuse its `FourTaskPresentation` for existing four tasks; send the **full** paired identity in the existing default binding handshake. The server must use `LoadGuide1206` for that same session. Do not silently opt in via presence of a file or NPC.
- Create Guide coordinator with the real transport instance/generation, authenticated CharacterId/ConnectionGeneration, actual current world position, complete roster/life gate, and real entity lookup. Enable only after the accepted full identity matches.
- Register63062 reply decoding through `NewConfiguredGuide1206.DecodeReply`, then the coordinator reducer. Outbound63061 comes exclusively from the coordinator, never directly from buttons.
- Render `Current` through the existing original TaskForm presenter. Render `Dialogue` through a source-bound dialogue view equivalent to `NewDefaultGenericDialogueView`, but use `NewGuide1206DialogueDisplay` and the exact Guide page; do not convert it into a Talk completion. ACK is explicit per page; Close invokes coordinator Close.
- Source NPC/menu filtering must use compiled publisher/verifier identities. Add1206 only in the paired configuration; no Career3/1209 expansion. Tracker text is source landmark/confirmed phase, not invented local progress. Existing click/GoTo must remain readonly navigation/Inspect, never Execute or ACK.
- Tick/retire on same existing movement, pose, map epoch, actor generation, death/revive, transport and character-selection lifecycle. Pending mutation uncertainty must remain outside the disposable window.

## Release gate

Hold foundation production and this client increment until paired Main/UI default path is usable and tested atomically. The new Generic marker rejects all old Generic roots, including named four-task profiles: document this fresh-only incompatibility explicitly; no migration/deletion. Do not publish an incompatible fresh marker merely for a disabled feature.

## Reproduction

Requires the paired server foundation and Store files plus existing repository client UI contracts. Tests compile exact production adapter sources (no Godot rendering needed):

```sh
dotnet build tests/OrdinaryGuide1206ClientAdapter/OrdinaryGuide1206ClientAdapter.csproj -m:1 -nodeReuse:false -p:UseSharedCompilation=false
dotnet tests/OrdinaryGuide1206ClientAdapter/bin/Debug/net8.0/OrdinaryGuide1206ClientAdapter.dll config/new-configured-world
```

The synthetic server reply suite is not TCP/Main/UI evidence. The separate TCP bridge uses the actual production adapter and real Host, but remains a non-rendering test driver, not Main.
