#!/usr/bin/env python3
import argparse,copy,hashlib,importlib.util,json,pathlib,subprocess,tempfile
p=argparse.ArgumentParser();p.add_argument('--root',type=pathlib.Path,required=True);p.add_argument('--dotnet',required=True);a=p.parse_args();r=a.root.resolve()
spec=importlib.util.spec_from_file_location('generator',r/'tools/generate_skill_cost_domains.py');g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g)
raw=(r/'config/ordinary-mp-domains.generated.json').read_bytes();base=json.loads(raw);manifest=json.loads((r/'config/ordinary-mp-domains.json').read_bytes());count=0
for label,change in [('unknown-capability',lambda j:j['rows'][0].update(capability='arbitrary-constructor')),('wrong-source',lambda j:j['rows'][0].update(sourceSkillId=999)),('duplicate',lambda j:j['rows'].__setitem__(1,j['rows'][0])),('missing',lambda j:j['rows'].pop()),('zero',lambda j:j['rows'][0].update(manaCost=0)),('negative',lambda j:j['rows'][0].update(manaCost=-1)),('overflow',lambda j:j['rows'][0].update(manaCost=2147483648)),('bool',lambda j:j['rows'][0].update(manaCost=True)),('digest',lambda j:j['rows'][0].update(sourceSha256='x'*64)),('wrong-legacy',lambda j:j['rows'][0].update(legacyDefinitionId='invented'))]:
 j=copy.deepcopy(base);change(j)
 try:g.generate(json.dumps(j).encode());raise AssertionError(label)
 except (ValueError,KeyError):count+=1;print('PASS generator rejects '+label)
with tempfile.TemporaryDirectory(prefix='cost-source-negative-') as t:
 t=pathlib.Path(t);(t/'config').mkdir()
 for label,change in [('git-pin',lambda j:j['rows'][0]['source'].update(gitBlob='0'*40)),('helper-pin',lambda j:j['helper'].update(sha256='0'*64)),('path-escape',lambda j:j['rows'][0]['source'].update(localPath='../../outside')),('missing-raw',lambda j:j['rows'][0]['source'].update(localPath='not-present.lua')),('coverage',lambda j:j['rows'].__setitem__(1,j['rows'][0])),('mechanism',lambda j:j['rows'][0].update(mechanism='invented'))]:
  j=copy.deepcopy(manifest);change(j);(t/'config/ordinary-mp-domains.json').write_text(json.dumps(j));out=t/(label+'.json')
  v=subprocess.run([a.dotnet,str(r/'tests/ExportSkillCostDomains/bin/Debug/net8.0/Jianxia2.BusinessScripts.Tests.dll'),str(t),str(out),str(r/'server-business/Online/CombatSkills/Resources')],capture_output=True)
  assert v.returncode!=0 and not out.exists(),label
  count+=1;print('PASS actual source exporter rejects '+label+' before output')
print('FINALPASS source negative checks',count)
