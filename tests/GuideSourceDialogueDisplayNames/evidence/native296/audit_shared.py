# Read-only metadata audit: never loads CLR code or runs the product.
from pathlib import Path
import struct,hashlib,json
root=Path('/workspace/scratch/82170c2f696a');p=root/'xinwulin-clean-clone-20261108/tests/CurrentSharedIdentity/Build/bin/Release/net8.0/Jianxia2.Shared.pdb';d=p.read_bytes();u=lambda o:struct.unpack_from('<I',d,o)[0];o=(16+u(12)+3)&~3;n=struct.unpack_from('<H',d,o+2)[0];o+=4;ss={}
for _ in range(n):
 a,b=u(o),u(o+4);e=d.index(0,o+8);ss[d[o+8:e].decode()]=(a,b);o=(e+4)&~3
t=d[ss['#~'][0]:sum(ss['#~'])];b=d[ss['#Blob'][0]:sum(ss['#Blob'])];valid=struct.unpack_from('<Q',t,8)[0];o=24;rows={}
for i in range(64):
 if valid>>i&1:rows[i]=struct.unpack_from('<I',t,o)[0];o+=4
assert min(rows)==48
def ci(b,i):
 x=b[i]
 if x<128:return x,i+1
 if x<192:return((x&63)<<8)|b[i+1],i+2
 return((x&31)<<24)|(b[i+1]<<16)|(b[i+2]<<8)|b[i+3],i+4
def blob(i):n,j=ci(b,i);return b[j:j+n]
bs=4 if t[6]&4 else 2;gs=4 if t[6]&2 else 2;docs={}
for _ in range(rows[48]):
 ni=int.from_bytes(t[o:o+bs],'little');o+=bs+gs;hi=int.from_bytes(t[o:o+bs],'little');o+=bs+gs;nb=blob(ni);j=1;parts=[]
 while j<len(nb):i,j=ci(nb,j);parts.append(blob(i).decode())
 name=chr(nb[0]).join(parts);assert name not in docs;docs[name]=blob(hi).hex();assert hashlib.sha256(Path(name).read_bytes()).hexdigest()==docs[name],name
H=lambda b:hashlib.sha256(b).hexdigest();assert len(docs)==267
pe=p.with_suffix('.dll').read_bytes();peoff=int.from_bytes(pe[60:64],'little');coff=peoff+4;sections=int.from_bytes(pe[coff+2:coff+4],'little');optsize=int.from_bytes(pe[coff+16:coff+18],'little');opt=coff+20;magic=int.from_bytes(pe[opt:opt+2],'little');dd=opt+(112 if magic==523 else 96);rva,size=struct.unpack_from('<II',pe,dd+48);sec=opt+optsize
def off(rva):
 for i in range(sections):
  vsize,va,rawsize,raw=struct.unpack_from('<IIII',pe,sec+i*40+8)
  if va<=rva<va+max(vsize,rawsize):return raw+rva-va
 raise ValueError(rva)
base=off(rva);ident=d[ss['#Pdb'][0]:ss['#Pdb'][0]+20];norm=bytearray(d);norm[ss['#Pdb'][0]:ss['#Pdb'][0]+20]=bytes(20);checks=[]
for i in range(size//28):
 _,stamp,_,_,ty,n,_,ptr=struct.unpack_from('<IIHHIIII',pe,base+i*28);data=pe[ptr:ptr+n]
 if ty==2:
  assert data[:4]==b'RSDS' and data[4:20]==ident[:16] and int.from_bytes(data[20:24],'little')==1 and stamp==int.from_bytes(ident[16:20],'little');checks.append('CodeView_GUID_Age1_Stamp')
 if ty==19:
  algo,checksum=data.split(b'\0',1);assert algo==b'SHA256' and checksum==hashlib.sha256(norm).digest();checks.append('normalized_PDB_checksum')
assert len(checks)==2
receipt=json.loads((root/'xinwulin-clean-clone-20261108/tests/CurrentSharedIdentity/identity-receipt.json').read_text())['shared']
assert docs==receipt['documents']
assert H(pe)==receipt['peSha256'] and H(d)==receipt['pdbSha256']
print(json.dumps({'peSha256':H(pe),'pdbSha256':H(d),'documents':len(docs),'all_current_source_sha_match':True,'pe_pdb_checks':checks,'runtime_loaded_identity':'pending native execution'},indent=2))
