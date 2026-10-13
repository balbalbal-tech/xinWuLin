#!/usr/bin/env python3
"""Independent raw-memory slot2 specification, not an ELF/instruction emulator.

Hand-authored from the frozen source analysis before reading slot2 production.
Imports no production code, framework, SDK or runtime helper implementation.
"""
import copy
import hashlib
import struct

SOURCE_SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
# Caller order from source; tuple = (source index, cache offset, append selector).
STAGES = [(1,0xc4,0x11),(14,0xc8,0x15),(16,0xcc,0x18),(17,0xd0,0x19),
          (31,0xd4,0x25),(30,0xd8,0x27),(33,0xdc,0x29),(32,0xe0,0x2b)]

def signed32(v):
    return v-(1<<32) if v & (1<<31) else v

def snapshot(memory):
    raw = bytes(memory)
    return {'checker_hex':raw.hex(), 'checker_sha256':hashlib.sha256(raw).hexdigest(),
            'count':raw[0x1bc], 'cache_a8_14c_hex':raw[0xa8:0x14c].hex(),
            'pending_pairs_hex':raw[0x1a8:0x1bc].hex()}

def derive(spec):
    memory = bytearray.fromhex(spec['initial_checker_hex'])
    assert len(memory)==448 and 0<=memory[0x1bc]<=5
    trace, used = [], {}
    streams = copy.deepcopy(spec['streams'])

    def read(port, index=None, argument=None):
        key = f'attr:{index}' if port=='attr' else port
        ordinal = used.get(key,0)
        queue = streams['attrs'][str(index)] if port=='attr' else streams[{'flag':'flags'}.get(port,port)]
        if ordinal >= len(queue):
            raise AssertionError(('Input queue exhausted',key,ordinal))
        response = queue[ordinal]
        used[key] = ordinal+1
        event = {'port':port,'ordinal':ordinal}
        if index is not None:
            event['index'] = index
        if argument is not None:
            event['argument_raw64_hex'] = f'{argument:016x}'
        field = 'raw32_hex' if 'raw32_hex' in response else 'raw64_hex'
        event[field] = response[field]
        event['state_before'] = snapshot(memory)
        for mutation in response.get('mutations',[]):
            offset = int(mutation['checker_offset_hex'],16)
            raw = bytes.fromhex(mutation['bytes_hex'])
            # Injection is restricted to the candidate's actual cache view.
            assert 0xa8<=offset and offset+len(raw)<=0x14c
            memory[offset:offset+len(raw)] = raw
        if response.get('mutations'):
            event['state_after_injected_mutation'] = snapshot(memory)
        trace.append(event)
        return int(response[field],16)

    def append(selector, offset, value):
        count=memory[0x1bc]
        dual=selector not in (0x18,0x19)
        if count>4 or (dual and 5-count<=2):
            return False
        if dual:
            struct.pack_into('<HH',memory,0x1a8+4*count,selector-1,value>>16)
            count+=1
            memory[0x1bc]=count
        struct.pack_into('<I',memory,offset,value)
        struct.pack_into('<HH',memory,0x1a8+4*count,selector,value&0xffff)
        memory[0x1bc]=count+1
        return True

    stop='null_npc'
    if spec['npc_present']:
        if read('flag') & 0x200:
            if read('flag') & 0x200:
                index=signed32(read('owner_index'))
                global_address=read('global')
                pool=read('pool_pointer',argument=global_address)
                if index>=0 and index<signed32(read('pool_count',argument=pool)):
                    array=read('pool_array',argument=pool)
                    read('pool_entry',index=index,argument=array)
        stop='completed_eight_stages'
        for ordinal,(index,offset,selector) in enumerate(STAGES,1):
            cached=struct.unpack_from('<I',memory,offset)[0]
            comparison=read('attr',index=index)
            if cached!=comparison:
                value=read('attr',index=index)
                success=append(selector,offset,value)
                if not success:
                    stop=f'helper_rejected_stage{ordinal}'
                    break
    return {'observable_reads':trace,'final_state':snapshot(memory),'consumed':used,
            'stop_reason':stop,
            'return_contract':'void; no expected native return value; stop_reason is diagnostic only'}
