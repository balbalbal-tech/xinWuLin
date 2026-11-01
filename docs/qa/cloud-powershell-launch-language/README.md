# PowerShell language validation, cloud only

Official PowerShell 7.6.9 Linux x64 was downloaded from Microsoft’s PowerShell GitHub release. API artifact size/SHA256 and official release `hashes.sha256` were verified before portable workspace extraction. Actual version is 7.6.9 Core on Debian 13. No global installation, PATH, security policy or Windows host was changed.

Original published `Start-ConfiguredWorld.ps1` SHA256 `ff055b7cc0b6790a87509aa3c1f0e924211735318b5955ecc9f1b117430134b0` parses with zero errors. Actual PowerShell execution of exact original AST pure portions passed 672 assertions across 108 cases. These cover true switch binding and PSBoundParameters, both target labels, default/explicit false/true, 14 exclusions, four prerequisites, nearby pure guards, Server argument array appending and Client AST argument/splat binding to a local pure collector.

The complete launcher, BAT, Godot and business processes were NOT run. No real credential was read. The collector is a pure argument unit, not a mocked successful external launch. Windows PowerShell 5.1, Windows-native argument quoting, working-directory behavior, executable discovery, auth files and two-BAT process startup remain untested. Explicit true cases on excluded profiles test selection preservation, not acceptance by later file-dependent validators.

Original static 63 checks remain separate. First official hash-list UTF-8 assumption and first runtime read-only XDG cache failure are retained; the official list is UTF-16LE and a single standard workspace-local XDG retry succeeded. No denied security mechanism was bypassed.

Source product remains unchanged. Reproduce the language unit using portable `pwsh -NoLogo -NoProfile -NonInteractive -File Language.Tests.ps1 <original-script> <new-result-json>` with workspace-local HOME/XDG cache/config/data/runtime; never substitute execution of the original entry script. Official provenance: https://github.com/PowerShell/PowerShell/releases/tag/v7.6.9
