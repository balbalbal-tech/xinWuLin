from pathlib import Path
import hashlib,json,xml.etree.ElementTree as ET
p=Path(__file__).resolve().parent;r=p.parents[1]
def h(f):return hashlib.sha256(f.read_bytes()).hexdigest()
for name,pin in json.loads((p/'input-pins.json').read_text()).items():assert h(r/name)==pin,name
closure=json.loads((p/'source-closure.json').read_text());expected=[str((r/f).resolve()) for f in closure['production']+closure['candidates']]+[str((p/f).resolve()) for f in closure['fixture']]
cs=ET.parse(p/'ConfiguredTargetCycleIntegration.csproj');actual=[str((p/x.attrib['Include']).resolve()) for x in cs.findall('.//Compile')]
assert len(actual)==len(set(actual))==38 and set(actual)==set(expected),'exact 30+6+2 Compile items'
assert cs.find('.//EnableDefaultCompileItems').text=='false'
# Verify integration candidates are narrow edits against unchanged actual production. No application performed.
base=json.loads((p/'base-source-pins.json').read_text());mapping=json.loads((p/'candidate-map.json').read_text())
for name,pin in base.items():
 if pin is None:assert not (r/name).exists(),name
 else:assert h(r/name)==pin,name
main=(r/mapping['client/Business/New_ConfiguredWorldMain.cs']).read_text();original=(r/'client/Business/New_ConfiguredWorldMain.cs').read_text()
assert main.replace('        if(HandleTargetCycleShortcut(input))return;\n','',1)==original
assert main.index('if(HandleCancelBasicAttackShortcut(input))')<main.index('if(HandleTargetCycleShortcut(input))')<main.index('if(HandleNearestBasicAttackShortcut(input))')<main.index('if(HandleBasicAttackShortcut(input))')
click=(r/mapping['client/Business/New_ConfiguredWorldMain.ClickAttack.cs']).read_text()
insert='CloseNpc();pendingPortal=null;\n  if(!RememberClickedTargetBeforeApproach(entity,life.Generation,owner))return;\n  clickAttack.Begin'
assert click.replace(insert,'CloseNpc();pendingPortal=null;clickAttack.Begin',1)==(r/'client/Business/New_ConfiguredWorldMain.ClickAttack.cs').read_text()
print('VERIFIED exact 38 Compile inputs, dependency pins, production baselines and narrow Main/click insertion; no full Main compilation')
