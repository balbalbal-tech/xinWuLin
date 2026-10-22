#!/usr/bin/env python3
import argparse,importlib.util,json,os,shutil,subprocess,tempfile
from pathlib import Path
root=Path(__file__).resolve().parents[2]
p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');a=p.parse_args()
def run(cmd):subprocess.run(cmd,check=True)
def build(project):run([a.dotnet,'build',str(project),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false'])
project=root/'tests/OriginalManaBatch/OriginalManaBatch.csproj';build(project)
with tempfile.TemporaryDirectory(prefix='original-mana-test-') as t:
 t=Path(t);fixture=t/'source.json'
 run([a.dotnet,str(project.parent/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(root/'server-business/Online/CombatSkills/Resources'),str(root/'config/ordinary-skill-mana-sources.json'),str(root/'config/ordinary-skill-mana.generated.json'),str(fixture)])
 spec=importlib.util.spec_from_file_location('g',root/'tools/generate_skill_mana.py');g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g)
 consumer=t/'consumer';consumer.mkdir();(consumer/'ConfiguredSkillManaDebit.Generated.cs').write_text(g.generate(fixture.read_bytes()))
 shutil.copy2(root/'server/GS/WalkStep/ConfiguredSkillManaDebit.cs',consumer/'ConfiguredSkillManaDebit.cs')
 shutil.copy2(root/'tests/OriginalManaPropagation/Program.cs',consumer/'Program.cs')
 text=(root/'tests/OriginalManaPropagation/OriginalManaPropagation.csproj.template').read_text().replace('<ItemGroup><Compile Include="../../server/GS/WalkStep/ConfiguredSkillManaDebit.cs" /></ItemGroup>','')
 (consumer/'OriginalManaPropagation.csproj').write_text(text);build(consumer/'OriginalManaPropagation.csproj')
 run([a.dotnet,str(consumer/'bin/Debug/net8.0/OriginalManaPropagation.dll')])
 # Negative manifests execute in a copy, never mutate a build/source authority.
 copied=t/'exporter';shutil.copytree(root/'tests/ExportSkillManaDefinitions/bin/Debug/net8.0',copied)
 path=copied/'ordinary-skill-mana-sources.json';original=json.loads(path.read_text())
 def reject(mutator):
  data=json.loads(json.dumps(original));mutator(data);path.write_text(json.dumps(data));out=t/'rejected.json';report=t/'rejected-report.json'
  result=subprocess.run([a.dotnet,str(copied/'Jianxia2.BusinessHost.Tests.dll'),str(out),str(report)],stdout=subprocess.PIPE,stderr=subprocess.PIPE)
  if result.returncode==0 or out.exists() or report.exists():raise AssertionError('manifest mutation accepted or wrote output')
 reject(lambda d:d['rows'].append(d['rows'][0]))
 reject(lambda d:d['rows'].pop())
 reject(lambda d:d['rows'][0].update(mechanism='arbitrary-handler'))
 reject(lambda d:d['rows'][0].update(level=2))
 reject(lambda d:d['rows'][0]['source'].update(sha256='0'*64))
 print('PASS 5 exporter manifest rejection cases; no output on rejection')
print('PASS source-batch end-to-end suite')
