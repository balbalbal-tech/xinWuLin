"""Independent slot6 raw-memory specification from original source, no production.
This is a hand-written contract model, not an ELF runner/instruction emulator.
"""
import copy,hashlib,struct
SOURCE_SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
# selector, cache offset, cache bytes, owner source offset (None means NPC18a)
STAGES=[(0x1c,0x134,4,0x6820),(0x60,0x140,4,0x8718c),(0x59,0x138,2,0x6828),(0x5a,0x13a,2,0x6828),(0x5b,0x13c,2,0x682c),(0x5c,0x13e,2,0x682c),(0x61,0x144,2,0x87198),(0x69,0x146,2,0x3a8),(0x70,0x148,4,None)]
def signed(v,bits=32):return v-(1<<bits) if v&(1<<(bits-1)) else v
def snapshot(m):
    raw=bytes(m)
    return dict(checker_hex=raw.hex(),checker_sha256=hashlib.sha256(raw).hexdigest(),count=m[0x1bc],cache_a8_14c_hex=raw[0xa8:0x14c].hex(),pending_pairs_hex=raw[0x1a8:0x1bc].hex())
def derive(spec):
    m=bytearray.fromhex(spec['initial_checker_hex']);assert len(m)==448 and m[0x1bc]<=5 and spec['npc_present']
    streams=copy.deepcopy(spec['streams']);used={};trace=[];attempts=[];writes=[]
    def read(port,index=None,argument=None):
        key=f'{port}:{index}' if port in ('attr','owner_field') else port
        queue=streams['attrs' if port=='attr' else 'owner_fields'][str(index)] if port in ('attr','owner_field') else streams['flags' if port=='flag' else port]
        n=used.get(key,0);assert n<len(queue),('Unexpected read',key,n);r=queue[n];used[key]=n+1
        field='raw32_hex' if 'raw32_hex' in r else 'raw64_hex';v=int(r[field],16)
        e=dict(port=port,ordinal=n,**{field:r[field]},state_before=snapshot(m))
        if index is not None:e['index']=index
        if argument is not None:e['argument_raw64_hex']=f'{argument:016x}'
        for mutation in r.get('mutations',[]):
            off=int(mutation['checker_offset_hex'],16);raw=bytes.fromhex(mutation['bytes_hex']);assert 0xa8<=off and off+len(raw)<=0x14c
            m[off:off+len(raw)]=raw
        if r.get('mutations'):e['state_after_injected_mutation']=snapshot(m)
        trace.append(e);return v
    def output(stop):
        return dict(observable_reads=trace,helper_attempts=attempts,helper_writes=writes,final_state=snapshot(m),consumed=used,stop_reason=stop,return_contract='No native return-value assertion; diagnostic only')
    owner=0
    if read('flag')&0x200 and read('flag')&0x200:
        idx=signed(read('owner_index'));g=read('global');pool=read('pool_pointer',argument=g)
        if idx>=0 and idx<signed(read('pool_count',argument=pool)):
            arr=read('pool_array',argument=pool);owner=read('pool_entry',index=idx,argument=arr)
    if not owner:return output('owner_null_skips_all_nine')
    def value(stage,source):
        if source is None:return read('attr',0x18a,argument=int(spec['npc_handle_raw64_hex'],16))
        raw=read('owner_field',source,argument=owner)
        if stage in (3,5):return raw%65536
        if stage in (4,6):return raw//65536
        if stage==7:
            n=signed(raw);q=abs(n)//60
            if n<0:q=-q
            return min(q,32000)%0x100000000
        return raw
    def cache(stage,off,width):
        v=int.from_bytes(m[off:off+width],'little')
        return signed(v,16)%0x100000000 if stage in (7,8) else v
    def write(stage,off,width,v,kind):
        raw=(v%2**(width*8)).to_bytes(width,'little');m[off:off+width]=raw
        writes.append(dict(stage=stage,kind=kind,offset_hex=hex(off),bytes_hex=raw.hex()))
    def pair(stage,type_,v):
        count=m[0x1bc];write(stage,0x1a8+4*count,2,type_,'type');write(stage,0x1aa+4*count,2,v,'value');write(stage,0x1bc,1,count+1,'count')
    for stage,(sel,off,width,src) in enumerate(STAGES,1):
        if stage<=2:old=cache(stage,off,width);v=value(stage,src)
        else:v=value(stage,src);old=cache(stage,off,width)
        if old==v:continue
        if stage not in (7,9):v=value(stage,src)
        before=m[0x1bc];accepted=before<(3 if stage<=2 else 5)
        if accepted:
            if stage<=2:pair(stage,0x1d if stage==1 else 0x5f,v//65536)
            write(stage,off,width,v,'cache')
            pair(stage,sel,v%65536)
        attempts.append(dict(stage=stage,selector_hex=hex(sel),value_raw32_hex=f'{v:08x}',count_before=before,count_after=m[0x1bc],accepted=accepted))
        if not accepted:return output(f'helper_rejected_stage{stage}')
    return output('completed_nine_stages')
