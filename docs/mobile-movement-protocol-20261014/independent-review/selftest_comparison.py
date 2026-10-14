from pathlib import Path
import copy,json,runpy
P=Path(__file__).parent;v=runpy.run_path(str(P/'review_movement.py'));base=v['expected'];compare=v['compare'];rows=[]
def probe(name,fn):
 a=copy.deepcopy(base);fn(a)
 try:compare(base,a)
 except AssertionError:rows.append({'name':name,'rejected':True})
 else:raise AssertionError(name)
probe('missing_case',lambda a:a.pop())
probe('extra_case',lambda a:a.append(a[0]))
def reorder(a):a[0],a[1]=a[1],a[0]
probe('reordered_case',reorder)
def swap(a):a[0]['fields']['Position'],a[0]['fields']['Direction']=a[0]['fields']['Direction'],a[0]['fields']['Position']
probe('same_width_vector_swap',swap)
probe('lost_direction_identity',lambda a:a[7]['fields'].update(ObjectGuid=None))
probe('inner_outer_bool_swap',lambda a:a[5]['fields'].update(EnterStateOuter=True))
probe('speed_inst_ack_swap',lambda a:a[15]['fields'].update(SpeedSyncInst=99,AckKey=7))
probe('path_count_changed',lambda a:a[0]['fields']['Path']['RemainingPoints'].pop())
(P/'COMPARATOR_SELFTEST.json').write_text(json.dumps({'pass':True,'negativeComparisons':rows},indent=2)+'\n');print('PASS',len(rows),'comparator negative probes')
