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
for site,target in [(0x44c432,0x45220e),(0x44c445,0x452fda),(0x44c456,0x45318a),(0x44c46e,0x452fda),(0x4531ff,0x4536e0),(0x45323d,0x453868),(0x67b668,0x6e8744),(0x67b698,0x6e7f4e),(0x453732,0x47f38e),(0x453747,0x48ed1e),(0x45375c,0x46c2d6),(0x453771,0x465bbc),(0x453786,0x4789cc),(0x45379b,0x48645e),(0x6ce992,0x5aa094),(0x6ceaf0,0x5aa094),(0x6cec4e,0x7aae08),(0x6ced7c,0xe236ae),(0x6cedf8,0x4dc0c2),(0x6cee5b,0xdef9fc),(0x6dcfe7,0x4b9eca),(0x6dd00b,0x4ca324),(0x452feb,0x4862f2),(0x453042,0x4862fc),(0x486326,0x49b640),(0x6ce72c,0x4b9eee)]:call(site,target)
check(readva(0x67b331,2)==bytes.fromhex('7f0a'),'normal gate rejects positive signed result, accepting equality')
check(readva(0x67b4c9,3)==bytes.fromhex('8d5001') and readva(0x67b4d3,3)==bytes.fromhex('89501c'),'core increments frame once at accepted branch')
check(readva(0x4b9ed6,3)==bytes.fromhex('8b4008'),'NPC current-identity getter reads DWORD +8, not named generation')
check(readva(0x4b9efa,11)==bytes.fromhex('8b80380100002500020000'),'neutral primary-expiry bypass is DWORD138 and bit200')
check(readva(0x4862f2,10)==bytes.fromhex('554889e548897df8c9c3'),'4862f2 is an empty boundary, not client shutdown')
for address,base,name in [(0x1c20c50,0x1c20c70,'KCharacter'),(0x1c22590,0x1c20c50,'KNpc'),(0x1c20e00,0x1c20c70,'KPlayer')]:check(struct.unpack('<Q',readva(address+16,8))[0]==base,name+' RTTI direct base')
result={'status':'PASS','checks':len(checks),'sampleSha256':hashlib.sha256(data).hexdigest(),'method':'read-only ELF bytes through PT_LOAD address mapping','originalGsExecuted':False,'worlddbRead':False,'checksPassed':checks}
if len(sys.argv)>1:Path(sys.argv[1]).write_text(json.dumps(result,indent=2)+'\n')
print('GS_LIFECYCLE_STATIC_EVIDENCE PASS checks='+str(len(checks)))
