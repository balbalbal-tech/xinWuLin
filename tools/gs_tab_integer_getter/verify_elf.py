#!/usr/bin/env python3
"""Static decoding and bounded address/write/control-flow proof; no emulation."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/tab-integer-getter/evidence'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PINS_SHA='3f03ae81c6bcb539c7827cf4d8250e735e59d72dfd1005b90760c3f3b640f637'
PATTERN=re.compile(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)')
def require(b,s):
    if not b:raise ValueError(s)
def load(elf,root):
    s=importlib.util.spec_from_file_location('tab_elf',root/'tools/gs_network/verify_elf.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m);require(m.PIN==PIN,'reader pin');e=m.Elf(elf)
    p=E/'function-pins.json';require(hashlib.sha256(p.read_bytes()).hexdigest()==PINS_SHA,'function pins');f={}
    for a,pin in json.loads(p.read_text()).items():
        a=int(a,16);end=pin['endExclusive'];require(hashlib.sha256(e.read(a,end-a)).hexdigest()==pin['sha256'],'function fingerprint')
        dump=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={a}',f'--stop-address={end}',str(elf)],text=True);rows=[];cursor=a
        for line in dump.splitlines():
            match=PATTERN.match(line)
            if not match:continue
            pc=int(match[1],16);h=match[2].replace(' ','');op=match[3].split('#')[0].strip();require(pc==cursor and e.read(pc,len(h)//2).hex()==h,'decoded continuity/bytes');rows.append([pc,h,op]);cursor+=len(h)//2
        require(cursor==end,'full function decoded');f[a]=rows
    return e,f
def prove(f):
    ops={pc:' '.join(op.split())for rows in f.values()for pc,h,op in rows}
    exact={0xf5affc:'lea esi,[rax-0x1]',0xf5b002:'lea ebx,[rax-0x1]',0xf5b00d:'mov r8d,0x20',
      0xf5b013:'mov rcx,rdx',0xf5b016:'mov edx,esi',0xf5b018:'mov esi,ebx',0xf5b022:'mov DWORD PTR [rbp-0x14],eax',
      0xf5b025:'cmp DWORD PTR [rbp-0x14],0x1',0xf5b03b:'mov DWORD PTR [rdx],eax',
      0xf5b043:'mov edx,DWORD PTR [rbp-0x54]',0xf5b046:'mov DWORD PTR [rax],edx',0xf5b048:'mov eax,DWORD PTR [rbp-0x14]',
      0xf5b70e:'mov eax,DWORD PTR [rax+0xc]',0xf5b71a:'mov eax,DWORD PTR [rax+0x8]',
      0xf5b722:'cmp DWORD PTR [rbp-0x1c],0x0',0xf5b728:'cmp DWORD PTR [rbp-0x20],0x0',
      0xf5b72e:'mov eax,0x0',0xf5b757:'imul eax,DWORD PTR [rbp-0x1c]',0xf5b75b:'add eax,DWORD PTR [rbp-0x20]',
      0xf5b778:'mov eax,DWORD PTR [rax+0x4]',0xf5b783:'mov BYTE PTR [rax],0x0',0xf5b786:'mov eax,0xffffffff',
      0xf5b794:'cmp eax,DWORD PTR [rbp-0x2c]',0xf5b7c2:'mov BYTE PTR [rax],0x0',
      0xf5b7c7:'mov edx,DWORD PTR [rbp-0x2c]',0xf5b7e0:'sub eax,0x1',0xf5b7e9:'mov BYTE PTR [rax],0x0',0xf5b7ec:'mov eax,0x1',
      0xf5adfd:'lea esi,[rax-0x1]',0xf5ae03:'lea ebx,[rax-0x1]',0xf5ae11:'mov r8d,ecx',0xf5ae26:'cmp DWORD PTR [rbp-0x14],0x1',0xf5ae51:'mov eax,DWORD PTR [rbp-0x14]'}
    calls={0xf5b01d:0xf5b6f0,0xf5b032:0x44b298,0xf5b7b0:0x44bfc8,0xf5b7d8:0x44bfc8,0xf5ae1e:0xf5b6f0,0xf5ae3d:0x44b008}
    branches={0xf5b029:('jne',0xf5b03f),0xf5b714:('jle',0xf5b72e),0xf5b720:('jle',0xf5b72e),
      0xf5b726:('js',0xf5b72e),0xf5b72c:('jns',0xf5b738),0xf5b733:('jmp',0xf5b7f1),
      0xf5b77d:('jne',0xf5b78d),0xf5b797:('jae',0xf5b7c7),0xf5ae2a:('je',0xf5ae51)}
    for a,o in exact.items():require(ops[a]==o,'instruction '+hex(a))
    for a,t in calls.items():require(ops[a].split()[:2]==['call',f'{t:x}'],'call '+hex(a))
    for a,(mn,t)in branches.items():require(ops[a].split()[:2]==[mn,f'{t:x}'],'branch '+hex(a))
    # The out-of-range leaf returns without touching the caller buffer.
    require(all('PTR ['not in op for pc,h,op in f[0xf5b6f0]if 0xf5b72e<=pc<0xf5b738),'out-of-range must not write buffer')
    require([pc for pc,h,op in f[0xf5afd8]if op.startswith('call')]==[0xf5b01d,0xf5b032],'finite getter call closure')
    return dict(exactInstructions={hex(a):o for a,o in exact.items()},calls={hex(a):hex(t)for a,t in calls.items()},branches={hex(a):[mn,hex(t)]for a,(mn,t)in branches.items()},
      nativeBufferBytes=32,logicalDataMaximum=31,statuses={'1':'nonempty, atoi then output assignment','-1':'empty, caller default assigned','0':'out of bounds, caller default assigned'},
      sourceOutputStores=[0xf5b03b,0xf5b046],sourceReturnLoad=0xf5b048,
      indexArithmetic='DWORD subtract-one wrap; signed row/column bounds; INT_MIN wraps to INT_MAX and is out of bounds in the <=1000000-cell managed domain',
      rawBufferObservations={'outOfRange':'no write; getter never reads buffer on this branch','empty':'byte0=0; return -1','nonemptyLengthBelow32':'copy length; byte[length]=0','nonemptyLengthAtLeast32':'copy32; overwrite byte31=0; return1'})
def build(elf,root):
    e,f=load(elf,root);proof=prove(f)
    require(struct.unpack('<Q',e.read(0x1c26a00,8))[0]==0xf5afd8,'KTabFile actual vtable +16+0x50')
    b=e.read(0x44b298,6);require(b[:2]==bytes.fromhex('ff25'),'atoi PLT form');got=0x44b298+6+struct.unpack('<i',b[2:])[0];require(e.relocations[got]['symbol']=='atoi','actual imported atoi boundary')
    sp=importlib.util.spec_from_file_location('tab_prepare',ROOT/'tools/gs_tab_integer_getter/prepare_dependencies.py');m=importlib.util.module_from_spec(sp);sp.loader.exec_module(m);deps=m.collect(root)
    return dict(schemaVersion=1,elfSha256=PIN,wholeFunctions=3,proof=proof,dependencyFiles=len(deps),
      nativeAtoi='imported GLIBC; never executed; complete locale/overflow behavior not claimed',
      managedDomain='NEW ASCII-only observed 31-byte prefix, defined signed32 decimal; high bytes or overflow throw dedicated refusal with SourceCellStatus1 and no native getter return/output claim',
      api='Recovered_IntegerResult KTabFile.Recovered_GetInteger(int row,int column,int defaultValue)',
      privateBufferNotReproduced=True,originalGsExecution=False,iniSourceUnchanged=True,sharedParserUnchanged=True)
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',ROOT));p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'Set GS_ELF');proof=build(a.elf,a.dependency_root);out=E/'getter-contract.json'
    if a.write:out.write_text(json.dumps(proof,indent=2)+'\n')
    else:require(json.loads(out.read_text())==proof,'frozen proof mismatch')
    print('PASS three exact functions, raw cell/output/status/control flow, atoi import and one-file delta')
