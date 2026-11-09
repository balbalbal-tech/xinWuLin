import collections,json,pathlib,subprocess
snapshot=json.loads(pathlib.Path('/workspace/scratch/82170c2f696a/map-entry-reachability-audit-20261108/docs/ordinary-skill-entry-audit-20261108/published-heads.json').read_text())
path='client/Business/New_ConfiguredWorldMain.BasicAttack.cs';groups=collections.Counter()
for h in snapshot['heads']:
 tree=subprocess.check_output(['git','ls-tree',h['commit'],'--',path],text=True)
 groups[tree.split()[2] if tree else 'absent']+=1
records=[]
for blob,count in groups.items():
 if blob=='absent':records.append({'kind':'absent','heads':count});continue
 text=subprocess.check_output(['git','cat-file','blob',blob]).decode()
 records.append({'blob':blob,'heads':count,'oldOverbroadText':'没有技能学习、装备授予或原版公式。' in text,'newCorrection':'部分输入仍为NEW。此入口不提供技能学习或装备技能。' in text})
print(json.dumps({'heads':len(snapshot['heads']),'excluded':snapshot['excluded_without_reading'],'path':path,'groups':records,'scope':'Exact published snapshot path only; not later/unpublished work.'},indent=2))
assert not any(r.get('newCorrection') for r in records)
