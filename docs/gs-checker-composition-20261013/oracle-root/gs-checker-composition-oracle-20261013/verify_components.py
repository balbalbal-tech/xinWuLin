#!/usr/bin/env python3
"""Compare new source composition projection with PREEXISTING independently frozen
source fixtures. Does not inspect or execute candidate/production/SDK/GS.
"""
import gzip,json,pathlib,collections
from source_model import Composition,Slot0View,route
HERE=pathlib.Path(__file__).resolve().parent;ROOT=HERE.parent

def jsonlines(path):
    with gzip.open(path,'rt') as f:
        for line in f:yield json.loads(line)

def skeleton(before):
    return {'id':'crosscheck','checker_hex':before,'checkers':[{'id':'A','hex':before,'arena':'R','generation':'1'}],
            'arenas':[{'id':'R','hex':'','begin':'0x0','generation':'1'}],'memory':[],
            'relation_state':{'name_index':[],'pool_limit':0,'pool':[],'records':{},'overrides':[],'clock':0},'operations':[]}

class Replay(Composition):
    def prepare(self,reads):self.queue=reads;self.reads=[]
    def read(self,a,w):
        n=len(self.reads);assert n<len(self.queue),('extra read',hex(a),w)
        e=self.queue[n];assert (int(e['address'],16),e['width']//8)==(a,w),('read identity',e,hex(a),w)
        self.reads.append({**e,'before':self.c.hex()})
        return int(e['value'],16)

stats=collections.Counter()
for inp,ex in zip(jsonlines(ROOT/'gs-inplace-caller-review-20261013/source.inputs.jsonl.gz'),jsonlines(ROOT/'gs-inplace-caller-review-20261013/source.expected.jsonl.gz'),strict=True):
    assert inp['id']==ex['id'];m=Replay(skeleton(inp['before']))
    for op,want in zip(inp['steps'],ex['steps'],strict=True):
        assert m.c.hex()==want['before'],inp['id'];m.prepare(op.get('reads',[]));kind=op['op']
        if kind=='slot':
            n=op['slot'];npc=int(op['npc'],16)
            if npc:getattr(m,f'slot{n}')(npc)
            stats[f'slot{n}_invocations']+=1
        elif kind=='drain':m.putc(0x1bc,1,0)
        elif kind.startswith('reset_'):m.reset(kind=='reset_full',op.get('owner'))
        else:raise AssertionError(kind)
        assert m.reads==want['events'],(inp['id'],kind,'reads')
        assert m.c.hex()==want['after'],(inp['id'],kind,'final448')
        stats['inplace_reads']+=len(m.reads);stats['inplace_steps']+=1
    assert m.c.hex()==ex['after'];stats['inplace_cases']+=1

class Slot0Replay(Composition):
    def prepare(self,c):self.tapes={(r['address'],r['width_bytes']):r['values'] for r in c['read_tapes']};self.used={};self.reads=[]
    def read(self,a,w):
        key=(a,w);q=self.tapes[key];i=self.used.get(key,0);v=q[min(i,len(q)-1)];self.used[key]=i+1
        self.reads.append({'address':a,'width_bytes':w,'value':v,'checker_hex_before':self.c.hex()});return v
cases=json.loads(gzip.decompress((ROOT/'gs-slot0-readiness-20261013/oracle-fixtures.json.gz').read_bytes()))['cases']
for c in cases:
    if c['mutations']:stats['slot0_instrumentation_excluded']+=1;continue
    m=Slot0Replay(skeleton(c['checker_hex_before']));m.prepare(c)
    if c['npc_address']:
        v=Slot0View(m,c['npc_address']);v.run()
        assert v.stages==c['expected_checked_indices'],c['name']
        assert v.rejected==c['expected_rejected_index'],c['name']
    assert m.c.hex()==c['expected_checker_hex_after'],c['name']
    assert m.reads==c['expected_source_reads'],c['name']
    stats['slot0_cases']+=1;stats['slot0_reads']+=len(m.reads)

# New composition inherits routing algorithms rather than copying their expectation.
# Verify inherited helper/caller projection against every normal routing case outside
# selected tick dispatch; then compare each complete tick8/tick9.
rd=json.loads(gzip.decompress((ROOT/'gs-checker-routing-readiness-20261013/oracle-fixtures.json.gz').read_bytes()))
for c in rd['cases']:
    old=route.run(c)
    assert old==c['expected'],c['id']
    if c['class']!='normal-stable':continue
    if c['operation'] not in ('tick_empty8','tick_slot9'):continue
    inp={**skeleton(c['checker_hex']),'id':c['id'],'memory':c['memory'],'boundaries':c.get('boundaries',{}),'operations':[{'kind':'tick'}]}
    d=Composition(inp).run()['steps'][0]
    projected=[]
    for e in d['events']:
        e=dict(e);e['checker_hex']=e.pop('state')['checkers']['A'];projected.append(e)
    assert projected==old['events'],c['id']
    assert d['after']['checkers']['A']==old['checker_hex'] and d['return']==old['return'],c['id']
    stats['routing_normal_ticks']+=1
stats['status']='PASS_SOURCE_MODELS_ONLY'
(HERE/'COMPONENT_CROSSCHECK.json').write_text(json.dumps(dict(stats),indent=2)+'\n')
print(json.dumps(dict(stats),indent=2))
