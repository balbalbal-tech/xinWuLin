# NEW local six-slot skill preferences

## Player-visible change

The six manually assigned root-skill shortcuts now survive a normal portal transfer,
character re-entry, reconnect, and client restart. A different account, character,
character generation, local server endpoint/port, or root-world policy has separate
preferences. A new identity starts with empty slots, not an automatic skill layout.
The editing slot resets to slot 1 on entry; targets and pending casts are never restored.

This is a **NEW local UX rule**, not a recovered original GS persistence mechanism.
No original effects, resources, skills, network opcodes, gameplay saves, or GameUi
files are modified. The no-damage action-demo selection is unchanged.

## Source-confirmed gap and authority

Before this change, `client/Business/MobileRootSkillHotbar.cs` stored only an in-memory
six-element array. `BusinessMain.MobileTumoDemo.cs::ResetMobileTumoDemoUi` cleared it
when the connection, map scope, or hero creation changed, including normal re-entry.

The preference key is SHA-256 over a length-delimited identity: explicit local
endpoint and port, the mobile world profile, the confirmed root policy, the
authenticated account name, and the confirmed `CharacterId` / `Generation`.
Only the hash and six integer display IDs are written. No credentials, account
names, tokens, movement sessions, player resources, target identities, cooldowns,
accepted casts, or network state are serialized.

The existing networking facade validates the state’s role, generation, map,
policy, and complete action catalog before Business receives it. Restoration
additionally requires the current owner and a confirmed enabled/saved catalog.
Persisted IDs absent from that catalog become empty slots and the cleaned layout
is saved. An unknown or pending catalog cannot restore or revoke preferences.
Every later cast still passes the unchanged owner, target, equipment, life,
resources, cooldown, and current-catalog checks.

Map and connection epochs are deliberately not part of the preference key.
Catalog versions are not part of the key either: the new authoritative catalog
revalidates individual IDs instead of resetting every still-valid shortcut.
The current protocol does not expose a stable server-save UUID. Replacing a
server save while reusing the exact endpoint, policy, account, character ID, and
generation may reuse local shortcut preferences, but never grants a skill or
restores gameplay state. Cross-save identity beyond those confirmed fields is
not claimed.

## Storage and failure behavior

Preferences are written beneath Godot’s user directory:
`user://preferences/new-mobile-root-hotbar-v1/<opaque-scope-hash>.json`.
Each file is limited to 2,048 bytes, has a required format version and exact scope
hash, and must contain exactly six nonnegative integers. Unknown fields,
unsupported versions, malformed JSON, invalid shape, and foreign scope files
are ignored. File contents are not trusted as admission.

There is one read after the first confirmed catalog for an entered role scope,
not one read per frame. Writes occur on explicit rebinding or confirmed removal
of a previously saved ID. A same-directory unique temporary file is flushed and
replaced atomically; interrupted writes cannot publish partial JSON. Multiple
local clients with the same identity use last successful write wins.

Unavailable or corrupt local storage does not block gameplay. A brief notice is
shown at most once per running scene, and manual bindings continue in memory.
A later explicit binding can replace an invalid file. Preferences are not synced
between computers and are not part of a server character save.

## Focused verification

Run with a .NET 8 SDK:

```sh
dotnet run --project tests/MobileRootSkillHotbarPersistence/MobileRootSkillHotbarPersistence.csproj
dotnet run --project tests/MobileRootSkillHotbar/MobileRootSkillHotbar.csproj
```

Observed in the isolated round5 lane:

- 60 NEW persistence checks passed, including disk round-trip and fresh-instance
  restart, all identity dimensions, known versus unknown catalogs, removed IDs,
  duplicate/empty slots, malformed/foreign/oversized files, atomic replacement,
  rejected-write preservation, storage errors, and the exact nonsecret schema.
- Existing 20 hotbar checks passed without modification.
- Both focused projects compiled with warnings treated as errors.

The reconnect and role-entry checks are pure C# simulations of reset/restore,
not real-socket or graphical acceptance. Full client compilation and graphical
portal/reconnect/restart acceptance remain separate coordinated verification.
