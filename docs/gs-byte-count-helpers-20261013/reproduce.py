#!/usr/bin/env python3
"""Direct local compiler reproduction; deliberately never invokes NuGet/MSBuild.
Requires the full published source tree plus exactly SDK 8.0.425 / net8 8.0.31.
--dry-run validates every input and prepares the command plan without dotnet.
"""
from pathlib import Path
import argparse,fcntl,gzip,hashlib,json,os,shutil,subprocess,sys
D=Path(__file__).resolve().parent
ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--tree',type=Path,default=D.parents[1]);ap.add_argument('--out',type=Path);ap.add_argument('--workspace-inputs',type=Path,help='Optional exact legacy-candidate source fallback for the original research workspace only');ap.add_argument('--dry-run',action='store_true');a=ap.parse_args()
R=a.tree.resolve();SDK=a.sdk.resolve();O=(a.out or R/'runtime/gs-foundation/byte-count-helpers/reproduction').resolve();O.mkdir(parents=True,exist_ok=True)
H=lambda b:hashlib.sha256(b).hexdigest()
def checked(path,entry):
 b=path.read_bytes();assert len(b)==entry['bytes'] and H(b)==entry['sha256'],'Input identity mismatch: '+str(path);return path.resolve()
sources={}
for row in json.loads((D/'UNCHANGED_DEPENDENCIES.json').read_text()):
 f=R/row['treePath']
 if not f.exists() and a.workspace_inputs:f=a.workspace_inputs/row['originalWorkspacePath']
 sources[row['treePath']]=checked(f,row)
for row in json.loads((D/'STAGE_INPUTS.json').read_text()):checked(R/row['treePath'],row)
meta=json.loads((D/'SDK_REFERENCES.json').read_text());dotnet=SDK/'dotnet';csc=SDK/'sdk/8.0.425/Roslyn/bincore/csc.dll'
assert H(dotnet.read_bytes())==meta['dotnetSha256'] and H(csc.read_bytes())==meta['compilerSha256'],'SDK identity mismatch'
refs=[checked(SDK/x['sdkRelativePath'],x) for x in meta['references']]
U=O/'ImplicitUsings.g.cs';U.write_text('global using System;\nglobal using System.Collections.Generic;\nglobal using System.IO;\nglobal using System.Linq;\nglobal using System.Net.Http;\nglobal using System.Threading;\nglobal using System.Threading.Tasks;\n')
common=[sources[x] for x in ['server/GS/AttributePackets/Recovered_RawAttributePair.cs','server/GS/AttributePackets/Recovered_S2C34Encoder.cs','server/GS/IndexedAttributeHelpers/Recovered_IndexedAttributeHelpers.cs','server/GS/CacheReset/Recovered_CheckerDataReset.cs']]
changed=[R/'server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs',R/'server/GS/AttributePackets/Recovered_ThreePairAttributeHelper.cs']
old=[D/'baseline'/p.name for p in changed];runner=R/'tests/GsByteCountHelpers/Program.cs'
plans=[]
def plan(name,src,reference=(),exe=False):
 dll=O/(name+'.dll');rsp=O/(name+'.rsp');args=['/nostdlib+','/target:'+('exe' if exe else 'library'),'/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output','/out:'+str(dll)]+['/reference:'+str(p) for p in refs+list(reference)]+[str(p) for p in src+[U]]
 rsp.write_text('\n'.join('"'+x+'"' for x in args)+'\n')
 cmd=[str(dotnet),'exec',str(csc),'/noconfig','@'+str(rsp)]
 if exe:(O/(name+'.runtimeconfig.json')).write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}},indent=2)+'\n')
 plans.append({'name':name,'command':cmd,'sources':[{'path':str(p),'sha256':H(p.read_bytes())} for p in src+[U]],'responseFileSha256':H(rsp.read_bytes())})
 return dll
module=plan('GsByteCountHelpers.Candidate',changed+common);baseline=plan('GsByteCountHelpers.Baseline',old+common)
names=['GsScalarPairAttributeHelpers','GsAttributePackets','GsIndexedAttributeHelpers','GsCacheReset']
for n in names:plan(n,[sources[f'tests/{n}/Program.cs']],[module],True)
plan('GsByteCountHelpers',[runner],[module],True)
(O/'command-plan.json').write_text(json.dumps({'route':'Direct local Roslyn, never csproj build','frameworkReferences':[str(p) for p in refs],'commands':plans},indent=2)+'\n')
if a.dry_run:print('PASS exact source and 163-reference identities; command plan prepared without SDK execution.');sys.exit(0)
with (R/'.sdk-owner.lock').open('w') as lock:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode==1,'Existing dotnet process: refusing concurrency'
 env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1',MSBUILDDISABLENODEREUSE='1')
 def run(cmd):subprocess.run([str(x) for x in cmd],check=True,env=env)
 for p in plans:run(p['command'])
 for n in names:
  for key,p in sources.items():
   if key.startswith('tests/'+n+'/') and p.suffix=='.tsv':shutil.copyfile(p,O/p.name)
  run([dotnet,O/(n+'.dll')])
 review=D/'gs-byte-count-helper-review-20261013';fixture=review/'oracle.jsonl.gz';freeze='0c93cb4454fdf778a817f32a69c40d5794716cd0683225c993b8509989ae0c10'
 run([dotnet,O/'GsByteCountHelpers.dll',fixture,O/'actual.jsonl.gz',freeze])
 for label,dll in [('production',module),('baseline',baseline)]:run([dotnet,O/'GsByteCountHelpers.dll','--dump-il',O/(label+'-il.json'),dll])
 for label,f,h in [('missing',O/'does-not-exist.jsonl.gz',freeze),('wrong-hash',fixture,'0'*64)]:
  output=O/(label+'-must-not-exist.gz');result=subprocess.run([str(dotnet),str(O/'GsByteCountHelpers.dll'),str(f),str(output),h],capture_output=True,text=True,env=env)
  assert result.returncode==1 and not output.exists(),'Fail-closed probe failed: '+label
 for before,after in zip(old,changed):assert after.read_bytes().startswith(before.read_bytes().rstrip()[:-1]),'Old source prefix changed'
 b=json.loads((O/'baseline-il.json').read_text());p=json.loads((O/'production-il.json').read_text());methods={(m['type'],m['signature']):m for m in p['methods']}
 def norm(x):return json.dumps(x,sort_keys=True).replace('GsByteCountHelpers.Baseline, Version=','GsByteCountHelpers.Module, Version=').replace('GsByteCountHelpers.Candidate, Version=','GsByteCountHelpers.Module, Version=')
 for m in b['methods']:assert norm(m['instructions'])==norm(methods[m['type'],m['signature']]['instructions']),m['signature']
 run([sys.executable,'-B',review/'verify_actual.py',O/'actual.jsonl.gz','--output',O/'actual-check.json'])
 run([sys.executable,'-B',review/'verify_il.py',O/'production-il.json','--output',O/'il-check.json'])
 print('PASS direct local compilation, all four legacy suites, independent final-state/IL checks, and fail-closed probes. Standard csproj build is a separate uncompleted route.')
