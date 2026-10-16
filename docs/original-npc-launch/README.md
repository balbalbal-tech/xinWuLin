# Explicit original NPC startup

The new server mode defaults to false. For the existing bounded equipment cross-map server, set these properties in `runtime/business-launcher.local.json`:

- `MobileNpcDialogueTest`: true
- `MobileOriginalNpcDialogue`: true
- `OriginalNpcRealm`: the path to your actual original servercfg.ini configuration file; no location is assumed

Keep the existing client `MobileNpcDialogue` setting separate. These server properties do not enable a client or send an automatic request. The ordinary launcher preserves the new settings and explains that it does not enable them.

Equivalent server CLI additions are `--mobile-original-npc-dialogue true --mobile-original-npc-realm <file>` alongside the existing equipment cross-map, bounded lifetime and NPC dialogue flags. Missing dependencies or realm files are rejected. Disabled mode needs no realm file; an explicit realm CLI argument without the enabled mode is rejected.

The Windows server requires both `business_lua.dll` and `fixed_module_lua.dll` from the current source tree. The optional module library is resolved beside the existing business library, checked using the existing module-loader ABI probe, and copied beside BusinessHost only when no conflicting file exists. To rebuild it, use `tools/modern_lua_business/build_native_windows.py --with-module-loader` with the normal source/output arguments for that build tool. This launcher does not download source or automatically rebuild native libraries.

`OriginalNpcDialogueRuntime` owns the original eight target readers, their shared actual global-task owner, INI/table caches, realm configuration and startup libraries. It runs the fixed complete original initialization and `PrepareOriginalNpcTalk` on the same resulting center. All actual time reads delegate to the Host clock; the configured local timezone is passed to the loader and phase owner. The original `today_date` initialization is retained. No calendar advancement or synthetic Player/history setup is performed. The open-time table uses a dedicated runtime directory, separate from original resources.

The Host integration installs the resulting scope, script and subsystem-switch services before listening. Failure must abort startup rather than selecting the old compatibility service. This finite mode supports the verified original main Say and the finite callbacks covered by the paired consumer batch. It does not imply that the full calendar or other choice business functions have been restored.

PowerShell focused checks execute the production configuration, mode guards, argument forwarding and optional-library copy blocks. Their probe command is mocked to inspect its arguments; they do not certify Windows DLL execution. Combined native/Host run 82195 completed naturally with exit 0, strict native build and Debug 0 warnings/0 errors, and 117 checks. The actual CLI parser enabled mode, the Host constructor built this runtime, and its resulting real services handled the first menu and finite callbacks (Info, life-skill information, Level-1 learning rejection through original Talk, and exit). The three C# inputs match the recorded build manifest exactly. The 29 PowerShell checks passed separately; real Windows DLL execution remains unverified.
