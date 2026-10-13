#!/usr/bin/env python3
"""Independent read-only source/actual/build/PE binding review after source freeze.
Never calls dotnet, executes candidate, or writes candidate output.
"""
import gzip,hashlib,json,re,shlex,sys
from pathlib import Path
from pe_metadata import read
P=Path(__file__).resolve().parent;S=P.parent;R=S.parent;C=R/'gs-checker-routing-candidate-20261013';D=C/'overlay/docs/gs-checker-routing-20261013';L=C/'local-build/logs'
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def check(d):
 p=Path(d['path']);assert p.is_file() and p.stat().st_size==d['bytes'] and digest(p)==d['sha256'],d;return p
# Independently compare actual JSON against this author's ORIGINAL frozen expectations,
# not against the candidate's copied expected or comparator's printed PASS.
frozen=json.loads((S/'MANIFEST.json').read_text())
for x in frozen['files']:p=S/x['path'];assert p.stat().st_size==x['bytes'] and digest(p)==x['sha256']
inputs=[json.loads(x) for x in gzip.decompress((S/'source.inputs.jsonl.gz').read_bytes()).splitlines()]
expected=[json.loads(x) for x in gzip.decompress((S/'source.expected.jsonl.gz').read_bytes()).splitlines()]
actual=[json.loads(x) for x in gzip.decompress((L/'source.actual.jsonl.gz').read_bytes()).splitlines()]
assert len(inputs)==len(expected)==len(actual)==133
assert len({r['id'] for r in actual})==len(actual)
assert expected==actual
for name in ['source.inputs.jsonl.gz','source.expected.jsonl.gz','MANIFEST.json']:
 assert (D/'source'/name).read_bytes()==(S/name).read_bytes(),name
# Source-level review is separately recorded in REVIEW.md. Bind exact versions here.
source=C/'overlay/server/GS/CheckerRouting/Recovered_CheckerRoutingSource.cs';harness=C/'overlay/tests/GsCheckerRouting/Program.cs'
assert digest(source)=='b5d8ac5ed6e31c61e9dead60d0c21a8189b8c0c7f89b69a0548dc023fb732535'
assert 'GetProperty("expected")' not in harness.read_text()
assert 'Require(!input.TryGetProperty("expected", out _)' in harness.read_text()
# Verify final emitted compile receipt, every source/reference/output byte and each flag.
receipt=json.loads((L/'compile.json').read_text())
for k in ['orchestrator','sdk','compiler','referenceManifest','dependencyManifest','oracleRunner','oracleComparator']:check(receipt[k])
sdk=Path(receipt['sdk']['path']).parent
refs=json.loads((D/'SDK_REFERENCES.json').read_text())['files']
for x in refs:p=sdk/x['path'];assert p.stat().st_size==x['bytes'] and digest(p)==x['sha256']
framework=sorted(str(sdk/x['path']) for x in refs if '/ref/net8.0/' in x['path'])
assert len(framework)==163
commands=[]
for cmd in receipt['commands']:
 rsp=check(cmd['responseFile']);src=[check(x) for x in cmd['sources']];ref=[check(x) for x in cmd['references']];out=check(cmd['output'])
 assert cmd['command']==[receipt['sdk']['path'],'exec',receipt['compiler']['path'],'/noconfig','@'+str(rsp)]
 opts=shlex.split(rsp.read_text())
 for flag in ['/nostdlib+','/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output']:assert flag in opts
 assert [x[11:] for x in opts if x.startswith('/reference:')]==framework+list(map(str,ref))
 assert [x for x in opts if x.endswith('.cs')]==list(map(str,src))
 assert '/out:'+str(out) in opts
 assert not any(x.startswith(('/analyzer:','/additionalfile:')) for x in opts)
 for p in src:assert not re.search(r'^\s*#\s*(if|elif|define)\b',p.read_text(),re.M),p
 commands.append({'output':out.name,'sha256':digest(out),'sources':len(src),'assembly_refs':len(ref)})
assert len(commands)==16
for x in json.loads((D/'DEPENDENCIES.json').read_text())['files']:
 p=R/x['workspacePath'];assert p.stat().st_size==x['bytes'] and digest(p)==x['sha256']
# PE file parser resolves true metadata ownership and MemberRef call targets.
route=read(C/'local-build/GsFoundation.CheckerRouting.dll');inplace=read(C/'local-build/GsFoundation.InplaceAttributeCallers.dll');test=read(C/'local-build/GsCheckerRouting.dll')
assert route['sha256']=='a790bf3b3369a39967d3a33872628bd40207adf192024fac29048066485bbba1'
interface='Jianxia2.Server.GS.InplaceAttributeCallers.IRecovered_CheckerRawMemory'
assert interface not in [t['name'] for t in route['type_defs']]
assert interface in [t['name'] for t in inplace['type_defs']]
irt=[x for x in route['type_refs'].values() if x['name']==interface];assert len(irt)==1 and irt[0]['scope_table']==35
assert route['assembly_refs'][irt[0]['scope_row']]=='GsFoundation.InplaceAttributeCallers'
methods={m['name']:m for m in route['methods'] if m['type']=='Jianxia2.Server.GS.CheckerRouting.Recovered_CheckerRoutingSource'}
def targets(name):return [c['target'] for c in methods[name]['calls']]
build=targets('Recovered_BuildAndRoute34')
assert any(x.endswith('Recovered_S2C34Encoder::Recovered_EncodePending') for x in build)
assert sum(x.endswith('::Recovered_ResolveOwner5ffb94') for x in build)==2
assert any(x.endswith('IExternal_CheckerRoutingBoundaries::Aoi64844a') for x in build)
assert any(x.endswith('IExternal_CheckerRoutingBoundaries::DirectSender130b20') for x in build)
assert any(x.endswith('Recovered_Slot9AttributeCaller::Recovered_Check5317d4DefaultGlobals') for x in targets('Recovered_RunSlot9'))
dispatch=targets('Recovered_Dispatch34FromChecker');assert dispatch[0].endswith('IRecovered_CheckerRawMemory::Read64') and dispatch[-1].endswith('::Recovered_BuildAndRoute34')
# Cross-bind parser's raw MethodDef bytes to the existing separate independent parser.
sys.path.insert(0,str(R/'gs-byte-count-helper-review-20261013'))
from pe_methods import read_assembly
for item in [route,inplace,test]:
 p=read_assembly(item['path']);assert item['sha256']==p['sha256'] and item['mvid']==p['mvid']
 for m in item['methods']:
  if not m['rva']:continue
  same=[v for v in p['methods'] if v['token']==m['token']];assert len(same)==1 and same[0]['rawIlSha256']==m['il_sha256']
# Reflection log is corroborated by actual PE hashes and reference names.
for x in json.loads((L/'assembly-identity.json').read_text()):assert digest(Path(x['path']))==x['sha256']
# Verify mutants compile, their actual expected mismatch or exact tape-order failure,
# and unchanged final production restoration. Never count compilation failure as kill.
negative=json.loads((L/'negative-results.json').read_text());assert negative['source_sha256']==digest(source) and negative['restored_assembly_sha256']==route['sha256']
assert len(negative['compiled_mutants'])==18 and len(negative['fixture_fail_closed'])==4
for m in negative['compiled_mutants']:
 assert m['result']=='KILLED' and m['build_exit']==0
 base=L/'mutants'/m['name'];assert digest(base.with_suffix('.cs'))==m['mutation_sha256']
 receipt_mut=json.loads(base.with_suffix('.compile.json').read_text());assert receipt_mut['commands'][-1]['output']['sha256']==m['candidate_assembly_sha256']
 if m['run_exit']==0:
  exp=[json.loads(x) for x in gzip.open(base.with_suffix('.expected.jsonl.gz'),'rt')];act=[json.loads(x) for x in gzip.open(base.with_suffix('.actual.jsonl.gz'),'rt')]
  assert exp!=act and exp[0]['id']==m['target']
 else:assert any(x in base.with_suffix('.run.log').read_text() for x in ['Input tape mismatch','unconsumed raw read tape'])
for n in negative['fixture_fail_closed']:
 assert n['result']=='REJECTED' and n['exit']!=0 and n['verified_signature'] in (L/'mutants'/f'{n["name"]}.run.log').read_text()
# Preserve raw IL identity and resolved call inventory, without copying DLLs.
peout={k:v for k,v in route.items() if k!='methods'};peout['methods']=route['methods'];(P/'ROUTING_PE_METADATA.json').write_text(json.dumps(peout,indent=2)+'\n')
result={'result':'PASS','scope':'Independent post-freeze source/actual/build/PE read-only review; no SDK or candidate execution by reviewer','frozen_source_manifest_sha256':digest(S/'MANIFEST.json'),'source_sha256':digest(source),'harness_sha256':digest(harness),'compile_receipt_sha256':digest(L/'compile.json'),'actual_sha256':digest(L/'source.actual.jsonl.gz'),'expected_sha256':digest(S/'source.expected.jsonl.gz'),'cases':len(actual),'reads':sum(e['event']=='read' for c in actual for e in c['events']),'direct':sum(e['event']=='direct130b20' for c in actual for e in c['events']),'aoi':sum(e['event']=='aoi64844a' for c in actual for e in c['events']),'framework_refs':163,'build_commands':commands,'raw_interface_unique_owner':route['assembly_refs'][irt[0]['scope_row']],'routing_assembly_sha256':route['sha256'],'routing_mvid':route['mvid'],'routing_methoddefs':len(route['methods']),'compiled_mutants_killed':18,'fail_closed_fixtures':4,'normal_source_order_review':'PASS','actual_observer_review':'PASS','standard_csproj_build_verified':False,'all_slots_composed':False,'network_recipients_restored':False}
(P/'CANDIDATE_REVIEW_RESULT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k!='build_commands'},indent=2))
