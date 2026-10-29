from pathlib import Path
import re,subprocess,json,hashlib
p=Path(__file__).resolve().parent;elf=p.parents[1]/'toolchain/original-gs/derived.data';b=elf.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
f=subprocess.check_output(['readelf','--debug-dump=frames',str(elf)],text=True);fdes={int(a,16):int(z,16) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',f)}
def decode(a):
 z=fdes[a];s=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True);rows=[]
 for line in s.splitlines():
  parts=line.split('\t')
  if len(parts)<2 or not re.match(r'^\s*[0-9a-f]+:$',parts[0]):continue
  pc=int(parts[0].strip()[:-1],16);code=bytes.fromhex(parts[1]);ins=re.sub(r' <[^>]*>','',parts[2]).strip() if len(parts)>2 else ''
  if ins:rows.append([pc,code,ins])
  elif code:rows[-1][1]+=code
 return rows
queue=[(0xcc89f0,0x4f3858),(0xcc8a16,0x4f387e),(0xcc8a30,0x4f3a04),(0xcc8a52,0x54afe0),(0xcc8a68,0x4f3858),(0xcc8a8e,0x4f387e),(0xcc8aa8,0x4f3a04),(0xcc8aca,0x54afe0)];seen=set();out=[]
while queue:
 a,c=queue.pop(0)
 if (a,c) in seen:continue
 seen.add((a,c));x,y=decode(a),decode(c);assert fdes[a]-a==fdes[c]-c,(hex(a),hex(c),'size');assert len(x)==len(y)
 for (pc,raw,ins),(qc,other,jns) in zip(x,y):
  assert pc-a==qc-c and len(raw)==len(other),(hex(pc),hex(qc),'layout')
  ma=re.fullmatch(r'call\s+([0-9a-f]+)',ins);mb=re.fullmatch(r'call\s+([0-9a-f]+)',jns)
  if ma and mb:
   assert raw[0]==other[0]==0xe8;ta,tb=int(ma[1],16),int(mb[1],16);queue.append((ta,tb));continue
  ja=re.fullmatch(r'(j\w+)\s+([0-9a-f]+)',ins);jb=re.fullmatch(r'(j\w+)\s+([0-9a-f]+)',jns)
  if ja and jb:assert ja[1]==jb[1] and int(ja[2],16)-a==int(jb[2],16)-c and raw==other;continue
  assert ins==jns and raw==other,(hex(pc),hex(qc),ins,jns)
 out.append({'newStart':hex(a),'existingStart':hex(c),'bytes':fdes[a]-a,'newSha256':hashlib.sha256(b[a-0x400000:fdes[a]-0x400000]).hexdigest(),'existingSha256':hashlib.sha256(b[c-0x400000:fdes[c]-0x400000]).hexdigest()})
r={'status':'PASS_STATIC_FULL_FDE_CALLGRAPH_EQUIVALENCE','pairs':out,'pairCount':len(out),'sourceBytesCompared':sum(x['bytes'] for x in out),'normalization':'only direct CALL destination pairing and corresponding internal branch PCs; remaining instruction bytes exact','originalExecuted':False};assert r==json.loads((p/'evidence/map-equivalence.json').read_text());print(r['status'],len(out),r['sourceBytesCompared'])
