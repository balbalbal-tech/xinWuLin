#!/usr/bin/env python3
"""Read-only instruction decoding and finite address/write-set analysis; no GS execution."""
import argparse,hashlib,importlib.util,json,os,re,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
FUNCTIONS={0x5ae3ee:(0x5ae43d,'567257d41ac2d621a197503d9862144f74f2c54e28e9cecfc8ccfedbd0114e9b'),0x5e9e48:(0x5e9ea3,'518c8901a64d65f0cb6312960bc9e7bc959f3650ef73a54f6acc59e868a836ac')}
EXPECTED=[(0x5ae404,0xc,4,'index'),(0x5ae40e,0x108,4,'index'),(0x5e9e5c,0x118,8,'same-root')]+[(p,o,4,0) for p,o in zip([0x5e9e63,0x5e9e6e,0x5e9e79,0x5e9e84,0x5e9e8f,0x5e9e9a],range(0x120,0x138,4))]+[(0x5ae435,0x14d8,4,'index')]

def require(value,reason):
    if not value:raise ValueError(reason)

def analyze(functions):
    """Propagate only symbolic argument/address facts in the two finite decoded bodies."""
    writes=[];calls=[];paths=[]
    def function(entry,args):
        require(entry in FUNCTIONS and entry in functions,'Unclosed callee')
        registers=dict(args);stack={};ended=False
        alias={'eax':'rax','edx':'rdx','esi':'rsi','edi':'rdi'}
        def address(s):
            m=re.fullmatch(r'([a-z]+)([+-]0x[0-9a-f]+)?',s);require(m is not None,'Unsupported address')
            d=int(m[2],16) if m[2] else 0
            if m[1]=='rbp':return ('stack',d)
            base=registers.get(alias.get(m[1],m[1]));require(isinstance(base,tuple) and base[0]=='root','Nonlocal address')
            return ('root',base[1]+d)
        def value(s):
            if re.fullmatch(r'(0x[0-9a-f]+|[0-9]+)',s):return int(s,0)
            if '[' not in s:
                require(alias.get(s,s) in registers,'Unproven register');return registers[alias.get(s,s)]
            a=address(s[s.index('[')+1:s.index(']')]);require(a[0]=='stack','Unexpected object/global read')
            require(a[1] in stack,'Unknown stack value');return stack[a[1]]
        for site,h,op in functions[entry]:
            require(not ended,'Instruction after return');paths.append(site)
            mn=op.split()[0];ops=[x.strip() for x in op[len(mn):].strip().split(',')]
            if mn in ['push','leave']:continue
            if mn=='ret':ended=True;continue
            if mn=='sub' and ops==['rsp','0x10']:continue
            if mn=='mov':
                dst,src=ops
                if ops==['rbp','rsp']:continue
                v=value(src)
                if '[' not in dst:registers[alias.get(dst,dst)]=v;continue
                a=address(dst[dst.index('[')+1:dst.index(']')])
                if a[0]=='stack':stack[a[1]]=v;continue
                width=8 if dst.startswith('QWORD') else 4 if dst.startswith('DWORD') else 0
                require(width in (4,8),'Unsupported width')
                if v==('root',0):v='same-root'
                require(v in ['same-root','index',0],'Unexpected write value')
                writes.append((site,a[1],width,v));continue
            if mn=='add':
                require(ops==['rdx','0x118'],'Unexpected address arithmetic');a=value('rdx');require(a==('root',0),'Child base must be root')
                registers['rdx']=('root',0x118);continue
            if mn=='call':
                target=int(ops[0].split()[0],16);require(entry==0x5ae3ee and site==0x5ae429 and target==0x5e9e48,'Unexpected call')
                require(registers['rdi']==('root',0x118) and registers['rsi']==('root',0),'Owner/child arguments')
                calls.append(dict(site=site,target=target,thisOffset=0x118,owner='same-root'))
                function(target,{'rdi':registers['rdi'],'rsi':registers['rsi']})
                for r in ['rax','rdx','rdi','rsi']:registers.pop(r,None)
                continue
            raise ValueError('Unsupported instruction '+op)
        require(ended,'Missing return')
    function(0x5ae3ee,{'rdi':('root',0),'rsi':'index'})
    require(writes==EXPECTED,'Ordered write-set mismatch')
    return dict(writes=[dict(site=p,offset=o,width=n,value=v) for p,o,n,v in writes],calls=calls,instructionPath=paths,objectReads=[],globalReads=[],branches=[])

def verify_dependencies(root):
    manifest=json.loads((ROOT/'docs/gs-foundation/npc-index-setup/evidence/source-manifest.json').read_text());change=manifest['sharedChanges'][0]
    for row in manifest['dependencies']:
        allowed={row['sha256']}
        if row['path']==change['path']:allowed.add(change['afterSha256'])
        require(hashlib.sha256((root/row['path']).read_bytes()).hexdigest() in allowed,'Dependency mismatch '+row['path'])
    before=(root/change['path']).read_bytes();after=(ROOT/change['path']).read_bytes()
    if hashlib.sha256(before).hexdigest()==change['beforeSha256']:
        require(after==before.replace(b'public sealed class Recovered_NpcFreshConstruction : IDisposable',b'public sealed partial class Recovered_NpcFreshConstruction : IDisposable'),'Shared delta is larger than partial modifier')
    require(hashlib.sha256(after).hexdigest()==change['afterSha256'],'Shared delta hash')
    return len(manifest['dependencies'])

def build(elf_path,dependency_root):
    reader_path=dependency_root/'tools/gs_network/verify_elf.py'
    spec=importlib.util.spec_from_file_location('gs_index_elf_reader',reader_path);v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
    require(v.PIN==PIN,'Reader pin mismatch');elf=v.Elf(elf_path)
    functions={};evidence=[]
    for entry,(end,digest) in FUNCTIONS.items():
        b=elf.read(entry,end-entry);require(hashlib.sha256(b).hexdigest()==digest,'Function byte hash mismatch')
        out=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={entry}',f'--stop-address={end}',str(elf_path)],text=True)
        seq=[];cursor=entry
        for line in out.splitlines():
            m=re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)',line)
            if not m:continue
            site=int(m[1],16);h=m[2].replace(' ','');op=m[3].split('#')[0].strip()
            require(site==cursor,'Instruction gap/overlap');require(bytes.fromhex(h)==elf.read(site,len(h)//2),'Decoder byte mismatch');cursor+=len(h)//2;seq.append([site,h,op])
        require(cursor==end,'Incomplete decode');functions[entry]=seq
        evidence.append(dict(entry=entry,endExclusive=end,sha256=digest,codeHex=b.hex(),exactDynamicSymbols=[s['symbol'] for s in elf.symbols if s['address']==entry],instructions=seq))
    proof=analyze(functions)
    return dict(schemaVersion=1,elfSha256=PIN,authority='GS_STATIC_ELF_ONLY',functions=evidence,proof=proof,
        writtenBytes=44,allInt32PatternsAccepted=True,sourceReturn='No stable return-value contract; final RAX is this as an incidental machine value',
        typeNameAtOwner118=None,actualFunctionNames=None,sourceIdentityOrPoolMembershipGranted=False,
        nativeExecution=False,worlddbUsed=False,managedPolicy='NEW same-root managed reference; serialized caller; live-root guard and trace reservation before mutation; independent owned trace')

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));p.add_argument('--write',action='store_true');a=p.parse_args()
    require(a.elf is not None,'Set GS_ELF or --elf');count=verify_dependencies(a.dependency_root)
    contract=build(a.elf,a.dependency_root);path=ROOT/'docs/gs-foundation/npc-index-setup/evidence/index-setup-contract.json'
    if a.write:path.write_text(json.dumps(contract,indent=2)+'\n')
    else:require(json.loads(path.read_text())==contract,'Frozen contract mismatch')
    print('PASS: 2 complete bodies, 1 same-root call, 10 ordered writes / 44 bytes;',count,'pinned dependency checks')
