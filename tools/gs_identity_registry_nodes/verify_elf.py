#!/usr/bin/env python3
"""Static normal-path and local read/write witnesses, not native execution/emulation."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PINS_SHA='f697bbe43c8f5ddaba867a28de44eebc46ed81e11cd990dc08d6e6c7c9686c46'
PATTERN=re.compile(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)')
BRANCHES={0x4d873e:True,0x4d86f3:False}
NATIVE_BOUNDARIES={0x1355000:'NEW owned managed allocation replaces native new[] runtime',0x13543c0:'NEW owned managed release replaces native delete[] runtime'}
def require(x,why):
    if not x:raise ValueError(why)

def normal_path(entry,functions,branches=BRANCHES):
    rows={pc:(h,op) for pc,h,op in functions[entry]};pc=entry;path=[]
    for _ in range(150):
        require(pc in rows,'path left function');h,op=rows[pc];path.append([pc,h,op]);mn=op.split()[0];nxt=pc+len(bytes.fromhex(h))
        if mn=='ret':return path
        if mn=='jmp':nxt=int(op.split()[1],16)
        elif mn.startswith('j'):
            require(pc in branches,'unproved conditional');
            if branches[pc]:nxt=int(op.split()[1],16)
        pc=nxt
    raise ValueError('unbounded function path')

def expand(entry,functions):
    paths={};calls=[];external=[]
    def visit(a,depth):
        require(depth<12,'depth bound');path=normal_path(a,functions);paths[hex(a)]=path
        for pc,h,op in path:
            if not op.startswith('call'):continue
            target=int(op.split()[1],16);calls.append([a,pc,target])
            if target in NATIVE_BOUNDARIES:external.append([pc,target,NATIVE_BOUNDARIES[target]])
            else:require(target in functions,'unclosed normal callee');visit(target,depth+1)
    visit(entry,0);return dict(paths=paths,expandedCalls=calls,nativeBoundaries=external)

def prove_local(functions):
    ops={pc:op for rows in functions.values() for pc,h,op in rows}
    checks={
        0x4d86b9:'mov    esi,0x1',0x4d86b4:'mov    edx,0x0',
        0x4d876a:'movabs rax,0x666666666666666',0x4d872c:'cmp    rax,QWORD PTR [rbp-0x10]',
        0x4d8730:'setb   al',0x4d874c:'shl    rax,0x2',0x4d8750:'add    rax,rdx',0x4d8753:'shl    rax,0x3',
        0x4d84a9:'lea    rbx,[rax+0x20]',0x4d86e3:'mov    edi,0x8',
        0x45d142:'mov    rax,QWORD PTR [rbp-0x10]',0x4d86f9:'mov    rdx,QWORD PTR [rdx]',0x4d86fc:'mov    QWORD PTR [rax],rdx',
        0x4d6d95:'lea    rbx,[rax+0x20]',0x4d7e50:'mov    edx,0x1',
        0x4d6b22:'add    rax,0x8',0x4d5bf4:'mov    rax,QWORD PTR [rax+0x10]',
        0x4d6d66:'mov    rax,QWORD PTR [rax+0x18]',0x4d6d78:'mov    rax,QWORD PTR [rax+0x10]',
        0x45d3c6:'setb   al',0x4d6b64:'xor    eax,0x1',
        0x4d791c:'cmp    rax,QWORD PTR [rbp-0x58]',0x4d79b1:'mov    QWORD PTR [rax+0x28],rdx'}
    norm=lambda x:' '.join(x.split())
    for pc,expected in checks.items():require(norm(ops[pc])==norm(expected),f'instruction witness {pc:x}')
    # All allocator/pair destructor leaves are actually no external-memory-write bodies.
    leaves=[0x4d85bc,0x4d8702,0x4d85e8,0x4d7e10]
    for a in leaves:
        for pc,h,op in functions[a]:
            require(not op.startswith('call'),'leaf unexpectedly calls')
            if op.startswith('mov') and '[' in op.split(',')[0]:require('[rbp-' in op.split(',')[0],'leaf external write')
    require(1<=0x666666666666666,'count-one allocator bound');require(((1<<2)+1)<<3==40,'allocation bytes')
    construction=expand(0x4d8482,functions);release=expand(0x4d6d7e,functions)
    require([x[1] for x in construction['nativeBoundaries']]==[0x1355000],'construction boundary order')
    require([x[1] for x in release['nativeBoundaries']]==[0x13543c0],'release boundary order')
    require([x[1] for x in release['expandedCalls'] if x[0]==0x4d6d7e]==[0x4d6da7,0x4d6db6,0x4d6de3,0x4d6df6],'normal destructor order')
    return dict(construction=construction,release=release,allocationBytes=40,copyOffset=32,copyWidth=8,
        sourceUnknownRange=[0,32],nonemptyLinkStateEstablished=False,sourceNoWriteLeaves=leaves,
        allocatorCount=1,allocatorMaxCount=0x666666666666666,nativeUnwindImplemented=False)

def verify_dependencies(root):
    rows=json.loads((ROOT/'docs/gs-foundation/identity-registry-nodes/evidence/source-manifest.json').read_text())['dependencies']
    for x in rows:require(hashlib.sha256((root/x['path']).read_bytes()).hexdigest()==x['sha256'],'Dependency '+x['path'])
    return len(rows)

def build(elf_path,root):
    spec=importlib.util.spec_from_file_location('node_reader',root/'tools/gs_network/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);require(v.PIN==PIN,'reader pin');e=v.Elf(elf_path)
    p=ROOT/'docs/gs-foundation/identity-registry-nodes/evidence/function-pins.json';require(hashlib.sha256(p.read_bytes()).hexdigest()==PINS_SHA,'function pins');pins=json.loads(p.read_text());functions={};spans=[]
    for start,row in pins.items():
        a=int(start,16);end=row['endExclusive'];b=e.read(a,end-a);require(hashlib.sha256(b).hexdigest()==row['sha256'],'function hash')
        output=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={a}',f'--stop-address={end}',str(elf_path)],text=True);rows=[];cursor=a
        for l in output.splitlines():
            m=PATTERN.match(l)
            if not m:continue
            pc=int(m[1],16);h=m[2].replace(' ','');op=m[3].split('#')[0].strip();require(pc==cursor,'decode gap');require(e.read(pc,len(h)//2).hex()==h,'decoder byte mismatch');cursor+=len(h)//2;rows.append([pc,h,op])
        require(cursor==end,'decode incomplete');functions[a]=rows;spans.append(dict(start=a,endExclusive=end,sha256=row['sha256'],instructions=rows))
    local=prove_local(functions)
    plt=e.read(0x44c058,6);require(plt[:2]==b'\xff\x25','PLT form');got=0x44c05e+struct.unpack('<i',plt[2:])[0];r=e.relocations[got]
    require(got==0x1e8eed0 and r['type']==7 and r['address']==0 and r['symbol']=='_ZSt29_Rb_tree_insert_and_rebalancebPSt18_Rb_tree_node_baseS0_RS_','rebalance import')
    require(e.read(0x4d799c,5)==bytes.fromhex('e8b746f7ff'),'rebalance call')
    require(e.read(0x4caaf3,2)==bytes.fromhex('8910'),'caller mapped DWORD store')
    require(e.read(0x4d4d34,4)==bytes.fromhex('4883c004'),'mapped slot adds four to pair')
    require(e.read(0x4d58fb,4)==bytes.fromhex('4883c020'),'iterator dereference adds node pair offset')
    return dict(schemaVersion=1,elfSha256=PIN,functions=spans,localProof=local,
        queryContract=dict(entry=0x4d65dc,loop=0x4d6b28,initialRootGetter=0x4d5be8,initialCandidate='header+8',
            unsignedLessComparator=0x45d3a8,keyAccessChain=[0x4d7ca8,0x4d8596,0x4d78de],
            ifNodeKeyNotLess='candidate=node; node=left at+0x10',ifNodeKeyLess='node=right at+0x18',whenNull='return candidate/header sentinel',implementedInThisSlice=False),
        rebalance=dict(site=0x4d799c,plt=0x44c058,got=got,symbol=r['symbol'],bodyProvided=False,
            countIncrementStoreAfterReturn=0x4d79b1,approvedFutureAdaptation='Explicit NEW owned managed red-black tree standard semantics, not native ABI/body/exception equivalence',implementedInThisSlice=False),
        mappedValueStore=dict(site=0x4caaf3,bytes='8910',nodeOffset=36,width=4,pairOffsetWitness=[0x4d58fb,'4883c020'],mappedOffsetWitness=[0x4d4d34,'4883c004'],registryPublicationEstablished=False),
        repeatedKeyLayers='Existing-node reuse at operator[]/insertion; caller 0x4caaf3 still overwrites mapped index. No registry uniqueness or permanent mapped-value first-wins claim.',
        originalNativeOrLuaExecution=False,worlddbUsed=False)

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'Set GS_ELF');n=verify_dependencies(a.dependency_root);proof=build(a.elf,a.dependency_root);out=ROOT/'docs/gs-foundation/identity-registry-nodes/evidence/node-contract.json'
    if a.write:out.write_text(json.dumps(proof,indent=2)+'\n')
    else:require(json.loads(out.read_text())==proof,'frozen contract mismatch')
    print('PASS 31 body fingerprints; closed normal node storage/copy/release with explicit native allocation boundaries;',n,'dependencies')
