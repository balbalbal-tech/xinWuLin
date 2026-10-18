# NEW single-target endurance UI and menu25

## Scope and authority

Default-off, single-player and fresh-only. Menu25 reuses the current two-blade K page and shortcut1 for one current live target28732 in map8, reached through the original25/8 portal. Menu22 is still the no-damage demonstration; menu23 retains its standard single target; menu24 retains its Field29 directory. First menu default8 and the saved-selection mechanism remain unchanged. This is a NEW test health policy, not recovered original monster HP, a damage multiplier, or a Field29 health change.

The dedicated BladeRootEndurance API and current accepted state authorize this mode. Business validates PolicyId, action catalog3 and the exact server TargetHealth. UI shows the multiplier only when SourceKnown and MobileBladeRootEnduranceContract.IsTargetHealthValid agree. The server DTO contains Id=NEW-single28732-test144x10-v1, Version1, BaseHp144, Multiplier10, MaxHp1440. Presentation renders these verified fields; it never computes current HP from the multiplier, infers policy from a1440 value, or alters a server projection.

Actual health remains the selected current scope.Project(entry).Health64/MaximumHealth64; MP remains the current hero85 projection. Selection still binds owner, scope, entry, creation and death identity. Unknown, retired, invalid or mismatched maximum health disables submission and remains unknown rather than becoming0 or being clamped. Policy maximum is shown separately from current HP. Changing selection never casts; one explicit shortcut1 uses the chosen server definition. Accepted pending identity is unchanged by the next local selection. Disconnect/map/character retirement revokes old policy, selection and values.

No new panel, font, atlas or icon is introduced. The original K details reuse existing reflow, original two blade icons and current HUD. The short opener is 耐打试验 K. The ordinary six-skill book, learned state, shortcut arrangement, input/modal gates and renderer hooks are unchanged.

## Windows entry

Use the existing server and client test BATs and select25 at both ends after this feature is published. Only one client/active character is allowed. The fixed profile accepts no extra switches, including explicit false overrides, and exposes no arbitrary HP setting.

- Switch: -BladeRootEndurance; raw bool pair: --mobile-blade-root-endurance true.
- Runtime marker: new-mobile-blade-root-endurance-25-8-v1.
- Independent save: runtime/saves-mobile-blade-root-endurance-20261018-v1; no migration/overwrite of22/23/24.
- Existing transport parents: repeated/native/Godot/OrdinaryCreature/EquipmentCrossMap/MultiCornerPath; the server uses bounded portal transfer. Only the new blade capability is enabled.
- I equips this save's real blade. Follow map guidance to the original portal into府西8, click the current live无赖, K explicitly selects屠魔/无怖, close the panel, and press/click1 once. Possible misses remain. No automatic approach, attack, refill or child-skill chain is added.

Server health/ledger/digest and fresh v5 are separate shared/Host responsibilities; the two original skill IDs and stage shapes do not imply reusing the old max144 configuration digest. UI consumes the confirmed descriptors. All old build-success receipt, exclusive/shared locks, actual resource paths and BATs remain.

## Validation status

Fixed base: sealed113, manifest66eaecbf68b9b1dbbed6af4e4bb1bf0d4c4c1ac8a7f52b0896b1e430f97f1906. This independent UI layer has completed its finite local checks; publication is handled by the joint acceptance/official commit, not implied by these local results.

The first actual lightweight PowerShell run completed naturally: launcher configuration89 checks and menu212 checks, both exit0. It extracts actual launcher configuration functions and uses a no-game menu dispatch substitute, retaining previous24 definitions/default8/BAT checks. The exact input lock and both original logs/exits are retained; post-run inputs were unchanged. No game, native process or save was started. The original UI scene actually completed73 checks (previous53 plus20 endurance checks), natural exit0, for confirmed policy, unknown/malformed/mismatched data, true HP readout, local selection, one explicit submission and owner retirement. Synthetic UI values do not prove actual1440 spawn, hurt, death or respawn; those need the separate Host/client contract chain.

The existing26 original UI/font/atlas/scene prerequisites were reused and independently reverified. The joint first Godot build completed with0 warnings/0 errors; the actual client Compile capture contains896 authored sources plus3 generated sources, including all6 C# leaves of this UI layer at their locked hashes. The same DLL then ran the original res://QA/MobileTumoDemoUiProbe.tscn without extra environment flags:73 checks, natural exit0, with no node warning/error. No production or fixture repair was required in this UI layer.

The client owner retained the first logs at mobile-blade-root-endurance-client/validation/first/{godot-build,ui-node}.log with separate natural exits, evaluated995 build inputs,26 explicit node resources and the unchanged53-leaf joint candidate. Own launcher89/menu212 evidence remains separate from the actual UI73. The client consumer36 uses actual outgoing187 with synthetic incoming frames and is not a live Host claim. Authoritative spawn, damage, death and respawn acceptance belongs to the separate Host contract chain; this document does not promote the synthetic UI values into live observations.
