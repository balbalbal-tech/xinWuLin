#!/usr/bin/env python3
"""Second expression of source order/state, plus frozen artifact integrity checks.
No SDK/production imports, no execution/emulation of original ELF.
"""
import copy,gzip,hashlib,json,re,struct
from pathlib import Path
from oracle_model import derive
from reset_model import reset,SPEC
ROOT=Path(__file__).resolve().parent

def h(b):return hashlib.sha256(b).hexdigest()
def load(name):
    b=(ROOT/name).read_bytes();assert b,('Empty fixture',name)
    raw=gzip.decompress(b) if name.endswith('.gz') else b
    d=json.loads(raw);assert isinstance(d,dict) and d['scenarios'],('Empty scenarios',name)
    return d

def s32(n):return n if n<2147483648 else n-4294967296

def replay(case):
    spec=case['input'];want=case['expected'];m=bytearray.fromhex(spec['initial_checker_hex']);cursor=0;consumed={};attempts=[];writes=[]
    def snap():return dict(checker_hex=m.hex(),checker_sha256=h(m),count=m[444],cache_a8_14c_hex=m[168:332].hex(),pending_pairs_hex=m[424:444].hex())
    def take(name,index=None,argument=None):
        nonlocal cursor
        assert cursor<len(want['observable_reads']),('Missing expected event',case['id'],name)
        e=want['observable_reads'][cursor];cursor+=1
        assert e['port']==name and e.get('index')==index
        if argument is None:assert 'argument_raw64_hex' not in e
        else:assert e['argument_raw64_hex']==f'{argument:016x}'
        key=name+':'+str(index) if name in ['attr','owner_field'] else name
        n=consumed.get(key,0);assert n==e['ordinal'];consumed[key]=n+1
        stream=spec['streams']['attrs' if name=='attr' else 'owner_fields'][str(index)] if name in ['attr','owner_field'] else spec['streams']['flags' if name=='flag' else name]
        assert n<len(stream);v=stream[n];field='raw32_hex' if 'raw32_hex' in v else 'raw64_hex'
        assert e[field]==v[field] and e['state_before']==snap()
        for x in v.get('mutations',[]):
            at=int(x['checker_offset_hex'],16);b=bytes.fromhex(x['bytes_hex']);m[at:at+len(b)]=b
        if v.get('mutations'):assert e['state_after_injected_mutation']==snap()
        else:assert 'state_after_injected_mutation' not in e
        return int(v[field],16)
    owner=0
    if take('flag')&512:
        if take('flag')&512:
            idx=s32(take('owner_index'));glob=take('global');pool=take('pool_pointer',argument=glob)
            if idx>=0:
                count=s32(take('pool_count',argument=pool))
                if count>idx:
                    array=take('pool_array',argument=pool);owner=take('pool_entry',index=idx,argument=array)
    stop='owner_null_skips_all_nine'
    if owner:
        stop='completed_nine_stages'
        # Separate declarations, use raw arithmetic and serialized primitive writes.
        descriptors=[(28,308,4,26656,'all'),(96,320,4,553356,'all'),(89,312,2,26664,'low'),(90,314,2,26664,'high'),(91,316,2,26668,'low'),(92,318,2,26668,'high'),(97,324,2,553368,'divide'),(105,326,2,936,'all'),(112,328,4,None,'all')]
        def src(off,mode):
            x=take('attr',394,int(spec['npc_handle_raw64_hex'],16)) if off is None else take('owner_field',off,owner)
            if mode=='low':return x&65535
            if mode=='high':return x>>16
            if mode=='divide':
                n=s32(x);hi=(n*(-2004318071))//4294967296;q=((hi+n)//32)-(n//2147483648)
                return (32000 if q>32000 else q)&0xffffffff
            return x
        def cached(off,width,stage):
            n=int.from_bytes(m[off:off+width],'little')
            if stage in (7,8) and n>=32768:n-=65536
            return n&0xffffffff
        def store(stage,kind,off,width,value):
            b=(value&((1<<(8*width))-1)).to_bytes(width,'little');m[off:off+width]=b
            writes.append(dict(stage=stage,kind=kind,offset_hex=hex(off),bytes_hex=b.hex()))
        for stage,(selector,offset,width,field,mode) in enumerate(descriptors,1):
            if stage in (1,2):old=cached(offset,width,stage);new=src(field,mode)
            else:new=src(field,mode);old=cached(offset,width,stage)
            if new==old:continue
            if stage in (1,2,3,4,5,6,8):new=src(field,mode)
            count=m[444];before=count;allowed=count in ({0,1,2} if stage in (1,2) else {0,1,2,3,4})
            if allowed:
                ops=[]
                if stage in (1,2):ops.extend([('type',424+count*4,2,29 if stage==1 else 95),('value',426+count*4,2,new>>16),('count',444,1,count+1)]);count+=int(stage in (1,2))
                ops.extend([('cache',offset,width,new),('type',424+count*4,2,selector),('value',426+count*4,2,new),('count',444,1,count+1)])
                for kind,off,w,v in ops:store(stage,kind,off,w,v)
            attempts.append(dict(stage=stage,selector_hex=hex(selector),value_raw32_hex=f'{new:08x}',count_before=before,count_after=m[444],accepted=allowed))
            if not allowed:stop=f'helper_rejected_stage{stage}';break
    assert cursor==len(want['observable_reads']) and consumed==want['consumed']
    assert attempts==want['helper_attempts'] and writes==want['helper_writes']
    assert snap()==want['final_state'] and stop==want['stop_reason']
    assert derive(spec)==want,case['id']

def check_resets():
    # Bind every copied full/partial primitive store to current frozen ASM text.
    for which in ['full','partial']:
        asm=(ROOT.parent/'asm'/(which+'_reset.asm')).read_text()
        for s in SPEC[which+'_stores']:
            line=next(x for x in asm.splitlines() if x.lstrip().startswith(s['site'][2:]+':'))
            width={1:'BYTE',2:'WORD',4:'DWORD',8:'QWORD'}[s['width']]
            assert f'mov    {width} PTR [rax+{s["offset"]}],0x{s["value"]:x}' in line,(s,line)
    assert {x['offset']:x['value'] for x in SPEC['full_stores'] if x['offset'] in ('0x134','0x138','0x13a','0x13c','0x13e','0x140','0x144','0x146','0x148')}=={'0x134':0,'0x138':0,'0x13a':0,'0x13c':0,'0x13e':0,'0x140':0,'0x144':0,'0x146':2,'0x148':0}
    assert not any(0x134<=int(x['offset'],16)<0x14c for x in SPEC['partial_stores'])

def main():
    count=0
    full=load('source_scenarios.json.gz');inputs=load('source_inputs.json.gz')
    assert [{k:v for k,v in c.items() if k!='expected'} for c in full['scenarios']]==inputs['scenarios']
    for c in full['scenarios']:replay(c);count+=1
    for c in load('linked_scenarios.json.gz')['scenarios']:
        replay(c['first']);replay(c['second']);count+=2
        m=bytearray.fromhex(c['first']['expected']['final_state']['checker_hex']);m[444]=0
        assert m.hex()==c['second']['input']['initial_checker_hex']
    chains=load('chained_scenarios.json.gz')['scenarios']
    for chain in chains:
        previous=None
        for c in chain['calls']:
            if previous:
                m=bytearray.fromhex(previous);m[444]=0;assert m.hex()==c['input']['initial_checker_hex']
            replay(c);count+=1;previous=c['expected']['final_state']['checker_hex']
        assert [c['expected']['final_state']['count'] for c in chain['calls']]==[5,5,1,0]
    check_resets();resets=load('reset_scenarios.json.gz')['scenarios']
    for c in resets:
        replay(c['first']);replay(c['second']);count+=2
        b=c['between_calls'];actual=reset(c['first']['expected']['final_state']['checker_hex'],b['operation'],int(b['opaque_owner_raw64_hex'],16))
        assert actual==b['expected_state']['checker_hex']==c['second']['input']['initial_checker_hex']
    # Gzip decode and nonempty-scene checks are mandatory, no empty fallback.
    for invalid in [b'',b'not gzip',gzip.compress(b''),gzip.compress(b'{"scenarios":[]}'),gzip.compress(b'{"scenarios":[]}')[:-4]]:
        try:
            d=json.loads(gzip.decompress(invalid));assert d['scenarios']
        except (AssertionError,EOFError,OSError,ValueError):pass
        else:raise AssertionError('Invalid gzip unexpectedly accepted')
    manifest=ROOT/'ORACLE_MANIFEST.json'
    if manifest.exists():
        for row in json.loads(manifest.read_text())['files']:
            b=(ROOT/row['path']).read_bytes();assert len(b)==row['bytes'] and h(b)==row['sha256'],row['path']
            if row['path'].endswith('.gz'):
                raw=gzip.decompress(b);assert len(raw)==row['uncompressed_bytes'] and h(raw)==row['uncompressed_sha256']
    print(json.dumps(dict(result='PASS',scope='Independent event replay, source-model regeneration, reset ASM primitive stores and compressed/uncompressed integrity; no candidate production or GS execution',standalone=len(full['scenarios']),linked_two_calls=67,four_call_chains=1,reset_two_calls=len(resets),caller_invocations=count,manifest_checked=manifest.exists()),indent=2))
if __name__=='__main__':main()
