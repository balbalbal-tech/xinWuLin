"""Prepare a two-stage offline csc/run recipe, never launch it. BCL-only.
Run the emitted commands only after a coordinator allocates a bounded window.
"""
from pathlib import Path
import argparse, json
p=argparse.ArgumentParser();p.add_argument('--sdk',type=Path,required=True);p.add_argument('--source-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
test=Path(__file__).resolve().parent;root=a.source_root.resolve();sdk=a.sdk.resolve();out=a.output.resolve()
out.mkdir(parents=True,exist_ok=False)
csc=list((sdk/'sdk').glob('*/Roslyn/bincore/csc.dll'));refs=list((sdk/'packs/Microsoft.NETCore.App.Ref').glob('*/ref/net8.0'))
assert len(csc)==len(refs)==1
sources=[root/'server-business/Online/BusinessServer.MobilePracticeAvailability.cs',root/'server-business/Online/MobilePracticeAvailabilityView.cs']+sorted(test.glob('*.cs'))
assert len(sources)==8 and all(x.is_file() for x in sources)
name='MobilePracticeAvailabilityAdapterGate.Checks';assembly=out/(name+'.dll');rsp=out/'compile.rsp'
lines=['/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/warnaserror+','/deterministic+','/out:'+str(assembly)]+['/reference:'+str(x) for x in sorted(refs[0].glob('*.dll'))]+[str(x) for x in sources]
rsp.write_text('\n'.join('"'+x+'"' for x in lines)+'\n')
(out/(name+'.runtimeconfig.json')).write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.0'}}})+'\n')
commands=[{'name':name+'-compile','argv':[str(sdk/'dotnet'),'exec',str(csc[0]),'/noconfig','@'+str(rsp)]},{'name':name+'-run','argv':[str(sdk/'dotnet'),str(assembly)],'expected_stdout_lines':json.loads((test/'EXPECTED-STDOUT.json').read_text()),'expected_check_count':32}]
(out/'COMMANDS.json').write_text(json.dumps(commands,indent=2)+'\n')
(out/'COMPILE-INPUTS.json').write_text(json.dumps([str(x) for x in sources],indent=2)+'\n')
print(json.dumps({'prepared':True,'SDK_executed':False,'commands':len(commands),'source_files':len(sources),'project_references':0,'output':str(out)}))
