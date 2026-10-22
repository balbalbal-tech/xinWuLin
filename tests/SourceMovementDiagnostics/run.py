from pathlib import Path
import os,subprocess,json,hashlib,sys,time,math,re,argparse
parser=argparse.ArgumentParser();parser.add_argument('--repository-root',required=True);parser.add_argument('--reference-dir',required=True);parser.add_argument('--dotnet',required=True);parser.add_argument('--output',required=True);args=parser.parse_args()
P=Path(__file__).resolve().parent;R=Path(args.repository_root).resolve();E=Path(args.output).resolve();assert not E.exists(),'fresh output required';E.mkdir(parents=True);sdk=Path(args.dotnet).resolve();refs=Path(args.reference_dir).resolve();env=os.environ.copy()
for key in list(env):
 if 'HEAPHARDLIMIT' in key.upper():env.pop(key)
for key in ['HOME','XDG_CONFIG_HOME','XDG_DATA_HOME','XDG_CACHE_HOME','DOTNET_CLI_HOME']:
 p=E/'environment'/key.lower();p.mkdir(parents=True,exist_ok=True);env[key]=str(p)
env.update(DOTNET_ROOT=str(sdk.parent),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1');env.pop('SOURCE_MOVEMENT_DIAGNOSTICS',None)
manifest=json.loads((P/'MANIFEST.json').read_text());pins=[]
for x in manifest['files']:
 p=R/x['path'];pins.append({'path':str(p),'sha256':x['sha256']})
for p in [sdk,refs/'Jianxia2.Shared.dll',refs/'MobileWorldProtocol.dll']:
 assert p.is_file();pins.append({'path':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
assert b'SourceMovementDiagnosticBuffer\0' not in (refs/'Jianxia2.Shared.dll').read_bytes(),'use pre-diagnostic Shared outputs; the logger is source-linked, not mocked'
def verify():
 return [x['path'] for x in pins if not Path(x['path']).is_file() or hashlib.sha256(Path(x['path']).read_bytes()).hexdigest()!=x['sha256']]
(E/'input-pins.json').write_text(json.dumps(pins,indent=2)+'\n')
errors=verify();assert not errors,errors;(E/'inputs-before.json').write_text(json.dumps({'errors':errors}));commands=[];exits=[];start=time.monotonic();results=[]
# Exact extraction is checked against the current production source without editing it.
command=[sys.executable,str(P/'verify-extraction.py'),str(R)];commands.append(command)
p=subprocess.run(command,cwd=E,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=10);(E/'extraction.log').write_bytes(p.stdout);exits.append(p.returncode)
try:
 assert p.returncode==0,'extraction mismatch'
 for flavor in ['baseline','candidate']:
  out=E/'artifacts'/flavor
  cmd=[str(sdk),'build',str(P/'DiagnosticTests.csproj'),'--configuration','Debug','--verbosity','normal','--configfile',str(P/'NuGet.Config'),'--disable-build-servers','-m:1','-p:UseSharedCompilation=false','-p:SourceFlavor='+flavor,'-p:RepositoryRoot='+str(R),'-p:ReferenceDirectory='+str(refs),'-p:BaseOutputPath='+str(out/'bin')+'/','-p:BaseIntermediateOutputPath='+str(out/'obj')+'/']
  commands.append(cmd)
  with (E/(flavor+'-build.log')).open('wb') as f:p=subprocess.run(cmd,cwd=E,env=env,stdout=f,stderr=subprocess.STDOUT,timeout=180)
  exits.append(p.returncode);assert p.returncode==0,flavor+' build'
  buildlog=(E/(flavor+'-build.log')).read_text();csc=[line for line in buildlog.splitlines() if 'csc.dll' in line and '/define:' in line];assert csc,'actual Csc invocation missing'
  defines=re.search(r'/define:([^\s]+)',csc[-1]).group(1).strip(chr(34)).split(';');assert ('CANDIDATE' in defines)==(flavor=='candidate'),'wrong actual Csc define'
  (E/(flavor+'-csc-defines.json')).write_text(json.dumps({'sourceFlavor':flavor,'defines':defines},indent=2)+'\n')
  for mode in ['off','on']:
   runenv=env.copy()
   if mode=='on':runenv['SOURCE_MOVEMENT_DIAGNOSTICS']='1'
   cmd=[str(sdk),str(out/'bin/Debug/net8.0/DiagnosticTests.dll'),mode];commands.append(cmd)
   with (E/(flavor+'-'+mode+'.log')).open('wb') as f:p=subprocess.run(cmd,cwd=E,env=runenv,stdout=f,stderr=subprocess.STDOUT,timeout=90)
   exits.append(p.returncode);assert p.returncode==0,flavor+' '+mode+' tests'
   raw=(E/(flavor+'-'+mode+'.log')).read_bytes();lines=raw.decode().splitlines();assert b'private-sentinel' not in raw
   observations=[json.loads(line[len('SOURCE_MOVE_DIAG '):]) for line in lines if line.startswith('SOURCE_MOVE_DIAG ')]
   assert mode!='off' or not observations,'disabled emitted output'
   allowed={'Side','Kind','Reason','TransportOrdinal','CommandOrdinal','ScopeEpoch','MapId','Opcode','SpeedEpoch','Frame','PointCount','Reported','Target','Authority','UnixMilliseconds','MonotonicMilliseconds'}
   for record in observations:
    assert set(record)<=allowed,'unexpected field'
    for key,value in record.items():
     if key in ['Reported','Target','Authority']:
      assert set(value)=={'X','Z'}
      assert all(math.isfinite(v) and abs(v)<=100000 and abs(v*1000-round(v*1000))<0.000001 for v in value.values())
     elif key not in ['Side','Kind','Reason']:assert isinstance(value,(int,float)) and not isinstance(value,bool) and math.isfinite(value)
   if flavor=='candidate' and mode=='on':
    assert any(x['Kind']=='SocketWriteCompleted' and x['CommandOrdinal']==1 and x['ScopeEpoch']==11 and x['MapId']==8 for x in observations),'old captured scope missing'
    assert any(x['Kind']=='NotSent' and x['CommandOrdinal']==2 and x['ScopeEpoch']==12 and x['MapId']==25 and x['Reason']=='CancelledBeforeWrite' for x in observations),'retired queued cancellation missing'
    assert not any(x['Kind']=='SocketWriteCompleted' and x['CommandOrdinal']==2 for x in observations),'cancelled marked sent'
    chain=[x for x in observations if x['TransportOrdinal']==2]
    assert {x['CommandOrdinal'] for x in chain if x['Kind']=='NotSent' and x['ScopeEpoch']==11 and x['MapId']==8}=={1,2},'both retired FIFO commands missing cancellation'
    assert not any(x['Kind']=='SocketWriteCompleted' and x['CommandOrdinal'] in [1,2] for x in chain),'retired prior-tail chain marked written'
    assert any(x['Kind']=='SocketWriteCompleted' and x['CommandOrdinal']==3 and x['ScopeEpoch']==12 for x in chain),'fresh post-retirement write missing'
   summary=json.loads(lines[-1]);assert summary['status']=='PASS';results.append({'flavor':flavor,'mode':mode,'checks':summary['checks'],'diagnosticLines':len(observations),'transportEvidence':summary['transportEvidence']})
 assert all(item['transportEvidence']==results[0]['transportEvidence'] for item in results),'baseline/candidate transport outcomes differ'
except Exception as error:
 errors.append(str(error))
errors+=verify();(E/'inputs-after.json').write_text(json.dumps({'errors':verify()}));(E/'commands.json').write_text(json.dumps(commands,indent=2)+'\n')
outputs=[{'path':str(p.relative_to(E)),'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in sorted((E/'artifacts').rglob('*')) if p.is_file() and p.suffix in ['.dll','.pdb']];(E/'outputs.json').write_text(json.dumps(outputs,indent=2)+'\n')
result={'status':'PASS' if len(results)==4 and not errors and all(x==0 for x in exits) else 'FAIL','stepExits':exits,'inputErrors':verify(),'errors':errors,'results':results,'seconds':time.monotonic()-start,'coverage':'real baseline/candidate GameConnection TCP + actual source-linked logging and queued send methods with explicit scope/property fixture. No full Client/Host/GUI gameplay claim.'};(E/'result.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result));sys.exit(0 if result['status']=='PASS' else 1)
