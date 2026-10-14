#!/usr/bin/env python3
"""Independent source/PE/actual review. Reads PEs; never runs SDK/CLR/GS."""
import argparse,datetime,hashlib,importlib.util,json,pathlib,subprocess,sys
sys.dont_write_bytecode=True
ap=argparse.ArgumentParser();ap.add_argument('--candidate',type=pathlib.Path,required=True);ap.add_argument('--verification',default='verification/standard');ap.add_argument('--output',type=pathlib.Path,required=True);ap.add_argument('--portable-dependency-subset',action='store_true');args=ap.parse_args()
C=args.candidate.resolve();R=C/'repo';V=C/args.verification
O=pathlib.Path('/tmp/jianxia-player-checker-tail-oracle-20261014')
BASE=pathlib.Path('/tmp/jianxia-restored-20261014/network-repo')
P=R/'docs/gs-player-checker-tail-20261014'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def load(p):return json.loads(p.read_text())
freeze=load(O/'FREEZE.json');assert sha(O/'FREEZE.json')=='af48b1a76374c8f11a13e4e46fe0a8a4c94fc89f6e1b787a9864f4f7b9b9280a'
assert sha(O/'MANIFEST.json')==freeze['manifestSha256']
for entry in load(O/'MANIFEST.json')['files']:
    assert sha(O/entry['path'])==entry['sha256'],entry['path']
    assert sha(P/'independent'/entry['path'])==entry['sha256'],entry['path']
pins={
 'server/GS/PlayerCheckerTail/Recovered_PlayerCheckerTail.cs':'6ac7390d3f1426678e2eb66cab27ff5a401d4e4600c62c3675382c925e37a17f',
 'tests/GsPlayerCheckerTail/Program.cs':'48760d59db3e841487a185502dc59fd3b9726c0a8cd147189b60f45717793274',
 'tests/GsPlayerCheckerTailComposition/Program.cs':'6370c2688357397b62199194c424d2e86d0e60e8ac223e7e6e1604e1c4b764ac'}
for path,digest in pins.items():assert sha(R/path)==digest,path
assert sha(P/'compare_exact.py')=='5b0c03ef8ae88f869243efe722b0e714891cd33623a072106e4f3f9e90315d2d'
dependencies=load(P/'DEPENDENCIES.json')['files']
required={entry['path'] for entry in dependencies}
for entry in dependencies:
    file=R/entry['path'];assert file.is_file() and file.stat().st_size==entry['bytes'] and sha(file)==entry['sha256'],entry['path']
baseline=[];excluded_baseline=[]
for group in ['server','tests']:
 for file in sorted((BASE/group).rglob('*')):
    if not file.is_file() or file.suffix not in ['.cs','.csproj'] or any(x in file.parts for x in ['bin','obj']):continue
    rel=file.relative_to(BASE)
    if not (R/rel).is_file() and args.portable_dependency_subset:
        assert str(rel) not in required,str(rel)
        excluded_baseline.append(str(rel));continue
    assert (R/rel).is_file() and sha(file)==sha(R/rel),str(rel)
    baseline.append({'path':str(rel),'sha256':sha(file)})
pepath=BASE/'docs/gs-checker-routing-20261013/independent-review/pe_metadata.py'
spec=importlib.util.spec_from_file_location('independent_pe_metadata',pepath);pe=importlib.util.module_from_spec(spec);spec.loader.exec_module(pe)
tail=pe.read(R/'server/GS/PlayerCheckerTail/bin/Release/net8.0/GsFoundation.PlayerCheckerTail.dll')
standalone=pe.read(R/'tests/GsPlayerCheckerTail/bin/Release/net8.0/GsPlayerCheckerTail.dll')
composed=pe.read(R/'tests/GsPlayerCheckerTailComposition/bin/Release/net8.0/GsPlayerCheckerTailComposition.dll')
core='Jianxia2.Server.GS.PlayerCheckerTail.Recovered_PlayerCheckerTail'
memory='Jianxia2.Server.GS.PlayerCheckerTail.IRecovered_PlayerCheckerRawMemory'
call='Jianxia2.Server.GS.PlayerCheckerTail.IExternal_PlayerCheckerCall'
method=next(m for m in tail['methods'] if m['name']=='RunAt4dc7a0')
assert [c['target'] for c in method['calls']]==[
 'System.ArgumentNullException::ThrowIfNull','System.ArgumentNullException::ThrowIfNull',
 memory+'::Read32',memory+'::Read32',memory+'::Write32',memory+'::Read32',memory+'::Write32',call+'::CallChecker52f74e']
standalone_run=next(m for m in standalone['methods'] if m['type']=='Recorder' and m['name']=='Run')
composed_run=next(m for m in composed['methods'] if m['name']=='RunTail')
composed_call=next(m for m in composed['methods'] if m['name'].endswith('.CallChecker52f74e'))
assert any(c['target']==core+'::RunAt4dc7a0' for c in standalone_run['calls'])
assert any(c['target']==core+'::RunAt4dc7a0' for c in composed_run['calls'])
assert any(c['target']=='Jianxia2.Server.GS.CheckerComposition.Recovered_CheckerComposition::RunOnce' for c in composed_call['calls'])
assemblies={p.stem:pe.read(p) for p in sorted((R/'tests/GsPlayerCheckerTailComposition/bin/Release/net8.0').glob('GsFoundation*.dll'))}
owners={}
for name,owner in [(core,'GsFoundation.PlayerCheckerTail'),(memory,'GsFoundation.PlayerCheckerTail'),(call,'GsFoundation.PlayerCheckerTail'),
 ('Jianxia2.Server.GS.InplaceAttributeCallers.IRecovered_CheckerRawMemory','GsFoundation.InplaceAttributeCallers'),
 ('Jianxia2.Server.GS.CheckerComposition.Recovered_CheckerComposition','GsFoundation.CheckerComposition'),
 ('Jianxia2.Server.GS.Slot7RelationCaller.Recovered_Slot7RelationCaller','GsFoundation.RelationVectorBinding'),
 ('Jianxia2.Server.GS.CacheReset.Recovered_CheckerDataReset','GsFoundation.RelationVectorBinding')]:
 found=[assembly for assembly,meta in assemblies.items() if any(t['name']==name for t in meta['type_defs'])]
 assert found==[owner],(name,found);owners[name]=owner
comparisons=[]
for suite,expected in [('GsPlayerCheckerTail','EXPECTED.json'),('GsPlayerCheckerTailComposition','COMPOSITION_EXPECTED.json')]:
 actual=V/(suite+'.actual.json');e=load(O/expected);a=load(actual)
 assert [x['id'] for x in e['cases']]==[x['id'] for x in a['cases']]
 # Full raw Python equality independently checks every key/array/state, beyond wrapper output.
 assert e==a,suite+' actual differs from independently frozen expected'
 comparisons.append({'suite':suite,'cases':len(a['cases']),'actualSha256':sha(actual),'status':'PASS_FULL_OBJECT_EQUALITY'})
report={'status':'PASS_INDEPENDENT_SOURCE_PE_AND_ACTUAL_REVIEW','reviewedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),
 'sourceSha256':pins,'baselineSourcesAndProjectsUnchanged':baseline,'baselineFilesOutsidePortableDependencyClosure':excluded_baseline,
 'sameRepositoryDependencyFilesVerified':len(dependencies),'freezeSha256':sha(O/'FREEZE.json'),
 'peParserSha256':sha(pepath),'peSha256':{x['path']:x['sha256'] for x in [tail,standalone,composed]},
 'productionMethod':method,'standaloneCallsRealTail':True,'compositionCallsRealTailAndChecker':True,
 'singleTypeOwners':owners,'comparisons':comparisons,
 'comparatorKnownBoundary':'Frozen comparator ignores top-level case order; separately pinned wrapper and this review require exact ID order/full-object equality.',
 'newProductionReadBeforeFreeze':False,'reviewerSdkOrClrExecuted':False,'originalGsExecutedOrEmulated':False,
 'freshOriginalElfByteComparison':False,'negativeMutantsAndRecovery':'Separate implementation receipts require final review; not implied by this result.'}
args.output.parent.mkdir(parents=True,exist_ok=True);args.output.write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps({'status':report['status'],'output':str(args.output),'unchangedBaselineFiles':len(baseline),'comparisons':comparisons}))
