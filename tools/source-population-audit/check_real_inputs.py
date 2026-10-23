"""Exercise the real C# CLI with caller-supplied pinned sources. No mocked parser."""
import argparse,copy,hashlib,json,subprocess
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--dll',type=Path,required=True);p.add_argument('--input',type=Path,required=True);p.add_argument('--workdir',type=Path,required=True);a=p.parse_args()
if any(not x.is_absolute() for x in (a.dll,a.input,a.workdir)):raise ValueError('absolute paths')
a.workdir.mkdir();spec=json.loads(a.input.read_bytes());checks=[]
def run(inp,out,*extra):return subprocess.run(['dotnet',str(a.dll),'--input',str(inp),'--output',str(out),*extra],capture_output=True,text=True)
strict=a.workdir/'strict';r=run(a.input,strict)
report=json.loads((strict/'source-reader-audit.json').read_bytes())
assert r.returncode==(2 if report['readerRejected'] else 0)
assert report['mapsChecked']==report['readerMatched']+report['readerRejected']==len(report['maps'])
assert sum(not m['readerMatched'] for m in report['maps'])==report['readerRejected']
assert not report['productionEnabled'] and not report['nativeRootsAllocated'] and not report['listenerOpened']
assert all(not m['runtimeReady'] for m in report['maps']);checks.append('strict exit matches actual reader failures')
only=a.workdir/'report-only';r=run(a.input,only,'--report-only');assert r.returncode==0
assert (strict/'source-reader-audit.json').read_bytes()==(only/'source-reader-audit.json').read_bytes();checks.append('explicit report-only has identical evidence')
before=hashlib.sha256((strict/'source-reader-audit.json').read_bytes()).hexdigest();r=run(a.input,strict)
assert r.returncode!=0 and 'population_audit_output_exists' in r.stderr
assert hashlib.sha256((strict/'source-reader-audit.json').read_bytes()).hexdigest()==before;checks.append('existing output preserved')
def bad(label,edit,code,*extra):
 value=copy.deepcopy(spec);edit(value);inp=a.workdir/(label+'.json');inp.write_text(json.dumps(value,ensure_ascii=False));out=a.workdir/(label+'-output');r=run(inp,out,*extra)
 assert r.returncode!=0 and code in r.stderr and not out.exists(),(label,r.stderr)
 checks.append(label)
bad('unknown member',lambda x:x.update(unknown=True),'could not be mapped')
bad('wrong package pin',lambda x:x.update(mapsPackageSha256='0'*64),'population_audit_shape')
bad('wrong catalog pin',lambda x:x['populationCatalog'].update(configurationSha256='0'*64),'source_population_configuration_sha256')
bad('unknown overlay map',lambda x:x['mapOverlays'].append({'sourceGsMapId':2147483647,'files':[]}),'population_audit_unknown_overlay_map')
def unused(x):
 m=next(m for m in report['maps'] if m['readerMatched']);f=copy.deepcopy(x['looseFiles'][0]);f['virtualPath']='\\maps\\__audit_unused.ini';x['mapOverlays']=[{'sourceGsMapId':m['mapId'],'files':[f]}]
bad('unused overlay',unused,'population_audit_unused_overlay','--report-only')
bad('source IO remains fatal',lambda x:x['looseFiles'][0].update(path=str(a.workdir/'absent-original.ini')),'FileNotFoundException','--report-only')
print(json.dumps({'actualCSharpCli':True,'checks':len(checks),'cases':checks,'mapsChecked':report['mapsChecked'],'readerMatched':report['readerMatched'],'readerRejected':report['readerRejected'],'runtimeReadyClaimed':False},indent=2))
