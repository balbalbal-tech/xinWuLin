"""Focused direct-API parity and old-view compatibility; no gameplay or original execution.
Usage: check_queries.py PACKET_ROOT SOURCE_ROOT [--map] [--map-root PUBLISHED_MAP_ROOT]
"""
from pathlib import Path
import gzip, hashlib, importlib.util, json, subprocess, sys
r=Path(sys.argv[1]).absolute(); source=Path(sys.argv[2]).absolute(); verification=r/'verification'
reader=r/'reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
baseline=r/'baseline-reader/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
def module(path,name):
    spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
q=module(r/'overlay/tools/source-configuration-query/query.py','script_current')
old=module(r/'base/tools/source-configuration-query/query.py','script_baseline')
checks=0;receipts=[]
def check(value,label):
    global checks
    checks+=1
    if not value:raise AssertionError(label)
def sha(value):return hashlib.sha256(json.dumps(value,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
def host(dll,kind,view,key,expected=0):
    args=[kind,view,*map(str,key if kind=='item' else [key])]
    if kind=='task':args.append(str(source/'server-business/Online/StarterStory/Resources'))
    if kind=='npc':args.append(str(source/'config'))
    result=subprocess.run(['dotnet',str(dll),*args],capture_output=True,check=False)
    check(result.returncode==expected,'reader_exit:'+kind+'/'+view+':'+result.stderr.decode())
    value=json.loads(result.stdout);check(value['runtimeAcceptance']=='not-evaluated-not-implied','runtime_unknown');return value
direct=json.loads((verification/'direct-api.json').read_text())
check(direct['status']=='PASS' and direct['hostSha256']==json.loads((r/'host-reference.json').read_text())['sha256'],'same_actual_host_direct_snapshot')
view='genre2-script-initial-writes'
fields=['exactParsedInitialWrites','exactRepresentableStoredKey','exactStoredInitialWrites','exactParsedDeclarations',
    'exactStoredDeclarations','excludedOutsideGenre2ParsedDeclarations','excludedOutsideGenre2StoredDeclarations','canonicalCandidates']
for case in direct['cases']:
    key=case['key'];opts={k:str(key[k]) for k in ('genre','detail','particular')};opts['view']=view
    wrapped=q.execute(source,'item',opts,reader);result=wrapped['readerResult'];label=case['label']
    for field in fields:check(result[field]==case[field],label+':exact_owned_output_order:'+field)
    projected=bool(case['exactParsedInitialWrites'] or case['exactStoredInitialWrites'])
    available=bool(case['exactParsedDeclarations'] or case['exactStoredDeclarations'] or case['canonicalCandidates'])
    check(result['projectionAvailable']==projected and wrapped['sourceData']['available']==available,label+':projection_vs_source_presence')
    check(wrapped['status']==('SourceDataAvailable' if available else 'NotFoundInPinnedScope'),label+':scoped_status')
    excluded=bool(case['excludedOutsideGenre2ParsedDeclarations'] or case['excludedOutsideGenre2StoredDeclarations'])
    status='matched-owned-genre2-script-initial-write-evidence' if projected else 'matched-excluded-outside-genre2-source-declaration' if excluded else 'source-declaration-outside-pinned-native-genre2-projection' if available else 'no-source-candidates-in-pinned-catalog'
    check(result['cohortStatus']==status,label+':cohort_status')
    check(result['coverage']==dict(nativeTableCount=29,nativeRows=30343,nativeDeclaredRows=30216,unsupportedKeyRows=127,inDomainRows=11275,canonicalRows=11239,nativeOnlyRows=36,excludedRows=19068),label+':coverage_and_identity_split')
    groups=result['corpusIdentityGroups'];check(groups==dict(scope='pinned-genre2-cohort-only-not-global-uniqueness-or-native-winner-evidence',rawTextRepeatedGroups=353,templatePayloadRepeatedGroups=353,initialHashRepeatedGroups=353,truncationCollisionGroups=0,byteFoldAliasGroups=0,hashCollisionGroups=0),label+':corpus_only_groups')
    check(result['selectedWinner'] is None and not result['runtimeEnabled'] and all(result[k]=='Unknown' for k in ['scriptFileExistence','scriptRegistrationOrExecution','laterFinalState','nativeDuplicateOutcome']),label+':no_file_execution_finalstate_or_winner_claim')
    check(not wrapped['gameplayExecuted'] and not wrapped['grantsRuntimeAdmission'] and wrapped['runtimeAcceptance']=='not-evaluated-not-implied',label+':no_admission')
    if label.startswith('usable-genre2-'):
        f=result['exactParsedInitialWrites'][0]['field'];check(f['branch']=='EmptyTemplateDirectZero' and f['initialStoredBits']==0 and f['hashCallAddress'] is None,label+':empty_skips_hash')
    if label.startswith('no-narrowing') or label=='not-found-int32-max':check(result['exactRepresentableStoredKey'] is None and not projected,label+':no_narrowing')
    receipts.append(dict(label=label,key=key,status=wrapped['status'],projectionAvailable=projected,readerResultSha256=sha(result)))
first=direct['cases'][0];key=[first['key'][k] for k in ('genre','detail','particular')]
raw=host(reader,'item',view,key)
check(raw['readerResult']==q.execute(source,'item',dict(zip(('genre','detail','particular'),map(str,key)),view=view),reader)['readerResult'],'wrapper_forwards_exact_json')
for key_text in ['-1','01','2147483648',' 2']:
    check(q.execute(source,'item',dict(genre=key_text,detail='0',particular='417',view=view),reader)['status']=='InvalidQuery','strict_query_key:'+key_text)
check(host(reader,'item',view,[-1,0,417],2)['status']=='InvalidQuery','direct_negative_key_rejected')
check(q.execute(source,'item',dict(genre='2',detail='0',particular='417',view=view),r/'absent-reader.dll')['status']=='ReaderUnavailable','view_does_not_hide_missing_reader')
for previous in old.VIEWS['item']:
    key=[1,0,32]
    check(host(reader,'item',previous,key)==host(baseline,'item',previous,key),'old_item_view_exact_json:'+previous)
# These are the two most recently published neighboring views. Other non-item
# branches must also remain byte-identical, not merely happen to pass one query.
check(host(reader,'task','progress-declarations',920)==host(baseline,'task','progress-declarations',920),'published_task_progress_exact_json')
with gzip.open(source/'tools/source-configuration-query/native-seeds-check/direct-api.v1.json.gz','rb') as stream:npc=json.load(stream)
npc_key=next(c['key'] for c in npc['cases'] if c['physicalLine']==13)
check(host(reader,'npc','lifecycle-seeds',npc_key)==host(baseline,'npc','lifecycle-seeds',npc_key),'published_npc_lifecycle_exact_json')
before=(r/'base/tools/source-configuration-query/HostReader.cs').read_text();after=(r/'overlay/tools/source-configuration-query/HostReader.cs').read_text()
tail='    private static object Task('
check(before[before.index(tail):]==after[after.index(tail):],'all_task_npc_placement_code_byte_identical')
check(q.VIEWS['item']==old.VIEWS['item']+[view],'single_additive_item_view')
for kind in old.VIEWS:
    if kind!='item':check(q.VIEWS[kind]==old.VIEWS[kind],'other_view_lists_unchanged:'+kind)
check(q.PINS==old.PINS,'all_reader_byte_pins_preserved')
map_cases=[]
if '--map' in sys.argv[3:]:
    map_root=Path(sys.argv[sys.argv.index('--map-root')+1]).absolute() if '--map-root' in sys.argv[3:] else source
    for namespace,revision,number,status in [('client-map',q.UNITY,36,'SourceDataAvailable'),('client-map',q.UNITY,22,'SourceDataAvailable'),('gs-map',q.GS,36,'NotFoundInPinnedScope')]:
        opts=dict(namespace=namespace,key=revision+':'+str(number));x=q.execute(map_root,'map',opts);y=old.execute(map_root,'map',opts)
        check(x==y and x['status']==status,'latest_map_exact_parity:'+namespace+':'+str(number));map_cases.append(dict(namespace=namespace,key=opts['key'],status=status,sha256=sha(x)))
report=dict(status='PASS',checks=checks,cases=receipts,mapCases=map_cases,mapReaderPin=q.PINS['tools/source-map-relations/query_configuration.py'],hostSha256=direct['hostSha256'],
    directChecks=direct['checks'],consumers=direct['consumers'],frozenProducerChanged=False,originalExecuted=False,luaExecuted=False,hostEntryExecuted=False,gameplayExecuted=False,broadTestsReplayed=False,runtimeAdmissionChanged=False)
(verification/'query-checks.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(json.dumps(dict(status='PASS',checks=checks,cases=len(receipts),mapCases=len(map_cases))))
