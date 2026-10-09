import struct,hashlib,json
from pathlib import Path
r=Path(__file__).resolve().parent;t=r/'tree'
def documents(file):
 b=file.read_bytes();u16=lambda p:struct.unpack_from('<H',b,p)[0];u32=lambda p:struct.unpack_from('<I',b,p)[0]
 assert b[:4]==b'BSJB';p=(16+u32(12)+3)&~3;n=u16(p+2);p+=4;streams={}
 for _ in range(n):
  off,size=u32(p),u32(p+4);end=b.index(0,p+8);name=b[p+8:end].decode();streams[name]=(off,size);p=(end+4)&~3
 p=streams['#~'][0];heaps=b[p+6];valid=struct.unpack_from('<Q',b,p+8)[0];p+=24;rows={}
 for i in range(64):
  if valid>>i&1:rows[i]=u32(p);p+=4
 assert all(i>=48 for i in rows)
 bl=4 if heaps&4 else 2;gd=4 if heaps&2 else 2;blobstart=streams['#Blob'][0]
 def ci(data,pos):
  x=data[pos]
  if x<128:return x,pos+1
  if x<192:return ((x&63)<<8)|data[pos+1],pos+2
  return ((x&31)<<24)|(data[pos+1]<<16)|(data[pos+2]<<8)|data[pos+3],pos+4
 def blob(index):
  z=blobstart+index;l,z=ci(b,z);return b[z:z+l]
 def ix(pos,width):return int.from_bytes(b[pos:pos+width],'little')
 out=[]
 for _ in range(rows.get(48,0)):
  name=blob(ix(p,bl));h=blob(ix(p+bl+gd,bl));p+=2*bl+2*gd
  sep=chr(name[0]);j=1;parts=[]
  while j<len(name):i,j=ci(name,j);parts.append(blob(i).decode())
  path=Path(sep.join(parts))
  if 'obj'in path.parts:continue
  assert path.exists(),path
  actual=hashlib.sha256(path.read_bytes()).digest();assert h==actual,path
  out.append({'source':str(path.relative_to(r)),'sha256':h.hex()})
 return out
suites=['Quest283HostRegistration','Quest283TravelCompatibility','Quest283Atomic','FactionTravelHost','HostUnpublishedRecovery','Quest293Planning','PathResyncHost']
files=[t/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.pdb']+[t/'tests'/s/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.pdb'for s in suites]
files += [r/'red-tree/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.pdb',r/'red-tree/tests/Quest283HostRegistration/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.pdb']
files += [r/'red-ticket-tree/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.pdb',r/'red-ticket-tree/tests/Quest283HostRegistration/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.pdb']
result=[]
for p in files:result.append({'pdb':str(p.relative_to(r)),'pdbSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'documents':documents(p)})
assemblies=[]
for suite in suites:
 p=t/'tests'/suite/'bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
 assemblies.append({'suite':suite,'hostSha256':hashlib.sha256(p.read_bytes()).hexdigest()})
assert len(set(x['hostSha256']for x in assemblies))==1
(r/'FINAL_PDB_PROOF.json').write_text(json.dumps({'allMatch':True,'pdbCount':len(result),'files':result,'sameGreenHostAssemblies':assemblies},indent=2)+'\n');print('PDB all matched',sum(len(x['documents'])for x in result))
