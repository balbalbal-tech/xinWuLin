"""Static evidence checks and optional compile preparation. Never executes SDK/native."""
from pathlib import Path
import argparse,json,hashlib,shutil,base64,shlex
P=Path(__file__).resolve().parent
p=argparse.ArgumentParser()
for n in ['sdk','godot-api','shared','loader','generator','out']:p.add_argument('--'+n,type=Path)
a=p.parse_args();v=json.loads((P/'PACKAGE-PINS.json').read_text())
for n,r in v.items():
 b=(P/n).read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256']
e=json.loads((P/'EXPECTED.json').read_text());wanted=[e['prefix']]+['CHECK '+x for x in e['labels']]+[e['terminal']]
for name in ['ACTUAL-RUN.log','ACTUAL-ENGINE.log']:
 lines=(P/name).read_text().splitlines();assert not any(x.lstrip().startswith(('ERROR:','SCRIPT ERROR:'))for x in lines)
 assert [x for x in lines if x.startswith(('SORTER MODULE ','CHECK ','PASS '))]==wanted
assert (P/'ACTUAL-RUN.log').read_bytes()==(P/'ACTUAL-ENGINE.log').read_bytes()
for stage in json.loads((P/'ACTUAL-RECEIPT-PROJECTIONS.json').read_text()).values():
 assert stage['failure'] is None and stage['stage_exit_codes']==[0] and stage['guard_post_scans']==[[],[],[]]
 assert stage['direct_reaped'] and stage['lock_released'] and stage['cleanup']['runtime_scans']==[[],[],[]] and stage['cleanup']['flock_reacquired_released']
 calls=stage['calls'];assert calls[-1]['result']['exit_code']==0
 assert json.loads(''.join(x['result']['output']for x in calls))['result_sha256']==stage['original_result']['sha256']
if a.out:
 assert all([a.sdk,a.godot_api,a.shared,a.loader,a.generator])and not a.out.exists()
 deps=json.loads((P/'DEPENDENCIES.json').read_text())
 for k in ['godot_api','shared','loader','generator']:
  b=getattr(a,k).read_bytes();assert hashlib.sha256(b).hexdigest()==deps[k]['sha256'] and len(b)==deps[k]['bytes']
 refs=sorted((a.sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)==163
 for f in refs:assert hashlib.sha256(f.read_bytes()).hexdigest()==deps['framework_refs'][f.name]['sha256']
 o=a.out.resolve();o.mkdir();project=o/'project';project.mkdir();(o/'generated').mkdir();files=[]
 for n in ['SorterBoundaryProbe.cs','GlobalUsings.cs','AssemblyInfo.cs','TargetFramework.cs']:shutil.copyfile(P/n,project/n);files.append(project/n)
 prefix=str(project)+'/'
 cfg=o/'generator.editorconfig';cfg.write_text('is_global = true\nbuild_property.ProjectDir = '+prefix+'\nbuild_property.GodotProjectDir = '+prefix+'\nbuild_property.GodotProjectDirBase64 = '+base64.b64encode(prefix.encode()).decode()+'\nbuild_property.GodotSourceGenerators = enabled\nbuild_property.IsGodotToolsProject = false\n')
 args=['/nologo','/nostdlib+','/langversion:12','/nullable:enable','/target:library','/deterministic+','/debug:portable','/checksumalgorithm:SHA256','/embed','/utf8output','/define:DEBUG;TRACE;GODOT;GODOT4;GODOT4_6;GODOT4_6_3','/out:'+str(o/'Map25SorterChecks.dll'),'/refout:'+str(o/'Map25SorterChecks.ref.dll'),'/pdb:'+str(o/'Map25SorterChecks.pdb'),'/generatedfilesout:'+str(o/'generated'),'/analyzer:'+str(a.generator.resolve()),'/analyzerconfig:'+str(cfg)]+['/reference:'+str(x.resolve())for x in refs+[a.godot_api,a.shared,a.loader]]+list(map(str,files))
 rsp=o/'compile.rsp';rsp.write_text('\n'.join('"'+x+'"'for x in args)+'\n');print(shlex.join([str(a.sdk.resolve()/'dotnet'),str(a.sdk.resolve()/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'@'+str(rsp)]))
else:print('STATIC PACKAGE VERIFIED; no SDK/native execution')
