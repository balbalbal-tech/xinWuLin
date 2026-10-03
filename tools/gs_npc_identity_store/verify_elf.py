#!/usr/bin/env python3
"""Static identity-store closure and bounded seed/registry audit; never executes GS."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
SPANS={
 0x4affe1:(0x4b0005,'41d5fe363c1644c018fbf31e0688df283ea72581451eccaa45f614d02e8961ad'),
 0x4b0104:(0x4b013c,'9275a2ffcf0af59f7bfb856e0350aa2b8cb3b83e1f059fbfadeef404f7a1e839'),
 0x4b093e:(0x4b094f,'98b2e582a39bba44e6348ac60f65645cc4963428f5fbc9a70fdedee68d2892a2'),
 0x4b3b5e:(0x4b3bc8,'1daa74623503791a1a6f5a97f2d18e6fed8428511586128e907122c7bce543fe'),
 0x4cbb32:(0x4cbb4f,'4f67b54012e8865a3c7a432dc7baaadb023291ce28811003186d3e2d6ac3faa9'),
 0x4d4878:(0x4d488f,'6cb595316107fe7105accd607ed5581e6ca98c4499974422abe52a12d4aa3bc3'),
 0x4b9eca:(0x4b9edb,'f57175ac51b9b93d04c5ccf1358c4dc29a4175615516c607610105d2a25de39f'),
 0x4caa9a:(0x4caaf5,'262c4164b686322031cc43254d616ca01e7927311d379968cee8f8fce5eff5ee'),
 0x4d4c58:(0x4d4d3f,'a2d0ded196ba7439db4d838828850f2d1fb9b562a06e13e6fa8985576b1d6084'),
 0x4d58ac:(0x4d58d1,'ed625b5f492a79b803b0ca3cad72d0753743ac846f97dde69a242ea1417474ea'),
 0x4d58ec:(0x4d5901,'83736b72a7cd0643225bd87000f16b50a78de2e22734a805e7549664ccb44943'),
 0x4d5902:(0x4d592d,'3c51fdd0438a1ea6e6e8bd1c4ac51db8b746351543bda8ebadc28aca511b6a25'),
 0x4d592e:(0x4d596e,'19490b9132978931b22d3cc19d7e0beae3f2f057f78f3104b38f56087c9e5bee'),
 0x45d3a8:(0x45d3cb,'38682aa472f463bee901b1e57028c9a3aa63061970ae05435756f452c23548b0')}
PATTERN=re.compile(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)')
COUNTER_SITES=[0x4b0945,0x4b3b6d,0x4b3b7d,0x4b3b8a,0x4b3ba3,0x4b3bb3,0x4b3bc0]

def require(x,why):
    if not x:raise ValueError(why)

def analyze_store(rows):
    registers={'rdi':('root',0),'esi':'uint32 argument'};stack={};writes=[];ended=False
    def address(s):
        m=re.fullmatch(r'([a-z]+)([+-]0x[0-9a-f]+)?',s);require(m is not None,'address syntax');off=int(m[2],16) if m[2] else 0
        if m[1]=='rbp':return ('stack',off)
        require(registers.get(m[1])==('root',0),'nonlocal or unknown base');return ('root',off)
    for pc,h,op in rows:
        require(not ended,'after return');mn=op.split()[0];ops=[x.strip() for x in op[len(mn):].strip().split(',')]
        if mn in ['push','leave']:continue
        if mn=='ret':ended=True;continue
        require(mn=='mov','unclosed instruction')
        if ops==['rbp','rsp']:continue
        dst,src=ops
        if '[' in src:
            a=address(src[src.index('[')+1:src.index(']')]);require(a[0]=='stack','unexpected object/global read');require(a[1] in stack,'unknown stack');value=stack[a[1]]
        else:require(src in registers,'unknown register');value=registers[src]
        if '[' not in dst:registers[dst]=value;continue
        a=address(dst[dst.index('[')+1:dst.index(']')])
        if a[0]=='stack':stack[a[1]]=value
        else:
            require(dst.startswith('DWORD'),'store width');writes.append(dict(site=pc,offset=a[1],width=4,value=value))
    require(ended,'missing return');require(writes==[dict(site=0x4d488a,offset=8,width=4,value='uint32 argument')],'write-set')
    return dict(writes=writes,objectReads=[],calls=[],branches=[],globals=[],allUint32PatternsAccepted=True)

def verify_dependencies(root):
    rows=json.loads((ROOT/'docs/gs-foundation/npc-identity-store/evidence/source-manifest.json').read_text())['dependencies']
    for r in rows:require(hashlib.sha256((root/r['path']).read_bytes()).hexdigest()==r['sha256'],'Dependency '+r['path'])
    return len(rows)

def build(elf_path,root):
    spec=importlib.util.spec_from_file_location('identity_reader',root/'tools/gs_network/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);require(v.PIN==PIN,'reader');e=v.Elf(elf_path)
    evidence=[];by_entry={};ops={}
    for a,(end,sha) in SPANS.items():
        b=e.read(a,end-a);require(hashlib.sha256(b).hexdigest()==sha,'span hash')
        out=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={a}',f'--stop-address={end}',str(elf_path)],text=True);rows=[];cursor=a
        for l in out.splitlines():
            m=PATTERN.match(l)
            if not m:continue
            pc=int(m[1],16);h=m[2].replace(' ','');op=m[3].split('#')[0].strip();require(pc==cursor,'decode gap');require(e.read(pc,len(h)//2).hex()==h,'decoder bytes');cursor+=len(h)//2;rows.append([pc,h,op]);ops[pc]=op
        require(cursor==end,'incomplete span');by_entry[a]=rows;evidence.append(dict(start=a,endExclusive=end,sha256=sha,codeHex=b.hex(),instructions=rows))
    proof=analyze_store(by_entry[0x4d4878])
    # Complete enumeration of literal displacement occurrences in executable sections.
    hits=[]
    for section in e.sections:
        if not section[2]&4:continue
        data=e.data[section[4]:section[4]+section[5]];position=0
        while (position:=data.find(struct.pack('<I',0x12ef0c),position))>=0:
            hits.append(section[3]+position);position+=1
    require(hits==[site+2 for site in COUNTER_SITES],'counter displacement inventory')
    # Independently decode all executable sections and retain only the requested refs.
    refs=[];process=subprocess.Popen(['objdump','-d','--insn-width=16','-M','intel',str(elf_path)],stdout=subprocess.PIPE,text=True)
    for line in process.stdout:
        m=PATTERN.match(line)
        if not m:continue
        op=m[3].strip()
        if '0x12ef0c' in op or re.search(r'\bcall\s+(4b3b5e|4cbb32|4d4878)\b',op):refs.append([int(m[1],16),m[2].replace(' ',''),op])
    require(process.wait()==0,'objdump failure');require([pc for pc,h,op in refs if '0x12ef0c' in op]==COUNTER_SITES,'decoded counter xrefs')
    writers=[pc for pc,h,op in refs if re.match(r'mov\s+DWORD PTR \[rax\+0x12ef0c\],',op)]
    require(writers==[0x4b0945,0x4b3b7d,0x4b3bb3],'explicit writers')
    require(ops[0x4b0945].endswith(',0x2710'),'seed literal')
    fdes=[]
    for line in subprocess.check_output(['readelf','--debug-dump=frames',str(elf_path)],text=True).splitlines():
        m=re.search(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',line)
        if m and int(m[1],16)<=0x4b0945<int(m[2],16):fdes.append([int(m[1],16),int(m[2],16)])
    require(fdes==[[0x4affe1,0x4b0efb]],'seed FDE')
    for slot,symbol in [(0x1e8e4c8,'g_GlobalVariable'),(0x1e8c9e8,'g_GlobalFunction')]:
        r=e.relocations[slot];require(r['symbol']==symbol and r['type']==6 and r['addend']==0,'global relocation')
    require(ops[0x45d3c6].startswith('setb'),'unsigned key comparison')
    return dict(schemaVersion=1,elfSha256=PIN,authority='GS_STATIC_ELF_ONLY',spans=evidence,storeProof=proof,
        exactMethodSymbols=[s['symbol'] for s in e.symbols if s['address']==0x4d4878],
        directReferenceScan=dict(rows=refs,literalDisplacementByteAddresses=hits,explicitCounterWriterSites=writers,
            coverage='All direct decoded calls to three entries and exact executable displacement occurrences; NOT exhaustive alias/indirect/bulk-write proof'),
        seed=dict(globalOffset=0x12ef0c,site=0x4b0945,value=10000,enclosingFde=fdes[0],firstUnclosedCall=dict(site=0x4afff1,target=0xf6d736),
            additionalOpaqueGlobalArgumentCall=0x4b013a,productionInitializerImplemented=False,defaultCounterCreated=False),
        counter=dict(entry=0x4b3b5e,globalOffset=0x12ef0c,sourceWidth=32,firstWrite=0x4b3b7d,conditionalSecondWrite=0x4b3bb3,
            formula='n=(observed+1) mod 2^32; if ((n+1) mod 2^32 & 0x7ff)==0 then n=(n+1) mod 2^32; return n',zeroCanBeReturned=True,
            currentCounterMustBeObserved=True,distinctFromColdPoolOffset14=True,globalStateHostImplemented=False),
        caller=dict(entry=0x4ca9f6,orderedCalls=[[0x4caaa6,0x5ae3ee],[0x4caab2,0x4cbb32],[0x4caac2,0x4d4878],[0x4caace,0x4b9eca],[0x4caaeb,0x4d4c58]],mappedIndexWriteSite=0x4caaf3),
        registry=dict(thisOffset=0x12a880,entry=0x4d4c58,firstSearchCall=[0x4d4c77,0x4d58ac],searchNextCall=[0x4d58ca,0x4d65dc],
            unsignedComparator=0x45d3a8,conditionalPairConstruction=[0x4d4d08,0x4d5902],conditionalInsertion=[0x4d4d1f,0x4d592e],insertionNextCall=[0x4d5967,0x4d6656],
            dereferenceAdds=0x20,returnedMappedValueOffset=4,implemented=False,sourceUniquenessClaim=False),
        nativeExecution=False,worlddbUsed=False)

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',str(ROOT)));p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'Set GS_ELF');n=verify_dependencies(a.dependency_root);proof=build(a.elf,a.dependency_root);path=ROOT/'docs/gs-foundation/npc-identity-store/evidence/identity-contract.json'
    if a.write:path.write_text(json.dumps(proof,indent=2)+'\n')
    else:require(proof==json.loads(path.read_text()),'frozen evidence mismatch')
    print('PASS complete scalar store, seed/counter direct refs and pending registry contract;',n,'dependencies')
