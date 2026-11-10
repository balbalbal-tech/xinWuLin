from pathlib import Path
p=Path(__file__).resolve().parent;r=p.parents[2]
s=(p/'ExtractedContract.cs').read_text()
for f,needle in [('shared/New_ConfiguredAll31CombatProtocol.cs','public sealed record NewConfiguredAll31HealthRow('),('shared/New_ConfiguredWorldContract.cs','public static bool Finite(double value)')]:
 line=next(x.strip() for x in (r/f).read_text().splitlines() if needle in x)
 assert line in s,f
print('PRODUCTION_HEALTH_DTO_AND_FINITE_EXACT')
