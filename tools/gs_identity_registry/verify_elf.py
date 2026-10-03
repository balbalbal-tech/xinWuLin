#!/usr/bin/env python3
"""Instruction decoding and finite symbolic constructor writes only. Never native execution."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PINS_SHA='e4f2477fb8616ecc2c862ecea0b868eb035d95b1df659d7ccf519e648a338aad'
PATTERN=re.compile(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)')
CTOR={0x4d4e8a,0x4d5b4a,0x4d6cc4,0x4d7d5e,0x4d85b2,0x4d7d78}
def require(b,why):
    if not b:raise ValueError(why)
def normal_constructor_writes(functions):
    writes=[];calls=[]
    def visit(entry,this,depth):
        require(depth<8 and entry in CTOR,'unclosed constructor callee')
        regs={'rdi':this};stack={};rows={a:(h,op)for a,h,op in functions[entry]};pc=entry
        def value(s):
            if s.startswith('0x')or s.isdecimal():return int(s,0)
            if s in regs:return regs[s]
            if s.startswith('QWORD PTR [rbp-'):return stack.get(s[10:],None)
            raise ValueError('unknown symbolic source '+s)
        for _ in range(100):
            require(pc in rows,'constructor left body');h,raw=rows[pc];op=' '.join(raw.split());parts=op.split(' ',1);mn=parts[0];args=parts[1]if len(parts)>1 else'';nxt=pc+len(h)//2
            if mn=='ret':return
            if mn=='jmp':nxt=int(args.split()[0],16)
            elif mn=='call':
                callee=int(args.split()[0],16);calls.append([entry,pc,callee]);visit(callee,regs.get('rdi'),depth+1)
                for r in ['rax','rdx','rdi','rsi','rcx']:regs.pop(r,None)
            elif mn in ['push','pop','leave','nop']or(mn in ['sub','add']and args.startswith('rsp,')):pass
            elif mn=='mov':
                dst,src=args.split(',')
                if dst=='rbp'and src=='rsp':pass
                elif dst.startswith('QWORD PTR [rbp-'):stack[dst[10:]]=value(src)
                elif '[' in dst:
                    m=re.fullmatch(r'(DWORD|QWORD) PTR \[(\w+)\+0x([0-9a-f]+)\]',dst);require(m is not None,'unsupported external store')
                    base=regs.get(m[2]);require(isinstance(base,tuple)and base[0]=='this','unknown destination base')
                    off=base[1]+int(m[3],16);v=value(src);require(v is not None,'unknown field write value');writes.append([pc,off,4 if m[1]=='DWORD' else 8,v])
                else:regs[dst]=value(src)
            elif mn=='lea':
                dst,src=args.split(',');m=re.fullmatch(r'\[(\w+)\+0x([0-9a-f]+)\]',src);require(m is not None,'unsupported lea');base=regs.get(m[1]);require(isinstance(base,tuple),'unknown lea base');regs[dst]=(base[0],base[1]+int(m[2],16))
            else:raise ValueError('unproved constructor instruction '+op)
            pc=nxt
        raise ValueError('constructor step bound')
    visit(0x4d4e8a,('this',0),0)
    expected=[[0x4d6ce3,8,4,0],[0x4d6cee,16,8,0],[0x4d6cfa,24,8,0],[0x4d6d06,32,8,0],[0x4d6d12,40,8,0],[0x4d7d84,8,4,0],[0x4d7d8f,16,8,0],[0x4d7da3,24,8,('this',8)],[0x4d7db3,32,8,('this',8)]]
    require(writes==expected,'constructor exact nine ordered stores')
    known={i for _,off,n,_ in writes for i in range(off,off+n)};unknown=[i for i in range(48)if i not in known]
    require(unknown==[0,1,2,3,4,5,6,7,12,13,14,15],'bounded header unknowns')
    return dict(orderedWrites=writes,normalCalls=calls,boundedExtent=48,sourceUnwrittenOffsets=unknown)

def prove_witnesses(functions):
    ops={a:' '.join(o.split())for rows in functions.values()for a,h,o in rows}
    exact={0x45d3bc:'mov edx,DWORD PTR [rax]',0x45d3c2:'mov eax,DWORD PTR [rax]',0x45d3c4:'cmp edx,eax',0x45d3c6:'setb al',0x4d6b22:'add rax,0x8',0x4d5bf4:'mov rax,QWORD PTR [rax+0x10]',
        0x4d6d66:'mov rax,QWORD PTR [rax+0x18]',0x4d6d78:'mov rax,QWORD PTR [rax+0x10]',
        0x4d6b64:'xor eax,0x1',0x4d6b6f:'mov QWORD PTR [rbp-0x28],rax',
        0x4d6b95:'cmp QWORD PTR [rbp-0x20],0x0',0x4d6ba1:'mov rdx,QWORD PTR [rbp-0x28]',
        0x4d4cef:'mov DWORD PTR [rbp-0x14],0x0',0x4d4d34:'add rax,0x4',0x4d58fb:'add rax,0x20',
        0x4d79a5:'mov rax,QWORD PTR [rax+0x28]',0x4d79a9:'lea rdx,[rax+0x1]',0x4d79b1:'mov QWORD PTR [rax+0x28],rdx',
        0x4d5bba:'mov QWORD PTR [rbp-0x8],rax',0x4d5bd1:'mov rax,QWORD PTR [rbp-0x8]',
        0x4d6aed:'mov rax,QWORD PTR [rbp-0xa0]',0x4d6b06:'mov rax,QWORD PTR [rbp-0x20]'}
    for pc,expected in exact.items():require(ops[pc]==expected,f'instruction {pc:x}')
    targets={0x4d4c77:0x4d58ac,0x4d4c87:0x4d4d66,0x4d4c9e:0x4d4d80,0x4d4ca5:0x4d4cdf,
        0x4d4cd6:0x45d3a8,0x4d4cdd:0x4d4ce6,0x4d4ced:0x4d4d28,0x4d4d08:0x4d5902,0x4d4d1f:0x4d592e,
        0x4d6b5f:0x45d3a8,0x4d6b69:0x4d6b85,0x4d6b7a:0x4d6d6c,0x4d6b8c:0x4d6d5a,
        0x4d6b9f:0x4d6b42,0x4d6baf:0x4d6be6,0x4d797a:0x4d8482,0x4d799c:0x44c058,
        0x4d67cd:0x4d6944,0x4d6986:0x4d6aed,0x4d6b01:0x4d6be6,
        0x4d5b97:0x4d6d5a,0x4d5ba9:0x4d5b7e,0x4d5bb5:0x4d6d6c,0x4d5bcc:0x4d6d7e,
        0x4d4ee6:0x4d5b7e,0x4d4eeb:0x4d4f0c,0x4d4f13:0x4d4ea4}
    branches={0x4d4ca5:'jne',0x4d4cdd:'je',0x4d4ced:'je',0x4d6b69:'je',0x4d6b9f:'jne',0x4d67cd:'je',0x4d6986:'je',0x4d4eeb:'jmp'}
    for pc,target in targets.items():
        require(ops[pc].split()[0]==branches.get(pc,'call'),'control opcode '+hex(pc))
        require(int(ops[pc].split()[1],16)==target,f'control target {pc:x}')
    for entry in [0x4d6d50,0x4d85b2,0x4d6630]:
        for pc,h,op in functions[entry]:
            require(not op.startswith('call'),'unexpected call in proved no-write leaf')
            if op.startswith('mov') and '[' in op.split(',')[0]:require('[rbp-' in op.split(',')[0],'unexpected external leaf write')
    # Comparator must not use a guessed stateful functor byte; it reads only the two input DWORDs.
    for pc,h,op in functions[0x45d3a8]:
        if '[' in op and '[rbp-'not in op:require(pc in [0x45d3bc,0x45d3c2],'unexpected comparator memory access')
    return dict(exactInstructions={hex(k):v for k,v in exact.items()},controlTargets={hex(k):hex(v)for k,v in targets.items()},
        comparatorUnsigned=True,duplicateKey='same node; current mapped value retained by operator[]; caller later overwrites',
        insertion='allocate at4d797a, imported rebalance at4d799c, QWORD count store at4d79b1',
        cleanup='right recursion; save left; release current; iterate left')

def load(elf_path,root):
    spec=importlib.util.spec_from_file_location('registry_elf_reader',root/'tools/gs_network/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);require(v.PIN==PIN,'reader pin');e=v.Elf(elf_path)
    file=ROOT/'docs/gs-foundation/identity-registry/evidence/function-pins.json';require(hashlib.sha256(file.read_bytes()).hexdigest()==PINS_SHA,'function pins');pins=json.loads(file.read_text());functions={}
    for a,row in pins.items():
        start=int(a,16);end=row['endExclusive'];require(hashlib.sha256(e.read(start,end-start)).hexdigest()==row['sha256'],'function hash')
        output=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf_path)],text=True);cursor=start;rows=[]
        for line in output.splitlines():
            m=PATTERN.match(line)
            if not m:continue
            pc=int(m[1],16);h=m[2].replace(' ','');op=m[3].split('#')[0].strip();require(pc==cursor and e.read(pc,len(h)//2).hex()==h,'instruction bytes/continuity');rows.append([pc,h,op]);cursor+=len(h)//2
        require(cursor==end,'full body decoding');functions[start]=rows
    return e,functions

def verify_import(e,plt,expected):
    b=e.read(plt,6);require(b[:2]==b'\xff\x25','PLT form');got=plt+6+struct.unpack('<i',b[2:])[0];r=e.relocations[got]
    require(r['type']==7 and r['address']==0 and r['symbol']==expected,'unresolved standard-library boundary')
    return dict(plt=plt,got=got,symbol=expected,bodyProvided=False,nativeExecuted=False)

def build(elf_path,root):
    e,f=load(elf_path,root);ctor=normal_constructor_writes(f);proof=prove_witnesses(f)
    imports=[verify_import(e,0x44c058,'_ZSt29_Rb_tree_insert_and_rebalancebPSt18_Rb_tree_node_baseS0_RS_'),
        verify_import(e,0x44bff8,'_ZSt18_Rb_tree_decrementPKSt18_Rb_tree_node_base'),
        verify_import(e,0x44bd58,'_ZSt18_Rb_tree_incrementPKSt18_Rb_tree_node_base')]
    require(e.read(0x4caaf3,2).hex()=='8910','caller mapped DWORD overwrite')
    require(e.read(0x4d6cda,5).hex()=='e87f100000','constructor allocator wrapper')
    deps=json.loads((ROOT/'docs/gs-foundation/identity-registry/evidence/source-manifest.json').read_text())['dependencies']
    for row in deps:require(hashlib.sha256((root/row['path']).read_bytes()).hexdigest()==row['sha256'],'dependency '+row['path'])
    return dict(schemaVersion=1,elfSha256=PIN,functionCount=len(f),constructor=ctor,localContract=proof,imports=imports,
        managedAdaptation='NEW canonical owned red-black insertion replaces hint/predecessor/successor/rebalance internals; no native ABI/body/shape/exception equivalence',
        logicalAllocation='frozen actual owned40-byte node prerequisite; wrapper/link metadata excluded',
        mappedWrite={'site':0x4caaf3,'bytes':'8910','nodeOffset':36,'width':4},dependencyCount=len(deps),
        noNativeExecution=True,noWorlddb=True,noStartupOrPoolAuthority=True)
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'Set GS_ELF');proof=build(a.elf,a.dependency_root);out=ROOT/'docs/gs-foundation/identity-registry/evidence/registry-contract.json';canonical=json.loads(json.dumps(proof))
    if a.write:out.write_text(json.dumps(canonical,indent=2)+'\n')
    else:require(json.loads(out.read_text())==canonical,'frozen contract mismatch')
    print('PASS',proof['functionCount'],'body fingerprints; exact constructor writes/unsigned lookup/duplicate/caller overwrite/cleanup;',proof['dependencyCount'],'dependencies')
