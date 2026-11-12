"""Prepare direct offline csc inputs; does not invoke the SDK or execute any test.

The two supplied assemblies must come from a separately verified matching baseline.
Run each emitted compile argv and run argv under the coordinator's resource guard.
"""
from pathlib import Path
import argparse,json,shutil,xml.etree.ElementTree as ET
p=argparse.ArgumentParser()
p.add_argument('--sdk',required=True,type=Path)
p.add_argument('--shared',required=True,type=Path)
p.add_argument('--protocol',required=True,type=Path)
p.add_argument('--output',required=True,type=Path)
a=p.parse_args();out=a.output.resolve();out.mkdir(parents=True,exist_ok=False)
sdk=a.sdk.resolve();root=Path(__file__).resolve().parents[2]
cscs=list((sdk/'sdk').glob('*/Roslyn/bincore/csc.dll'));refs=list((sdk/'packs/Microsoft.NETCore.App.Ref').glob('*/ref/net8.0'))
if len(cscs)!=1 or len(refs)!=1:raise ValueError('ambiguous_sdk_or_reference_pack')
global_file=out/'GlobalUsings.cs'
global_file.write_text('global using System;\nglobal using System.Collections.Generic;\nglobal using System.IO;\nglobal using System.Linq;\nglobal using System.Net.Http;\nglobal using System.Threading;\nglobal using System.Threading.Tasks;\n')
commands=[]
for test in ('MobileCombatLessonLifecycle.Checks','MobileCombatLessonNpcIdentity.Checks','MobileCombatLessonReopenFeedback.Checks'):
 project=root/'tests'/test/(test+'.csproj');xml=ET.parse(project).getroot()
 sources=[(project.parent/q).resolve() for x in xml.findall('./ItemGroup/Compile') for q in x.attrib['Include'].split(';')]
 if len(sources)!=len(set(sources)) or not all(x.is_file() for x in sources):raise ValueError('missing_or_duplicate_source:'+test)
 target=out/test;target.mkdir()
 for dep in (a.shared,a.protocol):shutil.copyfile(dep.resolve(),target/dep.name)
 assembly=target/(test+'.dll');rsp=target/'compile.rsp'
 lines=['/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/warnaserror+','/deterministic+','/out:'+str(assembly)]
 lines+=['/reference:'+str(x) for x in sorted(refs[0].glob('*.dll'))]+['/reference:'+str(target/x.name) for x in (a.shared,a.protocol)]
 lines += [str(global_file)]+[str(x) for x in sources]
 rsp.write_text('\n'.join('"'+x+'"' for x in lines)+'\n')
 (target/(test+'.runtimeconfig.json')).write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.0'}}})+'\n')
 commands.extend([{'name':test+'-compile','argv':[str(sdk/'dotnet'),'exec',str(cscs[0]),'/noconfig','@'+str(rsp)]},{'name':test+'-run','argv':[str(sdk/'dotnet'),str(assembly)]}])
(out/'COMMANDS.json').write_text(json.dumps(commands,indent=2)+'\n')
print(json.dumps({'prepared':True,'SDK_executed':False,'commands':len(commands),'output':str(out)}))
