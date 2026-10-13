#!/usr/bin/env python3
"""Portable archival identity recheck, using the independent frozen PE reader.
Does not replace the original independent review and never executes dotnet/candidate.
"""
from pathlib import Path
import argparse,gzip,hashlib,importlib.util,json,shlex,sys
sys.dont_write_bytecode=True
D=Path(__file__).resolve().parent;P=D/'proof';I=D/'independent-review';S=D/'source'
ap=argparse.ArgumentParser();ap.add_argument('--repo',type=Path,default=D.parents[1]);ap.add_argument('--sdk',type=Path);ap.add_argument('--output',type=Path);a=ap.parse_args();R=a.repo.resolve()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def equal_file(p,d):assert p.is_file() and p.stat().st_size==d['bytes'] and sha(p)==d['sha256'],(str(p),d)
for directory,manifest in [(S,'MANIFEST.json'),(I,'REVIEW_MANIFEST.json')]:
 for entry in json.loads((directory/manifest).read_text())['files']:equal_file(directory/entry['path'],entry)
source=R/'server/GS/CheckerRouting/Recovered_CheckerRoutingSource.cs'
review=json.loads((I/'CANDIDATE_REVIEW_RESULT.json').read_text());assert sha(source)==review['source_sha256']
assert sha(R/'tests/GsCheckerRouting/Program.cs')==review['harness_sha256']
expected=[json.loads(x) for x in gzip.open(S/'source.expected.jsonl.gz','rt')];actual=[json.loads(x) for x in gzip.open(P/'source.actual.jsonl.gz','rt')]
assert expected==actual and len(actual)==133
assert sha(P/'source.actual.jsonl.gz')==review['actual_sha256']
assert sha(P/'compile.json')==review['compile_receipt_sha256']
for entry in json.loads((D/'DEPENDENCIES.json').read_text())['files']:equal_file(R/entry['path'],entry)
# Original absolute build paths are provenance, not required filesystem locations.
# Map each file by its source role to canonical repo or the archived exact build bytes.
receipt=json.loads((P/'compile.json').read_text())
for key,name in [('orchestrator','reproduce.py'),('referenceManifest','SDK_REFERENCES.json'),('dependencyManifest','DEPENDENCIES.json'),('oracleRunner','run_oracle.py'),('oracleComparator','compare_actual.py')]:equal_file(D/name,receipt[key])
original_sdk=Path(receipt['sdk']['path']).parent
framework=sorted(str(original_sdk/x['path']) for x in json.loads((D/'SDK_REFERENCES.json').read_text())['files'] if '/ref/net8.0/' in x['path']);assert len(framework)==163
for cmd in receipt['commands']:
 assert cmd['command']==[receipt['sdk']['path'],'exec',receipt['compiler']['path'],'/noconfig','@'+cmd['responseFile']['path']]
 rsp=P/'response-files'/Path(cmd['responseFile']['path']).name;equal_file(rsp,cmd['responseFile']);opts=shlex.split(rsp.read_text())
 assert [x[11:] for x in opts if x.startswith('/reference:')]==framework+[d['path'] for d in cmd['references']]
 assert not any(x.startswith(('/analyzer:','/additionalfile:')) for x in opts)
 for flag in ['/nostdlib+','/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output']:assert flag in opts
 for desc in cmd['sources']:
  old=desc['path']
  target=P/'response-files/ImplicitUsings.g.cs' if old.endswith('/ImplicitUsings.g.cs') else R/old.split('/overlay/',1)[1]
  equal_file(target,desc)
 for desc in cmd['references']+[cmd['output']]:equal_file(P/'assemblies'/Path(desc['path']).name,desc)
 # Bind archived options to the exact original receipt strings, without dereferencing them.
 assert [x for x in opts if x.endswith('.cs')]==[d['path'] for d in cmd['sources']]
 assert '/out:'+cmd['output']['path'] in opts
framework_refs='NOT_REHASHED_WITHOUT_EXPLICIT_SDK'
if a.sdk:
 sdk=a.sdk.resolve()
 for desc in json.loads((D/'SDK_REFERENCES.json').read_text())['files']:equal_file(sdk/desc['path'],desc)
 equal_file(sdk/'dotnet',receipt['sdk']);equal_file(sdk/'sdk/8.0.425/Roslyn/bincore/csc.dll',receipt['compiler']);framework_refs='PASS_EXACT_PINNED_FILES_READ_ONLY'
spec=importlib.util.spec_from_file_location('routing_independent_pe',I/'pe_metadata.py');pe=importlib.util.module_from_spec(spec);spec.loader.exec_module(pe)
route=pe.read(P/'assemblies/GsFoundation.CheckerRouting.dll');owner=pe.read(P/'assemblies/GsFoundation.InplaceAttributeCallers.dll')
assert route['sha256']==review['routing_assembly_sha256'] and route['mvid']==review['routing_mvid']
interface='Jianxia2.Server.GS.InplaceAttributeCallers.IRecovered_CheckerRawMemory'
assert interface not in [x['name'] for x in route['type_defs']] and interface in [x['name'] for x in owner['type_defs']]
types=[x for x in route['type_refs'].values() if x['name']==interface];assert len(types)==1 and types[0]['scope_table']==35 and route['assembly_refs'][types[0]['scope_row']]=='GsFoundation.InplaceAttributeCallers'
recorded=json.loads((I/'ROUTING_PE_METADATA.json').read_text());assert route['methods']==recorded['methods']
negative=json.loads((P/'negative-results.json').read_text());assert len(negative['compiled_mutants'])==18 and len(negative['fixture_fail_closed'])==4 and negative['restored_assembly_sha256']==route['sha256']
for case in negative['compiled_mutants']:
 stem=P/'mutants'/case['name'];assert case['result']=='KILLED' and case['build_exit']==0 and sha(stem.with_suffix('.cs'))==case['mutation_sha256']
 mr=json.loads(stem.with_suffix('.compile.json').read_text());assert mr['commands'][-1]['output']['sha256']==case['candidate_assembly_sha256']
 if case['run_exit']==0:
  e=[json.loads(x) for x in gzip.open(stem.with_suffix('.expected.jsonl.gz'),'rt')];v=[json.loads(x) for x in gzip.open(stem.with_suffix('.actual.jsonl.gz'),'rt')];assert e!=v and e[0]['id']==case['target']
 else:assert any(x in stem.with_suffix('.run.log').read_text() for x in ['Input tape mismatch','unconsumed raw read tape'])
for case in negative['fixture_fail_closed']:assert case['exit']!=0 and case['verified_signature'] in (P/'mutants'/(case['name']+'.run.log')).read_text()
result={'result':'PASS','scope':'Portable archival source/fixture/actual/response/PE/mutation recheck only; not another independent review or SDK run','canonical_prerequisites':39,'source_case_count':len(actual),'build_receipts':len(receipt['commands']),'framework_reference_files':framework_refs,'routing_dll_sha256':route['sha256'],'actual_sha256':sha(P/'source.actual.jsonl.gz'),'independent_review_result_sha256':sha(I/'CANDIDATE_REVIEW_RESULT.json'),'portable_recheck_script_sha256':sha(Path(__file__)),'sdk_or_candidate_executed':False}
if a.output:a.output.write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps(result,indent=2))
