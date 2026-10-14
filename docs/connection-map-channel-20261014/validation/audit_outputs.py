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


def load_closure():
    root=R/'overlay/docs/connection-map-channel-20261014'; report=json.loads((root/'PDB_CLOSURE.json').read_text())
    if 'uniqueDocuments' in report:return report
    for key,segments in [('uniqueDocuments','documentSegments'),('identicalCopies','copySegments')]:
        rows=[]
        for x in report[segments]:
            b=(root/x['path']).read_bytes();assert len(b)==x['bytes'] and digest(b)==x['sha256'];rows.extend(json.loads(b))
        report[key]=rows
    return report

if __name__=='__main__':
    assemblies=[];documents={};copies=[];external=[];seen={}
    for dll in sorted(S.rglob('*.dll')):
        rel=str(dll.relative_to(S))
        if '/bin/' not in rel or any(x in ('ref','refint','obj') for x in dll.relative_to(S).parts):continue
        pdb=dll.with_suffix('.pdb')
        if not pdb.exists():external.append(hashes(dll));continue
        key=(digest(dll.read_bytes()),digest(pdb.read_bytes()))
        if key in seen:
            copies.append(dict(hashes(dll),pdbSha256=key[1],sameBindingAs=seen[key]));continue
        b,ss,docs=pdb_read(pdb);binding=bind(dll,b,ss)
        row=dict(hashes(dll),**binding,documents=[d['path'] for d in docs]);assemblies.append(row);seen[key]=rel
        for d in docs:
            if d['path'] in documents:assert documents[d['path']]['sha256']==d['sha256']
            documents[d['path']]=d
    report={'note':'Retained physical input bytes verified against portable PDB document SHA256/SHA1 checksums; PE CodeView/PDB checksum verified. Identical copied outputs explicitly bound. Third-party no-PDB libraries listed separately, not source-verified.',
        'assemblies':assemblies,'identicalCopies':copies,'uniqueDocuments':list(documents.values()),'externalNoPdb':external}
    root=R/'overlay/docs/connection-map-channel-20261014'; doclist=report.pop('uniqueDocuments'); copylist=report.pop('identicalCopies')
    ids={x['path']:i for i,x in enumerate(doclist)}
    for row in report['assemblies']:row['documentIds']=[ids[p] for p in row.pop('documents')]
    for key,rows,amount,prefix in [('documentSegments',doclist,400,'PDB_DOCUMENTS'),('copySegments',copylist,250,'PDB_COPIES')]:
        report[key]=[]
        for start in range(0,len(rows),amount):
            name=f'{prefix}_{start//amount:03d}.json';b=(json.dumps(rows[start:start+amount],indent=2)+'\n').encode();(root/name).write_bytes(b)
            report[key].append({'path':name,'bytes':len(b),'sha256':digest(b),'rows':len(rows[start:start+amount])})
    report['counts']={'assemblies':len(assemblies),'identicalCopies':len(copies),'uniqueDocuments':len(documents),'externalNoPdb':len(external)}
    (root/'PDB_CLOSURE.json').write_text(json.dumps(report,indent=2)+'\n')
    print('verified',len(assemblies),'unique DLL/PDB bindings,',len(copies),'copies,',len(documents),'source documents;',len(external),'external libraries')
