"""Read-only static analysis of the existing SHA-pinned input; never execute it."""
import hashlib,json,pathlib,struct,subprocess,re
root=pathlib.Path(__file__).resolve().parent
source=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data')
b=source.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0];size,count=struct.unpack_from('<HH',b,54)
segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*size) for i in range(count)]
hits=[]
for kind,flags,offset,va,_,length,_,_ in segments:
 if kind!=1 or not flags&1:continue
 data=b[offset:offset+length];start=0
 while True:
  i=data.find(b'\xe8',start)
  if i<0 or i+5>len(data):break
  start=i+1
  if va+i+5+struct.unpack_from('<i',data,i+1)[0]==0x5e20d2:hits.append(va+i)
frames=subprocess.check_output(['readelf','-wf',str(source)],text=True)
ranges=sorted(set((int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)))
records=[]
for pc in hits:
 bounds=next(((a,z) for a,z in ranges if a<=pc<z),None)
 record={'candidate':hex(pc),'fde':list(map(hex,bounds)) if bounds else None,'verifiedInstruction':False}
 if bounds:
  a,z=bounds
  assert z-a<100000,'Unexpected large caller requires separate review'
  asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(source)],text=True)
  asm=re.sub(r' <[^>]+>','',asm).replace(str(source),'hash-verified-derived-ELF')
  record['verifiedInstruction']=bool(re.search(rf'^\s*{pc:x}:.*\bcall\s+5e20d2\s*$',asm,re.M))
  for kind,flags,offset,va,_,length,_,_ in segments:
   if kind==1 and va<=a<va+length:
    record['bodySha256']=hashlib.sha256(b[offset+a-va:offset+z-va]).hexdigest();break
  (root/f'{a:x}.asm').write_text('\n'.join(line.rstrip() for line in asm.splitlines())+'\n')
 records.append(record)
def virtual_bytes(address, size):
 for kind,flags,offset,va,_,length,_,_ in segments:
  if kind==1 and va<=address and address+size<=va+length:return b[offset+address-va:offset+address-va+size]
 raise ValueError(hex(address))
bindings=[]; start=0; needle=struct.pack('<Q',0x9de76a)
while True:
 i=b.find(needle,start)
 if i<0:break
 start=i+1
 if i<8:continue
 pointer=struct.unpack_from('<Q',b,i-8)[0]
 try:
  raw=virtual_bytes(pointer,100);name=raw.split(b'\0')[0].decode('ascii')
 except (ValueError,UnicodeDecodeError):continue
 if not name or not re.fullmatch('[A-Za-z_][A-Za-z_0-9]*',name):continue
 pair_va=next(va+i-8-offset for kind,flags,offset,va,_,length,_,_ in segments if kind==1 and offset<=i-8<offset+length)
 bindings.append({'pairVa':hex(pair_va),'stringVa':hex(pointer),'name':name,'wrapper':'0x9de76a','pairBytes':b[i-8:i+8].hex()})
a,z=next((a,z) for a,z in ranges if a==0x5e2136)
assert z-a<10000
writer=virtual_bytes(a,z-a)
writer_asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(source)],text=True)
writer_asm=re.sub(r' <[^>]+>','',writer_asm).replace(str(source),'hash-verified-derived-ELF')
(root/'5e2136.asm').write_text('\n'.join(line.rstrip() for line in writer_asm.splitlines())+'\n')
writer_pin={'start':hex(a),'endExclusive':hex(z),'bytes':len(writer),'sha256':hashlib.sha256(writer).hexdigest()}
constant=virtual_bytes(0x1468e78,8)
result={'writerPin':writer_pin,'bindings':bindings,'pushedDouble':struct.unpack('<d',constant)[0],'pushedDoubleBytes':constant.hex(),'elfSha256' :hashlib.sha256(b).hexdigest(),'target':'0x5e20d2','directCallCandidates':records,'originalExecuted':False,'scope':'Direct rel32 candidates confirmed against whole FDE disassembly; no indirect caller or scheduler claim.'}
(root/'caller-evidence.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
