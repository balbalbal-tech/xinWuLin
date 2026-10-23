# Existing monster source parameter extraction

Scope: existing GS2336 and GS2337 L1 primary consumers only. The live coefficient and probability values now come from `Source.Value.Records` after the existing complete original source validation. The production damage vectors, full source guards, CanonicalRules, contracts, identities, registration, and RNG statement order are retained. No alternate JSON copy or unproved level/mechanism is added.

`SourceDamageMonsterParameters` is intentionally separate from the `damage_life` parser. It requires the existing five-record category/index order, exact `damage_life_monster` positional vector and canonical Int32 tokens. It rejects nonzero M rather than silently introducing cap behavior. It is parameter parsing, not execution admission; the caller's complete original-source guard remains mandatory.

## Reproduce

With .NET SDK 8.0.426 and the project's source-built Lua bridge available through the platform library search path:

```sh
dotnet build tests/MonsterSourceParameters/MonsterSourceParameters.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false
dotnet run --project tests/MonsterSourceParameters/MonsterSourceParameters.csproj -c Release --no-build --no-restore
```

The default run compares 3,084 complete production traces with the SHA256 frozen from a separately executed pre-change Host. An independent old formula additionally checks 648 signed-truncation/intermediate-overflow cases. The test constructs only managed source-item/snapshot fixtures, not a world, native actor, or listener.

For independently regenerating the pre-change trace oracle, use a separate test output directory and a source-built pre-change Host output at `<baseline-host-output>`:

```sh
dotnet build tests/MonsterSourceParameters/MonsterSourceParameters.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false -p:BaselineOnly=true -p:HostSnapshot=<baseline-host-output>
```

`BaselineOnly` excludes the new parser checks so the test actually executes the unmodified Host DLL. Do not overwrite the candidate output when doing this comparison. All baseline runtime resource files are copied from that explicit Host output; no production dependencies are stubbed. `RESULT.json` records the independent baseline DLL and trace identities.

Result: candidate build 0 warnings/0 errors, 9,951 checks passed, trace digest identical to pre-change output. No gameplay, original GS, native actor, network, or deployment acceptance is claimed.
