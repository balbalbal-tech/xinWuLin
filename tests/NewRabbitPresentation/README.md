# Rabbit regression after removal of artificial source admission

The 422 `source-rows.json` records are historical test fixtures, NOT a runtime map/spawn allowlist. The product now consumes the complete original prototype/resource/manifest data. The retired `client/Business/Data/RabbitPresentationSources.v1.json` is removed and this project embeds the same three current data sources as the product.

The historical 7,189-assertion result tested the former restrictive policy. This updated regression retains real wrong model/resource/source/entity/path negatives, while deliberately changing three obsolete expectations: another valid current map does not reject an original rabbit, Role=Npc may display the same source body under its passive owner, and prototype1187/model4101 is an original known pair rather than unknown. Assertion count equality does not imply the old and new semantics are identical.

Run with .NET 8: `dotnet run --project tests/NewRabbitPresentation/NewRabbitPresentation.csproj -c Release -p:ImportDirectoryBuildProps=false -p:ImportDirectoryBuildTargets=false -p:ImportDirectoryPackagesProps=false`. No model rendering, GS behavior or Windows raster is proved by this pure test.
