#!/usr/bin/env python3
"""Static instruction/operand proof for Specified caller and bounded append; not native execution."""
import argparse,hashlib,importlib.util,json,re,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/momentum-specified/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
b=load('bounded',ROOT/'tools/gs_player_independent_87220/bounded.py')
RANGES={0xa8d631:0xa8dc0c,0xa940d0:0xa94128,0xa94128:0xa94761,0xa94762:0xa94edc,0x45d136:0x45d148,0x4acc5c:0x4acc87,0x4f3770:0x4f3857,0x4f58fe:0x4f5929,0x464aa0:0x464ac3}
PAIR=[0xa8d6c4,0xa8d72e,0xa8d799,0xa8d804,0xa8d86f,0xa8d8d7]
FIRST=[0xa8d6d8,0xa8d743,0xa8d7ae,0xa8d819,0xa8d884,0xa8d8ec]
SECOND=[0xa8d6e8,0xa8d753,0xa8d7be,0xa8d829,0xa8d891,0xa8d8f9]
def build(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);fs={a:b.decode(elf,path,a,z) for a,z in RANGES.items()};rows={va:row for f in fs.values() for va,row in f.items()}
 def op(site,wanted):b.require(rows[site][1]==wanted,f'operand {site:x}')
 def call(site,target):
  raw=bytes.fromhex(rows[site][0]);b.require(raw[0]==0xe8 and site+5+struct.unpack('<i',raw[1:])[0]==target,f'call {site:x}')
 for site,target in [(0xa8d680,0xa940d0),(0xa8d996,0xa94142),(0xa9417d,0xa942ec),(0xa9419f,0xa94762),(0xa941b5,0xa94356),(0xa94547,0xa942ec),(0xa9458f,0xa94a0a),(0xa945d9,0xa94a0a),(0xa9460f,0xa94a6e),(0xa94664,0xa947e4),(0xa94bd7,0x1355000),(0xa94af3,0x13543c0),(0xa9430c,0x45d136),(0xa94e24,0x45d136),(0xa8d9fb,0x44b208),(0xa8da1d,0x44b5c8),(0xa8da83,0x44b008),(0xa8da99,0x44b298),(0xa8daac,0x44b298),(0xa8db1e,0x44b298),(0xa8dae3,0x4f3770),(0xa8db3e,0x4f3770),(0xa8daf5,0xa941bc),(0xa8db50,0xa941bc),(0xa8db9c,0x44bfb8),(0xa8dbfb,0x45b8e8),(0x4f3820,0x4f58fe),(0x4f3837,0x4f592a)]:call(site,target)
 for site,wanted in {0xa8d9bf:'mov    r9d,0x200',0xa8da62:'cmp    DWORD PTR [rbp-0x14],0x7',0xa8da68:'mov    DWORD PTR [rbp-0x14],0x7',0xa8dab4:'cmp    DWORD PTR [rbp-0x1c],0x0',0xa8dac4:'jl     a8db5a',0xa8db0e:'setle  al',0xa8dafd:'mov    DWORD PTR [rbx],eax',0xa8db58:'mov    DWORD PTR [rbx],eax',0xa8db7f:'add    DWORD PTR [rbp-0x34],0x1',0xa8dbb0:'add    rdx,0x30',0xa8dbc4:'call   rdx',0xa8dbcd:'jne    a8d676',0xa9418a:'lea    rdx,[rax+0x38]',0xa94192:'mov    QWORD PTR [rax+0x8],rdx',0xa94392:'je     a944a5',0xa94674:'mov    QWORD PTR [rax],rdx',0xa94682:'mov    QWORD PTR [rax+0x8],rdx',0xa946ad:'mov    QWORD PTR [rax+0x10],rdx',0xa94c94:'movabs rax,0x492492492492492',0x45d142:'mov    rax,QWORD PTR [rbp-0x10]',0x4f3807:'mov    DWORD PTR [rbp-0x14],0x0',0x4f5924:'mov    DWORD PTR [rax+0x4],edx',0x464abe:'setl   al'}.items():op(site,wanted)
 for site in PAIR:op(site,'call   rbx')
 for site in FIRST+SECOND:b.require(rows[site][1].startswith('mov    DWORD PTR [rbp'),'actual fallback DWORD store')
 b.require(all(a<c<d for a,c,d in zip(PAIR,FIRST,SECOND)),'pair call then fallback first then second')
 def string(a):return elf.read(a,64).split(b'\0')[0]
 b.require(string(0x148a7a8)==b'WorldID' and string(0x148a7b0)==b',' and string(0x148a7b2)==b'Specified_%d','literal byte identities')
 b.EXTENT=56;b.GOT={};b.MEMSET={0xa940ed:(('self',0),0,24),0xa94107:(('self',24),0,24),0xa94121:(('self',48),0,8)}
 constructor,memory=b.analyze({0xa940d0:fs[0xa940d0]},0xa940d0,{i:0xa5 for i in range(56)});b.require(len(constructor['writes'])==3 and all(memory[x]==0 for x in range(56)),'actual temporary constructor')
 symbols=[elf.named(x) for x in ['_ZN15KPlayerMomentum29ms_sGeneralMomentumChangeRuleE','_ZN15KPlayerMomentum34ms_vecSpecifiedMomentumChangeRulesE','_ZN15KPlayerMomentum32ms_mapWorldID2SpecifiedRuleIndexE']]
 b.require([(s['address'],s['size']) for s in symbols]==[(0x367a920,56),(0x367a960,24),(0x367a980,48)],'actual global footprints')
 return dict(schemaVersion=1,elfSha256=hashlib.sha256(elf.data).hexdigest(),sourceGlobals=symbols,normalTemporaryConstructor=constructor,
 specifiedOrder=dict(pairCalls=PAIR,fallbackFirstStores=FIRST,fallbackSecondStores=SECOND,scalarCalls=[0xa8d93d,0xa8d980],append=0xa8d996,worldGetter=0xa8d9d9,nextIndex=0xa8db7f,nextName=0xa8db9c,sectionExists=0xa8dbc4),
 vector=dict(recordBytes=56,headerBytes=24,inCapacityCopiesQwords=7,growth='size+max(size,1), source maximum/overflow check',allocate=0x1355000,release=0x13543c0,normalPublication=[0xa94674,0xa94682,0xa946ad],generalInsertionBranchExcluded=[0xa94398,0xa944a5],nativeExceptionPathsNotExecuted=True),
 world=dict(capacity=512,logicalDataLimit=511,rangeLeftDataLimit=7,positiveOnly=True,inclusiveRange=True,firstHyphen=True,commaSkipsEmpty=True,newKeyDefaultValue=0,mappedValue='current actual vector size minus one',mapNativeBodyImplemented=False,newAdapter='private reuse of Recovered_IdentityRegistry.New_ForTemplateQuery8192',inherited40ByteNodeAccountingIsNotMomentumNativeNodeSize=True),
 newBounds=dict(maxRules=256,maxUniqueIds=8192,maxRangeLength=8192,maxMapWriteAttempts=262144,maxRangeEnd=2147483646,maxSingleId=2147483647),
 originalResourceAndFlagBoundary=dict(normalRelease=0xa8dbfb,normalReleaseTarget=0x45b8e8,nativeReleaseImplemented=False,nativeFlagWritten=False,wholeNativeLoaderCompleted=False),
 functions=[dict(begin=a,endExclusive=z,sha256=hashlib.sha256(elf.read(a,z-a)).hexdigest(),instructions=[[va,*row] for va,row in fs[a].items()]) for a,z in RANGES.items()])
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';f=E/'specified-contract.json'
 if a.write:f.write_text(out)
 else:b.require(f.read_text()==out,'frozen contract differs')
 print('PASS: exact Specified caller order, temporary writes, bounded append/source allocator boundaries and WorldID primitives; NEW map profile distinct')
if __name__=='__main__':main()
