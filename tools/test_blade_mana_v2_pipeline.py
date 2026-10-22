#!/usr/bin/env python3
"""Isolated synthetic source edit, real updater/Host, and actual durable store/live debit.
The fixture argument is a previously generated TEST save, never a user's live save.
Do not archive the workspace, fixture, or generated save files.
"""
import argparse,hashlib,json,shutil,subprocess,sys
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--root',type=Path,required=True);p.add_argument('--workspace',type=Path,required=True);p.add_argument('--dotnet',required=True);p.add_argument('--fixture',type=Path,required=True);a=p.parse_args()
r=a.workspace.resolve()
if r.exists():raise SystemExit('fresh workspace required')
shutil.copytree(a.root,r,ignore=shutil.ignore_patterns('bin','obj','.godot','.git','evidence','__pycache__'))
manifest=r/'config/blade-mana-v2-sources.json';original=manifest.read_bytes();m=json.loads(original)
row=next(x for x in m['rows'] if x['skillId']==24);resources=r/'server-business/Online/CombatSkills/Resources';oldpath=resources/row['source']['localPath'];old=oldpath.read_bytes()
needle=b'{"cost_mana_point",{{1,2},{5,4}}}';replacement=b'{"cost_mana_point",{{1,9},{5,4}}}'
assert old.count(needle)==1
changed=old.replace(needle,replacement);newpath=resources/'cost-v2-fixture/24.lua';newpath.parent.mkdir();newpath.write_bytes(changed)
row['source'].update(localPath='cost-v2-fixture/24.lua',upstreamPath='TEST_ONLY_SYNTHETIC_COST_CHANGE_NOT_UPSTREAM',bytes=len(changed),sha256=hashlib.sha256(changed).hexdigest(),gitBlob=hashlib.sha1(b'blob '+str(len(changed)).encode()+b'\0'+changed).hexdigest())
m['commit']='0'*40;m['testOnlySyntheticSource']=True
manifest.write_text(json.dumps(m,ensure_ascii=False,indent=2)+'\n')
subprocess.run([sys.executable,str(r/'tools/update_blade_mana_v2.py'),'--dotnet',a.dotnet],check=True)
projection=json.loads((r/'config/blade-mana-v2.generated.json').read_bytes());assert next(x for x in projection['rows'] if x['sourceSkillId']==24)['manaCost']==9
project=r/'tests/BladeManaV2Transaction/BladeManaV2Transaction.csproj'
subprocess.run([a.dotnet,'build',str(project),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false','-p:BuildProjectReferences=false'],check=True)
run=subprocess.run([a.dotnet,str(project.parent/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(a.fixture.resolve()),str(r)],check=True,text=True,stdout=subprocess.PIPE);print(run.stdout)
assert 'DOMAIN 1 COST 2 STORE_AND_RUNTIME_COMMIT_PASS' in run.stdout
assert 'DOMAIN 2 COST 9 STORE_AND_RUNTIME_COMMIT_PASS' in run.stdout
assert oldpath.read_bytes()==old and (a.root/'config/blade-mana-v2-sources.json').read_bytes()==original
# Full exported historical records, order, fields, digest remain byte identical.
project=r/'tests/ExportLegacyManaCatalog/ExportLegacyManaCatalog.csproj'
subprocess.run([a.dotnet,'build',str(project),'-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],check=True)
out=r/'legacy-mutated.json'
subprocess.run([a.dotnet,str(project.parent/'bin/Debug/net8.0/ExportLegacyManaCatalog.dll'),str(r/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'),str(out)],check=True)
assert out.read_bytes()==(r/'tests/BladeManaV2/catalog44-golden.json').read_bytes()
# Exporter rejects missing, duplicate, unapproved mechanism, raw pin tamper before output.
exporter=r/'tests/ExportBladeManaV2/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll'
for label in ['missing','duplicate','mechanism','pin']:
 bad=json.loads(json.dumps(m))
 if label=='missing':bad['rows'].pop()
 elif label=='duplicate':bad['rows'].append(bad['rows'][0])
 elif label=='mechanism':bad['rows'][0]['mechanism']='unapproved'
 else:bad['rows'][0]['source']['sha256']='0'*64
 manifest.write_text(json.dumps(bad))
 dest=r/('negative-'+label+'.json');result=subprocess.run([a.dotnet,str(exporter),str(r),str(dest)],capture_output=True,text=True)
 assert result.returncode!=0 and not dest.exists(),label
 print('PASS exporter rejects '+label)
manifest.write_text(json.dumps(m,ensure_ascii=False,indent=2)+'\n')
subprocess.run([sys.executable,str(r/'tools/update_blade_mana_v2.py'),'--dotnet',a.dotnet,'--check'],check=True)
print('PASS full source Lua 2->9 -> shared/token -> Host -> durable transaction/live debit; legacy cost2 and all catalog9..44 frozen')
