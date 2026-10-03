#!/usr/bin/env python3
"""Static transport-boundary verifier. Reads approved ELF bytes; never loads/executes GS or libraries."""
import argparse,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
VTABLES={'_ZTV20KG_AsyncSocketStream':(0x1c20780,128),'_ZTV17KG_SocketAcceptor':(0x1c20800,56),'_ZTV23KG_SecuritySocketStream':(0x1c20880,128),'_ZTV15KG_SocketStream':(0x1c20900,128),'_ZTV16IKG_SocketStream':(0x1c20980,128),'_ZTV9KG_Buffer':(0x1c20540,136)}
SLOTS={0x1c20780:{0x10:0x4aa144,0x38:0x4aab84,0x50:0x4ac03e,0x58:0x4ac05e,0x60:0x4ac08e,0x68:0x4ac070},0x1c20540:{0x18:0x4a39fe,0x20:0x4a3a10}}
CHECKS={
0x48662d:'4883c038',0x486646:'ffd0',0x486757:'4883c018',0x486772:'4883c020',
0x4aa1a5:'488d5210488910',0x4aa2a0:'48c7809000000004000000',
0x4aabb0:'4883f804',0x4aabcb:'4883f802',0x4aabee:'b805000000',0x4aabf5:'b803000000',
0x4aaceb:'8b00',0x4aad1e:'0fb700',0x4aad62:'3b45c4',0x4aad65:'7236',
0x4aada4:'8b4060',0x4aada7:'3b45c4',0x4aadaa:'7336',
0x4aaf8a:'2945c4',0x4ab032:'895070',0x4ab07d:'ffd2',0x4ab0d8:'c745b8fdffffff',0x4ab199:'ffd3',
0x486086:'c744240802000000',0x48608e:'c7042400000000',0x48609b:'41b800200000',
0x4ab6c9:'8b7d80',0x4ab6cc:'897c2408',0x4ab6c5:'897c2410',
0x4aa43b:'8b4518',0x4aa455:'8b5520',0x4ac084:'48899090000000',
0x4a79ef:'be02000000',0x4aa009:'be02000000',0x4a3a0a:'488b4020',0x4a3a1c:'8b401c',0x4a3b3b:'89501c'}
CALLS={0x48649b:0x4abb42,0x48650d:0x49c282,0x48680c:0x486894,0x4860b0:0x4ab2f8,
0x4abb9a:0x4ab78a,0x4abbbc:0x4ab9ce,0x4ab84c:0x4ab4e6,0x4ab63a:0x4aa182,0x4ab6d8:0x4aa2ca,
0x4ab5ac:0x44bc28,0x4abaca:0x44b6f8,0x4aaece:0x44be38,0x4aae51:0x44b028,0x4ab017:0x44bfc8,
0x4aafab:0x4a2e48,0x4aa443:0x4a73f6,0x4aa45d:0x4abbdc,0x4abc03:0x4a74fb,0x4ab5fd:0x4a77fe}
GOTS={0x1e89a58:'_ZTV20KG_AsyncSocketStream',0x1e8c128:'_ZTV9KG_Buffer',0x1e89c68:'_Z13KSG_EncodeBufmPhPj',0x1e8e3f8:'_Z13KSG_DecodeBufmPhPj',0x1e8df38:'Encrypt',0x1e8d8c0:'Decrypt',0x1e89d10:'_Z19KSG_EncodeBufSimplemPhPj',0x1e89f78:'_Z19KSG_DecodeBufSimplemPhPj',0x1e8a7d0:'_Z17KSG_EncodeDynamicmPhPj',0x1e89e00:'_Z17KSG_DecodeDynamicmPhPj',0x1e8a088:'_Z19KSG_GenIdentifyCodePhPj',0x1e8c8d8:'_Z22KSG_VerifyIdentifyCodePhPj'}
RANGES=[(0x48645e,0x486894),(0x4ab2f8,0x4ab472),(0x4abb42,0x4abbdc),(0x4ab4e6,0x4ab78a),(0x4aa182,0x4aa2ca),(0x4aa2ca,0x4aa50e),(0x4aab84,0x4ab230),(0x4a73f6,0x4a74fb),(0x4a74fb,0x4a75cb),(0x4ac03e,0x4ac0be),(0x4a2e48,0x4a2ef2)]
NEEDED=['libdl.so.2','libpthread.so.0','librt.so.1','libstdc++.so.6','libm.so.6','libgcc_s.so.1','libc.so.6','ld-linux-x86-64.so.2']
def parser(path):
 s=importlib.util.spec_from_file_location('gs_elf_reader',path);v=importlib.util.module_from_spec(s);s.loader.exec_module(v);return v

def build(elf_path,parser_path):
 v=parser(parser_path);e=v.Elf(elf_path);require=v.require
 vt=[]
 for symbol,(address,size) in VTABLES.items():
  original=e.named(symbol);require((original['address'],original['size'])==(address,size),'vtable symbol mismatch')
  words=list(struct.unpack('<'+'Q'*(size//8),e.read(address,size)))
  for offset,target in SLOTS.get(address,{}).items():require(words[2+offset//8]==target,'vtable slot mismatch')
  vt.append(dict(symbol=symbol,address=address,addressPoint=address+16,size=size,rawWords=words))
 for address,code in CHECKS.items():require(e.read(address,len(bytes.fromhex(code))).hex()==code,f'instruction mismatch {address:x}')
 for address,target in CALLS.items():
  b=e.read(address,5);require(b[0]==0xe8 and address+5+struct.unpack('<i',b[1:])[0]==target,f'call mismatch {address:x}')
 bindings=[]
 for address,symbol in GOTS.items():
  r=e.relocations[address];require(r['type']==6 and r['addend']==0 and r['symbol']==symbol,'GOT binding mismatch')
  bindings.append(dict(got=address,symbol=symbol,address=r['address']))
 branches=[0x135cfb4+n for n in struct.unpack('<5i',e.read(0x135cfb4,20))]
 require(branches==[0x4a7465,0x4a7477,0x4a748f,0x4a74a7,0x4a74bf],'transform selector branches')
 needed=[]
 for s in e.sections:
  if s[1]!=6:continue
  strings=e.sections[s[6]];data=e.data[strings[4]:strings[4]+strings[5]]
  for off in range(s[4],s[4]+s[5],16):
   tag,value=struct.unpack_from('<qQ',e.data,off)
   if tag==1:needed.append(data[value:data.find(b'\0',value)].decode())
 require(needed==NEEDED,'DT_NEEDED changed')
 diagnostics={0x135d4d4:'Recv',0x135d400:'uPackSize > (unsigned int)(PackHeaderLen)',0x135d430:'uPackSize <= m_uRecvBufferSize',0x135ad80:'/libDynamicPwdLogin.so',0x135ad97:'CreateDynamicPwdLogin'}
 for address,label in diagnostics.items():require(e.read(address,len(label)+1)==label.encode()+b'\0','diagnostic mismatch')
 result=dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=PIN,vtables=vt,relocationBindings=bindings,
  instructionChecks=[dict(address=a,bytes=b) for a,b in CHECKS.items()],directCalls=[dict(address=a,target=b) for a,b in CALLS.items()],
  codeRanges=[dict(start=a,endExclusive=b,sha256=hashlib.sha256(e.read(a,b-a)).hexdigest(),exactDynamicSymbols=[s['symbol'] for s in e.symbols if s['address']==a]) for a,b in RANGES],
  diagnostics=[dict(address=a,text=b) for a,b in diagnostics.items()],neededLibraries=needed,
  transformSelectorBranches=[dict(selector=i-1,target=a) for i,a in enumerate(branches)],
  framing=dict(lengthFieldWidths=[2,4],byteOrder='little-endian x86 direct integer load',lengthIncludesHeader=True,optionalIdentifyByte=True,strictlyPositivePayload=True,maxTotal='actual receive-buffer capacity at object+0x60',initialAsyncWidth=4,clientInitTransformSelector=0,clientInitIdentifySelector=2,initialClientHeaderBytes=5,callbackAlgorithmsImplemented=False),
  boundaries=dict(nativeCodeExecuted=False,portsOpened=False,keysPasswordsTokensExtracted=False,authenticationOrArbiterBypassed=False,managedFramerImplemented=False,unityCompatibilityEstablished=False))
 return json.dumps(result,ensure_ascii=False,indent=2)+'\n'

def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
 if a.elf is None:p.error('--elf or GS_ELF required')
 result=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/transport/evidence/transport-evidence.json'
 if a.write:path.write_text(result)
 elif path.read_text()!=result:raise ValueError('transport evidence artifact mismatch')
 print(f'PASS pinned ELF: {len(VTABLES)} vtables, {len(CHECKS)} instruction sites, {len(CALLS)} direct calls, {len(GOTS)} relocations, selector branches and DT_NEEDED; static only')
if __name__=='__main__':main()
