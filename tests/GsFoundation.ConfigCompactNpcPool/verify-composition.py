import pathlib,json,hashlib,sys
root=pathlib.Path(sys.argv[1]);repo=root/'runtime/dependency-repo';prior=root/'runtime/baseline-repo';out=root/'runtime/gs-foundation/config-compact-npc-pool/acceptance';checks=0
def check(x):
 global checks
 assert x;checks+=1
config='server/GS/ConfigNpcPool/Recovered_ConfigNpcPool.cs';cold='server/GS/NpcPoolInitialization/Recovered_ColdNpcPool.cs'
a=(prior/config).read_text();b=(repo/config).read_text()
# All opening, selection, origin/hash, byte-budget and seven-getter operations are identical.
start='        ArgumentNullException.ThrowIfNull(source);';end='        return Compose(observation,newLimits'
check(a[a.index(start):a.index(end)]==b[b.index(start):b.index(end)])
start='        if(!Enum.IsDefined(cause))';end='        return Compose(observation,newLimits'
check(a[a.index(start):a.index(end,a.index(start))]==b[b.index(start):b.index(end,b.index(start))])
a=(prior/cold).read_text();b=(repo/cold).read_text();start='    private void Live()';end='    public void Dispose()=>New_DisposeOwnedRoots();\n}'
check(a[a.index(start):a.index(end)+len(end)]==b[b.index(start):b.index(end)+len(end)])
check('pool.held=compactRuntime?New_OwnedNpcBlockPool.New_CreateCompactRuntimeOwner(n,s,blockLimits):new(n,s,blockLimits);' in b)
check('=>Initialize(maximum,maximum/10,limits,null,true);' in b)
check('New_CompactHardMaximumRegistrySlots' in b and 'n>registryCeiling' in b)
for kind in ['config','cold']:
 check((out/f'baseline-{kind}.json').read_bytes()==(out/f'old-{kind}-Release.json').read_bytes())
 check((out/f'old-{kind}-Debug.json').read_bytes()==(out/f'old-{kind}-Release.json').read_bytes()==(out/f'old-{kind}-default.json').read_bytes())
check((out/'small-Debug.json').read_bytes()==(out/'small-Release.json').read_bytes()==(out/'small-default.json').read_bytes())
for configuration in ['Debug','Release']:
 r=json.loads((out/f'full-{configuration}.json').read_text())['capacity'];m=r['measurements']
 check((m['sourceMaximum'],m['stride'],m['firstBlockRoots'],m['allRoots'],m['releasedRoots'],r['weakSurvivors'])==(2000,200,199,1990,1990,0))
 check((m['word14AtFull'],m['word14AfterReleaseAll'],m['word14AfterReuseAll'])==(9,19,9))
 check(m['managedHeapHardLimit']=='0x20000000' and m['fullDelta']<512*1024*1024)
 check(m['logicalAccounting']['ActualRetainedChildLogicalBytes']==1990*1644 and m['logicalAccounting']['ActualSuccessfulChildRequests']==1990*9)
j=json.loads((out/'dependencies.json').read_text());modified={r['path'] for r in j['sourceChanges']}
for row in j['files']+j['unchangedRegressions']:
 check(hashlib.sha256((prior/row['path']).read_bytes()).hexdigest()==row['sha256'])
 if row['path'] not in modified:check(hashlib.sha256((repo/row['path']).read_bytes()).hexdigest()==row['sha256'])
(out/'composition-verification.json').write_text(json.dumps({'checks':checks,'unchangedParserAndErrorBody':True,'unchangedLiveColdBookkeepingAndLifetimeBody':True,'oldConfigAndColdJsonByteIdentical':True,'allDependencyAndRegressionHashesVerified':True,'sameActualOwner':True,'sourceMaximumUnclamped':True,'ServerReady':False},indent=2)+'\n')
print('CONFIG_COMPACT_COMPOSITION_PASS checks='+str(checks))
