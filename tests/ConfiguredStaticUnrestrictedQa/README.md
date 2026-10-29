# Static unrestricted native QA — native probes

These three explicit fixture variants use real product DLLs via `-p:ProductBin=<absolute product output directory>` and must be built Debug, since actual assembly evidence reads the private Debug PE. Requires Godot Mono 4.6.3 with its supported SDK package source and .NET8. Each source scene is isolated native projection only, not Main/TCP/Windows.

The package intentionally omits product DLLs, original assets, logs, tokens and private saves. Supply the exact current assembly-pins and each variant asset-inputs closure, copied into a fresh private fixture tree with distinct inodes. No symlink/hardlink of source assets, no editor import after originals are copied. Godot process environment must use private HOME/XDG_DATA_HOME/runtime/temp. External supervisor must enforce the recorded 128MiB/100s/512start256reserve/RSS budgets, dual locks, all-process-group cleanup and full input posthash. These files are reusable probe sources, not an independently clone-and-run game distribution.

Static223 actual 203+20 passed on final 8cc560/efac767. V4Map9 actual49+48 passed on the same final product. V4Map39 actual37+36 also passed on final product. Private V4 config changes only enabled to true, production remains false. HP is explicitly controlled client fixture input, not original server damage. Selecting test maps is not a product map allowlist.

The parameterized ProductBin project is a packaging adaptation of the actual fixed-reference build; the adaptation has not been independently rebuilt. All C# test source/expected arrays are byte-identical to the recorded actual cases. The external runner requirements are intentional; this is not a one-command full game checkout acceptance.
