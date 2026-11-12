"""Static published evidence verification; optional compilation preparation never executes SDK."""
from pathlib import Path
import argparse,json,hashlib,shutil,base64,shlex
P=Path(__file__).resolve().parent
p=argparse.ArgumentParser()
for n in ['sdk','godot-api','shared','loader','generator','out']:p.add_argument('--'+n,type=Path)
a=p.parse_args()
for name,r in json.loads((P/'PACKAGE-PINS.json').read_text()).items():
 b=(P/name).read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256']
e=json.loads((P/'EXPECTED.json').read_text());wanted=[e['prefix']]+['CHECK '+x for x in e['labels']]+[e['terminal'],e['cleanup']]
for name in ['ACTUAL-RUN.log','ACTUAL-ENGINE.log']:
 lines=(P/name).read_text().splitlines();assert not any(x.lstrip().startswith(('ERROR:','SCRIPT ERROR:')) or 'Exception:' in x for x in lines)
 assert [x for x in lines if x.startswith(('MODULE ','CHECK ','PASS ','CLEANUP '))]==wanted
assert (P/'ACTUAL-RUN.log').read_bytes()==(P/'ACTUAL-ENGINE.log').read_bytes()
r=json.loads((P/'ACTUAL-CLEANUP.json').read_text());assert r['ready_returned'] and r['observer_instance_invalid'] and r['nodes_before']==r['nodes_after']==2 and r['orphans_before']==r['orphans_after']==0 and r['resource_release_proven'] is False
for r in json.loads((P/'ACTUAL-RECEIPT-PROJECTIONS.json').read_text()).values():
 assert r['failure'] is None and r['stage_exit_codes']==[0] and r['outer_exit']==0 and r['guard_post_scans']==[[],[],[]] and r['direct_reaped'] and r['lock_released']
 c=r['independent'];assert c['scans']==[[],[],[]] and c['original_pid_start_gone'] and c['flock_acquired_released']
 assert r['calls'][-1]['result']['exit_code']==0
 assert json.loads(''.join(c['result']['output'] for c in r['calls']))['result_sha256']==r['original_result']['sha256']
if a.out:
 assert all([a.sdk,a.godot_api,a.shared,a.loader,a.generator])and not a.out.exists()
 deps=json.loads((P/'DEPENDENCIES.json').read_text())
 for k in ['godot_api','shared','loader','generator']:
  b=getattr(a,k).read_bytes();assert hashlib.sha256(b).hexdigest()==deps[k]['sha256'] and len(b)==deps[k]['bytes']
 refs=sorted((a.sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)==163
 for f in refs:assert hashlib.sha256(f.read_bytes()).hexdigest()==deps['framework_refs'][f.name]['sha256']
 o=a.out.resolve();o.mkdir();project=o/'project';project.mkdir();(o/'generated').mkdir();files=[]
 for n in ['CoordinateLeafProbe.cs','GlobalUsings.cs','AssemblyInfo.cs','TargetFramework.cs']:shutil.copyfile(P/n,project/n);files.append(project/n)
 prefix=str(project)+'/'
 cfg=o/'generator.editorconfig';cfg.write_text('is_global = true\nbuild_property.ProjectDir = '+prefix+'\nbuild_property.GodotProjectDir = '+prefix+'\nbuild_property.GodotProjectDirBase64 = '+base64.b64encode(prefix.encode()).decode()+'\nbuild_property.GodotSourceGenerators = enabled\nbuild_property.IsGodotToolsProject = false\n')
 args=['/nologo','/nostdlib+','/langversion:12','/nullable:enable','/target:library','/deterministic+','/debug:portable','/checksumalgorithm:SHA256','/embed','/utf8output','/define:DEBUG;TRACE;GODOT;GODOT4;GODOT4_6;GODOT4_6_3','/out:'+str(o/'CoordinateLeafChecks.dll'),'/refout:'+str(o/'CoordinateLeafChecks.ref.dll'),'/pdb:'+str(o/'CoordinateLeafChecks.pdb'),'/generatedfilesout:'+str(o/'generated'),'/analyzer:'+str(a.generator.resolve()),'/analyzerconfig:'+str(cfg)]+['/reference:'+str(x.resolve())for x in refs+[a.godot_api,a.shared,a.loader]]+list(map(str,files))
 rsp=o/'compile.rsp';rsp.write_text('\n'.join('"'+x+'"'for x in args)+'\n');print(shlex.join([str(a.sdk.resolve()/'dotnet'),str(a.sdk.resolve()/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'@'+str(rsp)]))
else:print('STATIC PACKAGE VERIFIED; no SDK/native execution')
