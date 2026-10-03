#!/usr/bin/env python3
"""Static instruction/CFG witnesses only. Never executes/emulates original code."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
EVIDENCE=ROOT/'docs/gs-foundation/npc-template-query/evidence'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PINS_SHA='e7d047db8ed3d6474a48727bc04136c8a99b40873159ea981c94788294df8a18'
PATTERN=re.compile(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)')
def require(b,why):
    if not b:raise ValueError(why)
def load(elf_path,root):
    sp=importlib.util.spec_from_file_location('template_elf',root/'tools/gs_network/verify_elf.py');v=importlib.util.module_from_spec(sp);sp.loader.exec_module(v);require(v.PIN==PIN,'reader pin');e=v.Elf(elf_path)
    pins=EVIDENCE/'function-pins.json';require(hashlib.sha256(pins.read_bytes()).hexdigest()==PINS_SHA,'pins identity');f={}
    for a,pin in json.loads(pins.read_text()).items():
        a=int(a,16);end=pin['endExclusive'];require(hashlib.sha256(e.read(a,end-a)).hexdigest()==pin['sha256'],'whole body pin')
        dump=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={a}',f'--stop-address={end}',str(elf_path)],text=True);rows=[];cursor=a
        for line in dump.splitlines():
            m=PATTERN.match(line)
            if not m:continue
            pc=int(m[1],16);h=m[2].replace(' ','');op=m[3].split('#')[0].strip();require(pc==cursor and e.read(pc,len(h)//2).hex()==h,'decode continuity/bytes');rows.append([pc,h,op]);cursor+=len(h)//2
        require(cursor==end,'complete decode');f[a]=rows
    return e,f
def prove(f):
    ops={pc:' '.join(o.split())for rows in f.values()for pc,h,o in rows}
    exact={
      0x45d3bc:'mov edx,DWORD PTR [rax]',0x45d3c2:'mov eax,DWORD PTR [rax]',0x45d3c6:'setb al',
      0x5d938e:'add rax,0x8',
      0x5d93d0:'xor eax,0x1',0x5d93db:'mov QWORD PTR [rbp-0x28],rax',
      0x5d7e99:'setne al',0x5d946f:'sete al',
      0x5fe55b:'add rax,0x20',0x5f81cf:'add rax,0x4',0x5f81d9:'add rax,0x60',
      0x5f6f3e:'add rax,0x60',0x5f6f42:'mov edx,0x16c',0x5f6f47:'mov esi,0x0',
      0x5f6fba:'mov DWORD PTR [rbp-0x20],0x2',0x5f7002:'mov r9d,0x80',0x5f7012:'mov edx,0x1',
      0x5f7040:'cmp eax,0x3f',0x5f7095:'lea rcx,[rdx+0x4]',0x5f7099:'mov edx,0x40',
      0x5f70a9:'mov BYTE PTR [rbp-0x57d],0x0',0x5f70bb:'mov edx,0x0',
      0x5f70d2:'mov DWORD PTR [rbp-0x324],eax',0x5f70db:'mov DWORD PTR [rbp-0x5c0],eax',
      0x5fe257:'mov DWORD PTR [rax],edx',0x5fe261:'add rax,0x4',0x5fe268:'mov r8d,0x16c',
      0x5fe26e:'mov rdx,rax',0x5fe271:'and edx,0x4',0x5fe285:'sub r8d,0x4',
      0x5fe29a:'rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]',
      0x5fe2fb:'mov DWORD PTR [rax],edx',0x5fe305:'add rax,0x4',0x5fe309:'lea rbx,[rdx+0x4]',0x5fe30d:'mov r8d,0x16c',
      0x5fe33f:'rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]',
      0x5fe87f:'mov BYTE PTR [rbp-0x29],0x0',0x5fe887:'lea rcx,[rbp-0xd0]',
      0x5fed95:'mov rax,QWORD PTR [rbp-0x48]',0x5fed99:'mov QWORD PTR [rax+0x28],rdx',
      0x5f7d4b:'add DWORD PTR [rbp-0x20],0x1',0x5f7d52:'cmp eax,DWORD PTR [rbp-0x1c]',
      0xf5b00d:'mov r8d,0x20',0xf5b025:'cmp DWORD PTR [rbp-0x14],0x1'}
    calls={0x5d7a7c:0x5d7e62,0x5d7a93:0x5d7e3c,0x5d7aaa:0x5d7e7c,
      0x5d7e5a:0x5d8830,0x5d7e75:0x5d88e6,0x5d8875:0x5d9394,0x5d88c2:0x45d3a8,
      0x5d93cb:0x45d3a8,0x5d93e6:0x4d7ce6,0x5d93f8:0x4d7cf8,
      0x5f814e:0x4b306a,0x5f8162:0x5f816a,0x5f8193:0x5d7e3c,0x5f81a3:0x5d7e62,
      0x5f81ba:0x5d7e7c,0x5f81ca:0x5fe54c,
      0x5f6f4f:0x44b268,0x5f70a4:0x44b008,0x5f70cd:0x4b306a,
      0x5f7ce4:0x5fe23c,0x5f7cfd:0x5fe2e4,0x5f7d16:0x5fe38a,0x5fe3a8:0x5fe658,
      0x5fe6e1:0x45d3a8,0x5fe81f:0x45d3a8,0x5fe898:0x5fedbc,
      0x5fed62:0x5ff0f8,0x5fed84:0x44c058,0xf5b032:0x44b298}
    branches={0x5d93d5:('je',0x5d93f1),0x5d88a3:('jne',0x5d88cb),0x5d88c9:('je',0x5d88d9),
      0x5f81c1:('je',0x5f81d5),0x5fe826:('je',0x5fe87f),0x5f7025:('je',0x5f7d4a),
      0x5f7043:('jbe',0x5f7087),0x5f7d5a:('jne',0x5f6fc6)}
    for pc,s in exact.items():require(ops[pc]==s,'instruction '+hex(pc))
    for pc,t in calls.items():require(ops[pc].split()[:2]==['call',f'{t:x}'],'call '+hex(pc))
    for pc,(mn,t) in branches.items():require(ops[pc].split()[:2]==[mn,f'{t:x}'],'branch '+hex(pc))
    # Duplicate leaf only constructs an iterator/bool result; there is no value store.
    duplicate=[(pc,op)for pc,_,op in f[0x5fe658]if 0x5fe87f<=pc<0x5fe8c9]
    require(all('[rax]'not in op and '[rax+'not in op and '[rdi'not in op for _,op in duplicate),'duplicate path cannot overwrite node')
    after_insert=[op for pc,_,op in f[0x5f6eec]if 0x5f7d1b<=pc<0x5f7d4b]
    require(all('[rax]'not in op and '[rdi'not in op and not op.startswith('call') for op in after_insert),'caller has no mapped overwrite')
    require(0x5fed84<0x5fed99,'count after rebalance')
    extents=[]
    # Symbolic transfer-size algebra, not instruction execution/emulation.
    for alignment_prefix in [0,4]:
        remaining=0x16c-alignment_prefix;q=remaining//8;tail=remaining%8
        require(alignment_prefix+q*8+tail==0x16c and tail in[0,4],'copy extent')
        extents.append(dict(prefix=alignment_prefix,qwords=q,tail=tail,total=0x16c))
    return dict(exactInstructions={hex(p):s for p,s in exact.items()},calls={hex(p):hex(t)for p,t in calls.items()},
      branches={hex(p):[m,hex(t)]for p,(m,t)in branches.items()},keyComparison='uint32 unsigned less',
      duplicateBehavior='same prior node; inserted=false; no value overwrite in container or this loader caller',
      valueOffsetFromNode=0x24,valueBytes=0x16c,pairBytes=0x170,fallbackOffsetFromManager=0x60,
      fragmentKnownOffsets=[0,0x44],fragmentUnknownOffsets=[0x44,0x16c],copyExtentCases=extents)
def build(elf_path,root):
    e,f=load(elf_path,root);proof=prove(f)
    require(struct.unpack('<Q',e.read(0x1c26a00,8))[0]==0xf5afd8,'actual KTabFile integer getter')
    manifest=json.loads((EVIDENCE/'source-manifest.json').read_text())
    for r in manifest['dependencies']:require(hashlib.sha256((root/r['path']).read_bytes()).hexdigest()==r['sha256'],'dependency '+r['path'])
    return dict(schemaVersion=1,elfSha256=PIN,wholeFunctions=len(f),proof=proof,dependencyCount=len(manifest['dependencies']),
      representation='NEW private published RB index + independent owned 0x16c value/knownness; not native template-node layout',
      importScope='Only original name/row fragment; NEW private import composes filtering/hash/copy/unique insert. Complete loader skipped fields remain unknown.',
      absentFallback='Same owned 0x16c all-zero value from explicit 5f6f4f fragment; absence is not successful NPC initialization',
      nextBoundaries={'numericGetter':0xf5afd8,'entityTemplateEntry':0x5ad3f6,'attributePreparation':0x606d74},
      originalLoaderCompleted=False,originalStartupCompleted=False,nativeExecution=False)
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'Set GS_ELF');r=build(a.elf,a.dependency_root);out=EVIDENCE/'query-contract.json'
    if a.write:out.write_text(json.dumps(r,indent=2)+'\n')
    else:require(json.loads(out.read_text())==r,'frozen proof mismatch')
    print('PASS',r['wholeFunctions'],'whole body pins; unsigned lookup, first-wins, copy extents, fallback and',r['dependencyCount'],'dependencies')
