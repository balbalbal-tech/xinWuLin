#!/usr/bin/env python3
"""Independent review-only slot5 source-contract oracle, not production or ELF emulation.

STAGES is manually transcribed from reviewed source instructions, not imported
from CONTRACT.json, a candidate implementation, helper code, or runtime output.
Default CLI emits one compact JSON result. Invalid-source markers are oracle
instrumentation for unmet source preconditions, not an original GS return ABI.
"""
import argparse
import hashlib
import json
from pathlib import Path

# (attribute index or None for owner load, cache offset, cache bits, selector)
STAGES = (
    (0x92,0x106,16,0x42),(0xa2,0x108,16,0x43),(0x3c,0x10c,32,0x44),
    (None,0x114,32,0x47),(0x33,0x110,16,0x48),(0x35,0x118,16,0x4a),
    (0x34,0x11a,16,0x4b),(0xb4,0x11c,16,0x4d),(0xb3,0x11e,16,0x4e),
    (0x1ca,0x120,16,0x82),(0x1cd,0x122,16,0x83),(0x1cb,0x124,16,0x84),
    (0x1ce,0x126,16,0x85),(0x1d0,0x12c,16,0x86),(0x1d2,0x12e,16,0x87),
    (0x10e,0x130,16,0x88),(0x1db,0x128,16,0x89),(0x1dc,0x12a,16,0x8a),
)
COUNT=0x1bc; PENDING=0x1a8; SIZE=0x1c0

def integer(v):return int(v,0) if isinstance(v,str) else int(v)
def u32(v):return integer(v)&0xffffffff
def signed(v,bits):
    v&=(1<<bits)-1
    return v-(1<<bits) if v&(1<<(bits-1)) else v

def base_state(count=0,sentinel=0xa5):
    state=bytearray([sentinel]*SIZE)
    for _,off,bits,_ in STAGES:state[off:off+bits//8]=bytes(bits//8)
    state[COUNT]=count
    return state

class InvalidSourceRead(Exception):pass
class ModelDomainError(Exception):pass

class Oracle:
    def __init__(self, state, inputs):
        self.state=bytearray(state)
        if len(self.state)!=SIZE:raise ValueError('state must be exactly 0x1c0 bytes')
        self.initial=bytes(self.state);self.inputs=inputs;self.events=[];self.attempts=[]
        self.read_positions={};self.stage=0

    def event(self,kind,**data):
        row=dict(kind=kind,stage=self.stage,**data);self.events.append(row);return row

    def read_input(self,name,default=None,bits=32,arguments=()):
        pos=self.read_positions.get(name,0);value=self.inputs.get(name,default)
        if isinstance(value,list):
            if pos>=len(value):value='MISSING_READ'
            else:value=value[pos]
        self.read_positions[name]=pos+1
        if value is None or isinstance(value,str) and value in ('INVALID','MISSING_READ','POISON'):
            self.event('invalid_source_read',source=name,ordinal=pos+1,reason=str(value))
            raise InvalidSourceRead(name)
        value=integer(value)&((1<<bits)-1)
        self.event('source_read',source=name,ordinal=pos+1,bits=bits,value=value,arguments=list(arguments),state_before_sha256=hashlib.sha256(self.state).hexdigest())
        # Controlled reader-boundary test injection only; not runtime concurrency.
        for hook in self.inputs.get('source_hooks',[]):
            if hook['source']==name and hook.get('ordinal',1)==pos+1:
                off=integer(hook['offset']);width=hook['bits'];raw=integer(hook['value'])&((1<<width)-1)
                self.state[off:off+width//8]=raw.to_bytes(width//8,'little')
                self.event('external_test_write',offset=off,bits=width,value=raw)
        return value

    def read_checker(self,off,bits,role):
        value=int.from_bytes(self.state[off:off+bits//8],'little')
        self.event('checker_read',offset=off,bits=bits,value=value,role=role)
        return value

    def write_checker(self,off,bits,value,role):
        value&=(1<<bits)-1
        assert 0<=off and off+bits//8<=SIZE
        self.state[off:off+bits//8]=value.to_bytes(bits//8,'little')
        self.event('checker_write',offset=off,bits=bits,value=value,role=role)

    def resolve_owner(self):
        flag=self.read_input('npc_flag',[0x200,0x200])
        if not flag&0x200:return 0
        flag=self.read_input('npc_flag',[0x200,0x200])
        if not flag&0x200:return 0
        index=signed(self.read_input('npc_owner_index',0),32)
        global_ptr=self.read_input('global_object',0x1000,64)
        if not global_ptr:
            self.event('invalid_source_read',source='global_pool',reason='null global object');raise InvalidSourceRead('global_pool')
        pool=self.read_input('global_pool',0x2000,64,[global_ptr])
        if index<0:return 0
        if not pool:
            self.event('invalid_source_read',source='pool_count',reason='null pool');raise InvalidSourceRead('pool_count')
        count=signed(self.read_input('pool_count',1,32,[pool]),32)
        if count<=index:return 0
        array=self.read_input('pool_array',0x3000,64,[pool])
        if not array:
            self.event('invalid_source_read',source='owner_entry',reason='null array');raise InvalidSourceRead('owner_entry')
        return self.read_input('owner_entry',0x4000,64,[array,index])

    def owner_read(self,owner):
        if not owner:
            self.event('invalid_source_read',source='owner_92a90',reason='null resolved owner');raise InvalidSourceRead('owner_92a90')
        return self.read_input('owner_92a90',0,32,[owner])

    def append_pair(self,selector,value):
        count=signed(self.read_checker(COUNT,8,'pending_type_count'),8)
        self.write_checker(PENDING+count*4,16,selector,'pending_type')
        count=signed(self.read_checker(COUNT,8,'pending_value_count'),8)
        self.write_checker(PENDING+count*4+2,16,value,'pending_value')
        count=self.read_checker(COUNT,8,'increment_count')
        self.write_checker(COUNT,8,count+1,'count')

    def helper(self,selector,value,cache,bits):
        attempt=self.event('helper_attempt',selector=selector,value=value)
        self.attempts.append(attempt.copy())
        count=signed(self.read_checker(COUNT,8,'helper_capacity'),8)
        if count<0:raise ModelDomainError('negative signed count: unsafe source domain, no artificial GS behavior')
        if count>4:
            self.event('helper_return',value=0);return False
        if selector==0x47:
            count=signed(self.read_checker(COUNT,8,'double_capacity'),8)
            if 5-count<=2:
                self.event('helper_return',value=0);return False
            self.append_pair(0x46,value>>16)
            self.write_checker(cache,bits,value,'cache')
            self.append_pair(0x47,value&0xffff)
        else:
            self.write_checker(cache,bits,value,'cache')
            self.append_pair(selector,value)
        self.event('helper_return',value=1);return True

    def run(self):
        stop='finished';failed_stage=None
        try:
            owner=self.resolve_owner()
            for order,(index,cache,bits,selector) in enumerate(STAGES,1):
                self.stage=order
                if index is None:
                    old=self.read_checker(cache,bits,'cache')
                    first=self.owner_read(owner)
                    if old==first:continue
                    value=self.owner_read(owner)
                else:
                    value=self.read_input(f'attribute_{index:x}',0,32,[index])
                    self.event('save_source_local',value=value)
                    old=self.read_checker(cache,bits,'cache')
                    expected=u32(signed(old,16)) if bits==16 else old
                    if expected==value:continue
                    self.event('reuse_source_local',value=value)
                if not self.helper(selector,value,cache,bits):
                    stop='helper_refused';failed_stage=order;break
        except InvalidSourceRead as e:
            stop='invalid_source_precondition';failed_stage=self.stage
        except ModelDomainError as e:
            stop='unsupported_source_domain';failed_stage=self.stage
        return dict(scope='Reference oracle only; no original GS execution/emulation or production test.',stop=stop,stop_stage=failed_stage,
                    initial_checker_hex=self.initial.hex(),final_checker_hex=self.state.hex(),count=self.state[COUNT],
                    pending_pairs=[list(int.from_bytes(self.state[PENDING+i*4+j:PENDING+i*4+j+2],'little') for j in (0,2)) for i in range(5)],
                    events=self.events,helper_attempts=self.attempts,source_read_counts=self.read_positions)


def run_case(case):
    if 'state_hex' in case:state=bytearray.fromhex(case['state_hex'])
    else:state=base_state(case.get('count',0),case.get('sentinel',0xa5))
    for change in case.get('cache_values',[]):
        off=integer(change['offset']);bits=change['bits'];v=integer(change['value'])&((1<<bits)-1)
        state[off:off+bits//8]=v.to_bytes(bits//8,'little')
    return Oracle(state,case.get('inputs',{})).run()

if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('case',type=Path);a=p.parse_args()
    print(json.dumps(run_case(json.loads(a.case.read_text())),indent=2))
