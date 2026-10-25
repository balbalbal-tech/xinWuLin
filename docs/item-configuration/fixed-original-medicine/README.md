# Fixed-original medicine: actual-Host definition check

This checker references the already-built production Host DLL. It compiles only Program.cs, never production source shadows, and does not build or change the Host. HintPath has explicit precedence in assembly resolution; the runtime loaded Host SHA256 must match the caller's argument.

From repository root, after the production Release build:

```sh
dotnet run -c Release --project docs/item-configuration/fixed-original-medicine/FixedOriginalMedicine.Check.csproj -- "$PWD" "<sha256-of-current-Host-DLL>"
```

For an isolated checker overlay, add `-p:RepositoryRoot=/absolute/repository/root` before `--`. `HostDirectory` can independently select an already-built directory; default is `server-business/Online/bin/Release/net8.0` below RepositoryRoot. These paths do not launch the server. Local SDK CLI state should be directed to a writable directory if needed.

Assertions cover canonical reconstruction versus all 115583 pinned original bytes; exact HP/MP record equality versus direct Load; shipping HP/MP Definition equality versus their direct Load; original table Git blob; physical lines120/123 and row SHA256; percent60/stack99/weight0/price1/grade7 and cooldown/effect HP3240/199, MP1080/198. JSON serialization of both records is emitted with SHA256 for comparison. No grants, restore calculations, replay, game actions, Lua or GS execution are invoked. This is a definition check, not a gameplay acceptance test. Root routing is covered by parent source/PDB proof and integrated production compilation, not invoked by this checker.

## Changed source dependency

Shipping HP, MP and Root Lazies use authenticated canonical ITEM configuration, reconstruct exact original usable.txt bytes, then call the unchanged parser. They no longer read the loose shipping usable.txt, so missing/denied/read/length file failures from that dependency are replaced by fail-closed canonical manifest/part/compressed and expanded aggregate/table/row/byte/blob/pin validation errors. There is no fallback; not all loading errors are unchanged. Direct Load(path) retains its existing behavior. No ownership, issuance, replay, profile, policy, fixedMax100/Root105/110 or wire logic is changed.

## Recorded actual-Host evidence

See evidence.json. Host1170b984 was built by the parent from four medicine and two task source changes. The actual-Host checker passed without warnings or errors and agrees with the earlier thin-component record hashes. Parent production build/PDB evidence is separately appended by the integrating task. Historical V10 source pins remain unchanged. This packet contains only the explicitly listed .cs, .csproj, README and evidence files; build output is not publication content.
