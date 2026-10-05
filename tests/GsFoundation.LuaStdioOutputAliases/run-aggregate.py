#!/usr/bin/env python3
from pathlib import Path
import hashlib,json,os,subprocess,sys
repo=Path(__file__).resolve().parents[2];tests=repo/'tests/GsFoundation.LuaStdioOutputAliases';work=repo/'runtime/gs-foundation/lua-stdio-output-aliases';out=work/'acceptance';out.mkdir(parents=True,exist_ok=True);dotnet=os.environ['DOTNET'];foundation=Path(os.environ['GS_FOUNDATION_REPO']).resolve();elf=Path(os.environ['GS_ELF']).resolve();env=os.environ|{'DOTNET_GCHeapHardLimit':'0x20000000','DOTNET_PROCESSOR_COUNT':'2'}
paths=sorted([p for p in(repo/'server').rglob('*')if p.suffix in ['.cs','.csproj']]+[p for p in tests.iterdir()if p.suffix in ['.cs','.csproj','.py','.sh']]);inputs={str(p.relative_to(repo)):hashlib.sha256(p.read_bytes()).hexdigest()for p in paths};builds=[]
def run(args,log=None):
 if log:
  with log.open('w')as f:subprocess.run(list(map(str,args)),check=True,env=env,stdout=f,stderr=subprocess.STDOUT)
 else:subprocess.run(list(map(str,args)),check=True,env=env)
def buildtest(base,module,folder,label,extra=()):
 log=out/(label+'.build.txt');run([dotnet,'build',base/'tests'/('GsFoundation.'+module)/('GsFoundation.'+module+'.Tests.csproj'),'-c','Release','-m:1','-p:UseSharedCompilation=false',*extra],log);text=log.read_text();assert '0 Warning(s)'in text and '0 Error(s)'in text;builds.append(label);dest=out/label;dest.mkdir(exist_ok=True);run([dotnet,base/'runtime/gs-foundation'/folder/'bin/tests/Release/net8.0'/('GsFoundation.'+module+'.Tests.dll'),dest],dest/'tests.txt');print(label+': '+(dest/'tests.txt').read_text().strip(),flush=True);return dest
run([sys.executable,'-B',tests/'prepare-variants.py','--foundation',foundation,'--output',work/'variants']);before=work/'variants/before';current=work/'variants/current'
extra=['-p:GsFreshTableProjectPath='+str(current/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj'),'-p:GsContextArrayOwnedProjectPath='+str(current/'server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj')]
def check_first_input_topology(vectors,phases):
 for v in vectors:
  c,e=v['controlBit'],v['externalBit'];assert c in [0,1] and e in [0,1]
  assert (c==e)==(v['name']=='normal-0'),'original normal cases retain explicit same/split semantics'
 assert len(phases)==35
 for i,r in enumerate(phases):
  c,e=r['controlBit'],r['externalBit'];assert c in [0,1] and e in [0,1]
  assert r['oldBucket']==({'released':True,'heads':None}if i>=27 else {'released':False,'heads':[{'known':True,'value':'external'if i>=11 else 'control'}]})
  heads=[{'known':i>=14,'value':None},{'known':i>=15,'value':None}]
  if i>=20:heads[e]={'known':True,'value':'external'}
  if i>=25:heads[c]={'known':True,'value':'control'}
  assert r['newBucket']==(None if i<13 else {'released':False,'heads':heads})
  assert r['controlNext']=={'known':True,'value':'external'if i>=24 and c==e else None}
  assert r['externalNext']==(None if i<3 else {'known':i>=5,'value':'control'if 10<=i<19 else None})
new=buildtest(repo,'LuaStdioOutputAliases','lua-stdio-output-aliases','new',extra);identical=[];old=[]
for module,folder in [('LuaStdioInput','lua-stdio-input'),('LuaUserdataInitialization','lua-userdata-initialization'),('LuaUserdataLibraryRegistration','lua-userdata-library-registration')]:
 b=buildtest(before,module,folder,'before-'+folder);c=buildtest(current,module,folder,'current-'+folder)
 if module=='LuaStdioInput':
  for directory in [b,c]:check_first_input_topology(json.loads((directory/'vectors.json').read_text()),json.loads((directory/'phases.json').read_text()))
 names=sorted(p.name for p in b.glob('*.json'));assert names==sorted(p.name for p in c.glob('*.json'))
 # First-input vectors include actual pin topology; both sides contain that same fixed test domain but heap addresses may differ.
 for name in names:
  bj=json.loads((b/name).read_text());cj=json.loads((c/name).read_text())
  if module=='LuaStdioInput'and name in ['vectors.json','phases.json']:
   # Normalize only the actual residue and derived userdata-bucket graph, never global nodes/counters/knownness.
   def normalize(value):
    if isinstance(value,list):return [normalize(x)for x in value]
    if isinstance(value,dict):return {k:normalize(v)for k,v in value.items()if k not in ['controlBit','externalBit','oldBucket','newBucket','controlNext','externalNext']}
    return value
   assert normalize(bj)==normalize(cj),'unchanged first-input semantic data '+name
  else:assert(b/name).read_bytes()==(c/name).read_bytes(),'old output changed '+folder+'/'+name
  identical.append({'suite':folder,'file':name,'byteIdentical':(b/name).read_bytes()==(c/name).read_bytes()})
 old.append({'suite':folder,'before':json.loads((b/'results.json').read_text()),'current':json.loads((c/'results.json').read_text())})
default=buildtest(current,'LuaStdioOutputAliases','lua-stdio-output-aliases','default')
for label,d in [('new',new),('default',default)]:run([sys.executable,'-B',tests/'verify-model.py','--elf',elf,'--foundation',before,'--vectors',d/'vectors.json','--phases',d/'phases.json','--output',out/(label+'-model.json')])
run([sys.executable,'-B',tests/'verify-compatibility.py','--foundation',before,'--output',out/'compatibility.json'])
assert json.loads((new/'results.json').read_text())==json.loads((default/'results.json').read_text());assert inputs=={str(p.relative_to(repo)):hashlib.sha256(p.read_bytes()).hexdigest()for p in paths}
summary={'status':'STDIO_OUTPUT_ALIASES_AGGREGATE_PASS','testedInputs':inputs,'newSuite':json.loads((new/'results.json').read_text()),'defaultSuite':json.loads((default/'results.json').read_text()),'newModel':json.loads((out/'new-model.json').read_text()),'defaultModel':json.loads((out/'default-model.json').read_text()),'compatibility':json.loads((out/'compatibility.json').read_text()),'oldSuites':old,'oldOutputs':identical,'legacyFirstInputTopologyIndependentlyChecked':True,'releaseBuilds':builds,'warnings':0,'errors':0,'sourcePins':57,'sharedFiles':3,'newProductionFiles':2,'originalNativeExecution':False,'fullServerBuildRun':False,'recursiveHistoricMatricesRun':False};(out/'aggregate-results.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps({'status':summary['status'],'releaseBuilds':len(builds),'oldOutputs':len(identical)}))
