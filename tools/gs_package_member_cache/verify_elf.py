#!/usr/bin/env python3
"""Static source proof only; never executes source GS/native code."""
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/package-member-cache/evidence'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES={'init':(0xf81a64,0xf81aa2),'shutdown':(0xf81aa2,0xf81b2a),'clearSlot':(0xf8217e,0xf82340),'rawRead':(0xf82340,0xf823c4),'decodeDispatch':(0xf823c4,0xf824b4),'directorySearch':(0xf82890,0xf82938),'metadata':(0xf82938,0xf82ad4),'allocateDecode':(0xf82ad4,0xf82be2),'findCache':(0xf82be2,0xf82cdc),'insertCache':(0xf82cdc,0xf831b0),'read':(0xf831b0,0xf8351e),'packageIndexGuard':(0xf5ed22,0xf5ed9a)}
CALLS={0xf81a84:0x44b388,0xf81ac1:0x44b1f8,0xf81ad4:0xf8217e,0xf81b07:0x44b158,0xf81b16:0x44af58,0xf821cf:0x13543c0,0xf8224b:0x13543c0,0xf8297c:0xf82be2,0xf82a59:0xf82890,0xf82b09:0x1354b00,0xf82bb5:0xf823c4,0xf82bca:0x13543c0,0xf82e39:0xf8217e,0xf83211:0xf82be2,0xf83276:0xf82ad4,0xf8329b:0xf82cdc,0xf8343e:0x44bfc8,0xf83482:0xf838ca,0xf834d2:0x44bfc8,0xf8350f:0x44b158,0xf5ed87:0xf831b0,0xf82410:0xf82340,0xf82450:0xf82340,0xf82489:0xf83c78,0xf823ae:0xf8129c}
CHECKS={0xf81a73:'7521',0xf81a90:'c70001000000',0xf81af7:'c70000000000',0xf81b22:'c70000000000',0xf82cfb:'83f809',0xf82d16:'8910',0xf82d3c:'8d50ff',0xf82e25:'837de809',0xf82e19:'7306',0xf82c4b:'c74008ffffffff',0xf82cb1:'c74008ffffffff',0xf8321c:'66895004',0xf832a6:'66895004',0xf83377:'c7400c00000000',0xf83453:'89500c',0xf83502:'89500c',0xf83514:'8b45e4',0xf82f46:'c74008ffffffff',0xf82f70:'c7400c00000000',0xf82f9a:'48c70000000000',0xf82fc0:'7508',0xf82fc2:'8b45e4',0xf82fc5:'e9dc010000',0xf8230d:'c700ffffffff',0xf82336:'c7400c00000000',0xf82ab2:'895010',0xf82ab9:'c7400c00000000'}
def need(v,msg):
 if not v:raise ValueError(msg)
def elf(path):
 reader=ROOT/'tools/gs_network/verify_elf.py';need(hashlib.sha256(reader.read_bytes()).hexdigest()=='d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4','reader pin')
 s=importlib.util.spec_from_file_location('elf_reader',reader);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m.Elf(path)
def build(x):
 for a,t in CALLS.items():c=x.read(a,5);need(c[0]==0xe8 and a+5+struct.unpack('<i',c[1:])[0]==t,f'call {a:x}')
 for a,b in CHECKS.items():need(x.read(a,len(bytes.fromhex(b))).hex()==b,f'instruction {a:x}')
 names=['_ZN9XPackFile16ms_ElemFileCacheE','_ZN9XPackFile20ms_nNumElemFileCacheE','_ZN9XPackFile16ms_HasInitializeE','_ZN9XPackFile15ms_ReadCriticalE'];syms=[x.named(n) for n in names]
 need([(s['address'],s['size']) for s in syms]==[(0x49041e0,400),(0x4904370,4),(0x4904374,4),(0x4904380,40)],'source static identities')
 bss=[]
 for s in syms:
  seg=[p for p in x.segments if p[0]==1 and p[3]+p[5]<=s['address'] and s['address']+s['size']<=p[3]+p[6]];need(len(seg)==1,'actual PT_LOAD zero-fill producer');p=seg[0];bss.append(dict(symbol=s['symbol'],address=s['address'],bytes=s['size'],fileBackedEnd=p[3]+p[5],memoryEnd=p[3]+p[6],initialByte=0))
 return dict(schemaVersion=1,elfSha256=hashlib.sha256(x.data).hexdigest(),sourceGlobals=syms,zeroFillProducer=bss,
 functions=[dict(name=n,start=a,end=z,sha256=hashlib.sha256(x.read(a,z-a)).hexdigest()) for n,(a,z) in RANGES.items()],calls=[dict(address=a,target=t) for a,t in CALLS.items()],instructions=[dict(address=a,bytes=b) for a,b in CHECKS.items()],
 init=dict(entry=0xf81a64,onlyMutexThenFlag=True,doesNotClearSlots=True,shutdown=0xf81aa2,countReset=0xf81af7,flagReset=0xf81b22),
 slots=dict(count=10,logicalBytesPerSlot=40,fields={'0':'typed data pointer','8':'id:uint32','12':'length:uint32','16':'package:int32','20':'directory index:int32 retained by clear','24':'usage:uint32','28':'fragment count:uint32','32':'typed fragment table pointer'},match='hint then ascending ID-only scan',hitUsage=4294967295,fullPolicy='decrement each nonzero usage once; unsigned minimum; ties keep earliest; free victim then publish'),
 insertionStoreOrder=[0xf82e5d,0xf82e93,0xf82eca,0xf82ef8,0xf82f20,0xf82f46,0xf82f70,0xf82f9a],
 readOrder=['hint lookup/usage mutation','hint store','miss decode into separate backing','insert cache then update hint','validate package then directory then length','negative cursor to0','EOF cursor=length return0','clamp count','copy target prefix','advance cursor','return copied count'],
 normalDestinationCopies=[0xf8343e,0xf834d2],nonFragmentCopy=0xf8343e,fragmentedBranchExcluded=0xf838ca,
 metadataDecodedLengthStore=0xf82ab2,newProfile=dict(maxPackages=32,maxMemberBytes=8388608,maxOwnedAndPendingBytes=67108864,strictExistingDecoder=True,decodedBackingOwner='cache, not member descriptor'),
 remainingNativeProviders=['pthread init/lock/unlock/destroy','1354b00 malloc','13543c0 delete','f8129c/host seek/read provider','original process globals/unwind'],wholeVfsOrIniWrapperImplemented=False)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();x=elf(a.elf);need(hashlib.sha256(x.data).hexdigest()==PIN,'original ELF identity');text=json.dumps(build(x),indent=2)+'\n';f=E/'cache-contract.json'
 if a.write:f.write_text(text)
 else:need(f.read_text()==text,'frozen static contract')
 print('PASS:12 source spans, PT_LOAD zero-fill/init/shutdown, exact ID-only ten-slot cache and final destination copy ordering')
