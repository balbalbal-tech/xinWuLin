#!/usr/bin/env python3
"""Input construction only. Source spec may locate read-tape offsets; never production.
No expected state, recipient result, packet or send sequence is serialized as input.
"""
import copy,gzip,json,pathlib
from integration_spec import ROOT,run,hx,old
import build_fixtures as base
H=pathlib.Path(__file__).resolve().parent
B,G,F,N,P,PP,PT,NP,NT,S=base.B,base.G,base.F,base.N,base.P,base.PP,base.PT,base.NP,base.NT,base.S
SET=0x300000000;WA=0x310000000;RA=0x320000000;VP=0x500000000;SP=0x130000000;SPT=0x131000000

class Case(base.Case):
    def world(self,counts=None,neighbors=None,world=0,region=0):
        if counts is None:counts={(r,l):1 for r in range(9) for l in 'ps'}
        if neighbors is None:neighbors=list(range(1,9))
        self.d['aoi_owner']=hx(F);self.rec={}
        for a,w,v in [(0x1e8df68,8,SET),(SET,8,WA),(WA+world*0xc70+0x18,8,RA),(N,8,VP),(VP+0x10,8,0x5d74e8),
            (N+0x74,4,world),(N+0x7c,4,region),(G+0x1307a8,8,SP),(SP,8,SPT),(F+0x2950+0x340,8,0),(P+0x8720c,4,0)]:self.mem(a,w,v)
        for k,n in enumerate(neighbors):self.mem(RA+max(region,0)*0x1f88+0x128+4*k,4,n)
        idx=2
        for r in range(9):
            for li,l in enumerate('ps'):
                nodes=[]
                for i in range(counts.get((r,l),0)):
                    idx+=1;name=f'r{r}.{l}{i}';node=0x9000000000+idx*0x40
                    obj=(0x6000000000 if l=='p' else 0x8000000000)+idx*0x100000
                    npc=0x7000000000+idx*0x2000
                    self.rec[name]={'node':node,'obj':obj,'npc':npc,'index':idx,'kind':l};nodes.append(node)
                    self.mem(node+0x18,4,idx)
                    if l=='p':
                        self.mem(PT+idx*8,8,obj).mem(NT+idx*8,8,npc).mem(obj+0x178,4,idx)
                        self.mem(obj+0x2fc,4,1000+idx).mem(obj+0x8720c,4,0).mem(npc+8,4,0xfedcba98)
                    else:self.mem(SPT+idx*8,8,obj).mem(obj+0x150,4,1000+idx).mem(obj+0x198,4,1)
                head=RA+r*0x1f88+(0xc8 if l=='p' else 0xf8);tail=0xa000000000+(2*r+li)*0x40
                self.mem(tail+8,8,0).mem(head+8,8,nodes[0] if nodes else tail)
                for j,node in enumerate(nodes):self.mem(node+8,8,nodes[j+1] if j+1<len(nodes) else tail)
        for pool in [PP,NP,SP]:self.mem(pool+8,4,idx+1)
        return self
    def mod(self,name,link=None,flag=None,self_npc=False):
        r=self.rec[name];o=r['obj'];p=r['kind']=='p'
        if link is not None:self.mem(o+(0x2fc if p else 0x150),4,link)
        if flag is not None:self.mem(o+(0x8720c if p else 0x198),4,flag)
        if self_npc:self.mem(o+0x178,4,1)
        return self

def all_events(ex):return [e for s in ex['steps'] for e in s['events']]
def tape(d,edits):
    """edits=(address,occurrence,value|None,fault|None), located using source only."""
    ex=run(d);events=all_events(ex);out=[]
    for addr,occ,value,fault in edits:
        e=[x for x in events if x['event']=='read' and int(x['address'],16)==addr][occ]
        q={k:e[k] for k in ['read_index','address','width']}
        if fault:q['fault']=fault
        else:q['value_hex']=f'{value % (1<<(8*q["width"])):0{2*q["width"]}x}'
        out.append(q)
    d['read_tape']=sorted(out,key=lambda x:x['read_index']);return d

def cases():
    out=[]
    def add(c):
        d=c.finish() if isinstance(c,Case) else c
        assert d['id'] not in {x['id'] for x in out};out.append(d);return d
    add(Case('all10_three_cycles_real_aoi',count=0,dirty=True).world().ticks(30))
    c=Case('every_nonzero_slot_routes_pending_to_self',slot=1,count=1).world()
    for slot in range(1,10):
        if slot>1:c.op('checker_patch',patches=[base.patch(0xa0,4,slot),base.patch(0x1bc,1,1)])
        c.ticks(1)
    add(c)
    # Clean caller carries each legal preexisting count unchanged into true encoder/AOI.
    c=Case('slot0_all_five_packet_lengths',count=1).world(counts={(0,'p'):1,(0,'s'):1})
    for n in range(1,6):
        if n>1:c.op('checker_patch',patches=[base.patch(0xa0,4,0),base.patch(0x1bc,1,n)])
        c.ticks(1)
    add(c)
    add(Case('slot7_direct88_then_self34_then_aoi',slot=7,count=3,dirty=True).world().ticks(4))
    c=Case('resets_preserve_same_checker_arena',count=2,dirty=True).world(counts={(0,'p'):2})
    c.ticks(10).op('partial_reset').ticks(10).op('full_reset',owner=hx(B)).ticks(10).op('set_active',count=3).ticks(10);add(c)
    c=Case('two_checkers_share_arena_and_raw_aoi',slot=7,count=2,dirty=True).world(counts={(0,'p'):1,(0,'s'):1})
    c.add_checker('B','R',0x12000000,0,3,True)
    c.ticks(1,'A').ticks(1,'B').ticks(4,'A').ticks(9,'B');add(c)
    c=Case('budget100_filtered_body_prefix_later_heads',count=5).world(counts={(r,l):(7 if l=='p' else 6) for r in range(9) for l in 'ps'})
    c.mod('r0.p0',link=-1).mod('r0.s0',link=-1).mod('r3.p4',flag=4).mod('r7.s1',flag=0);add(c.ticks(1))
    c=Case('aoi_self_identity_and_secondary_gates',count=2).world(counts={(0,'p'):5,(0,'s'):3})
    c.mod('r0.p0',link=-1,self_npc=True).mod('r0.p1',flag=4,self_npc=True)
    c.mod('r0.p2',link=-1).mod('r0.p3',flag=4)
    c.mod('r0.s0',link=-1).mod('r0.s1',flag=0)
    c.d['boundaries']={'direct_return':-1};add(c.ticks(1))
    add(Case('neighbors_repeat_zero_and_negative',count=1).world(neighbors=[1,-1,0,2,-1,1,0,-1]).ticks(1))
    add(Case('empty_lists_and_nonzero_world_offset',count=4).world(counts={},world=2).ticks(1))
    add(Case('aoi_negative_region_still_normal_drain',count=3).world(region=-1).ticks(1))
    add(Case('outer_negative_link_no_aoi',count=5,dirty=True).world().mem(B+0x2fc,4,-1).ticks(1))
    add(Case('outer_missing_npc_no_aoi',count=5,dirty=True).world().mem(B+0x178,4,-1).ticks(1))
    add(Case('self_filtered_never_touches_aoi',slot=8,count=3).world().mem(N+0x138,4,0).ticks(1))
    add(Case('self_negative_link_remains_accepted',slot=9,count=3).world().mem(P+0x2fc,4,-17).ticks(1))
    # Pure read-port instrumentation, not stable-world mutation permission.
    c=Case('capture_sender_then_link_reread_both_lists','read-tape-probe',count=2).world(counts={(0,'p'):2,(0,'s'):1}).ticks(1)
    edits=[(G+0x130b20,i,S+11+i,None) for i in range(3)]
    for name,val in [('r0.p0',-71),('r0.p1',-72),('r0.s0',-73)]:
        r=c.rec[name];edits.append((r['obj']+(0x2fc if r['kind']=='p' else 0x150),1,val,None))
    add(tape(c.finish(),edits))
    c=Case('aoi_ignores_command_and_rereads_function','read-tape-probe',count=1).world(counts={(0,'p'):1}).ticks(1)
    add(tape(c.finish(),[(0x1e8c9e8,1,F+0x10000,None)]))
    c=Case('neighbors_second_index_read_controls_target','read-tape-probe',count=1).world(neighbors=[1,-1,-1,-1,-1,-1,-1,-1]).ticks(1)
    add(tape(c.finish(),[(RA+0x128,1,2,None)]))
    c=Case('NEW_nonnull_modifier_retains_sent_prefix','new-boundary-probe',count=3).world(counts={(0,'p'):3}).ticks(1)
    add(tape(c.finish(),[(F+0x2950+0x340,1,0x64a6a0,None)]))
    c=Case('NEW_changed_global_owner_retains_prefix','new-boundary-probe',count=3).world(counts={(0,'p'):3}).ticks(1)
    add(tape(c.finish(),[(0x1e8c9e8,3,F+0x10000,None)]))
    for target,label in [(0x4b9eaa,'false_kind'),(0x4bcd84,'unproven')]:
        add(Case('NEW_source_virtual_target_'+label,'new-boundary-probe',count=2).world().mem(VP+0x10,8,target).ticks(1))
    c=Case('NEW_sender_throw_after_one_aoi_send','new-boundary-probe',count=4).world(counts={(0,'p'):3}).ticks(1)
    c.d['boundaries']={'direct_throw_at':2};add(c)
    c=Case('NEW_read_fault_after_one_aoi_send','new-boundary-probe',count=4).world(counts={(0,'p'):3}).ticks(1)
    add(tape(c.finish(),[(c.rec['r0.p1']['node']+0x18,0,None,'NEW_INJECTED_READ_FAULT')]))
    c=Case('NEW_slot7_sender_throw_before_advance','new-boundary-probe',slot=7,count=3).world().ticks(1)
    c.d['boundaries']={'direct_throw_at':1};add(c)
    c=Case('NEW_player_pool_null_is_not_skip','new-boundary-probe',count=2).world(counts={(0,'p'):1}).ticks(1)
    c.mem(c.rec['r0.p0']['node']+0x18,4,-1);add(c)
    # One stronger failure after budget0: source MUST still read the neighbor head.
    c=Case('NEW_budget_zero_later_head_fault','new-boundary-probe',count=5).world(counts={(r,l):(7 if l=='p' else 6) for r in range(9) for l in 'ps'}).ticks(1)
    add(tape(c.finish(),[(RA+8*0x1f88+0xc8+8,0,None,'NEW_INJECTED_READ_FAULT')]))
    return out

def write(path,rows):
    with path.open('wb') as f:
        with gzip.GzipFile(filename='',mode='wb',fileobj=f,mtime=0,compresslevel=9) as z:
            for row in rows:z.write((json.dumps(row,separators=(',',':'))+'\n').encode())
    assert path.stat().st_size<=1024*1024

def main():
    data=cases()
    for name,predicate in [('source',lambda x:x['class']=='normal-stable'),('instrumentation',lambda x:x['class']!='normal-stable')]:
        write(H/f'{name}.inputs.jsonl.gz',[x for x in data if predicate(x)])
    print(json.dumps({'input_cases':len(data),'normal':sum(x['class']=='normal-stable' for x in data),'instrumentation':sum(x['class']!='normal-stable' for x in data)}))
if __name__=='__main__':main()
