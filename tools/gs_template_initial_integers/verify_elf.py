#!/usr/bin/env python3
"""Static instruction decoding and bounded argument/write analysis. No emulation."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/template-initial-integers/evidence'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATTERN=re.compile(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s*(.*)')
# column, template offset, width, block start/end, call, local store (0 means output pointer)
ROWS=[(2,0x44,1,0x5f70e1,0x5f7122,0x5f7114,0x5f711c),(3,0x4c,1,0x5f7122,0x5f7163,0x5f7155,0x5f715d),
 (4,0x4d,1,0x5f7163,0x5f71a4,0x5f7196,0x5f719e),(5,0x48,4,0x5f71a4,0x5f71dd,0x5f71db,0),
 (6,0x4e,1,0x5f71dd,0x5f721e,0x5f7210,0x5f7218),(7,0x4f,1,0x5f721e,0x5f725f,0x5f7251,0x5f7259),
 (8,0x50,1,0x5f725f,0x5f72a0,0x5f7292,0x5f729a),(9,0x51,1,0x5f72a0,0x5f72e1,0x5f72d3,0x5f72db),
 (10,0x54,4,0x5f72e1,0x5f731a,0x5f7318,0),(13,0x60,2,0x5f731a,0x5f735c,0x5f734d,0x5f7355),
 (14,0x62,2,0x5f735c,0x5f739e,0x5f738f,0x5f7397),(15,0x64,2,0x5f739e,0x5f73e0,0x5f73d1,0x5f73d9)]
def require(b,msg):
 if not b:raise ValueError(msg)
def module(path,name):
 spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
def load(elf,root):
 reader=module(root/'tools/gs_network/verify_elf.py','readelf');require(reader.PIN==PIN,'reader ELF');e=reader.Elf(elf);f={}
 for start,p in json.loads((E/'function-pins.json').read_text()).items():
  start=int(start,16);end=p['endExclusive'];b=e.read(start,end-start);require(hashlib.sha256(b).hexdigest()==p['sha256'],'function digest');require(b.hex()==p['bytesHex'],'exact function bytes')
  text=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={start}',f'--stop-address={end}',str(elf)],text=True);rows=[];cursor=start
  for line in text.splitlines():
   m=PATTERN.match(line)
   if not m:continue
   pc=int(m[1],16);h=m[2].replace(' ','');op=' '.join(m[3].split('#')[0].split());require(pc==cursor and e.read(pc,len(h)//2).hex()==h,'decoded bytes/continuity');rows.append((pc,h,op));cursor+=len(h)//2
  require(cursor==end,'whole function boundary');f[start]=rows
 return e,f
def prove(f):
 ops={pc:o for rows in f.values()for pc,h,o in rows};out=[]
 for column,offset,width,start,end,call,store in ROWS:
  b=[(pc,o)for pc,h,o in f[0x5f6eec]if start<=pc<end];v=[o for pc,o in b]
  for expected in ['add rdx,0x50','mov rbx,QWORD PTR [rdx]','mov esi,DWORD PTR [rbp-0x20]','mov r8,rdx','mov ecx,0x0',f'mov edx,0x{column:x}','mov rdi,rax']:
   require(v.count(expected)==(2 if expected=='mov rdi,rax' else 1),'getter argument '+str(column)+' '+expected)
  require(ops[call]=='call rbx','vtable integer call');require(len([o for pc,o in b if o.startswith('call')])==2,'only unwrap/getter')
  require(any(o.split()[:2]==['call','4bab46']for pc,o in b),'exact smart wrapper')
  require(not any(o.startswith(('j','test','cmp'))for pc,o in b),'no status-dependent branch')
  if width==4:
   require('lea rdx,[rbp-0x5c0]'in v and f'add rdx,0x{offset:x}'in v,'direct DWORD output pointer')
  else:
   require('lea rdx,[rbp-0x328]'in v,'temporary integer output')
   require(ops[call+2]=='mov eax,DWORD PTR [rbp-0x328]','consume output, not return status')
   expected=f'mov {"BYTE"if width==1 else"WORD"} PTR [rbp-0x{0x5c0-offset:x}],'+('al'if width==1 else'ax')
   require(ops[store]==expected,'low-width store')
  out.append(dict(column=column,defaultValue=0,templateOffset=offset,width=width,call=call,store=store or 'getter writes through output pointer',sourceStatusIgnored=True))
 require([o for pc,h,o in f[0x4bab46]]==['push rbp','mov rbp,rsp','mov QWORD PTR [rbp-0x8],rdi','mov rax,QWORD PTR [rbp-0x8]','mov rax,QWORD PTR [rax]','leave','ret'],'wrapper only loads held pointer')
 require(ops[0x5f6fda].split()[:2]==['call','44b268']and ops[0x5f6fcd]=='mov edx,0x16c','temporary zero not final knowledge')
 require(ops[0x5f73f2]=='add rdx,0x38'and ops[0x5f7413]=='mov edx,0x10'and ops[0x5f741b]=='call rbx','first later string column')
 require(ops[0x5f7431].split()[:2]==['call','4b3a3a'],'next concrete parser')
 require(ops[0x4b3a5f].split()[:2]==['call','44b3e8']and ops[0x4b3abd].split()[:2]==['call','44b298'],'next parser has strcpy/atoi boundary')
 require(ops[0x5f7d16].split()[:2]==['call','5fe38a'],'actual insertion remains later')
 known=set(range(68));written=set()
 for x in out:written.update(range(x['templateOffset'],x['templateOffset']+x['width']))
 require(len(written)==21 and not known.intersection(written),'first group disjoint stores');known|=written
 # Later direct local destinations (not a proof of unreviewed callees' complete side effects).
 later=[(0x68,8),(0x70,16),(0x80,8),(0x88,8),(0x90,4),(0x94,80),(0xe4,4),(0x5c,4),(0xe8,4),(0xec,4),(0x58,2),(0x5a,1),(0xf0,4),(0xf4,80),(0x144,4),(0x158,10),(0x162,10),(0x148,4),(0x14c,4),(0x150,4),(0x154,4)]
 for offset,width in later:require(not written.intersection(range(offset,offset+width)),'later local overlap')
 return dict(integerCalls=out,implementedIntegerCalls=out[:1],knownBytesAtPrefix=69,unmodeledBytes=295,representedValueBytes=364,continuation=0x5f7122,
  twelveCallInventoryKnownBytes=89,twelveCallInventoryImplemented=False,
  nextPendingIntegerCall=out[1],laterStringBoundaryAfterTwelveCalls={'stringColumn':16,'site':0x5f741b,'nextParserSite':0x5f7431,'nextParser':0x4b3a3a,'closed':False},
  laterDirectDestinationRanges=later,laterUnclosedCalleePreservationProven=False,originalMapInsertionExecuted=False,sourceReadiness=False)
def build(elf,root):
 e,f=load(elf,root);proof=prove(f);require(struct.unpack('<Q',e.read(0x1c26a00,8))[0]==0xf5afd8,'exact KTab vtable+50')
 deps=module(ROOT/'tools/gs_template_initial_integers/prepare_dependencies.py','prepare').collect(root)
 return dict(elfSha256=PIN,sourceMethodNameUnknown=True,wholeFunctions=4,proof=proof,dependencyFiles=len(deps),
  separatelyPublishedDependencyUpgrade=json.loads((E/'dependency-upgrade.json').read_text()),
  managedBoundary='NEW private partial value import; full loader/opaque continuation not run; first retained value within this imported fragment only',originalCodeExecuted=False)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',ROOT));p.add_argument('--write',action='store_true');a=p.parse_args();require(a.elf is not None,'ELF required');b=build(a.elf,a.dependency_root);out=E/'field-contract.json'
 if a.write:out.write_text(json.dumps(b,indent=2)+'\n')
 else:require(json.loads(out.read_text())==json.loads(json.dumps(b)),'frozen contract mismatch')
 print('PASS complete local integer prefix, exact wrapper/getter slot, next unclosed boundary and one-file delta')
