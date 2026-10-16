# Explicit remote Player life capability in the Windows launchers

This small extension depends on the frozen Player-revive launcher batch. Existing switches, source resource roots and their admission rules are retained.

The new switch and JSON setting are `MobileCombatRemoteLife`, default false. Both server and client use the exact CLI pair `--mobile-combat-remote-life true`. It requires `MobileCombatRevive=true`, which retains its own retaliation/practice/growth prerequisite chain. Enable it in the already configured bounded equipment cross-map launcher for both endpoints; merely setting it on the ordinary BusinessLocal launcher preserves the setting but never activates it.

The JSON value must be a real boolean. Explicit PowerShell `-MobileCombatRemoteLife:$false` overrides saved true, and explicit true overrides saved false. Non-boolean strings, numbers, null, arrays and objects reject. When false, the generated arguments are exactly the previous own-revive argument set.

This negotiates a distinct remote-life receiver: current known Players can receive ratio85 and171/172. Earlier observer clients refresh through83 followed by a current82 projection; that is a display refresh, not replacement of the server Player root. This launcher does not implement packet behavior or extend gameplay by itself.

## Validation

The actual production functions were parsed/extracted and executed by the focused PowerShell check. It ended naturally with exit0 and168 checks, including all inherited launcher cases, both new endpoint arguments, dependency rejection, JSON boolean validation, explicit override precedence, ordinary-mode preservation and disabled/default equivalence. The check created only its isolated temporary configuration/resource-directory prerequisites and launched no SDK, native library, server or client.

Production after SHA256:
- Start-BusinessLocal.ps1: bb52926a135e19c3db085d59e911d46a62a9aab438021d38ed4487a448660b31
- Start-MobileRepeatedLocal.ps1: e3c77d0eb3f20d99f8f65d0cb2fc64680f6360ec3c43575bfbf73af0b0b66253

Run `tests/MobilePlayerRemoteLifeLauncher/Check.ps1 -SourceRoot <repository root>` to repeat the focused configuration test. Actual Host/TCP and Godot validation belong to the paired remote-life consumer batch.
