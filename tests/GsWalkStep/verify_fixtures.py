"""Independent arithmetic checks and tamper-negative tests, no candidate dependency."""
import copy, hashlib, json, math, pathlib, shutil, struct, tempfile
from verify_evidence import verify, require, ROOT
FIXTURE_SHA='b46e68db6be2607b15144ddc0f34a48cb2e3c8743b10e722bf3347ca9697093c'
def unique(pairs):
    d={}
    for k,v in pairs:
        require(k not in d,'Duplicate key '+k);d[k]=v
    return d
def verify_fixture(raw):
    require(hashlib.sha256(raw).hexdigest()==FIXTURE_SHA,'Fixture digest mismatch')
    f=json.loads(raw,object_pairs_hook=unique)
    require(set(f)=={'schema','oracle','sourceElfSha256','tables','directions','speeds','near','boundaries','context','partial'},'Exact top fields')
    require(f['schema']=='gs-walk-step-literal-v1','Schema')
    require(len(f['directions'])==11 and len(f['speeds'])==7 and len(f['boundaries'])==5 and len(f['context'])==3 and len(f['near'])==4,'Exact case count')
    t=json.loads((ROOT/'evidence/DIRECTION_TABLES.json').read_text());require(f['tables']=={k:t[k] for k in ('X','Y')},'All128 table literals')
    for c in f['directions']:
        require(set(c)=={'name','delta','distance','q','direction','table'},'Direction field membership')
        dx,dy=c['delta'];sq=dx*dx+dy*dy
        require(0<sq<2**24,'Finite square domain')
        d=int(math.sqrt(struct.unpack('<f',struct.pack('<f',sq))[0]));q=(abs(dy)*1024//d)*(1 if dy>=0 else -1)
        require((d,q)==(c['distance'],c['q']),'Float32/sqrt/idiv arithmetic')
        # Independent nearest-table search with stable smallest-index tie.
        i=min(range(33),key=lambda k:(abs(t['Y'][k]-q),k));direction=64-i if dx>=0 and i else i
        require(direction==c['direction'] and [t['X'][direction],t['Y'][direction]]==c['table'],'Literal direction')
    for c in f['speeds']:
        require(set(c)=={'speed','substeps'},'Speed fields');s=c['speed'];s=31 if s>32 else s
        require(c['substeps']==[31]*(s//31)+([s%31] if s%31 else []),'Literal speed split')
    for c in f['boundaries']:
        require(set(c)=={'name','cell','offset','delta','probeCell','probeOffset','commitCell','commitOffset'},'Boundary fields')
        for prefix,inclusive in [('probe',True),('commit',False)]:
            cells=c['cell'][:];offsets=[a+b for a,b in zip(c['offset'],c['delta'])]
            for axis in (0,1):
                if offsets[axis]<0: cells[axis]-=1;offsets[axis]+=32768
                elif offsets[axis]>=32768 if inclusive else offsets[axis]>32768:cells[axis]+=1;offsets[axis]-=32768
            require((cells,offsets)==(c[prefix+'Cell'],c[prefix+'Offset']),'Different strictness '+c['name'])
    p=f['partial'];require(p['nativePosition']==[95,64] and (95-80)**2<256 and p['sourceReturns']==[1,0],'Retained successful prefix')
    # Outside supported bound: integer sqrt is demonstrably not general source math.
    sq=4098**2-1;require(math.isqrt(sq)==4097 and int(math.sqrt(struct.unpack('<f',struct.pack('<f',sq))[0]))==4098,'Float32 adversarial guard')
    return f

def rejected(call):
    try: call()
    except (ValueError,KeyError,StopIteration): return
    raise ValueError('Tampered input incorrectly accepted')
if __name__=='__main__':
    verify();raw=(ROOT/'fixtures.json').read_bytes();f=verify_fixture(raw)
    for mutation in ('field','case','expected','duplicate','table'):
        m=copy.deepcopy(f)
        if mutation=='field':m['unexpected']=1
        if mutation=='case':m['speeds'].pop()
        if mutation=='expected':m['partial']['nativePosition'][0]=80
        if mutation=='duplicate':m['directions'].append(m['directions'][0])
        if mutation=='table':m['tables']['X'][56]=725
        rejected(lambda:verify_fixture(json.dumps(m).encode()))
    with tempfile.TemporaryDirectory(prefix='gs-step-evidence-negative-') as tmp:
        r=pathlib.Path(tmp);shutil.copytree(ROOT/'evidence',r/'evidence');shutil.copy(ROOT/'evidence-pins.json',r)
        p=r/'evidence/asm/5ffd94.asm';p.write_bytes(p.read_bytes().replace(b'7e 31',b'7c 31',1));rejected(lambda:verify(r))
    print('PASS independent arithmetic, exact fixture membership, 5 fixture tamper negatives and ASM tamper negative')
