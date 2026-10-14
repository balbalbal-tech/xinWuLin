from pathlib import Path
import hashlib,json,struct,uuid,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent; S=R/'source'
def digest(b): return hashlib.sha256(b).hexdigest()
def hashes(p):
 b=p.read_bytes(); return {'path':str(p.relative_to(S)),'bytes':len(b),'sha256':digest(b),'gitSha1':hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()}
def u16(b,o):return struct.unpack_from('<H',b,o)[0]
def u32(b,o):return struct.unpack_from('<I',b,o)[0]
def u64(b,o):return struct.unpack_from('<Q',b,o)[0]
def compressed(b,o):
 v=b[o]
 if v<128:return v,o+1
 if v<192:return ((v&63)<<8)|b[o+1],o+2
 assert v<224
 return ((v&31)<<24)|(b[o+1]<<16)|(b[o+2]<<8)|b[o+3],o+4
def pdb_read(p):
 b=p.read_bytes();assert b[:4]==b'BSJB';pos=(16+u32(b,12)+3)&~3;n=u16(b,pos+2);pos+=4;ss={}
 for i in range(n):
  off,sz=struct.unpack_from('<II',b,pos);pos+=8;end=b.index(0,pos);name=b[pos:end].decode();pos=(end+4)&~3;ss[name]=(off,sz)
 to,ts=ss['#~'];t=b[to:to+ts];valid=u64(t,8);pos=24;counts={}
 for i in range(64):
  if valid>>i&1:counts[i]=u32(t,pos);pos+=4
 assert all(k>=48 for k in counts)
 bl,bs=ss['#Blob'];blob=b[bl:bl+bs];go,gs=ss['#GUID'];guids=b[go:go+gs]
 def get(i):l,o=compressed(blob,i);return blob[o:o+l]
 def idx(n):
  nonlocal pos
  v=int.from_bytes(t[pos:pos+n],'little');pos+=n;return v
 docs=[]
 for i in range(counts.get(48,0)):
  name=idx(4 if t[6]&4 else 2);alg=idx(4 if t[6]&2 else 2);h=idx(4 if t[6]&4 else 2);lang=idx(4 if t[6]&2 else 2);v=get(name);sep=chr(v[0]);o=1;parts=[]
  while o<len(v):j,o=compressed(v,o);parts.append(get(j).decode())
  algstr=str(uuid.UUID(bytes_le=guids[16*(alg-1):16*alg]));assert algstr in ('8829d00f-11b8-4213-878b-770e8597ac16','ff1816ec-aa5e-4d10-87f7-6f4963833460'),algstr
  path=Path(sep.join(parts));rel=str(path.relative_to(S));source=path.read_bytes();assert (hashlib.sha256(source) if algstr.startswith('8829') else hashlib.sha1(source)).hexdigest()==get(h).hex(),rel
  docs.append(dict(hashes(path),generated='/obj/' in rel or '/bin/' in rel,checksumAlgorithm='SHA256' if algstr.startswith('8829') else 'SHA1'))
 return b,ss,docs

def bind(p,b,ss):
 pe=p.read_bytes();po=u32(pe,60);assert pe[po:po+4]==b'PE\0\0';opt=po+24;ns=u16(pe,po+6);os=u16(pe,po+20);dd=opt+(112 if u16(pe,opt)==0x20b else 96);rva,size=struct.unpack_from('<II',pe,dd+6*8);secs=[]
 for i in range(ns):
  h=opt+os+i*40;vs,va,rs,rp=struct.unpack_from('<IIII',pe,h+8);secs.append((va,max(vs,rs),rp))
 def raw(r):
  for va,sz,rp in secs:
   if va<=r<va+sz:return rp+r-va
  raise ValueError(r)
 ident=b[ss['#Pdb'][0]:ss['#Pdb'][0]+20]; zero=b[:ss['#Pdb'][0]]+b'\0'*20+b[ss['#Pdb'][0]+20:]; cv=cs=False
 for o in range(raw(rva),raw(rva)+size,28):
  _,stamp,major,minor,ty,sz,rv,ptr=struct.unpack_from('<IIHHIIII',pe,o);v=pe[ptr:ptr+sz]
  if ty==2:assert v[:4]==b'RSDS' and v[4:20]==ident[:16] and struct.pack('<I',stamp)==ident[16:20] and u32(v,20)==1;cv=True
  if ty==19:assert v[:7]==b'SHA256\0' and v[7:]==hashlib.sha256(zero).digest();cs=True
 assert cv and cs
 return {'codeViewPdbIdMatches':cv,'embeddedSha256OfPdbWithIdZeroedMatches':cs,'pdbId':ident.hex(),'pdbSha256':digest(b)}


if __name__=='__main__':
 changes={x['path'] for x in json.loads((R/'CHANGES.json').read_text())}
 inputs=json.loads((R/'BUILD_INPUTS.json').read_text())
 for x in inputs:assert digest((S/x['path']).read_bytes())==x['sha256'],x['path']
 seen={};rows=[];copies=0;documents={};covered=set();rebaseCovered=set()
 rebased={'client/Networking/GameConnection.cs','client/Networking/MobileBootstrap/MobileBootstrapClient.cs'}
 for dll in sorted(S.rglob('*.dll')):
  rel=str(dll.relative_to(S))
  if '/bin/' not in rel or any(x in ('ref','refint','obj') for x in dll.relative_to(S).parts):continue
  pdb=dll.with_suffix('.pdb')
  if not pdb.exists():continue
  key=(digest(dll.read_bytes()),digest(pdb.read_bytes()))
  if key in seen:copies+=1;continue
  b,ss,docs=pdb_read(pdb);binding=bind(dll,b,ss);relevant=[d for d in docs if d['path'] in changes];covered.update(d['path'] for d in relevant)
  rebaseDocs=[d for d in docs if d['path'] in rebased];rebaseCovered.update(d['path'] for d in rebaseDocs)
  rows.append(dict(hashes(dll),**binding,verifiedSourceDocuments=len(docs),changedSourceDocuments=relevant,rebasedDependencyDocuments=rebaseDocs));seen[key]=rel
  for d in docs:
   if d['path'] in documents:assert documents[d['path']]==d['sha256']
   documents[d['path']]=d['sha256']
 assert covered==changes,(covered,changes)
 assert rebaseCovered==rebased,(rebaseCovered,rebased)
 report=dict(status='PASS actual retained DLL/portable-PDB/source checksums',assemblies=rows,identicalCopiedBindings=copies,verifiedUniqueSourceDocuments=len(documents),changedInputsCovered=sorted(covered),allFinalInputsUnchanged=True,rebasedDependencyInputsCovered=sorted(rebaseCovered))
 (R/'PDB_VERIFICATION.json').write_text(json.dumps(report,indent=2)+'\n')
 print('verified',len(rows),'DLL/PDB',copies,'copies',len(documents),'documents',len(covered),'changed source inputs')
