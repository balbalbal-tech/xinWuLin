#!/usr/bin/env python3
"""Independent source-only byte specification. Not GS execution or instruction emulation.

Written before reading slot3 production. Port callbacks are NEW test abstractions,
not native GS calls. Cache/helper internal labels are not observable_reads.
"""
import copy
import hashlib
import struct

SOURCE_SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
# Source tuple: port, NPC offset or attribute index, cache offset, selector.
STAGES=[('direct32',0x1814,0xe4,0x2f),('direct16',0x1818,0xe6,0x30),
        ('direct32',0x181c,0xe8,0x31),('direct16',0x1820,0xea,0x32),
        ('direct16',0x1822,0xec,0x33),('attr',0x2a,0xee,0x39),
        ('attr',0x30,0xf0,0x3a),('attr',0x90,0xf2,0x3b)]

def s32(raw): return raw-0x100000000 if raw&0x80000000 else raw

def sx16(raw): return (raw-0x10000 if raw&0x8000 else raw)&0xffffffff

def snapshot(memory):
    raw=bytes(memory)
    return {'checker_hex':raw.hex(),'checker_sha256':hashlib.sha256(raw).hexdigest(),
            'count':raw[0x1bc],'cache_a8_14c_hex':raw[0xa8:0x14c].hex(),
            'pending_pairs_hex':raw[0x1a8:0x1bc].hex()}

def derive(spec):
    memory=bytearray.fromhex(spec['initial_checker_hex'])
    assert len(memory)==448 and memory[0x1bc] in range(6)
    streams=copy.deepcopy(spec['streams']); trace=[]; used={}

    def read(port, key=None, argument=None):
        indexed=port in ('attr','direct16','direct32')
        consumed=f'{port}:{key}' if indexed else port
        ordinal=used.get(consumed,0)
        queue=streams[('attrs' if port=='attr' else port)][str(key)] if indexed else streams['flags' if port=='flag' else port]
        assert ordinal<len(queue),('Input queue exhausted',consumed,ordinal)
        response=queue[ordinal]; used[consumed]=ordinal+1
        event={'port':port,'ordinal':ordinal}
        if port in ('attr','pool_entry'): event['index']=key
        if port in ('direct16','direct32'): event['offset']=key
        if argument is not None: event['argument_raw64_hex']=f'{argument:016x}'
        field=next(f for f in ('raw16_hex','raw32_hex','raw64_hex') if f in response)
        expected_field='raw16_hex' if port=='direct16' else 'raw32_hex' if port in ('flag','owner_index','pool_count','direct32','attr') else 'raw64_hex'
        assert field==expected_field
        event[field]=response[field]; event['state_before']=snapshot(memory)
        for mutation in response.get('mutations',[]):
            offset=int(mutation['checker_offset_hex'],16); raw=bytes.fromhex(mutation['bytes_hex'])
            assert 0xa8<=offset and offset+len(raw)<=0x14c
            memory[offset:offset+len(raw)]=raw
        if response.get('mutations'): event['state_after_injected_mutation']=snapshot(memory)
        trace.append(event)
        return int(response[field],16)

    def append(cache,selector,value):
        count=memory[0x1bc]
        if count>4: return False
        struct.pack_into('<H',memory,cache,value&0xffff)
        struct.pack_into('<H',memory,0x1a8+4*count,selector)
        struct.pack_into('<H',memory,0x1aa+4*count,value&0xffff)
        memory[0x1bc]=count+1
        return True

    stop='null_npc'
    if spec['npc_present']:
        if read('flag')&0x200:
            if read('flag')&0x200:
                index=s32(read('owner_index'))
                global_address=read('global')
                pool=read('pool_pointer',argument=global_address)
                if index>=0 and index<s32(read('pool_count',argument=pool)):
                    array=read('pool_array',argument=pool)
                    read('pool_entry',key=index,argument=array)
        stop='completed_eight_stages'
        for ordinal,(port,key,cache,selector) in enumerate(STAGES,1):
            cached=struct.unpack_from('<H',memory,cache)[0]
            if port!='direct16': cached=sx16(cached)
            comparison=read(port,key=key)
            if cached!=comparison:
                value=read(port,key=key)
                if port=='direct16': value=sx16(value)
                if not append(cache,selector,value):
                    stop=f'helper_rejected_stage{ordinal}'
                    break
    return {'observable_reads':trace,'final_state':snapshot(memory),'consumed':used,
            'stop_reason':stop,'return_contract':'void; stop_reason is an oracle diagnostic, not a native return or callback'}
