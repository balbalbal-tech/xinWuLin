"""Read-only pin check of previously permitted ELF; never executes native code."""
import hashlib,json,pathlib,struct,subprocess
source=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data')
b=source.read_bytes()
assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0];size,count=struct.unpack_from('<HH',b,54)
a,z=0x9de8f2,0x9de9bf
for i in range(count):
 kind,flags,offset,va,_,length,_,_=struct.unpack_from('<IIQQQQQQ',b,ph+i*size)
 if kind==1 and va<=a and z<=va+length:
  body=b[offset+a-va:offset+z-va];break
else:raise AssertionError('missing segment')
assert hashlib.sha256(body).hexdigest()=='f4a466498adb809c2ac0af1006f14444a241bdc36108c21a40414d689343bdae'
assert body[-1]==0xc3
asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(source)],text=True)
assert asm.count('call')==6
print(json.dumps({'elfSha256':hashlib.sha256(b).hexdigest(),'start':hex(a),'endExclusive':hex(z),'bytes':len(body),'bodySha256':hashlib.sha256(body).hexdigest(),'calls':6,'originalExecuted':False},indent=2))

def read_va(address,length):
 for i in range(count):
  kind,flags,offset,va,_,segment_size,_,_=struct.unpack_from('<IIQQQQQQ',b,ph+i*size)
  if kind==1 and va<=address and address+length<=va+segment_size:return b[offset+address-va:offset+address-va+length]
 raise AssertionError('missing binding segment')
assert read_va(0x1e97a00,16)==bytes.fromhex('5676460100000000f2e89d0000000000')
assert read_va(0x1467656,17)==b'GetWhoHitNpcMost'+bytes([0])
print('PASS static query name/function binding')
