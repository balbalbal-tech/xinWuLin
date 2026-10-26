import hashlib,json,pathlib
root=pathlib.Path('/workspace/scratch/82170c2f696a/semantic-integration-20261025/src')
deploy=root/'server-business/Online/bin/Release/net8.0'
out=pathlib.Path('/workspace/scratch/82170c2f696a/audit-blade-runtime-initializers-20261026')
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def real(p):
    for x in [p,*p.parents]:
        if x.is_symlink(): raise RuntimeError('symlink:'+str(x))
def pin(p,base):
    real(p);return {'path':str(p.relative_to(base)),'bytes':p.stat().st_size,'sha256':sha(p)}
expected=root/'tools/configuration-startup-preflight/expected.v21.json'
assert sha(expected)=='f1bb24743fc3221a6f982f9be2f71f08759c36ca3b1b34f54fdf014a64e18ac5'
e=json.loads(expected.read_text())
for r in e['reviewedSourceFiles']:
    assert sha(root/r['path'])==r['sha256'],r['path']
assert sha(deploy/'config/runtime-skill-costs.json')==e['runtimeConfigurationSha256']
for r in e['runtimeSources']:
    p=deploy/'config/runtime-skill-sources'/r['LocalPath'];real(p)
    assert p.stat().st_size==r['Bytes'] and sha(p)==r['Sha256'],str(p)
for name,rows in e.items():
    if name.endswith('OriginalFiles'):
        for r in rows:
            p=deploy/r['path'];real(p)
            assert p.stat().st_size==r['bytes'] and sha(p)==r['sha256'],str(p)
known={'Jianxia2.BusinessHost.dll':'4454662de4971a03082bbce6bf3b9c0df6a953aaa569daad6521680ff9402150','Jianxia2.Shared.dll':'a20377f24af6425b9001384339c4531e4fc1aafe223ff06c84d89d88b9ac6ae8','Jianxia2.BusinessScripts.dll':'e3c8c318ab21d85947d08de0a9ff1b790af38c624732f2b488ff590acfcbc1b1'}
for name,h in known.items(): assert sha(deploy/name)==h,name
active='BladeActionDefinitions BladeRootCombatDefinitions PlayerRootExtensionDefinitions TumoSourceConfig SourceSkillLiteralReader SourceSkillConfiguration RuntimeSkillCostSource SourceType1PrimaryParameters ConfiguredRootStageScalars ConfiguredSkillResourceCost DachengPassiveSource RootWeaponCombatArithmetic RootWeaponSourceConfig IndraRootCombatArithmetic MingjingSourceConfig QiongtuSourceConfig GunsaoSourceConfig BawangSourceConfig LiuheSourceConfig BawangSource LiuheSource SourceDaxumiL1Snapshot SourceFuhuL1Snapshot ConfiguredDaxumiL1Parameters ConfiguredFuhuL1Parameters ConfiguredSkillTableParameters SourceConfiguredSkillRowFactory SourceMagicVectorParameters SourceLevelScalarParameters SourceSkillTableParameters SourceDamageLifeParameters SourceSingleXzDamageParameters SourceDamageMonsterParameters LuohanRootCombatArithmetic JiayeRootCombatArithmetic WeituoRootCombatArithmetic WenshuRootCombatArithmetic DaxumiRootCombatArithmetic FuhuRootCombatArithmetic LuohanSource WeituoSource WenshuSource DaxumiSource FuhuSource PlayableSkillRegistry LuohanSourceRow LuohanWholeModels ActiveSkillArithmetic WuyingSource WuyingRootCombatArithmetic WuyingThreeImpactSource YangyanRootCombatArithmetic MeihuaSource MeihuaRootCombatArithmetic QiongtuRootCombatArithmetic GunsaoRootCombatArithmetic MingjingRootCombatArithmetic BawangRootCombatArithmetic LiuheRootCombatArithmetic LieyangSource JingangSource JingangRootCombatArithmetic ZhanmoRootFactor RanmuRootFactor FengmoRootFactor WuchangRootFactor DamoRootFactor BladeRootCombatArithmetic'.split()
shared='MobileSkillRuntimeConfiguration MobileSkillCostDomains MobileBladeRootAdmissionShapes MobileBladeCooldownProtocol MobileBladeManaV2Contract MobileBladeManaV2.Generated MobileBladeRootFieldProtocol New_MobileOrdinaryDefinitions MobileBladeActionProtocol MobileBladeRootCombatProtocol MobileBladeRootEnduranceProtocol MobileLuohanRootProtocol MobileTumoWeaponProtocol PlayerSkillCatalog PlayerSkillCatalog.Generated MobilePlayerRootExtensionContract MobilePlayerRootBatch2Contract MobilePlayerRootWeaponContract MobilePlayerRootWeaponContract.Generated MobileMeihuaRootContract MobileAggregatedQiRootContract MobileAggregatedQiExtensionContract MobileQiongtuRootContract MobileGunsaoRootContract MobileBawangRootContract MobileMingjingRootContract MobileAggregatedQiRecoveryContract MobileLiuheRootContract MobileLieyangSlowAuditContract SourceTargetDefense'.split()
paths=[root/'server-business/Online/ActiveSkills'/(n+'.cs') for n in active]+[root/'shared'/(n+'.cs') for n in shared]
paths += [root/p for p in ['tests/ExportSkillManaDefinitions/OriginalManaBatch.cs','server-business/ModernLua/LuaVm.cs','server-business/Online/BusinessStore.MobileJingang.cs','server-business/Online/Training/TrainingArithmetic.cs','shared/SourceSkills/SkillConfigurationCoverage.cs','shared/SourceSkills/SkillConfigurationRelations.cs','shared/SourceSkills/SkillConfigurationParameters.cs']]
paths += list((root/'server/GS/WalkStep').glob('ConfiguredSkillManaDebit*.cs'))
files=sorted(list((deploy/'CombatSkills/Resources').rglob('*'))+list((deploy/'config/runtime-skill-sources').rglob('*'))+[deploy/'config/runtime-skill-costs.json'],key=str)
manifest={'schemaVersion':1,'purpose':'read-only-two-validator-integration-not-Host-or-gameplay','repositoryRoot':str(root),'deploymentRoot':str(deploy),'expectedV21':pin(expected,root),'expectedRuntimeIdentity':e['runtimeConfigurationSha256'].upper(),'assemblies':[pin(p,deploy) for p in sorted(deploy.glob('*.dll')) if p.name!='ReadOnlyBladeAudit20261026.dll'],'auditedSourceFiles':[pin(p,root) for p in sorted(set(paths))],'deploymentDataFiles':[pin(p,deploy) for p in files if p.is_file()],'expectedEmbeddedResources':e['resources']}
p=out/'input-manifest.json';p.write_text(json.dumps(manifest,indent=2)+'\n')
print(json.dumps({'status':'input_pins_verified','manifestSha256':sha(p),'auditedSourceFiles':len(manifest['auditedSourceFiles']),'managedDeploymentFiles':len(manifest['assemblies']),'deploymentDataFiles':len(manifest['deploymentDataFiles']),'embeddedResourcesToVerify':len(e['resources'])}))
