# AcceptNpc local-expiry feedback: core unit regression

This test package covers a presentation-only change to the AcceptNpc early-return branch. The single real State.Accept call and its expiry-before-correlation order are unchanged. When previously active local state becomes empty, the existing narrow close is followed by the appropriate local-expiry notice. Already-empty duplicate replies keep the original narrow close but do not overwrite status.

## Verified scope
One controlled compile and CPU run passed eight core groups and two rejecting scope fences. The fixture compiles the full production State/helper, full NPC/Population protocol files, two exact WorldContract record declarations and the exact candidate Main entry prefix. It is not execution of Main or a full-client build.

The catalog is an explicit throwing boundary double. Every core group asserts zero catalog access. A live, correlated reply must reach a distinct identity-access sentinel through real State.Accept; a separate validation call must also throw. Neither is successful reply acceptance or real catalog validation. Inputs are synthetic DTOs.

Close/status/continuation are doubles. DirectStatusGeneration measures only the direct narrow-close double, not the real UI total: View.Close may fire Closed and the unchanged Main subscriber may increment it again.

## Still unverified
No real catalog, menu/page/idle-menu path, JSON round trip, successful continuation, actual UI, engine, network, auth or store is exercised. The separate reconstructed 12-group catalog fixture remains blocked and is not counted as passed. The interrupted earlier full-client attempt has no recovered terminal and is not used as evidence.

## Files and reproduction
Nine source files are explicitly listed in CoreNoCatalog.csproj with no package/project/resource references. That project is a portable recipe, not the invocation used for the recorded result. The recorded run used one direct csc invocation with .NET SDK 8.0.428/runtime 8.0.34 and 163 official net8 reference assemblies. It produced the DLL/PDB hashes in evidence/actual.json.

Run `python3 -B validate_evidence.py` for read-only source/log/evidence checks. An independently authorized new `dotnet run --project CoreNoCatalog.csproj` may exercise these core cases; it does not reproduce the original process supervision or prove the untested integrations.

Do not use this whole historical Main identity to overwrite unrelated changes. Apply the narrow production.diff to the current verified base and check its context.
