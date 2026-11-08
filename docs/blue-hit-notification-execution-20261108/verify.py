"""Read-only pin check of previously permitted ELF; never executes native code."""
import hashlib,json,pathlib,struct,subprocess
source=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data')
b=source.read_bytes()
assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0];size,count=struct.unpack_from('<HH',b,54)
a,z=0x58ba7e,0x58bcad
for i in range(count):
 kind,flags,offset,va,_,length,_,_=struct.unpack_from('<IIQQQQQQ',b,ph+i*size)
 if kind==1 and va<=a and z<=va+length:
  body=b[offset+a-va:offset+z-va];break
else:raise AssertionError('missing segment')
assert hashlib.sha256(body).hexdigest()=='a9c3dcbd6d1513c54f07ae64bcfccd5145d94dbf224c3d303cd1bd48a594f7a0'
assert body[-1]==0xc3
asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(source)],text=True)
assert asm.count('call')==14
print(json.dumps({'elfSha256':hashlib.sha256(b).hexdigest(),'start':hex(a),'endExclusive':hex(z),'bytes':len(body),'bodySha256':hashlib.sha256(body).hexdigest(),'calls':14,'originalExecuted':False},indent=2))
