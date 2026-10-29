# Ordinary persisted life validation

Product runs through the normal server/client BAT entry points; these are developer-only reproduction fixtures, not extra gameplay modes.

Protocol: `dotnet run --project Protocol/Protocol.csproj -p:ProductBin=/absolute/path/to/current/product/bin`. Supply an actual Shared build containing this protocol. The original 15 checks passed against exact production protocol source; this parameterized wrapper was not separately rebuilt.

Wire: build `Wire/Probe.csproj` with `-p:ProductBin=/absolute/path/to/complete/current/host/bin` and ancestor props/targets/packages disabled. The actual test used Host a805ebd0, Shared c301d279, Store d3e8e398. All dependencies must be included: the compile-only synthetic Host project's one-row deps file is not a runnable deployment descriptor. The actual smoke retained the original complete 86-assembly/90-runtime-row descriptor and verified every PE identity/reference before launch.

Use a PRIVATE fresh schema10 save directory and a loopback normal ordinary Host. Run `Probe.dll --wire PORT SAVE OUTPUT REPOSITORY EXPECTED_HP false` to perform two real authenticated connections, real roster acknowledgements and life reads. Expected fresh HP is 100.

To reproduce injured/dead cases, fully stop the Host and every owned process before `Probe.dll --seed SAVE REPOSITORY DAMAGE OUTPUT`. This uses the actual Store API under its exclusive lease; it never edits save JSON. Restart the same Host/save, run wire with expected HP75 after damage25, then stop again and seed damage100. Restart and use expected HP0 with final argument `true`: actual dead join, rejected movement, incorrect nonce, real new map entry, durable revival, replay rejection, and reconnect. This controlled seed is NOT an in-game damage or retaliation path.

Do not run against a personal save or concurrent Host. Keep credentials in local token files; never publish them. Original C# fixture source is identical to the actual successful run. Parameterized wrappers were not separately rebuilt. The three actual phases had 47/47/69 ordered checks; no claim of live Main input, real enemy damage, or all-map traversal follows from this TCP test.
