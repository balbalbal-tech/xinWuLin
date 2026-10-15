# Explicit equipment-crossmap lifetime experiment

Default remains false. Existing ordinary/combat modes and existing batch launchers are unchanged. This new flag is admitted only by the equipment two-player crossmap CLI profile; all other profiles reject it, including an explicitly false flag. Values must be exactly `true` or `false`. Parsing rejects illegal combinations before save-directory preparation or socket startup.

## Double-click entry

Double-click `Start-MobileEquipmentCrossMap-BoundedExperimental-Server.bat` to explicitly enable this experiment. Clients continue to use `Start-MobileEquipmentCrossMap-Client.bat`. The new server BAT passes the existing script's `-Target Server -EquipmentCrossMap -BoundedPortalLifetime`; ordinary, combat and existing equipment server BAT defaults stay unchanged.

This entry is idle-only: walk to the portal and let movement finish. Original immediate13 and gameplay map events remain deferred. The window pauses on exit so startup failures remain visible. It retains the existing quoted script-relative paths and64-bit PowerShell selection. Static argument/path/error-exit checks passed; Windows desktop execution was not performed.

Use the existing Windows script from the repository root:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/Start-MobileRepeatedLocal.ps1 -Target Server -EquipmentCrossMap -BoundedPortalLifetime
```

Use the existing EquipmentCrossMap clients normally. The lifetime switch is server-only; supplying it to the client or with older profile flags fails immediately before loading launcher helpers. Omitting it preserves the previous behavior. No new launcher or automatic enablement is added. Normal existing paths, assets, dedicated profile save, and build prerequisites still apply.

For a direct Host CLI launch, add `--mobile-bounded-portal-lifetime true` to the existing complete `new-mobile-two-player-equipment-crossmap-v1` arguments. The script passes exactly this pair only when requested. `false` is also accepted by the Host CLI for this profile and disables the experiment.

This is network-only and idle-only. Walk to a portal endpoint and let movement naturally finish. Crossing a portal radius while still moving can reject transfer and leave the source scope usable; a route finishing elsewhere need not transfer. Native immediate13 business, PC29 unresolved tail, native region lists and leave/enter-map gameplay events are deferred. Unknown/non-idle actions are refused. This option does not enable combat or original full gameplay. See the host-bounded-portal note for durable-failure cold-recovery and lifetime details.

Validation uses the CLI parser's actual returned options to construct the real two-player equipment TCP Host; it checks same P/NPC/children and normal roundtrips. Parameter tests cover default/false/true, every other known profile, malformed/duplicate/missing values and pre-save rejection. PowerShell validation is performed against the actual script AST and illegal parameter combinations; no Windows desktop launch is claimed by Linux tests.

Verified driver38179 naturally exited0: Debug build0 warnings/errors,33 CLI preflight assertions and350 actual TCP assertions. TCP frame-observation assertion totals may vary. Actual published-script PowerShell AST/guard/forwarding checks passed13 assertions. No Windows desktop execution is claimed. The243 source/project inputs in FINAL_BUILD_INPUTS.json remained unchanged through the run. Production baseline is Host22c6b364 plus the frozen P manifest a750d4a04602bce60a532376176f694eadcf079eaddf6f629b1c91415a495a48; no subsequent Companion changes are included.
