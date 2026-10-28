# Configured Kill protocol tests

Requires an installed .NET 8 SDK and its net8.0 targeting pack. No packages, downloads, original game assets, server, Unity/Godot, private workspace files or old save are needed. The project explicitly compiles the **repository's current** `shared/New_ConfiguredKillTaskProtocol.cs`, not a copied parser or prebuilt binary.

From repository root (PowerShell or a POSIX shell):

```text
dotnet restore tests/ConfiguredKillProtocol.Tests/ConfiguredKillProtocol.Tests.csproj --configfile tests/ConfiguredKillProtocol.Tests/NuGet.Config
dotnet run --project tests/ConfiguredKillProtocol.Tests/ConfiguredKillProtocol.Tests.csproj --no-restore
```

All package sources are cleared and there are no PackageReference entries. Missing SDK/targeting packs must be installed separately; this test does not download them. Build output stays under this test project's bin/obj unless your repository build settings override it.

The console exits nonzero on failure. It tests parser roundtrips, exact shape constraints, malformed/duplicate/unknown fields, forbidden client death-credit actions, request/reply budgets, and reward/ACK reply consistency. Accept/Submit roundtrips prove **wire shape only**, not permission to perform either action. It does not prove durable deaths, source NPC identity, same-root XP, single-use session capabilities, gameplay, Windows rendering, old-save compatibility or the broader raw/Main acceptance. Those require the separately documented integration evidence and fresh test characters.
