#!/usr/bin/env python3
"""Bounded CFG/address/read-write analysis of selected NPC entry paths, never GS execution."""
import argparse,hashlib,importlib.util,json,os,re,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES={
 0x5aa094:(0x5aa0fa,'4e5eb2f19e121c74dd29442b48b43ef2b0eb270ec6eea91f3ecc4d510dc581fd'),
 0x5aa78e:(0x5aa7a1,'e3b3ce85141bddad57ae0f38ce4b4d3955edc962ee20866773d12e36fbebd3f4'),
 0x5aa8af:(0x5aa8be,'09d608e367833b68efe184cdaaa57a0e3b323c860fcb4f7593069a2934ea7d51'),
 0x5aae9f:(0x5aaea5,'35637b97eeed5864b4db401e232a4e0d2c59b6cd482ce0f2e8bef9fc71d4dc63'),
 0x5aaeb1:(0x5aaeb4,'eb2302891689d892bf7cdaa44f00192673152b12c52f2ebce88a31d0fd52f5ec'),
 0x5aaebb:(0x5aaec5,'a36a2a443e6a0632ec1bde67e210c920196308328b3b5b90399a32ad4f9938c6')}
STOPS={0x5aa0fa:'UnsupportedKind4Body',0x5aa7a1:'UnsupportedKind14Body',0x5aa8be:'UnsupportedPositiveIndexBody'}
RETURNS={0x5aae9f:'SameFrameReturned',0x5aaea2:'Kind11Returned',0x5aaeb1:'NonPositiveIndexReturned'}

def require(x,why):
    if not x:raise ValueError(why)

def analyze(code,stamp,kind,index,frame):
    """Finite symbolic observation propagation over decoded operands; no native memory or CPU."""
    regs={'rdi':('root',0)};stack={};fields={0x18e8:stamp,0x15c:kind,0xc:index};path=[];trace=[];eq=le=None;result=None;written=False;pc=0x5aa094
    aliases={'eax':'rax','edx':'rdx'}
    def reg(s):return regs[aliases.get(s,s)]
    def address(s,nextpc):
        m=re.fullmatch(r'([a-z]+)([+-]0x[0-9a-f]+)?',s);require(m is not None,'unsupported address')
        delta=int(m[2],16) if m[2] else 0
        if m[1]=='rbp':return ('stack',delta)
        if m[1]=='rip':require(nextpc+delta==0x1e8e4c8,'unproved global');return ('got',0)
        base=reg(m[1]);require(isinstance(base,tuple),'unknown base');return (base[0],base[1]+delta)
    def read(s,site,nextpc):
        if re.fullmatch(r'(0x[0-9a-f]+|[0-9]+)',s):return int(s,0)
        if '[' not in s:return reg(s)
        a=address(s[s.index('[')+1:s.index(']')],nextpc)
        if a[0]=='stack':return stack[a[1]]
        if a[0]=='got':require(s.startswith('QWORD'),'global pointer width');return ('global',0)
        require(s.startswith('DWORD'),'observation width')
        if a==('global',0x1c):trace.append([site,'SuppliedStableFrameObservation',0x1c,frame,None]);return frame
        require(a[0]=='root' and a[1] in fields,'unproved root read')
        val=fields[a[1]]
        if val is None:raise UnknownField(site,a[1])
        trace.append([site,'RootRead',a[1],val,None]);return val
    for _ in range(100):
        if pc in STOPS:
            trace.append([pc,'UnsupportedBody',-1,None,None]);return dict(outcome=STOPS[pc],boundaryPc=pc,stampWritten=written,unknownRootOffset=None,trace=trace,path=path)
        if pc in RETURNS:result=RETURNS[pc]
        require(pc in code,'left proved CFG');h,op=code[pc];path.append(pc);nxt=pc+len(bytes.fromhex(h));mn=op.split()[0];ops=[x.strip() for x in op[len(mn):].strip().split(',')]
        try:
            if mn in ['push','pop','leave','nop']:pass
            elif mn=='ret':
                require(result is not None,'unclassified return');trace.append([pc,'SourceReturn',-1,None,None]);return dict(outcome=result,boundaryPc=pc,stampWritten=written,unknownRootOffset=None,trace=trace,path=path)
            elif mn in ['add','sub'] and ops[0]=='rsp':pass
            elif mn=='mov':
                dst,src=ops
                if ops!=['rbp','rsp']:
                    val=read(src,pc,nxt)
                    if '[' not in dst:regs[aliases.get(dst,dst)]=val
                    else:
                        a=address(dst[dst.index('[')+1:dst.index(']')],nxt)
                        if a[0]=='stack':stack[a[1]]=val
                        else:
                            require(a==('root',0x18e8) and pc==0x5aa0ce and dst.startswith('DWORD'),'unproved write')
                            fields[0x18e8]=val;written=True;trace.append([pc,'StampWrite',0x18e8,val,None])
            elif mn in ['cmp','test']:
                a,b=[read(s,pc,nxt) for s in ops];require(isinstance(a,int) and isinstance(b,int),'unproven compare')
                if mn=='test':require(a==b,'unexpected test');eq=a==0;le=a==0 or a>=0x80000000
                else:eq=a==b;le=None
            elif mn in ['je','jne','jle','jmp']:
                target=int(ops[0].split()[0],16)
                if mn=='jmp':take=True
                else:
                    take=eq if mn=='je' else not eq if mn=='jne' else le;require(take is not None,'unknown flags');trace.append([pc,'Branch',-1,None,take])
                if take:nxt=target
            else:raise ValueError('Unclosed instruction '+op)
        except UnknownField as x:
            trace.append([x.site,'UnknownCurrentField',x.offset,None,None]);return dict(outcome='UnknownCurrentField',boundaryPc=x.site,stampWritten=written,unknownRootOffset=x.offset,trace=trace,path=path)
        pc=nxt
    raise ValueError('unbounded path')

class UnknownField(Exception):
    def __init__(self,site,offset):self.site=site;self.offset=offset

def verify_dependencies(root):
    rows=json.loads((ROOT/'docs/gs-foundation/npc-heartbeat-entry/evidence/source-manifest.json').read_text())['dependencies']
    for r in rows:require(hashlib.sha256((root/r['path']).read_bytes()).hexdigest()==r['sha256'],'Dependency '+r['path'])
    return len(rows)

def build(elf_path,root):
    spec=importlib.util.spec_from_file_location('heartbeat_reader',root/'tools/gs_network/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);require(v.PIN==PIN,'Reader pin');e=v.Elf(elf_path)
    relocation=e.relocations[0x1e8e4c8];require(relocation['symbol']=='g_GlobalVariable' and relocation['type']==6 and relocation['addend']==0,'global relocation')
    evidence=[];code={}
    for start,(end,sha) in RANGES.items():
        b=e.read(start,end-start);require(hashlib.sha256(b).hexdigest()==sha,'Byte span hash')
        out=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf_path)],text=True);cursor=start;rows=[]
        for line in out.splitlines():
            m=re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)',line)
            if not m:continue
            pc=int(m[1],16);h=m[2].replace(' ','');op=m[3].split('#')[0].strip();require(pc==cursor,'decode gap');require(e.read(pc,len(h)//2).hex()==h,'decode bytes');cursor+=len(h)//2;rows.append([pc,h,op]);code[pc]=(h,op)
        require(cursor==end,'incomplete range');evidence.append(dict(start=start,endExclusive=end,sha256=sha,codeHex=b.hex(),instructions=rows))
    proof=json.loads((root/'docs/gs-foundation/npc-fresh-construction/evidence/root-contract.json').read_text())['proof']['writes'];fresh={}
    for w in proof:
        val=w['value'];off=w['offset'];n=w['width']
        for target in [0xc,0x15c,0x18e8]:
            for i in range(4):
                if off<=target+i<off+n:
                    j=target+i-off;fresh[target+i]=((val>>(8*j))&255) if isinstance(val,int) else val[1] if val[0]=='fill' else None
    values={hex(o):sum(fresh[o+i]<<(8*i) for i in range(4)) for o in [0xc,0x15c,0x18e8]};require(set(values.values())=={0},'Fresh kind/index/stamp proof')
    cases=[('fresh-frame-zero',0,0,0,0),('fresh-frame-one',0,0,0,1),('unknown-kind-same-frame',5,None,None,5),('unknown-stamp',None,0,0,1),('unknown-kind-after-write',0,None,0,1),('unknown-index-after-write',0,0,None,1),('kind11',0,11,None,1),('kind4',0,4,None,1),('kind14',0,14,None,1),('positive-index',0,0,1,1),('negative-index',0,0,0x80000000,1),('wrapped-frame',0xffffffff,0,0,0),('decreasing-frame',9,0,0,3)]
    witnesses=[dict(name=name,stamp=stamp,kind=kind,index=index,frame=frame,analysis=analyze(code,stamp,kind,index,frame)) for name,stamp,kind,index,frame in cases]
    require(all(len(x['analysis']['trace'])<=14 for x in witnesses),'trace bound')
    return dict(schemaVersion=1,elfSha256=PIN,ranges=evidence,exactEntrySymbols=[s['symbol'] for s in e.symbols if s['address']==0x5aa094],
        globalRelocation=dict(slot=0x1e8e4c8,symbol='g_GlobalVariable',type=6,addend=0),observedGlobalOffset=0x1c,
        freshRootFinalDwords=values,witnesses=witnesses,stopAddresses={hex(k):v for k,v in STOPS.items()},
        scope='Only three proven early returns and precise pending stops; no body/callback execution',
        newStableSnapshotDomain='One caller-supplied uint32 observation represents both source global loads; no real host read or concurrent frame-change equivalence',nativeExecution=False,worlddbUsed=False)

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'Set GS_ELF');n=verify_dependencies(a.dependency_root);proof=build(a.elf,a.dependency_root);path=ROOT/'docs/gs-foundation/npc-heartbeat-entry/evidence/entry-contract.json'
    if a.write:path.write_text(json.dumps(proof,indent=2)+'\n')
    else:require(proof==json.loads(path.read_text()),'Frozen contract mismatch')
    print('PASS: six code spans, three complete early returns, three pending body stops;',n,'dependency checks')
