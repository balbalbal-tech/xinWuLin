#!/usr/bin/env python3
"""Build isolated actual Host with one added config mapping, no production C# edits."""
import json,pathlib,shutil,subprocess,sys
root=pathlib.Path(__file__).resolve().parents[2]
out=root/'verification/config-extension'
if out.exists():raise SystemExit('isolated output exists; inspect it instead of overwriting')
out.mkdir()
for directory in ('server','server-business','shared','runtime','scripts','config','tests'):
 shutil.copytree(root/directory,out/directory,ignore=shutil.ignore_patterns('bin','obj','__pycache__'))
p=out/'config/ordinary/weapon-source-templates.v1.json';d=json.loads(p.read_text());d['entries'].append(dict(unityType=900001,previewOrdinal=None,genre=0,detail=3,particular=54));p.write_text(json.dumps(d,ensure_ascii=False,indent=2))
subprocess.run([sys.executable,'scripts/generate_weapon_source_templates.py'],cwd=out,check=True)
with (root/'verification/config-extension-build.log').open('w') as log:
 subprocess.run(['dotnet','build','tests/EquipmentSourceTemplatesHost/EquipmentSourceTemplatesHost.csproj','-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],cwd=out,stdout=log,stderr=subprocess.STDOUT,check=True)
with (root/'verification/config-extension-tests.log').open('w') as log:
 subprocess.run(['dotnet','tests/EquipmentSourceTemplatesHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll','--config-extension'],cwd=out,stdout=log,stderr=subprocess.STDOUT,check=True)
print('PASS: config-only 900001 → untouched original GS (0,3,54) reaches actual ordinary SourceDefinition; fixed grant index remains closed.')
