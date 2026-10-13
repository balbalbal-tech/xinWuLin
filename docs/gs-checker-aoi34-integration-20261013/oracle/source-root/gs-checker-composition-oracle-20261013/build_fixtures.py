#!/usr/bin/env python3
"""Create small deterministic gzip input/expected pairs from source_model only.
Raw inputs contain source bytes/logical records and explicit between-call edits,
never expected checker writes, computed relation answers, or ready-made packets.
"""
import copy,gzip,hashlib,json,pathlib,datetime
from source_model import Composition,run,slots,s0,s7,RESET,hx,put
HERE=pathlib.Path(__file__).resolve().parent
B=0x200000;B2=0x210000;G=0x300000;F=0x400000;NP=0x500000;NT=0x510000
N=0x600000;PP=0x700000;PT=0x710000;P=0x800000;P2=0x810000;S=0x900001;S2=0x900002
Q=0xa00000;V=0xb00000

def raw(v,w):return (v%(1<<(w*8))).to_bytes(w,'little').hex()
def patch(o,w,v):return {'offset':o,'hex':raw(v,w)}
def mempatch(a,w,v):return {'address':hx(a),'hex':raw(v,w)}
def entry(left,right,cache=0):
    left=bytes.fromhex(left) if isinstance(left,str) else left
    right=bytes.fromhex(right) if isinstance(right,str) else right
    assert len(left)<64 and len(right)<64
    return left+b'\0'+bytes(63-len(left))+right+b'\0'+bytes(63-len(right))+bytes.fromhex(raw(cache,4))

def relstate():
    return {'name_index':[{'name':b'A\0'.hex(),'index':0},{'name':b'B\0'.hex(),'index':1},{'name':b'C\0'.hex(),'index':2},{'name':b'\x80\xff\0'.hex(),'index':0}],
            'pool_limit':3,'pool':['101','102','103'],
            'records':{'101':{'key_field':1,'default_relation':2},'102':{'key_field':2,'default_relation':3},'103':{'key_field':0x80000001,'default_relation':0}},
            'overrides':[{'key':s7.pair_key(1,2),'value':7,'expiry':100}], 'clock':50}

class Case:
    def __init__(self,id,category='normal-stable',slot=0,count=0,dirty=False):
        self.d={'id':id,'class':category,'observe_relation':True,'checkers':[],'arenas':[],
                'relation_state':relstate(),'memory':[],'operations':[]}
        self.m={};self.cs={};self.add_checker('A','R',0x12000000,slot,count)
        for a,w,v in [(B+0x2fc,4,7),(B+0x178,4,1),(B2+0x2fc,4,19),(B2+0x178,4,1),
          (0x1e8e4c8,8,G),(0x1e8c9e8,8,F),(G+0x12a9e8,8,NP),(G+0x12a9e0,8,PP),(G+0x130b20,8,S),
          (NP,8,NT),(NP+8,4,3),(NT,8,N),(NT+8,8,N),(NT+16,8,V),
          (N+8,4,0xfedcba98),(N+0x138,4,0x200),(N+0x13c,4,0),
          (PP,8,PT),(PP+8,4,3),(PT,8,P),(PT+8,8,P2),(PT+16,8,0),
          (P+0x178,4,1),(P+0x2fc,4,101),(P2+0x178,4,1),(P2+0x2fc,4,-17),
          (N+0x1448,4,0),(N+0xd1,1,0),(N+0x19d8,4,0),(N+0xd2,1,0),(N+0xd3,1,0),
          (P+0x92aa0,8,Q),(Q+0x178,4,2),(V+0x19dc,4,0),(V+0x19e0,4,0),
          (P+0x6008,4,0),(P+0x5fd8,4,0),(P+0x5fdc,4,0),
          (P+0x87180,4,0),(P+0x92a90,4,0),(N+0x1800,8,0),
          (N+0x1814,4,0),(N+0x1818,2,0),(N+0x181c,4,0),(N+0x1820,2,0),(N+0x1822,2,0)]:self.mem(a,w,v)
        attrs=set([0x2d,0x67,0x9a,0x99,0xa8,0xc1,0x9f,0xa0,0xbd,0x105,0x106,0xe3,0xe5,0x17c,0x17d,0x17e,2,15,4,3,23,68,0x18a])
        attrs.update(x[0] for x in slots[2].STAGES)
        attrs.update(x[1] for x in slots[3].STAGES if x[0]=='attr')
        for indexes,_,_ in slots[4].STAGES:attrs.update(indexes)
        attrs.update(x[0] for x in slots[5].STAGES if x[0] is not None)
        attrs.update(range(0x191,0x19b));self.attrs=attrs
        for i in attrs:self.mem(N+0x1c0+4*i,4,0)
        for _,_,_,off in slots[6].STAGES:
            if off is not None:self.mem(P+off,4,2 if off==0x3a8 else 0)
        if dirty:self.make_dirty()
    def add_checker(self,id,arena,begin,slot=7,count=1,shared=False):
        b=bytearray(((i*73+29)%255)+1 for i in range(448))
        # Exact source reset write set, then explicit initial relation allocation/prefix.
        for r in RESET['full_stores']:put(b,int(r['offset'],16),r['width'],r['value'])
        for r in RESET['full_bulk_zero']:
            o=int(r['offset'],16);b[o:o+r['size']]=bytes(r['size'])
        cap=3;put(b,0x150,8,begin);put(b,0x158,8,begin+2*132);put(b,0x160,8,begin+cap*132)
        put(b,0xa0,4,slot);put(b,0x1bc,1,count);put(b,0x1a0,8,B if id=='A' else B2)
        for i,(t,v) in enumerate([(0x72,0xabcd),(0x72,0xffff),(0,0x8000),(0xffff,0),(0x72,0x1234)]):put(b,0x1a8+4*i,2,t);put(b,0x1aa+4*i,2,v)
        self.cs[id]=b;self.d['checkers'].append({'id':id,'arena':arena,'generation':'0000000000000001','hex':''})
        if not shared:self.d['arenas'].append({'id':arena,'begin':hx(begin),'generation':'0000000000000001','hex':(entry(b'A',b'B')+entry(b'B',b'A')+entry(b'C',b'A',0x12345678)).hex()})
        return self
    def cp(self,o,w,v,id='A'):put(self.cs[id],o,w,v);return self
    def mem(self,a,w,v):
        for i,b in enumerate(bytes.fromhex(raw(v,w))):self.m[a+i]=b
        return self
    def make_dirty(self):
        for i in self.attrs:self.mem(N+0x1c0+4*i,4,(i%31)+1)
        self.mem(N+0x1800,8,0x0123456789abcdef)
        for a,w,v in [(N+0x1448,4,0x208849),(N+0xd1,1,1),(N+0x19d8,4,1),(N+0xd2,1,1),(N+0xd3,1,2),
          (P+0x6008,4,1),(P+0x5fd8,4,3),(P+0x5fdc,4,2),(V+0x19dc,4,9),(V+0x19e0,4,11),
          (P+0x87180,4,43),(P+0x92a90,4,0x123456),(N+0x1814,4,5),(N+0x1818,2,6),(N+0x181c,4,7),(N+0x1820,2,8),(N+0x1822,2,9),
          (P+0x6820,4,0x123456),(P+0x8718c,4,0x789abc),(P+0x6828,4,0x12345678),(P+0x682c,4,0x9abcdeff),(P+0x87198,4,600),(P+0x3a8,4,3)]:self.mem(a,w,v)
        return self
    def ticks(self,n,checker='A'):self.d['operations'] += [{'kind':'tick','checker':checker} for _ in range(n)];return self
    def op(self,kind,**kw):self.d['operations'].append({'kind':kind,**kw});return self
    def finish(self):
        d=copy.deepcopy(self.d)
        for c in d['checkers']:c['hex']=self.cs[c['id']].hex()
        seg=[]
        for a,v in sorted(self.m.items()):
            if not seg or a!=seg[-1][0]+len(seg[-1][1]):seg.append([a,bytearray()])
            seg[-1][1].append(v)
        d['memory']=[{'address':hx(a),'hex':b.hex()} for a,b in seg]
        return d


def build_cases():
    cases=[]
    def add(c):
        d=c.finish() if isinstance(c,Case) else c
        assert d['id'] not in {x['id'] for x in cases}
        cases.append(d);return d
    # Six complete 60-tick histories, one initial count per legal capacity.
    for count in range(6):add(Case(f'all10_six_cycles_pending{count}',count=count,dirty=True).ticks(60))
    add(Case('all10_equal_four_cycles').ticks(40))
    for v in (0x8000,0x10000,0xffffffff,0x80000000):
        c=Case(f'all10_nonconvergent_{v:08x}',dirty=True)
        for i in c.attrs:c.mem(N+0x1c0+4*i,4,v)
        c.mem(N+0x1814,4,v).mem(N+0x181c,4,v).mem(P+0x87198,4,v)
        add(c.ticks(40))
    # No local cursor: clean/full capacity must still compare and reread dirty fields.
    for slot in range(10):add(Case(f'every_slot_full_pending_{slot}',slot=slot,count=5,dirty=True).ticks(11))
    for count in range(1,6):add(Case(f'slot7_immediate88_before_advance34_pending{count}',slot=7,count=count).ticks(3))
    for count in range(1,6):add(Case(f'slot8_drains_existing_pending{count}',slot=8,count=count).ticks(2))
    # Canonical active-prefix reset, never recreate arena/cache/list.
    c=Case('full_partial_resets_same_arena_multi_cycle',dirty=True).ticks(30)
    c.op('partial_reset').ticks(20).op('full_reset',owner=hx(B)).ticks(20)
    c.op('set_active',count=3).ticks(20);add(c)
    c=Case('partial_reset_preserves_slot7_pending_and_relation',slot=7,count=4,dirty=True)
    add(c.op('partial_reset').ticks(11))
    c=Case('full_reset_preserves_all_stale_pairs_and_arena',slot=7,count=5,dirty=True)
    add(c.op('full_reset',owner=hx(B)).ticks(8).op('set_active',count=3).ticks(10))
    # Helper-inclusive index10 and real caller-exclusive index0..9 alias at +17c.
    for v in (1,0xffff,0x80000000):
        c=Case(f'indexed10_alias_broadcast0_{v:08x}')
        c.op('indexed_helper',index=10,value=f'{v:08x}').ticks(20);add(c)
    c=Case('scalar_signextended_qword_shared_with_slot1',slot=1)
    c.op('scalar_helper',helper='531ff6',selector=15,value='80000000').ticks(20);add(c)
    for hi in (0x0001000000000000,0x8000000000000000,0xffff000000000000):
        add(Case(f'slot1_high48_cache_{hi:016x}',slot=1).mem(N+0x1800,8,hi).ticks(21))
    # True outer gates preserve ALL state and don't validate slot/count first.
    for link in (-1,-2147483648):
        add(Case(f'outer_negative_link_{link}',slot=7,count=4,dirty=True).mem(B+0x2fc,4,link).ticks(3))
        add(Case(f'outer_negative_link_bad_slot_count_{link}','scheduler-only-extension',slot=999,count=255).mem(B+0x2fc,4,link).ticks(2))
    for idx in (-1,-2147483648,3,2147483647):add(Case(f'outer_missing_npc_index{idx}',slot=7,count=5).mem(B+0x178,4,idx).ticks(2))
    add(Case('outer_missing_npc_null_entry',slot=7,count=5).mem(NT+8,8,0).ticks(2))
    add(Case('outer_npc_index0_valid',slot=8,count=5).mem(B+0x178,4,0).ticks(2))
    for flag in (0,1,0x400):add(Case(f'self_filtered_flags_{flag}',slot=8,count=3).mem(N+0x138,4,flag).ticks(2))
    for index in (-1,0):add(Case(f'self_first_owner_npcindex_{index}',slot=8,count=3).mem(P+0x178,4,index).ticks(1))
    add(Case('self_negative_link_passes',slot=8,count=3).mem(P+0x2fc,4,-17).ticks(2))
    for ret in (-1,0,1,37):
        c=Case(f'sender_normal_return_{ret}',slot=7,count=3);c.d['boundaries']={'direct_return':ret};add(c.ticks(3))
    c=Case('slot7_sender_absent_still_drains_filtered_pending',slot=7,count=2).mem(G+0x130b20,8,0).mem(N+0x138,4,0);add(c.ticks(2))
    # Multiple checker identities, shared relation state and optionally shared arena.
    for shared in (False,True):
        c=Case(f'two_checkers_shared_expiry_arena_{shared}',slot=7,count=2)
        c.add_checker('B','R' if shared else 'R2',0x12000000 if shared else 0x13000000,7,3,shared)
        c.d['relation_state']['clock']=100
        c.ticks(1,'A').ticks(1,'B').ticks(10,'A').ticks(10,'B');add(c)
    c=Case('expire_override_even_when_relation_cache_equal',slot=7)
    c.d['relation_state']['clock']=100
    a=bytearray.fromhex(c.d['arenas'][0]['hex']);put(a,128,4,2);put(a,260,4,3);c.d['arenas'][0]['hex']=a.hex();add(c.ticks(11))
    for value in (0,0xffffffff,0x80000000,0x7fffffff):
        c=Case(f'relation_raw_result_{value:08x}',slot=7,count=1)
        c.d['relation_state']['overrides'][0]['value']=value;add(c.ticks(21))
    for expiry,clock in [(0,-1),(-1,-2),(-1,0),(0x7fffffffffffffff,0x7ffffffffffffffe),(-0x8000000000000000,-0x8000000000000000)]:
        c=Case(f'relation_signed_expiry_{expiry}_{clock}',slot=7,count=1)
        c.d['relation_state']['overrides'][0]['expiry']=expiry;c.d['relation_state']['clock']=clock;add(c.ticks(11))
    c=Case('relation_same_record_high_name_missing_and_equal_fields',slot=7,count=5)
    c.d['relation_state']['records']['103']['key_field']=1
    c.d['arenas'][0]['hex']=(entry(b'A',b'A')+entry(b'\x80\xff',b'C')+entry(b'?',b'B')).hex()
    c.cp(0x158,8,0x12000000+3*132);add(c.ticks(11))
    # Independent source bodies still run; boundary faults are explicit NEW probes.
    for slot in (0,7,8):
        c=Case(f'NEW_send_fault_oldslot{slot}','new-boundary-probe',slot=slot,count=2,dirty=True)
        c.d['boundaries']={'aoi_throw':True} if slot==0 else {'direct_throw':True};add(c.ticks(1))
    for count in (6,127,128,255):add(Case(f'count_signed_slot8_{count}','scheduler-only-extension',slot=8,count=count).ticks(1))
    c=Case('NEW_diagnostic_fault_retains_pending','new-boundary-probe',slot=8,count=6);c.d['boundaries']={'diagnostic_throw':True};add(c.ticks(1))
    # Source read tape probes computed from independent source event addresses, not production.
    def probe(id,base,predicate,value=None,fault=None,occurrence=0):
        d=base.finish();d['id']=id;d['class']='read-tape-probe' if fault is None else 'new-boundary-probe'
        ex=run(d);reads=[e for st in ex['steps'] for e in st['events'] if e['event']=='read' and predicate(e)]
        e=reads[occurrence];t={k:e[k] for k in ('read_index','address','width')}
        if value is not None:t['value_hex']=f'{value%(1<<(8*t["width"])):0{2*t["width"]}x}'
        if fault:t['fault']=fault
        d['read_tape']=[t];add(d)
    for slot,index in ((1,2),(2,1),(3,None),(4,0x12),(5,0x3c),(6,None),(9,0x191)):
        addr=N+(0x1814 if slot==3 else 0x1c0+4*index) if slot!=6 else P+0x6820
        base=Case(f'_prefix{slot}',slot=slot,count=0,dirty=True).ticks(1)
        probe(f'NEW_source_fault_slot{slot}',base,lambda e,a=addr:int(e['address'],16)==a,fault='NEW_INJECTED_READ_FAULT')
    # slot5 attributes single-read; all other selected dirty getters do required second reads.
    for slot,addr in [(1,N+0x1800),(2,N+0x1c4),(3,N+0x1814),(4,N+0x208),(6,P+0x6820),(9,N+0x1c0+4*0x191)]:
        probe(f'dirty_second_read_reverts_slot{slot}',Case('_tmp',slot=slot,dirty=True).ticks(1),lambda e,a=addr:int(e['address'],16)==a,value=0,occurrence=1)
    probe('self_second_owner_differs_and_negative_link',Case('_tmp',slot=8,count=3).ticks(1),lambda e:int(e['address'],16)==PT,value=P2,occurrence=1)
    probe('slot7_fresh_sender_before_direct88',Case('_tmp',slot=7,count=3).ticks(1),lambda e:int(e['address'],16)==G+0x130b20,value=S2,occurrence=1)
    probe('slot6_packed_low_high_independent',Case('_tmp',slot=6,dirty=True).cp(0x134,4,0x123456).cp(0x140,4,0x789abc).ticks(1),lambda e:int(e['address'],16)==P+0x6828,value=0xabcd0000,occurrence=2)
    for slot in (0,5,6):
        c=Case(f'NEW_null_owner_prefix_slot{slot}','new-boundary-probe',slot=slot).mem(PT,8,0)
        if slot==0:c.mem(N+0x1c0+4*0x2d,4,1)
        if slot==5:c.mem(N+0x1c0+4*0x92,4,1)
        add(c.ticks(1))
    return cases

def encoded(rows):return b''.join((json.dumps(x,separators=(',',':'),ensure_ascii=True)+'\n').encode() for x in rows)
def write_gzip(path,raw):
    with path.open('wb') as f:
        with gzip.GzipFile(filename='',mode='wb',fileobj=f,compresslevel=9,mtime=0) as z:z.write(raw)
    z=path.read_bytes();return {'path':path.name,'bytes':len(z),'sha256':hashlib.sha256(z).hexdigest(),'raw_bytes':len(raw),'raw_sha256':hashlib.sha256(raw).hexdigest()}

def generate():
    cases=build_cases();expected=[run(c) for c in cases];files=[];index=[]
    for c,e in zip(cases,expected):
        ev=[x for s in e['steps'] for x in s['events']]
        index.append({'id':c['id'],'class':c['class'],'operations':len(c['operations']),'ticks':sum(x['kind']=='tick' for x in c['operations']),
                      'raw_reads':sum(x['event']=='read' for x in ev),'direct88':sum(x['event']=='direct130b20' and x['packet_hex'].startswith('88') for x in ev),
                      'direct34':sum(x['event']=='direct130b20' and x['packet_hex'].startswith('34') for x in ev),'aoi34':sum(x['event']=='aoi64844a' for x in ev),
                      'errors':[x['error'] for x in e['steps'] if x['error']]})
    for group,select in [('source',lambda c:c['class']=='normal-stable'),('instrumentation',lambda c:c['class']!='normal-stable')]:
        ins=[c for c in cases if select(c)];exp=[e for c,e in zip(cases,expected) if select(c)]
        for name,rows in [('inputs',ins),('expected',exp)]:
            r=write_gzip(HERE/f'{group}.{name}.jsonl.gz',encoded(rows));r['rows']=len(rows);files.append(r)
    (HERE/'CASE_INDEX.json').write_text(json.dumps(index,indent=2)+'\n')
    stats={'cases':len(cases),'class_counts':{k:sum(c['class']==k for c in cases) for k in sorted({c['class'] for c in cases})},
           'ticks':sum(x['ticks'] for x in index),'raw_reads':sum(x['raw_reads'] for x in index),
           'direct88':sum(x['direct88'] for x in index),'direct34':sum(x['direct34'] for x in index),'aoi34':sum(x['aoi34'] for x in index),'files':files}
    (HERE/'GENERATION.json').write_text(json.dumps(stats,indent=2)+'\n');print(json.dumps(stats,indent=2))
    return cases,expected
if __name__=='__main__':generate()
