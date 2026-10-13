#!/usr/bin/env python3
"""Read-only independent identity audit for explicit local Roslyn route."""
from pathlib import Path
import argparse,hashlib,json,re,shlex,sys
from pe_methods import read_assembly,verify_instruction_encoding
P=Path(__file__).resolve().parent;W=P.parent;C=W/'gs-byte-count-helpers-candidate-20261013'
a=argparse.ArgumentParser();a.add_argument('--output',type=Path,default=P/'BUILD_IDENTITY_REVIEW.json');args=a.parse_args()
def sh(b):return hashlib.sha256(b).hexdigest()
def check(i):
 p=W/i['path'];b=p.read_bytes();assert len(b)==i['bytes'] and sh(b)==i['sha256'],f'File identity mismatch {p}';return p
try:
 manifest=json.loads((C/'logs/compile-all.json').read_text());assert manifest['route']=='Direct local Roslyn, not csproj build'
 sdk=check(manifest['sdk']);compiler=check(manifest['compiler']);refs=[check(x) for x in manifest['frameworkReferences']]
 assert len(refs)==163 and all('/packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0/' in str(x) for x in refs)
 nsrc=0;commands=[]
 for cmd in manifest['commands']:
  rsp=check(cmd['responseFile']);sources=[check(x) for x in cmd['sources']];target=check(cmd['output']);extra=[check(x) for x in cmd['references']]
  command=cmd['command'];assert command==[str(sdk),'exec',str(compiler),'/noconfig','@'+str(rsp)],f'Unexpected compiler command {command}'
  options=shlex.split(rsp.read_text())
  for flag in ['/nostdlib+','/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output']:
   assert flag in options,(cmd['name'],flag)
  assert '/out:'+str(target) in options
  assert [x[len('/reference:'):] for x in options if x.startswith('/reference:')]==list(map(str,refs+extra))
  actualsources=[x for x in options if x.endswith('.cs')];assert actualsources==list(map(str,sources))
  for source in sources:
   assert not re.search(r'^\s*#\s*(if|elif|define)\b',source.read_text(),re.M),f'Conditional compilation requires extra equivalence review {source}'
  # Every framework reference is local. No packages/analyzers/generators/restore.
  assert not any(x.startswith(('/analyzer:','/additionalfile:')) for x in options)
  if cmd['name'] not in ['GsByteCountHelpers.Candidate','GsByteCountHelpers.Baseline']:
   assert len(extra)==1 and extra[0].name=='GsByteCountHelpers.Candidate.dll'
   cfg=json.loads(target.with_suffix('.runtimeconfig.json').read_text())
   assert cfg=={'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}}
  nsrc+=len(sources);commands.append({'name':cmd['name'],'sha256':sh(target.read_bytes()),'sources':len(sources),'extraReferences':len(extra)})
 usings=(C/'local-build/ImplicitUsings.g.cs').read_text().splitlines()
 baseline=(C/'verification/Baseline/obj/Release/net8.0/GsByteCountHelpers.Baseline.GlobalUsings.g.cs').read_text(encoding='utf-8-sig')
 baseline=[x for x in baseline.splitlines() if x.startswith('global using')]
 assert [x.replace('global::','') for x in baseline]==usings,'Manual implicit usings differ from actual baseline SDK generation'
 # Exact byte-for-byte preservation of pre-existing source bodies, apart from final class brace.
 pairs=[('gs-scalar-pair-core-candidate-20261013/overlay/server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs','overlay/server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs'),('gs-attribute-core-candidate-20261013/overlay/server/GS/AttributePackets/Recovered_ThreePairAttributeHelper.cs','overlay/server/GS/AttributePackets/Recovered_ThreePairAttributeHelper.cs')]
 for old,new in pairs:
  old=(W/old).read_bytes();new=(C/new).read_bytes();assert new.startswith(old[:old.rfind(b'}')]),'Original method bodies changed'
 # Bind both IL dumps to independent PE bodies, then compare every legacy method.
 dumps=[json.loads((C/'logs'/f).read_text()) for f in ['baseline-il.json','production-il.json']]
 for d in dumps:
  pe=read_assembly(d['assembly']);assert pe['sha256']==d['assemblySha256'] and pe['mvid']==d['mvid']
  for m in d['methods']:
   name=m['signature'].split('(')[0].split()[-1]
   matches=[x for x in pe['methods'] if x['type']==m['type'] and x['name']==name and x['rawIlSha256']==m['rawIlSha256']];assert len(matches)==1
   verify_instruction_encoding(matches[0],m)
 def normalize(ins):
  result=[]
  for x in ins:
   x=dict(x)
   if isinstance(x['operand'],str):
    x['operand']=x['operand'].replace('GsByteCountHelpers.Baseline, Version=','GsByteCountHelpers.Fixed, Version=').replace('GsByteCountHelpers.Candidate, Version=','GsByteCountHelpers.Fixed, Version=')
   result.append(x)
  return result
 latest={(m['type'],m['signature']):m for m in dumps[1]['methods']};oldmethods=[]
 for m in dumps[0]['methods']:
  n=latest[(m['type'],m['signature'])]
  assert normalize(m['instructions'])==normalize(n['instructions']),f'Legacy normalized IL changed {m["signature"]}'
  oldmethods.append(m['signature'])
 assert len(oldmethods)==9
 out={'result':'PASS','route':'Explicit local Roslyn direct compilation; NOT a full csproj build/restore result','frameworkReferenceFilesVerified':len(refs),'sourceReferencesVerifiedIncludingDuplicates':nsrc,'commands':commands,'manualRuntimeconfigsVerified':5,'implicitUsingsMatchActualSdkBaseline':True,'legacyMethodsNormalizedIlEqual':oldmethods,'candidateSha256':dumps[1]['assemblySha256'],'candidateMvid':dumps[1]['mvid'],'manifestSha256':sh((C/'logs/compile-all.json').read_bytes())};rc=0
except Exception as e:out={'result':'FAIL','error':str(e)};rc=1
args.output.write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out,indent=2));sys.exit(rc)
