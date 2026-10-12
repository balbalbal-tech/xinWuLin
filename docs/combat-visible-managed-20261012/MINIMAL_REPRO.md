# Managed fixture reproduction

Use .NET 8 (the recorded run used official SDK 8.0.425). Keep two independent source checkouts and separate output directories. The baseline must be commit `e4ef5b68c6c6623fd80e4a8105d6d96aa7befd9d`; the updated checkout must contain the complete tested deployment and appearance-weapon changes together. In particular, the ledger uses `CombatTestItemPolicy.Definition` from the additive appearance change.

Copy the three published `tests/HumanoidDeployment` files into the baseline at that same relative path. Do not copy updated production files into the baseline. Both versions use the same fixture source, including the exact `1u` key correction; `LegacySeed=true` selects the baseline-only branch.

Let `OLD` and `NEW` be absolute checkout paths and `OUT` a new private directory. Ensure the checked-in Host resources and original navigation data are present. The managed fixtures load these files directly; no display server, Godot renderer, `maps_s.pak`, or native Lua initialization is required by this test path.

1. Build the original Host and seed fixture:

   `dotnet build "$OLD/tests/HumanoidDeployment/HumanoidDeployment.Tests.csproj" -c Debug -t:Rebuild -p:ProductionRoot="$OLD" -p:LegacySeed=true`

2. Generate and cold-read the original save (the `seed` child directory must not already exist):

   `dotnet "$OLD/tests/HumanoidDeployment/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$OLD" "$OUT/seed" -`

   Require exit 0, the four exact labels in the deployment contract, and a passed result. Keep the seed files unchanged.

3. Build the updated Host and upgrade fixture in the separate checkout:

   `dotnet build "$NEW/tests/HumanoidDeployment/HumanoidDeployment.Tests.csproj" -c Debug -t:Rebuild -p:ProductionRoot="$NEW"`

4. Run the upgrade against the original seed:

   `dotnet "$NEW/tests/HumanoidDeployment/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$NEW" "$OUT/upgrade" "$OUT/seed"`

   Require exit 0, all 47 exact ordered labels, a passed result, and the original seed digest unchanged.

5. Build the appearance grant fixture:

   `dotnet build "$NEW/tests/CombatTestAppearanceWeapons/CombatTestAppearanceWeapons.csproj" -c Debug -t:Rebuild`

6. Create the report parent directory, then run the fixture:

   `dotnet "$NEW/tests/CombatTestAppearanceWeapons/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$OUT/appearance/report.json" "$NEW"`

   Require exit 0, the exact 129 ordered labels including repetitions, the passed report and the finally-written original-save manifest. The manifest must contain all ten files with matching byte counts and SHA-256 digests. Four intentionally corrupted files must remain classified as rejected cases.

Both fixture projects use the same friend assembly name. Keep their output folders separate and do not compare one fixture's PDB to the other's source. The recorded guarded run rebuilt the baseline and the two fixture projects separately, reused the proven updated Host binaries for the latter two, and checked every physical runtime copy before and after execution. The simple commands above rebuild dependencies normally; matching the recorded binary identities additionally requires the recorded source tree, SDK, build flags and paths.

Use fresh output directories for a new run. Do not retry an unknown post-replace request in an existing session; the fixture already tests recovery by reopening the actual durable file.
