from pathlib import Path
import copy,json,subprocess,sys,tempfile
P=Path(__file__).parent;C=Path('/tmp/jianxia-mobile-attribute-codec-candidate-20261014');base=[json.loads(x) for x in (C/'artifacts/actual-debug-final.jsonl').read_text().splitlines()];rows=[]
def probe(name,fn):
 a=copy.deepcopy(base);fn(a)
 with tempfile.NamedTemporaryFile(mode='w',suffix='.jsonl',dir='/tmp') as f:
  f.write(''.join(json.dumps(x)+'\n' for x in a));f.flush();p=subprocess.run([sys.executable,str(C/'tests/compare_actual.py'),f.name],capture_output=True,text=True)
  assert p.returncode!=0,name;rows.append({'name':name,'exitCode':p.returncode,'errorLastLine':p.stderr.splitlines()[-1]})
probe('empty_actual',lambda a:a.clear())
probe('missing_actual',lambda a:a.pop())
probe('duplicate_actual',lambda a:a.__setitem__(0,a[1]))
def swap(a):a[0],a[1]=a[1],a[0]
probe('reorder_actual',swap)
probe('raw_value_changed',lambda a:a[0]['values'][0].update(raw_hex='0000000000000001'))
probe('wrong_signed_view',lambda a:a[4]['values'][0].update(signed='4294967295'))
probe('lost_notifications',lambda a:a[0]['notifications'].clear())
probe('guid_truncated',lambda a:a[0].update(guid_raw_hex='00000000ffffffff'))
(P/'ACTUAL_COMPARATOR_NEGATIVES.json').write_text(json.dumps({'pass':True,'rejections':rows},indent=2)+'\n');print('Rejected',len(rows),'actual mutations')
