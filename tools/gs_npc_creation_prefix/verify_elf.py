#!/usr/bin/env python3
"""Decode static code/relocations; no original/native execution or runtime-global reads."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PINS_SHA='fc101ed3b273ce9107bc7e5fc887548531c8a7c41db5ea23db0013febaa17e86'
PATTERN=re.compile(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)')
def require(b,why):
    if not b:raise ValueError(why)
def load(elf_path,root):
    spec=importlib.util.spec_from_file_location('prefix_elf',root/'tools/gs_network/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);require(v.PIN==PIN,'reader');e=v.Elf(elf_path)
    p=ROOT/'docs/gs-foundation/npc-creation-prefix/evidence/function-pins.json';require(hashlib.sha256(p.read_bytes()).hexdigest()==PINS_SHA,'pins');functions={}
    for start,pin in json.loads(p.read_text()).items():
        a=int(start,16);end=pin['endExclusive'];require(hashlib.sha256(e.read(a,end-a)).hexdigest()==pin['sha256'],'body fingerprint')
        text=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={a}',f'--stop-address={end}',str(elf_path)],text=True);rows=[];cursor=a
        for line in text.splitlines():
            m=PATTERN.match(line)
            if not m:continue
            pc=int(m[1],16);h=m[2].replace(' ','');op=m[3].split('#')[0].strip();require(pc==cursor and e.read(pc,len(h)//2).hex()==h,'decode continuity/bytes');rows.append([pc,h,op]);cursor+=len(h)//2
        require(cursor==end,'full decode');functions[a]=rows
    return e,functions

def prove(f):
    ops={pc:' '.join(o.split())for rows in f.values()for pc,h,o in rows}
    exact={
      0x4caa1b:'mov rax,QWORD PTR [rax+0x12a9e8]',0x4caa22:'lea rdx,[rbp-0x28]',0x4caa26:'mov rsi,rdx',
      0x4caa34:'cmp DWORD PTR [rbp-0x1c],0x0',0x4caa9a:'mov rax,QWORD PTR [rbp-0x28]',
      0x4caa9e:'mov edx,DWORD PTR [rbp-0x1c]',0x4caaa1:'mov esi,edx',0x4caaa3:'mov rdi,rax',
      0x4caab7:'mov edx,eax',0x4caab9:'mov rax,QWORD PTR [rbp-0x28]',0x4caabd:'mov esi,edx',
      0x4caad3:'mov DWORD PTR [rbp-0x20],eax',0x4caad6:'mov rax,QWORD PTR [rbp-0x38]',
      0x4caada:'lea rdx,[rax+0x12a880]',0x4caae1:'lea rax,[rbp-0x20]',0x4caae5:'mov rsi,rax',0x4caae8:'mov rdi,rdx',
      0x4caaf0:'mov edx,DWORD PTR [rbp-0x1c]',0x4caaf3:'mov DWORD PTR [rax],edx',
      0x4caaf5:'cmp DWORD PTR [rbp-0x3c],0xffffffff',0x4caafb:'mov eax,0x1',0x4cab02:'mov eax,0x0',
      0x4cab0b:'mov ecx,DWORD PTR [rbp+0x20]',0x4cab0e:'mov edx,DWORD PTR [rbp-0x40]',0x4cab11:'mov esi,DWORD PTR [rbp-0x3c]',0x4cab14:'mov r8d,eax',
      0x4d523f:'cmp QWORD PTR [rbp-0x20],0x0',0x4d5246:'cmp DWORD PTR [rbp-0x4],0x0',
      0x4d5250:'mov rax,QWORD PTR [rax]',0x4d5253:'mov edx,DWORD PTR [rbp-0x4]',0x4d5256:'movsxd rdx,edx',
      0x4d5259:'shl rdx,0x3',0x4d5260:'mov rdx,QWORD PTR [rax]',0x4d5267:'mov QWORD PTR [rax],rdx',0x4d5270:'mov QWORD PTR [rax],0x0',
      0x4b0945:'mov DWORD PTR [rax+0x12ef0c],0x2710',0x4b3b6d:'mov eax,DWORD PTR [rax+0x12ef0c]',
      0x4b3b73:'lea edx,[rax+0x1]',0x4b3b7d:'mov DWORD PTR [rax+0x12ef0c],edx',0x4b3b8a:'mov eax,DWORD PTR [rax+0x12ef0c]',
      0x4b3b90:'add eax,0x1',0x4b3b93:'and eax,0x7ff',0x4b3ba3:'mov eax,DWORD PTR [rax+0x12ef0c]',
      0x4b3ba9:'lea edx,[rax+0x1]',0x4b3bb3:'mov DWORD PTR [rax+0x12ef0c],edx',0x4b3bc0:'mov eax,DWORD PTR [rax+0x12ef0c]',
      0x4cab73:'mov edx,0x0',0x4ca4d6:'lea rdx,[rax+0x12a880]',
      0x4ca86b:'mov QWORD PTR [rbp-0x38],rdi',0x4ca8bd:'mov rax,QWORD PTR [rbp-0x38]',0x4ca8cf:'mov rdi,rax',
      0x4cb24b:'mov QWORD PTR [rbp-0x38],rdi',0x4cb2c1:'mov rax,QWORD PTR [rbp-0x38]',0x4cb2da:'mov rdi,rax',
      0x4ca9ff:'mov QWORD PTR [rbp-0x38],rdi',0x4b0121:'mov r8,rdx',0x4b013a:'call rbx'}
    for pc,s in exact.items():require(ops[pc]==s,'dataflow witness '+hex(pc))
    calls={0x4caa2c:0x4d5220,0x4d5237:0x4d5f80,0x4caaa6:0x5ae3ee,0x4caab2:0x4cbb32,
      0x4cbb48:0x4b3b5e,0x4caac2:0x4d4878,0x4caace:0x4b9eca,0x4caaeb:0x4d4c58,
      0x4cab1a:0x5ad3f6,0x4caa49:0x5f816a,0x4caa63:0x4d527c,0x4caa8b:0xf6029c,
      0x4cab5c:0xf6029c,0x4cab68:0x4d48bc,0x4cab7d:0x4ca324,
      0x4ca4e7:0x4d4fda,0x4ca4f3:0x5a998c,0x4ca50e:0x4d5000,
      0x4ca8d2:0x4cb242,0x4cb2a5:0x6d9ade,0x4cb2dd:0x4ca9f6,0x4afff1:0xf6d736}
    for pc,target in calls.items():require(ops[pc].split()[:2]==['call',f'{target:x}'],'callee witness '+hex(pc))
    branches={0x4caa38:('jne',0x4caa9a),0x4d5244:('je',0x4d5277),0x4d524a:('je',0x4d526c),
      0x4b3b9a:('jne',0x4b3bb9),0x4caaf9:('jne',0x4cab02),0x4cab26:('je',0x4cab8c),
      0x4ca3a0:('je',0x4ca4c3)}
    for pc,(mn,target)in branches.items():require(ops[pc].split()[:2]==[mn,f'{target:x}'],'branch witness '+hex(pc))
    # The saved counter receiver is never reloaded. Actual counter reads use GOT base.
    require(sum('[rbp-0x8]'in op for _,_,op in f[0x4b3b5e])==1,'counter must ignore saved receiver')
    return dict(exactInstructions={hex(k):s for k,s in exact.items()},calls={hex(k):hex(v)for k,v in calls.items()},
      branches={hex(k):[mn,hex(t)]for k,(mn,t)in branches.items()},
      nonzeroIndexOrder=[0x4caaa6,0x4caab2,0x4caac2,0x4caace,0x4caaeb,0x4caaf3,0x4cab1a],
      fullDiagnosticBoundary=0x4caa49,templateBoundary=0x4cab1a,
      templateFailureOrder=[0x4cab5c,0x4cab68,0x4cab7d],cleanupAfterZeroFlag=[0x4ca4e7,0x4ca4f3,0x4ca50e])

def got_symbol(e,site,expected):
    b=e.read(site,7);require(b[:2]==bytes.fromhex('488b') and b[2]in[5,21],'GOT load form');got=site+7+struct.unpack('<i',b[3:])[0]
    require(e.relocations[got]['symbol']==expected,'GOT owner symbol');return dict(site=site,got=got,symbol=expected)

def build(elf_path,root):
    e,f=load(elf_path,root);p=prove(f)
    sites=[(0x4b011a,'g_GlobalVariable'),(0x6ce61b,'g_GlobalVariable'),(0x4caa14,'g_GlobalVariable'),(0x4cbb3e,'g_GlobalFunction'),(0x4b093e,'g_GlobalVariable')]
    sites +=[(x,'g_GlobalVariable')for x in [0x4b3b66,0x4b3b76,0x4b3b83,0x4b3b9c,0x4b3bac,0x4b3bb9]]
    owners=[got_symbol(e,a,n)for a,n in sites]
    require(e.read(0x6ce622,4).hex()=='488d7828','fixed-NPC global+28 receiver')
    require(e.read(0x6ce626,5).hex()=='e833c2dfff','fixed-NPC call4ca85e')
    manifest=json.loads((ROOT/'docs/gs-foundation/npc-creation-prefix/evidence/source-manifest.json').read_text())
    for row in manifest['dependencies']:require(hashlib.sha256((root/row['path']).read_bytes()).hexdigest()==row['sha256'],'dependency '+row['path'])
    return dict(schemaVersion=1,elfSha256=PIN,wholeFunctionCount=len(f),proof=p,owners=owners,
      fixedNpcOwnerRelations={'receiverRelativeToGlobal':0x28,'registryRelativeToReceiver':0x12a880,'registryRelativeToGlobal':0x12a8a8,'poolRelativeToGlobal':0x12a9e8,'counterRelativeToGlobal':0x12ef0c},
      sourceSeed={'site':0x4b0945,'value':10000,'enclosingFde':[0x4affe1,0x4b0efb],'firstUnclosedCall':0xf6d736,'opaqueGlobalArgumentCallSite':0x4b013a,'wholeInitializerClosed':False},
      scope='NEW privately owned standalone prefix; OriginalReturn remains null; no native global/startup/template/diagnostic/cleanup completion',
      arithmetic='two real held DWORD stores when conditional; wrapping32 including0; no counter refund',
      failures='full stops before5f816a; map adapter failure preserves reservation/index/counter/identity; per-actor erase/reset/release unsupported',
      dependencyCount=len(manifest['dependencies']),nativeExecution=False,worlddb=False)
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'Set GS_ELF');proof=build(a.elf,a.dependency_root);out=ROOT/'docs/gs-foundation/npc-creation-prefix/evidence/prefix-contract.json'
    if a.write:out.write_text(json.dumps(proof,indent=2)+'\n')
    else:require(json.loads(out.read_text())==proof,'frozen contract mismatch')
    print('PASS11 body fingerprints; source order, separate owners, real seed fragment and pending boundaries;',proof['dependencyCount'],'dependencies')
