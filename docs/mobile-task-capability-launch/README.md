# NEW task-value notification capability launch wiring

Default off independently on client and server. This is a compatibility extension, not an original mobile opcode claim.

## Windows explicit opt-in
In the existing ignored `runtime/business-launcher.local.json`, set `MobileTaskValueNotifications: true` for the mobile client and `MobileTaskValueNotificationsServer: true` for the mobile server. Values must be JSON booleans. Missing/false adds no argument. Existing Maps/Godot settings stay as they are. Ordinary/combat startup preserves these known settings when saving resource paths and prints that they do not activate extensions in that mode.

The mobile server launcher forwards `--mobile-task-value-notifications true`; mobile client forwards the valueless `--mobile-task-value-notifications-v1`. No save marker, account, default gameplay mode, script callback registration or task mutation is changed. Server CLI permits metric-backed mobile profiles only when enabled; static/idle enabled requests fail preflight. Client CLI requires mobile world mode and rejects duplicate/value/unknown-version spellings.

## Required paired capability implementation
These options alone cannot identify a capable peer. The paired shared/facade/server batch adds `TaskValueNotifications` to Auth and Resume and `TaskValueNotificationsAccepted` to the successful result. Server opt-in plus a successful explicit requesting authentication is required before any extension message. The facade validates acceptance; reconnect constructs a fresh facade with the same explicit requested setting. There is no implicit negotiation, probe, fallback or automatic enablement of an older server. Older strict schema servers may reject the new request; use matching versions or intentionally turn the setting off before a new connection.

## Validation
Actual production PowerShell configuration/argument ASTs: 19 checks. Actual ordinary launcher import/save functions: 15 checks, including preservation across a resource-path write and invalid/unknown values. Actual client parser: 9 checks, Debug zero warnings/errors. These checks execute no Windows process/native startup. Actual combined Godot.NET.Sdk4.6.3 Debug driver66077 naturally exited 0 at 2026-10-16T12:36:11Z with zero warnings/errors. It includes the frozen approach/selection/menu/reconnect/HUD chain and all four paired shared/facade capability files; all recorded source/resource inputs remained identical through build. Initial and resumed connections use the same configured factory. Paired Host tests are owned by the server author and must pass before combined publication. No visual or Windows process launch was claimed.

## Input chain
BusinessMain.MobileBootstrap overlays the frozen clear-segment NPC-approach batch; server Bootstrap overlays the frozen scheduled-announcement whitelist batch. All other existing files were read from official main and raw Git blob identity checked. This batch must follow those prerequisites and accompany the shared/facade/server capability implementation. It does not include or alter their codec/task logic.
