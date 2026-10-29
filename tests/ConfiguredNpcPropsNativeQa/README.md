# Passive NPC prop native key probe

The two C# sources, three real source rows and ordered48 oracle are byte-identical to the actual 2026-10-29 test inputs. The actual test compiled and ran against Client336bd489/Shared021efd57; see the paired QA note. This repository-relative wrapper is parameterized and has not been separately rebuilt; do not call it an additional test result.

For developer replay, prepare a fresh directory using `prepare.py --repo <repository> --product-bin <actual Client DLL directory> --work <fresh private directory> --godot-nupkgs <GodotSharp/Tools/nupkgs>`. It copies referenced original resources only; it does not generate substitute assets or modify the repository. Build the staged project using `dotnet build NpcPropsEntry.csproj -c Debug -p:ProductBin=<absolute DLL directory>`, then run Godot4.6.3 Mono headless against that private directory. The four referenced product DLLs must be a matching actual build. No Host, account, save or network is required. This is not an alternate user launcher.

Success requires exit0, exactly the ordered48 `NPC_PROPS_CHECK` labels, the expected result, matching loaded assembly PE identity and disk SHA, and no ERROR/SCRIPT ERROR/WARNING. Keep compilation/engine bounded and reap owned processes on failure. The original bounded runtime used128MiB output,100s total,60s build/30s engine,2GiB per process/3GiB total and private HOME/XDG.

Scope: real source body/props, passive owner, idle and retirement. No world-map/navigation/Host/dialogue or Windows raster claim. Original source transforms are preserved; no map/prototype allowlist is part of this probe or product admission.
