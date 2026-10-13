#!/usr/bin/env python3
"""Independently inspect real compiled mutants, input subset identity and failures."""
import pathlib,json,gzip,hashlib,itertools,sys,difflib
P=pathlib.Path(__file__).resolve().parent;R=P.parent;C=R/'gs-inplace-callers-candidate-20261013';L=C/'local-build/logs';M=L/'mutants'
sys.path.append(str(R/'gs-byte-count-helper-review-20261013'));from pe_methods import read_assembly
from verify_actual import difference

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def gzrows(p):
 with gzip.open(p,'rt') as f:
  for l in f:yield json.loads(l)

def check(info,override=None):
 p=override or pathlib.Path(info['path']);assert p.stat().st_size==info['bytes'] and sha(p)==info['sha256'],p;return p

wanted=set()
for slot in range(1,7):wanted.update(x['id'] for x in gzrows(M/f'slot{slot}.inputs.jsonl.gz'))
source={}
for suite in ['source','new_guards']:
 for i,e in zip(gzrows(P/(suite+'.inputs.jsonl.gz')),gzrows(P/(suite+'.expected.jsonl.gz'))):
  if i['id'] in wanted:source[i['id']]=(i,e)
assert len(source)==len(wanted)
for slot in range(1,7):
 ins=list(gzrows(M/f'slot{slot}.inputs.jsonl.gz'));ex=list(gzrows(M/f'slot{slot}.expected.jsonl.gz'));assert len(ins)==len(ex)>0
 for i,e in zip(ins,ex):assert source[i['id']]==(i,e)
reports=[];results=json.loads((M/'RESULTS.json').read_text());assert results['compiledSemanticMutants']==len(results['mutants'])==12
base=(C/'overlay/server/GS/InplaceAttributeCallers/Recovered_InplaceAttributeCallers.cs').read_text();basepe=read_assembly(C/'local-build/GsInplaceCallers.Candidate.dll')
archive=P/'reconstructed_mutant_response_files';archive.mkdir(exist_ok=True)
for row in results['mutants']:
 name=row['name'];slot=row['slot'];src=M/(name+'.cs');dll=M/(name+'.dll');actual=M/(name+'.actual.jsonl.gz');inp=M/f'slot{slot}.inputs.jsonl.gz';expect=M/f'slot{slot}.expected.jsonl.gz'
 assert sha(src)==row['sourceSha256'] and sha(dll)==row['dllSha256'] and sha(actual)==row['actualSha256'] and sha(inp)==row['inputSha256']
 assert not any(p.is_symlink() for p in [src,dll,actual,inp,expect])
 patch=''.join(difflib.unified_diff(base.splitlines(True),src.read_text().splitlines(True),fromfile='production.cs',tofile=name+'.cs'));assert (M/(name+'.patch')).read_text()==patch
 compile_=json.loads((M/(name+'.compile.json')).read_text());assert len(compile_['commands'])==1
 cmd=compile_['commands'][0];check(cmd['output'],dll);sources=[check(x) for x in cmd['sources']];assert src in sources
 check(compile_['sdk']);check(compile_['compiler']);refs=sorted((pathlib.Path(compile_['sdk']['path']).parent/'packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0').glob('*.dll'));assert len(refs)==163;assert not cmd['references']
 # The shared response-file pathname was reused by later compiles. Reconstruct
 # its exact bytes from recorded immutable sources/options and REQUIRE original
 # recorded hash, rather than treating today's final .rsp as mutant evidence.
 opts=['/nostdlib+','/target:library','/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output','/out:'+cmd['output']['path']]+['/reference:'+str(p) for p in refs]+list(map(str,sources))
 rb=('\n'.join('"'+x+'"' for x in opts)+'\n').encode();assert len(rb)==cmd['responseFile']['bytes'] and hashlib.sha256(rb).hexdigest()==cmd['responseFile']['sha256']
 (archive/(name+'.rsp')).write_bytes(rb)
 assert cmd['command']==[compile_['sdk']['path'],'exec',compile_['compiler']['path'],'/noconfig','@'+cmd['responseFile']['path']]
 pe=read_assembly(dll);assert pe['sha256']!=basepe['sha256']
 targets=[m for m in pe['methods'] if m['type'].endswith('.Recovered_InplaceAttributeCallers') and m['name'] in (f'Recovered_RunSlot{slot}','Recovered_ResolveOwner')]
 changed=[m['name'] for m in targets if any(b['type']==m['type'] and b['name']==m['name'] and b['rawIlSha256']!=m['rawIlSha256'] for b in basepe['methods'])];assert changed
 mismatches=[];cases=0;final_bad=0;intermediate_bad=0
 for a,e in itertools.zip_longest(gzrows(actual),gzrows(expect)):
  assert a is not None and e is not None;cases+=1
  if a['after']!=e['after']:final_bad+=1
  if difference([s['events'] for s in e['steps']],[s['events'] for s in a['steps']]):intermediate_bad+=1
  if d:=difference(e,a):mismatches.append(dict(id=e['id'],difference=d))
 assert len(mismatches)==row['mismatchedRows']>0
 if name in ('deferred_full_copyback','deferred_count32_copyback'):assert final_bad==0 and intermediate_bad>0
 reports.append(dict(name=name,result='KILLED',cases=cases,mismatched_rows=len(mismatches),final_state_mismatches=final_bad,intermediate_event_mismatches=intermediate_bad,first_failure=mismatches[0],dll_sha256=sha(dll),mvid=pe['mvid'],changed_real_method_bodies=changed,response_file_original_hash_reconstructed_and_verified=True))
fail=json.loads((L/'failclosed/RESULTS.json').read_text());assert fail['failClosedCases']==5;negative=[]
for x in fail['cases']:
 cmd=x['command'];target=pathlib.Path(cmd[2]);assert not target.is_symlink()
 assert target.parent.is_dir() and not target.parent.is_symlink()
 if x['name']=='missing':
  try:target.lstat();raise AssertionError('missing target actually exists')
  except FileNotFoundError:pass
  assert x['firstError'].startswith('System.IO.FileNotFoundException:'),x
 else:assert target.is_file() and sha(target)==x['inputSha256']
 assert x['exitCode']!=0 and (L/'failclosed'/(x['name']+'.log')).read_text().splitlines()[0]==x['firstError']
 negative.append(dict(name=x['name'],exit_code=x['exitCode'],verified_target=str(target),actual_error=x['firstError'],no_symlink_false_positive=True))
out=dict(result='PASS',real_compiled_mutants=12,mutants=reports,fail_closed=negative,scope='Independent source patch/PE body/command-source hash/archived DLL check; original frozen subset rows unchanged. RSP was overwritten by the shared build path, so independent reconstruction must match its original captured hash. No SDK invoked by reviewer.')
(P/'NEGATIVE_REVIEW.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out,indent=2))
