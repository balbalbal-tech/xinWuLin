from pathlib import Path
import hashlib,json,struct,uuid,xml.etree.ElementTree as ET,argparse
R=Path(__file__).resolve().parent; S=R/__import__('os').environ.get('AUDIT_SOURCE','source')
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
  algstr=str(uuid.UUID(bytes_le=guids[16*(alg-1):16*alg]));assert algstr=='8829d00f-11b8-4213-878b-770e8597ac16',algstr
  path=Path(sep.join(parts));rel=str(path.relative_to(S));source=path.read_bytes();assert digest(source)==get(h).hex(),rel
  docs.append(dict(hashes(path),generated='/obj/' in rel or '/bin/' in rel,checksumAlgorithm='SHA256'))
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


ap=argparse.ArgumentParser();ap.add_argument('--configs',nargs='+',default=['Debug','Release']);ap.add_argument('--projects',nargs='+',default=['MobilePlayerBacking','MobileRuntimeAdmission','MobileMetricTransaction','MobileRepeatedProfile','MobileAttributeAdmissionServer']);ap.add_argument('--output',default='PDB_CLOSURE.json');args=ap.parse_args()
pairs=[];documents={};copies=[];seen={}
for cfg in args.configs:
 for project in args.projects:
  folder=S/f'tests/{project}/bin/{cfg}/net8.0';assert folder.is_dir(),folder
  dlls=sorted(folder.glob('*.dll'));assert dlls,folder
  for dll in dlls:
   pdb=dll.with_suffix('.pdb');key=(digest(dll.read_bytes()),digest(pdb.read_bytes()))
   if key in seen:
    copies.append(dict(path=str(dll.relative_to(S)),sha256=key[0],pdbSha256=key[1],sameBindingAs=seen[key]));continue
   b,ss,docs=pdb_read(pdb);binding=bind(dll,b,ss)
   pairs.append(dict(path=str(dll.relative_to(S)),sha256=key[0],**binding,documents=[d['path'] for d in docs]));seen[key]=str(dll.relative_to(S))
   for d in docs:
    if d['path'] in documents:assert documents[d['path']]['sha256']==d['sha256']
    documents[d['path']]=d
assert len(pairs)>0
report={'note':'Read-only PE CodeView/SHA256-bound portable PDB closure; every document checksum matches retained source. No SDK invocation. Identical dependency copies are explicitly bound.', 'assemblies':pairs,'identicalCopies':copies,'uniqueDocuments':list(documents.values()),'counts':{'uniquePairs':len(pairs),'identicalCopies':len(copies),'physicalPairs':len(pairs)+len(copies),'uniqueDocuments':len(documents)}}
(R/args.output).write_text(json.dumps(report,indent=2)+'\n')
print('verified',len(pairs),'unique DLL/PDB bindings',len(copies),'identical copies',len(documents),'unique documents')
