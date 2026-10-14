"""Reject altered semantic output successfully parsed as JSON; no production/expected edits."""
from pathlib import Path
import json,copy,subprocess,sys
P=Path(__file__).parent;src=Path('/tmp/jianxia-mobile-world-codec-candidate-20261014/artifacts/decoded-semantics.json');base=json.loads(src.read_text());out=P/'comparator-selftests';out.mkdir(exist_ok=True);rows=[]
def run(name,fn):
 d=copy.deepcopy(base);fn(d);f=out/(name+'.json');f.write_text(json.dumps(d));cmd=[sys.executable,str(P/'compare_source_fields.py'),'--actual',str(f),'--out',str(out/(name+'-result.json'))];r=subprocess.run(cmd,capture_output=True,text=True);assert r.returncode!=0,name;rows.append({'name':name,'exitCode':r.returncode,'lastErrorLine':r.stderr.splitlines()[-1]})
run('missing_case',lambda d:d.pop('item_bit_21'))
run('extra_case',lambda d:d.update({'new_extra_case':d['creature_minimal']}))
def reorder(d):v=d.pop('creature_minimal');d['creature_minimal']=v
run('reorder_case',reorder)
run('guid_truncation',lambda d:d['hero_rich'].update(guidHex='00000000fedcba98'))
def swap(d):v=d['player_rich']['body']['Player'];v['CreateConfigId'],v['GuildId']=v['GuildId'],v['CreateConfigId']
run('same_width_field_swap',swap)
run('signed64_hp_change',lambda d:d['hero_rich']['body']['Values64'].__setitem__(0,0))
run('private_parent_ignored',lambda d:d['quest_bit_17_parent']['body']['Hero']['Quests']['Quests'][0]['PrivateTail']['Conditions'].clear())
run('bool_type_changed',lambda d:d['player_rich']['body']['Player']['Interactive'].update(IsFollower=1))
(P/'COMPARATOR_SELFTEST.json').write_text(json.dumps({'pass':True,'rejected':len(rows),'probes':rows},indent=2)+'\n');print('Independent comparator rejects',len(rows),'semantic/coverage corruptions')
