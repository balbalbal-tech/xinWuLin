# Reproduction helper: pin the announced concurrent Actor edit to the exact
# previously verified donor commit. Never writes into that worker's checkout.
from pathlib import Path
import subprocess,hashlib,json,xml.etree.ElementTree as E
repo=Path(__file__).resolve().parents[2];stage=repo.parent/'rebind-task-lifetime-native-stage-04';skill=repo.parent/'npc-skill-slot-audit-publication-20261108'
rel='client/World/ActorView.NewFieldWindupPresentation.cs';commit='98cbf1f160312572bf860141424e4ed1436c3fa4'
plan=json.loads(Path(__file__).with_name('source-plan.json').read_text());expected=plan['sources'][str(skill/rel)]
data=subprocess.check_output(['git','show',commit+':'+rel],cwd=skill);assert hashlib.sha256(data).hexdigest()==expected
p=stage/'frozen-npc-source-98cb'/rel;p.parent.mkdir(parents=True,exist_ok=True)
if p.exists():assert p.read_bytes()==data
else:p.write_bytes(data)
project=E.parse(stage/'NativeTask.csproj')
for n in project.iter('Compile'):
 if n.attrib['Include']==str(skill/rel):n.attrib['Include']=str(p)
project.write(stage/'NativeTask.csproj',encoding='unicode')
print('PINNED',p,expected)
