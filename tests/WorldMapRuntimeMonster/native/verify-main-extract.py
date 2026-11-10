from pathlib import Path
n=Path(__file__).resolve().parent;r=n.parents[2]
s=(r/'client/Business/New_ConfiguredWorldMain.OrdinaryPose.cs').read_text();a=s.index(' private NewOrdinaryMonsterPoseOwner? CurrentOrdinaryPoseOwner');b=s.index(' private void ObserveOrdinaryPoseHealth()',a)
assert s[a:b] in (n/'MainOwner.extracted.cs').read_text()
p=(r/'shared/New_ConfiguredPopulationContract.cs').read_text();assert p[:p.index('public sealed record NewConfiguredPopulationSnapshot')] in (n/'Population.extracted.cs').read_text()
p=next(x for x in (r/'shared/New_ConfiguredWorldContract.cs').read_text().splitlines() if x.startswith('public sealed record NewConfiguredWorldPosition('));assert p in (n/'Population.extracted.cs').read_text()
o=(n.parent/'overrides/New_ConfiguredWorldMain.cs').read_text();assert 'worldMap.ConfigureRuntimeMonsterPosition(CaptureWorldMapRuntimeMonster);' in o;assert 'worldMapRuntimeCatalog=catalog;worldMap.SetCatalog(catalog);worldMap.SetLocation' in o
print('CURRENT_OWNER_AND_SOURCE_DTO_EXACT; CANDIDATE_MAIN_HOOKS_PRESENT')
