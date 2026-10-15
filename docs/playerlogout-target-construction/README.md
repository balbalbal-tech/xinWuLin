# Complete playerlogout target construction

Fixed GS source: balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c. Baseline application: 2119d09d8562eddee0b179e9b7bad1b3efcd3ceb. This batch adds the finite VerifiedPlayerLogoutEntries and VerifiedKuafuNvnEntries catalogs and pairs the managed/native construction-date bridge. Existing TongFeast, LogoutDependency, OfflineLive, YpServerStart, EquipShop and FixedConstructionSources providers are required from that baseline. Original Lua bytes retain their Git object identities; local directory .gitattributes disables text normalization. Readers check original length and SHA256 before counted Lua4 compatibility adaptations.

The real New_IsolateExternalVmTargets.Prepare consumes the complete original global/playerlogout.lua Include tree and captures its handle_event function. It does not register an incomplete external target set or execute logout callbacks. Positive Player context, watcher delivery, synchronized task writes and PC0x50 are not validated by this construction test.

## Validation

Final Linux driver 92736 exited naturally with code 0: GCC -Wall -Wextra -Werror native build, .NET Debug 0 warnings/0 errors, 11 checks. Both current-clock and 2015-07-12 activity-date construction traverse the original complete tree, including tong feast and NVN finals. Tests cover stable target identity, incomplete-set Bind rejection, disposal, %Y/%y century and timezone boundaries, %S two-digit seconds, and %w Sunday zero. Original MkTime uses the existing real local-calendar implementation. Original floyd randomseed(date("%S")*19364) executes unchanged. Runtime date formats outside these construction paths remain unsupported.

Earlier local failures exposed an accidentally stale native test dependency (corrected to official inputs), missing %Y and missing %S. These logs remain local; final results use the corrected complete inputs. The intermediate 13230 run passed 9 checks; final 92736 additionally covers the historically reachable %w branch. No original ELF was executed.

Reproduce by building tests/PlayerLogoutTarget/PlayerLogoutTarget.csproj, building the paired native module loader against the existing Lua/native local-calendar dependencies, and running Jianxia2.BusinessHost.Tests.dll with server-business/ModernLua/data/player-events as its sole argument. The fixture has no external fixture-class dependency. Original source pins and precise compatibility/ABI details accompany this document.

Windows must rebuild the native module-loader DLL with the existing --with-module-loader option. The new module_loader_create_local_ymd export prevents silently mixing the old date callback ABI with this managed assembly; the managed failure includes module_loader_native_local_ymd_required and rebuild guidance. The existing Windows DllImport-based probe discovers the new export. Windows hardware/build execution has not been tested here.
