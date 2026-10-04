#!/usr/bin/env python3
"""Read-only static ELF/ABI boundary verification; no native code execution."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/atoi-runtime-contract/evidence'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATTERN=re.compile(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)')
def require(b,msg):
 if not b:raise ValueError(msg)
def cstr(data,offset,maximum=256):
 end=data.find(b'\0',offset,min(len(data),offset+maximum));require(end>=offset,'bounded metadata string');return data[offset:end].decode('ascii')
def reader(elf,root):
 p=root/'tools/gs_network/verify_elf.py';pin=json.loads((E/'dependency.json').read_text());require(hashlib.sha256(p.read_bytes()).hexdigest()==pin['readerSha256'],'published reader dependency')
 s=importlib.util.spec_from_file_location('gs_static_reader',p);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);require(m.PIN==PIN,'ELF pin');return m.Elf(elf)
def metadata(e):
 strings=e.sections[struct.unpack_from('<H',e.data,62)[0]];names=e.data[strings[4]:strings[4]+strings[5]]
 sections={cstr(names,s[0]):s for s in e.sections};ds=sections['.dynstr'];dynstr=e.data[ds[4]:ds[4]+ds[5]]
 dynamic=sections['.dynamic'];tags=[struct.unpack_from('<qQ',e.data,i)for i in range(dynamic[4],dynamic[4]+dynamic[5],16)]
 needed=[cstr(dynstr,value)for tag,value in tags if tag==1];require('libc.so.6'in needed,'libc dependency');require(not any(tag in(15,29)for tag,value in tags),'no RPATH/RUNPATH')
 interp=next(p for p in e.segments if p[0]==3);interpreter=cstr(e.data,interp[2]);require(interpreter=='/lib64/ld-linux-x86-64.so.2','interpreter request')
 vn=sections['.gnu.version_r'];off=vn[4];versions={}
 while True:
  ver,count,file,aux,nxt=struct.unpack_from('<HHIII',e.data,off);require(ver==1,'version format');lib=cstr(dynstr,file);a=off+aux
  for _ in range(count):
   hash_,flags,other,name,anext=struct.unpack_from('<IHHII',e.data,a);versions[other]=(lib,cstr(dynstr,name));a+=anext
  if nxt==0:break
  off+=nxt
 symindex=next(i for i,s in enumerate(e.sections)if s==sections['.dynsym']);vs=sections['.gnu.version'];out=[]
 for name,index,plt,got in [('atoi',82,0x44b298,0x1e8e7f0),('setlocale',215,0x44ba98,0x1e8ebf0),('strtol',249,0x44bcb8,0x1e8ed00)]:
  sym=e.symbol_tables[symindex][index];require(sym['symbol']==name and sym['address']==0 and sym['symbolType']==2,'undefined import '+name)
  # Raw ELF symbol section index must be SHN_UNDEF, not merely an address of zero.
  d=sections['.dynsym'];require(struct.unpack_from('<H',e.data,d[4]+index*d[9]+6)[0]==0,'SHN_UNDEF')
  version=struct.unpack_from('<H',e.data,vs[4]+index*2)[0]&0x7fff;require(versions[version]==('libc.so.6','GLIBC_2.2.5'),'version requirement')
  b=e.read(plt,6);require(b[:2]==b'\xff\x25'and plt+6+struct.unpack('<i',b[2:])[0]==got,'PLT target');rel=e.relocations[got];require(rel['type']==7 and rel['symbol']==name,'JUMP_SLOT')
  out.append(dict(symbol=name,dynsymIndex=index,sectionIndex=0,versionIndex=version,requiredVersion='GLIBC_2.2.5',providerSoname='libc.so.6',plt=plt,jumpSlot=got))
 require(('libc.so.6','GLIBC_2.7')in versions.values(),'additional libc requirement')
 return dict(imports=out,needed=needed,interpreter=interpreter,rpath=None,runpath=None,libcVersionRequirements=sorted(name for lib,name in versions.values()if lib=='libc.so.6'),actualRuntimeBuildIdentified=False)
def decode(elf,e):
 out={}
 witness=json.loads((E/'code-witness.json').read_text())
 require(witness['elfSha256']==PIN,'witness ELF pin')
 for pin in witness['nonSecretData']:
  raw=bytes.fromhex(pin['bytesHex']);require(e.read(pin['address'],len(raw))==raw,'exact necessary data witness')
 for pin in witness['codeSpans']:
  start=pin['start'];end=pin['endExclusive'];b=e.read(start,end-start);require(b.hex()==pin['bytesHex'],'exact code span')
  dump=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True);cursor=start
  for line in dump.splitlines():
   m=PATTERN.match(line)
   if not m:continue
   pc=int(m[1],16);h=m[2].replace(' ','');op=' '.join(m[3].split('#')[0].split());require(pc==cursor and e.read(pc,len(h)//2).hex()==h,'instruction bytes');out[pc]=op;cursor+=len(h)//2
  require(cursor==end,'span decode complete')
 return out
def prove(e,ops):
 exact={0xf5b00d:'mov r8d,0x20',0xf5b022:'mov DWORD PTR [rbp-0x14],eax',0xf5b025:'cmp DWORD PTR [rbp-0x14],0x1',0xf5b02f:'mov rdi,rax',0xf5b03b:'mov DWORD PTR [rdx],eax',0xf5b043:'mov edx,DWORD PTR [rbp-0x54]',0xf5b046:'mov DWORD PTR [rax],edx',0xf5b048:'mov eax,DWORD PTR [rbp-0x14]',
  0x4b0024:'lea rsi,[rip+0xead74e]',0x4b002b:'mov edi,0x6',0x4b0035:'mov ecx,0x100000',0x4b0048:'mov rax,QWORD PTR [rip+0x19dd8a9]',
  0xf98bde:'mov ecx,0x0',0xf98bea:'mov esi,0x2',0xf98c2b:'mov edx,0x0',0xf98c30:'mov esi,0x1',0xf98c40:'mov eax,DWORD PTR [rbp-0x4]',0xf98c45:'lea rcx,[rax*4+0x0]',0xf98c4d:'lea rax,[rip+0x5e7f6c]',0xf98c54:'mov eax,DWORD PTR [rcx+rax*1]',0xf98c57:'mov rsi,rdx',0xf98c5a:'mov edi,eax',
  0xfbb928:'lea rsi,[rip+0x845f40]',0xfbb92f:'xor edi,edi',0xfbb93d:'test rax,rax',0xfbb946:'mov edi,0xe'}
 for pc,o in exact.items():require(ops[pc]==o,'instruction '+hex(pc))
 calls={0xf5b01d:0xf5b6f0,0xf5b032:0x44b298,0x4b0030:0x44ba98,0xf98bf2:0xf9fa20,0xf98c01:0xf9f768,0xf98c38:0xf9f9b6,0xf98c5c:0x44ba98,0xfbb938:0x44ba98,0xfbb94b:0x44b9c8}
 for pc,target in calls.items():require(ops[pc].split()[:2]==['call',f'{target:x}'],'call '+hex(pc))
 require([pc for pc,o in ops.items()if 0xf5afd8<=pc<0xf5b052 and o.startswith('call')]==[0xf5b01d,0xf5b032],'only raw cell and atoi calls')
 require(ops[0xf5b029].split()[:2]==['jne','f5b03f']and ops[0xf5b03d].split()[:2]==['jmp','f5b048'],'status/default paths')
 require(not any(o.startswith(('cmp','test','j'))for pc,o in ops.items()if 0x4b0035<=pc<0x4b004f),'startup result not checked before overwrite')
 require(e.read(0x135d779,1)==b'\0'and e.read(0x180186f,1)==b'\0','exact empty strings')
 categories=struct.unpack('<6i',e.read(0x1580bc0,24));require(categories==(6,3,0,4,1,2),'category numbers')
 options=[]
 for i in range(7):
  ptr=struct.unpack('<Q',e.read(0x1c1e1e0+i*8,8))[0]
  if ptr==0:require(i==6,'only terminator');break
  b=bytearray()
  for j in range(16):
   x=e.read(ptr+j,1)
   if x==b'\0':break
   b+=x
  options.append(b.decode('ascii'))
 require(options==['all','collate','ctype','monetary','numeric','time'],'category option names')
 name,fn=struct.unpack('<QQ',e.read(0x1c1e110,16));require(fn==0xf98bce and e.read(name,10)==b'setlocale\0','exact registration pair')
 require(ops[0xfbb940].split()[:2]==['je','fbba0b'],'third locale return branch')
 return dict(tab=dict(call=0xf5b032,receivedRegister='EAX',outputStore=0xf5b03b,outputBytes=4,returnedCellStatusLoad=0xf5b048,errnoCheck=False,integerRangeCheck=False,calleeOverflowResultEstablished=False),
  localeCalls=[dict(site=0x4b0030,containingFunction=0x4affe1,category=6,localeArgument='empty string',returnCheckedBeforeOverwrite=False,globalInitComplete=False),
   dict(site=0xf98c5c,containingFunction=0xf98bce,registrationName='setlocale',registrationPair=0x1c1e110,categoryOptions=dict(zip(options,categories)),localeArgument='pointer returned by 0xf9f9b6(VM argument, 1, null default)',calleeHelpersFullyRecovered=False),
   dict(site=0xfbb938,containingFunction=0xfbb840,category=0,localeArgument='empty string',returnChecked=True,subsequentCall={'site':0xfbb94b,'import':'nl_langinfo','argument':14},originalFunctionNameUnknown=True)],actualLocaleAtNpcLoadUnknown=True)
def scan_calls(elf):
 # Decodes only executable sections; grep-like filtering does not expose unrelated code/data.
 p=subprocess.Popen(['objdump','-d','--no-show-raw-insn','-M','intel',str(elf)],stdout=subprocess.PIPE,text=True);sites=[]
 for line in p.stdout:
  m=re.match(r'\s*([0-9a-f]+):\s+(call|jmp)\s+44ba98(?:\s|$)',line)
  if m:sites.append(int(m[1],16))
 require(p.wait()==0,'full direct-reference scan');require(sites==[0x4b0030,0xf98c5c,0xfbb938],'three direct PLT references');return sites
def build(elf,root,scan=False):
 e=reader(elf,root);proof=dict(elfSha256=PIN,metadata=metadata(e),contract=prove(e,decode(elf,e)),originalCodeExecuted=False,conversionImplemented=False)
 if scan:proof['directLocaleCallsites']=scan_calls(elf)
 return proof
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',ROOT));p.add_argument('--scan-direct-calls',action='store_true');p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'ELF required');proof=build(a.elf,a.dependency_root,a.scan_direct_calls);out=E/'runtime-contract.json'
 if a.write:out.write_text(json.dumps(proof,indent=2)+'\n')
 else:
  expected=json.loads(out.read_text());expected.pop('directLocaleCallsites',None);actual=dict(proof);actual.pop('directLocaleCallsites',None);require(actual==expected,'frozen contract')
 print('PASS original imports/versions, EAX store, three locale call contracts; runtime libc identity remains unknown')
