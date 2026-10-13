#!/usr/bin/env python3
"""Static-derived slot7 behavioral oracle; not original-GS execution or emulation.
Only research/test code. Includes real lookup, evaluator and name-hash formulas.
"""
from copy import deepcopy
from struct import pack
M32=(1<<32)-1
M64=(1<<64)-1
def u32(x):return x&M32
def s32(x):return (x&M32)-(1<<32) if x&(1<<31) else x&M32
def s64(x):return (x&M64)-(1<<64) if x&(1<<63) else x&M64
def cbytes(h):return bytes.fromhex(h).split(b'\0',1)[0]
def name_hash(h):
    value=0
    for i,b in enumerate(cbytes(h)):
        signed_byte=b if b<128 else b-256
        summed=u32(value+signed_byte*(i+1))
        reduced=summed-(0x8000000b if summed>=0x8000000b else 0)
        value=u32(-17*reduced)
    return value^0x12345678
def pair_key(a,b):
    # 0x96a71e compares signed int32. No low-word masking of either addend.
    lo,hi=(a,b) if s32(a)<s32(b) else (b,a)
    return u32((hi<<16)+lo)
def lookup(state,name,trace):
    name=cbytes(name).hex();trace.append(['lookup_name',name])
    found=next((x for x in state['name_index'] if cbytes(x['name']).hex()==name),None)
    if found is None:
        trace.append(['name_not_found',name]);return None
    index=s32(found['index']);trace.append(['read_pool_index',index])
    if index<0:
        trace.append(['pool_negative_index']);return None
    limit=s32(state['pool_limit']);trace.append(['read_pool_limit',limit])
    if index>=limit:
        trace.append(['pool_index_outside']);return None
    result=state['pool'][index];trace.append(['read_pool_item',index,result]);return result
def evaluate(state,left,right,trace):
    trace.append(['evaluate',left,right])
    if left is None or right is None:
        trace.append(['evaluator_null',0]);return 0
    if left==right:
        trace.append(['same_record',4]);return 4
    a=u32(state['records'][left]['key_field']);trace.append(['read_record_key',left,a])
    b=u32(state['records'][right]['key_field']);trace.append(['read_record_key',right,b])
    key=pair_key(a,b);trace.append(['lookup_override',key])
    row=next((x for x in state['overrides'] if u32(x['key'])==key),None)
    if row is not None:
        expiry=s64(row['expiry']);trace.append(['read_expiry',expiry])
        active=expiry==0
        if not active:
            # Machine code dereferences the same expiry again before clock.
            trace.append(['reread_expiry',expiry]);now=s64(state['clock']);trace.append(['read_clock',now])
            active=expiry>now
        if active:
            result=u32(row['value']);trace.append(['read_override_value',result]);return result
        trace.append(['erase_override',key]);state['overrides'].remove(row)
    result=u32(state['records'][left]['default_relation']);trace.append(['read_record_default',left,result]);return result

def run(case):
    state=deepcopy(case['state']);epochs=[]
    for epoch in range(case.get('epochs',1)):
        trace=[];packets=[]
        owner=state['owner'];trace.append(['read_owner_gate',owner is not None])
        if owner is None:
            trace.append(['return_owner_null']);epochs.append({'trace':trace,'packets':packets});continue
        link=s32(owner['link']);trace.append(['read_link_gate',link])
        if link<0:
            trace.append(['return_negative_link']);epochs.append({'trace':trace,'packets':packets});continue
        sender=state['sender_present'];trace.append(['read_sender_gate',sender])
        if not sender:
            trace.append(['return_sender_null']);epochs.append({'trace':trace,'packets':packets});continue
        trace.append(['read_vector_begin',0]);i=0
        while True:
            trace.append(['read_vector_end',len(state['entries'])])
            if i==len(state['entries']):break
            entry=state['entries'][i];cached=u32(entry['cache']);trace.append(['read_cache_gate',i,cached])
            if s32(cached)>=0:
                # Both lookups always occur, including left miss.
                left=lookup(state,entry['left'],trace);right=lookup(state,entry['right'],trace)
                value=evaluate(state,left,right,trace) if left is not None and right is not None else 0
                if value==0:
                    value=1;trace.append(['normalize_to_one'])
                trace.append(['read_cache_compare',i,u32(entry['cache'])])
                if u32(entry['cache'])!=value:
                    entry['cache']=value;trace.append(['write_cache',i,value])
                    trace.append(['write_opcode',136])
                    h1=name_hash(entry['left']);trace.append(['hash_left',i,h1])
                    h2=name_hash(entry['right']);trace.append(['hash_right',i,h2])
                    current=u32(entry['cache']);trace.append(['read_cache_packet',i,current])
                    trace.append(['read_sender_send',state['sender_present']])
                    trace.append(['read_owner_send',state['owner'] is not None])
                    live_link=s32(state['owner']['link']);trace.append(['read_link_send',live_link])
                    packet=pack('<BIII',136,h1,h2,current).hex();packets.append({'link':live_link,'length':13,'packet_hex':packet})
                    trace.append(['send13',i,live_link,packet])
                    # Return value is observed by the harness only. Caller ignores it.
                    trace.append(['sender_normal_return',case.get('send_return',1)])
            i+=1;trace.append(['advance_entry',i])
        trace.append(['return_slot']);epochs.append({'trace':trace,'packets':packets})
    return {'epochs':epochs,'entries_after':state['entries'],'overrides_after':state['overrides'],'pending_after':state['pending'],'slot_after':state['slot']}
