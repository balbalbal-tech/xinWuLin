#!/usr/bin/env python3
"""Source-only raw-memory slot4 specification. Not an ELF/instruction emulator.
No production code or SDK is imported/read. Hand-authored from frozen GS evidence.
The raw-read fixture envelope follows the pre-existing source-only slot2 format.
"""
import copy
import hashlib
import struct
SOURCE_SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
# Source index sequence(s), cache offset, selector; literal source order.
STAGES=[((0x12,),0xf4,0x34),((0x13,),0xf6,0x35),((0x14,),0xf8,0x36),
        ((0x15,),0xfa,0x37),((0x16,),0xfc,0x38),((0x9e,0x9d),0xfe,0x3d),
        ((0x1b,),0x100,0x3e),((0x1a,),0x102,0x3f),((0xe4,),0x104,0x4f)]
def signed32(raw):return raw if raw<0x80000000 else raw-0x100000000
def snapshot(memory):
    raw=bytes(memory)
    return dict(checker_hex=raw.hex(),checker_sha256=hashlib.sha256(raw).hexdigest(),
                count=raw[0x1bc],cache_a8_14c_hex=raw[0xa8:0x14c].hex(),pending_pairs_hex=raw[0x1a8:0x1bc].hex())
def derive(spec):
    memory=bytearray.fromhex(spec['initial_checker_hex'])
    assert len(memory)==448 and 0<=memory[0x1bc]<=5
    # Source has no null guard. Invalid object memory is not modeled as success.
    assert spec['npc_present'] is True, 'Null NPC is outside original normal domain'
    trace=[];used={};streams=copy.deepcopy(spec['streams'])
    def read(port,index=None,argument=None):
        key=f'attr:{index}' if port=='attr' else port
        n=used.get(key,0)
        queue=streams['attrs'][str(index)] if port=='attr' else streams['flags' if port=='flag' else port]
        assert n<len(queue),('Exhausted read stream',key,n)
        response=queue[n];used[key]=n+1
        event=dict(port=port,ordinal=n)
        if index is not None:event['index']=index
        if argument is not None:event['argument_raw64_hex']=f'{argument:016x}'
        field='raw32_hex' if 'raw32_hex' in response else 'raw64_hex'
        value=int(response[field],16)
        assert 0<=value<2**(32 if field=='raw32_hex' else 64)
        event[field]=response[field];event['state_before']=snapshot(memory)
        for m in response.get('mutations',[]):
            off=int(m['checker_offset_hex'],16);raw=bytes.fromhex(m['bytes_hex'])
            assert 0xa8<=off and off+len(raw)<=0x14c
            memory[off:off+len(raw)]=raw
        if response.get('mutations'):event['state_after_injected_mutation']=snapshot(memory)
        trace.append(event);return value
    def source(indexes):
        first=read('attr',index=indexes[0])
        if len(indexes)==1:return first
        # Integer multiplication/modulus expresses the frozen SHL32+LEA32 bytes
        # without borrowing a candidate implementation's operators or casts.
        second=read('attr',index=indexes[1])
        return (first*256+second)%0x100000000
    def append(offset,selector,value):
        n=memory[0x1bc]
        if n>=5:return False
        struct.pack_into('<H',memory,offset,value%65536)
        struct.pack_into('<H',memory,0x1a8+4*n,selector)
        struct.pack_into('<H',memory,0x1aa+4*n,value%65536)
        memory[0x1bc]=n+1
        return True
    if read('flag')&0x200:
        if read('flag')&0x200:
            index=signed32(read('owner_index'))
            global_address=read('global')
            pool=read('pool_pointer',argument=global_address)
            if index>=0 and index<signed32(read('pool_count',argument=pool)):
                array=read('pool_array',argument=pool)
                read('pool_entry',index=index,argument=array)
    stop='completed_nine_stages'
    for ordinal,(indexes,offset,selector) in enumerate(STAGES,1):
        cached=struct.unpack_from('<h',memory,offset)[0]%0x100000000
        comparison=source(indexes)
        if cached!=comparison:
            value=source(indexes)
            if not append(offset,selector,value):
                stop=f'helper_rejected_stage{ordinal}'
                break
    return dict(observable_reads=trace,final_state=snapshot(memory),consumed=used,stop_reason=stop,
                return_contract='void; no expected native return value; stop_reason is diagnostic only')
