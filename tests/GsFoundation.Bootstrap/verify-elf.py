#!/usr/bin/env python3
"""Static byte checks only. Never loads or executes the supplied GS executable."""
import hashlib,json,os,struct,sys
from pathlib import Path
elf=Path(os.environ.get('GS_ELF',''))
if not os.environ.get('GS_ELF'):raise SystemExit('Set GS_ELF to the decoder-verified original sample path')
data=elf.read_bytes();checks=[]
def check(ok,name):
 if not ok:raise AssertionError(name)
 checks.append(name)
check(hashlib.sha256(data).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','exact verified GS ELF sha256')
check(data[:6]==b'\x7fELF\x02\x01','ELF64 little-endian input')
check(struct.unpack_from('<HH',data,16)==(2,62),'ET_EXEC x86-64 metadata; never executed')
phoff=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54);segments=[]
for i in range(count):
 p=struct.unpack_from('<IIQQQQQQ',data,phoff+i*size)
 if p[0]==1:segments.append((p[3],p[2],p[5]))
def readva(address,n):
 for va,offset,length in segments:
  if va<=address and address+n<=va+length:return data[offset+address-va:offset+address-va+n]
 raise AssertionError('unmapped source address '+hex(address))
def call(site,target):
 raw=readva(site,5);check(raw[0]==0xe8 and site+5+struct.unpack_from('<i',raw,1)[0]==target,f'call {site:#x} -> {target:#x}')
for site,target in [(0x452259,0xf5590e),(0x45230d,0xf56b28),(0x45232b,0x45b932),(0x4523e5,0xf56b28),(0xf5ec69,0xf81db4)]:call(site,target)
for address,raw,label in [(0x45224a,'ba01000000','normal startup package mode1'),(0x452395,'85c07528','required version nonzero branch, no positivity gate'),(0xf5eaba,'41b940000000','package name getter capacity64'),(0xf5ecca,'837ddc1f0f9ec0','inclusive numeric package key31 limit'),(0xf5ecdf,'bb01000000','package enumeration normal return1 regardless of mount count'),(0x45225e,'bf00000000','Init ignores package loader return before next call')]:
 check(readva(address,len(bytes.fromhex(raw)))==bytes.fromhex(raw),label)
for address,value in [(0x1356bf3,b'\\settings\\gs_version.ini'),(0x1356c72,b'version'),(0x1356c64,b'GameSvrVerion'),(0x1356ce5,b'version.ini'),(0x1356cf7,b'Version'),(0x1356cf1,b'Upper'),(0x1356b8c,b'\\server_package.ini'),(0x1356b84,b'Package'),(0x157bff4,b'Path')]:
 check(readva(address,len(value)+1)==value+b'\0','exact source literal at '+hex(address))
result={'status':'PASS','checks':len(checks),'sampleSha256':hashlib.sha256(data).hexdigest(),'method':'read-only ELF bytes through PT_LOAD address mapping','originalGsExecuted':False,'worlddbRead':False,'checksPassed':checks}
if len(sys.argv)>1:Path(sys.argv[1]).write_text(json.dumps(result,indent=2)+'\n')
print('GS_BOOTSTRAP_STATIC_EVIDENCE PASS checks='+str(len(checks)))
