#!/usr/bin/env python3
"""Independent source-derived composition contract, not production/GS execution.
Reuses pinned source-only slot0/slot1 quantization/slot2..6 stage specifications,
routing model and relation lookup/evaluator/hash. No production module import.
"""
import copy, importlib.util, json, pathlib, struct
HERE=pathlib.Path(__file__).resolve().parent
ROOT=HERE.parent

def load_module(name, relative):
    spec=importlib.util.spec_from_file_location(name,ROOT/relative)
    m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
route=load_module('composition_source_routing','gs-checker-routing-readiness-20261013/spec_oracle.py')
s0=load_module('composition_source_slot0','gs-slot0-readiness-20261013/spec_oracle.py')
slots={n:load_module(f'composition_source_slot{n}',f'gs-slot{n}-readiness-20261013/oracle/oracle_model.py') for n in range(1,7)}
binding=load_module('composition_source_binding','gs-relation-vector-binding-review-20261013/oracle/source_binding_model.py')
s7=load_module('composition_source_slot7','gs-slot7-readiness-20261013/oracle/source_model.py')
HELPERS=json.loads((ROOT/'gs-byte-count-helper-review-20261013/SOURCE_CONTRACT.json').read_text())['mapping']
HELPERS={k:{r[0]:r for r in rows} for k,rows in HELPERS.items()}
RESET=json.loads((ROOT/'gs-slot4-readiness-20261013/oracle/RESET_SPEC.json').read_text())
M32=(1<<32)-1
hx=route.hx

def sx(v,b):
    v&=(1<<b)-1
    return v-(1<<b) if v>>(b-1) else v

def get(b,o,w):return int.from_bytes(b[o:o+w],'little')
def put(b,o,w,v):b[o:o+w]=(v% (1<<(w*8))).to_bytes(w,'little')

class Trace:
    """Observer records are instrumentation, never an input to source semantics."""
    def __init__(self,owner):self.owner=owner
    def append(self,v):self.owner.observe(v)
    def extend(self,items):
        for item in items:self.append(item)

class Slot0View(s0.Spec):
    """Borrow composition checker and raw reader; reuse frozen 18-stage source body.
    Default indexed table is the already-pinned immutable table boundary, so its
    two native pointer/table reads are NOT invented as observable raw callbacks.
    """
    def __init__(self,c,npc):self.c=c;self.npc=npc;self.stages=[];self.rejected=None
    def read(self,obj,kind,off):
        if obj is None:raise route.BoundaryFault('NEW_NULL_OWNER_DEREFERENCE')
        addr=off if obj=='GOT' else obj+off
        value=self.c.read(addr,8 if kind=='ptr' else int(kind[1:])//8)
        return (value or None) if kind=='ptr' else value
    def cache(self,i):return self.c.getc(0x17c+2*i,2)
    def append(self,i,v):
        count=self.c.getc(0x1bc,1)
        if count>4:self.rejected=i;return False
        self.c.putc(0x17c+2*i,2,v)
        self.c.pair(s0.TYPES[i],v)
        return True
    def result(self):return None

class Composition(route.Spec):
    def __init__(self,case):
        self.source=copy.deepcopy(case['relation_state'])
        self.checkers={x['id']:bytearray.fromhex(x['hex']) for x in case['checkers']}
        self.arenas={x['id']:bytearray.fromhex(x['hex']) for x in case['arenas']}
        self.bindings={x['id']:x for x in case['checkers']}
        self.arena_info={x['id']:x for x in case['arenas']}
        for x in self.checkers.values():assert len(x)==448
        first=case['checkers'][0]['id']
        super().__init__({**case,'checker_hex':self.checkers[first].hex()})
        self.c=self.checkers[first];self.current=first;self.step_index=-1
        self.observe_relation=case.get('observe_relation',True)
        self.step_results=[]
        self.internal=[]
    def state(self):
        return {'checkers':{k:v.hex() for k,v in self.checkers.items()},
                'arenas':{k:v.hex() for k,v in self.arenas.items()},
                'relation_state':copy.deepcopy(self.source)}
    def read(self,addr,width):
        begin=len(self.events)
        state=self.state()
        try:return super().read(addr,width)
        finally:
            for e in self.events[begin:]:e['state']=state;e.pop('checker_hex',None)
    def boundary(self,kind,packet,**identity):
        begin=len(self.events);state=self.state()
        try:return super().boundary(kind,packet,**identity)
        finally:
            for e in self.events[begin:]:e['state']=state;e.pop('checker_hex',None)
    def observe(self,values):
        if self.observe_relation:self.events.append({'event':'relation_observe','values':values,'state':self.state()})
    def pair(self,t,v):
        n=self.getc(0x1bc,1);assert 0<=n<5
        self.putc(0x1a8+4*n,2,t);self.putc(0x1aa+4*n,2,v);self.putc(0x1bc,1,n+1)
    def helper(self,name,selector,v):
        n=self.getc(0x1bc,1)
        if n>5:raise route.BoundaryFault('NEW_HELPER_COUNT_GUARD')
        if name=='53326c':
            if selector!=15 or n>1:return False
            self.putc(0xa8,8,v)
            for t,shift in [(10,32),(14,16),(15,0)]:self.pair(t,v>>shift)
            return True
        row=HELPERS[name].get(selector)
        if row is None:return False
        _,off,width,high=row
        if n==5 or high is not None and 5-n<=2:return False
        v &= M32
        if high is not None:self.pair(high,v>>16)
        if width==0:self.putc(off,1,v>>8);self.putc(off+1,1,v)
        else:self.putc(off,width,sx(v,32) if width==8 else v)
        self.pair(selector,v);return True
    def attr(self,npc,index):return self.read(npc+0x1c0+4*index,4)
    def caller_owner(self,npc):return self.whole_owner(npc) if self.read(npc+0x138,4)&0x200 else 0
    def slot1(self,npc):
        owner=self.caller_owner(npc)
        old=self.getc(0xa8,8)
        if old!=self.read(npc+0x1800,8):
            if not self.helper('53326c',15,self.read(npc+0x1800,8)):return
        for off,index,selector in [(0xb0,2,0x13),(0xb4,15,0x17)]:
            old=self.getc(off,4)
            if old!=self.attr(npc,index):
                if not self.helper('531ff6',selector,self.attr(npc,index)):return
        if owner:
            old=self.getc(0xb8,4)
            if old!=self.read(owner+0x87180,4):
                if not self.helper('531ff6',0x1a,self.read(owner+0x87180,4)):return
        q4=slots[1].quantize(self.attr(npc,4));q3=slots[1].quantize(self.attr(npc,3))
        if sx(self.getc(0xbc,1),8)!=q4 or sx(self.getc(0xbd,1),8)!=q3:
            if not self.helper('531ff6',0x1b,((q4<<8)+q3)&M32):return
        for off,index,selector in [(0xbe,23,0x40),(0xc0,68,0x41)]:
            old=sx(self.getc(off,2),16)&M32
            if old!=self.attr(npc,index):
                if not self.helper('531ff6',selector,self.attr(npc,index)):return
    def slot2(self,npc):
        self.caller_owner(npc)
        for index,off,selector in slots[2].STAGES:
            old=self.getc(off,4)
            if old!=self.attr(npc,index):
                if not self.helper('532334',selector,self.attr(npc,index)):return
    def slot3(self,npc):
        self.caller_owner(npc)
        for kind,src,off,selector in slots[3].STAGES:
            width=2 if kind=='direct16' else 4
            addr=npc+(0x1c0+4*src if kind=='attr' else src)
            old=self.getc(off,2)
            if width==4:old=sx(old,16)&M32
            if old!=self.read(addr,width):
                value=self.read(addr,width)
                if width==2:value=sx(value,16)&M32
                if not self.helper('53284a',selector,value):return
    def slot4(self,npc):
        self.caller_owner(npc)
        def value(indexes):
            first=self.attr(npc,indexes[0])
            return ((first<<8)+self.attr(npc,indexes[1]))&M32 if len(indexes)>1 else first
        for indexes,off,selector in slots[4].STAGES:
            old=sx(self.getc(off,2),16)&M32
            if old!=value(indexes):
                if not self.helper('5329b2',selector,value(indexes)):return
    def slot5(self,npc):
        owner=self.caller_owner(npc)
        for index,off,bits,selector in slots[5].STAGES:
            if index is None:
                old=self.getc(off,bits//8)
                if not owner:raise route.BoundaryFault('NEW_NULL_OWNER_DEREFERENCE')
                first=self.read(owner+0x92a90,4)
                if old==first:continue
                v=self.read(owner+0x92a90,4)
            else:
                v=self.attr(npc,index);old=self.getc(off,bits//8)
                if bits==16:old=sx(old,16)&M32
                if old==v:continue
            if not self.helper('532b2e',selector,v):return
    def slot6(self,npc):
        owner=self.caller_owner(npc)
        if not owner:return
        def value(stage,source):
            if source is None:return self.attr(npc,0x18a)
            v=self.read(owner+source,4)
            if stage in (3,5):return v&65535
            if stage in (4,6):return v>>16
            if stage==7:
                n=sx(v,32);q=abs(n)//60
                if n<0:q=-q
                return min(q,32000)&M32
            return v
        for stage,(selector,off,width,src) in enumerate(slots[6].STAGES,1):
            if stage<=2:old=self.getc(off,width);v=value(stage,src)
            else:v=value(stage,src);old=self.getc(off,width)
            if stage in (7,8):old=sx(old,16)&M32
            if old==v:continue
            if stage not in (7,9):v=value(stage,src)
            if not self.helper('532e00',selector,v):return
    def read_sender(self):
        g=self.read(route.GOT_VARIABLE,8)
        return self.read(g+0x130b20,8)
    def slot7(self,npc):
        t=Trace(self);owner=self.getc(0x1a0,8);t.append(['read_owner_gate',owner!=0])
        if not owner:t.append(['return_owner_null']);return
        link=sx(self.read(owner+0x2fc,4),32);t.append(['read_link_gate',link])
        if link<0:t.append(['return_negative_link']);return
        sender=self.read_sender();t.append(['read_sender_gate',sender!=0])
        if sender==0:t.append(['return_sender_null']);return
        info=self.bindings[self.current];arena=self.arenas[info['arena']]
        ai=self.arena_info[info['arena']];begin=self.getc(0x150,8)
        if begin!=int(ai['begin'],16) or self.getc(0x160,8)!=begin+len(arena):raise route.BoundaryFault('NEW_BINDING_HEADER')
        cursor=begin;i=0;t.append(['read_vector_begin',begin])
        while True:
            finish=self.getc(0x158,8)
            if not begin<=finish<=begin+len(arena) or (finish-begin)%132:raise route.BoundaryFault('NEW_BINDING_FINISH')
            t.append(['read_vector_end',finish])
            if cursor==finish:break
            off=i*132;cached=get(arena,off+128,4);t.append(['read_cache_gate',i,cached])
            if sx(cached,32)>=0:
                left=bytes(arena[off:off+64]);right=bytes(arena[off+64:off+128])
                if b'\0' not in left or b'\0' not in right:raise route.BoundaryFault('NEW_MISSING_NAME_NUL')
                a=binding.resolve(self.source,left.split(b'\0')[0],t)
                b=binding.resolve(self.source,right.split(b'\0')[0],t)
                v=binding.evaluate(self.source,a,b,t) if a is not None and b is not None else 0
                if v==0:v=1;t.append(['normalize_to_one'])
                t.append(['read_cache_compare',i,get(arena,off+128,4)])
                if get(arena,off+128,4)!=v:
                    put(arena,off+128,4,v);t.append(['write_cache',i,v]);t.append(['write_opcode',136])
                    h1=s7.name_hash(left.hex());t.append(['hash_left',i,h1])
                    h2=s7.name_hash(right.hex());t.append(['hash_right',i,h2])
                    current=get(arena,off+128,4);t.append(['read_cache_packet',i,current])
                    sender=self.read_sender();t.append(['read_sender_send',sender!=0])
                    owner=self.getc(0x1a0,8);t.append(['read_owner_send',owner!=0])
                    link=sx(self.read(owner+0x2fc,4),32);t.append(['read_link_send',link])
                    packet=bytearray(struct.pack('<BIII',136,h1,h2,current))
                    t.append(['send13',i,link,packet.hex()])
                    self.boundary('direct130b20',packet,sender=hx(sender),link=link)
                    t.append(['sender_normal_return',self.case.get('boundaries',{}).get('direct_return',0)])
            i+=1;cursor+=132;t.append(['advance_entry',i])
        t.append(['return_slot'])
    def tick(self):
        gate=self.outer_gate()
        if gate['outcome']!='Resolved':return gate['outcome']
        npc=int(gate['npc'],16);slot=sx(self.getc(0xa0,4),32)
        if not 0<=slot<=9:raise route.BoundaryFault('NEW_SLOT_GUARD')
        if slot in range(7) and self.getc(0x1bc,1)>5:raise route.BoundaryFault('NEW_HELPER_COUNT_GUARD')
        if slot==0:Slot0View(self,npc).run()
        elif slot!=8:getattr(self,f'slot{slot}')(npc)
        # No source read/body for slot8. Every other arm invokes actual modeled caller.
        newslot=sx(self.getc(0xa0,4),32)+1
        self.putc(0xa0,4,newslot)
        if newslot>9:self.putc(0xa0,4,0)
        count=sx(self.getc(0x1bc,1),8)
        if 1<=count<=5:self.dispatch34(npc,count,'Aoi' if self.getc(0xa0,4)==1 else 'Self')
        remaining=sx(self.getc(0x1bc,1),8)
        if remaining>5:
            e={'event':'excess_pending','signed_count':remaining,'state':self.state()};self.events.append(e)
            if self.case.get('boundaries',{}).get('diagnostic_throw'):e['fault']='NEW_BOUNDARY_THROW';raise route.BoundaryFault('NEW_BOUNDARY_THROW')
        self.putc(0x1bc,1,0);return 'Completed'
    def reset(self,full,owner=None):
        if full:self.putc(0x1a0,8,int(owner,16))
        for r in RESET['full_stores' if full else 'partial_stores']:self.putc(int(r['offset'],16),r['width'],r['value'])
        if full:
            self.putc(0x158,8,self.getc(0x150,8))
            for r in RESET['full_bulk_zero']:
                o=int(r['offset'],16);self.c[o:o+r['size']]=bytes(r['size'])
    def operation(self,op):
        kind=op['kind'];self.current=op.get('checker',self.current);self.c=self.checkers[self.current]
        if kind=='tick':return self.tick()
        if kind=='full_reset':self.reset(True,op['owner']);return None
        if kind=='partial_reset':self.reset(False);return None
        if kind=='indexed_helper':
            i=op['index'];v=int(op['value'],16);n=self.getc(0x1bc,1)
            assert 0<=i<=10 and 0<=n<=5
            if n==5:return 0
            self.putc(0x168+2*i,2,v);self.pair(0x72+i,v);return 1
        if kind=='scalar_helper':return int(self.helper(op['helper'],op['selector'],int(op['value'],16)))
        # Explicit fixture edits occur only BETWEEN ticks, never invented GS actions.
        if kind=='set_active':self.putc(0x158,8,self.getc(0x150,8)+op['count']*132)
        elif kind=='checker_patch':self.patch(op['patches'])
        elif kind=='memory_patch':
            for p in op['patches']:
                a=int(p['address'],16)
                for i,b in enumerate(bytes.fromhex(p['hex'])):self.m[a+i]=b
        elif kind=='set_clock':self.source['clock']=op['value']
        elif kind=='set_default':self.source['records'][op['record']]['default_relation']=op['value']
        else:raise AssertionError(kind)
        return None
    def run(self):
        for i,op in enumerate(self.case['operations']):
            self.step_index=i;start=len(self.events);ret=None;error=None
            try:ret=self.operation(op)
            except route.BoundaryFault as e:error=str(e)
            self.step_results.append({'index':i,'kind':op['kind'],'checker':self.current,'return':ret,'error':error,
                                      'events':copy.deepcopy(self.events[start:]),'after':self.state()})
        assert self.tape_used==[x['read_index'] for x in self.case.get('read_tape',[])], 'unused read tape'
        return {'id':self.case['id'],'steps':self.step_results,'after':self.state()}

def run(case):return Composition(case).run()
