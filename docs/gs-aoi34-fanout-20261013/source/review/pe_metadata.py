"""Read-only ECMA-335 metadata and IL operand decoder; no code execution."""
import struct,hashlib,uuid
from pathlib import Path

def read(path):
 b=Path(path).read_bytes();pe=struct.unpack_from('<I',b,0x3c)[0];assert b[pe:pe+4]==b'PE\0\0'
 n=struct.unpack_from('<H',b,pe+6)[0];os=struct.unpack_from('<H',b,pe+20)[0];op=pe+24;di=op+(112 if struct.unpack_from('<H',b,op)[0]==0x20b else 96)
 seg=[struct.unpack_from('<IIII',b,op+os+40*i+8) for i in range(n)]
 def rva(a):
  for vs,va,sz,o in seg:
   if va<=a<va+sz:return o+a-va
  raise ValueError(hex(a))
 cli=rva(struct.unpack_from('<I',b,di+112)[0]);md=rva(struct.unpack_from('<I',b,cli+8)[0]);assert b[md:md+4]==b'BSJB'
 vl=struct.unpack_from('<I',b,md+12)[0];at=md+16+((vl+3)//4)*4;ns=struct.unpack_from('<H',b,at+2)[0];at+=4;streams={}
 for _ in range(ns):
  o,z=struct.unpack_from('<II',b,at);at+=8;e=b.index(0,at);name=b[at:e].decode();at+=(e-at+4)//4*4;streams[name]=(md+o,z)
 st=streams['#Strings'][0];gu=streams['#GUID'][0];tab=streams['#~'][0];hs=b[tab+6];mask=struct.unpack_from('<Q',b,tab+8)[0];at=tab+24;rows={}
 for t in range(64):
  if mask&(1<<t):rows[t]=struct.unpack_from('<I',b,at)[0];at+=4
 def idx(t):return 2 if rows.get(t,0)<65536 else 4
 def coded(bits,ts):return 2 if max(rows.get(t,0) for t in ts)<(1<<(16-bits)) else 4
 S=4 if hs&1 else 2;G=4 if hs&2 else 2;B=4 if hs&4 else 2
 rs=coded(2,[0,26,35,1]);td=coded(2,[2,1,27]);mr=coded(3,[2,1,26,6,27]);hca=coded(5,[6,4,1,2,8,9,10,0,14,23,20,17,26,27,32,35,38,39,40,42,44,43]);mdr=coded(1,[6,10]);imp=coded(2,[38,35,39])
 sizes={0:2+S+3*G,1:rs+2*S,2:4+2*S+td+idx(4)+idx(6),3:idx(4),4:2+S+B,5:idx(6),6:8+S+B+idx(8),7:idx(8),8:4+S,9:idx(2)+td,10:mr+S+B,11:2+coded(2,[4,8,23])+B,12:hca+coded(3,[6,10])+B,13:coded(1,[4,8])+B,14:2+coded(2,[2,6,32])+B,15:6+idx(2),16:4+idx(4),17:B,18:idx(2)+idx(20),19:idx(20),20:2+S+td,21:idx(2)+idx(23),22:idx(23),23:2+S+B,24:2+idx(6)+coded(1,[20,23]),25:idx(2)+2*mdr,26:S,27:B,28:2+coded(1,[4,6])+S+idx(26),29:4+idx(4),30:8,31:4,32:16+B+2*S,33:4,34:12,35:12+2*B+2*S,36:4+idx(35),37:12+idx(35),38:4+S+B,39:8+2*S+imp,40:8+S+imp,41:2*idx(2),42:4+coded(1,[2,6])+S,43:mdr+B,44:idx(42)+td}
 starts={}
 for t in sorted(rows):assert t in sizes,t;starts[t]=at;at+=sizes[t]*rows[t]
 def u(a,z):return int.from_bytes(b[a:a+z],'little')
 def ss(i):return b[st+i:b.index(0,st+i)].decode()
 def row(t,i):assert 1<=i<=rows[t];return starts[t]+(i-1)*sizes[t]
 assemblies={}
 for i in range(1,rows.get(35,0)+1):a=row(35,i);assemblies[i]=ss(u(a+12+B,S))
 type_refs={}
 for i in range(1,rows.get(1,0)+1):
  a=row(1,i);scope=u(a,rs);name=ss(u(a+rs,S));ns=ss(u(a+rs+S,S));type_refs[i]={'name':ns+'.'+name if ns else name,'scope_table':[0,26,35,1][scope&3],'scope_row':scope>>2}
 types=[]
 for i in range(1,rows.get(2,0)+1):
  a=row(2,i);name=ss(u(a+4,S));ns=ss(u(a+4+S,S));types.append({'name':ns+'.'+name if ns else name,'method_start':u(a+sizes[2]-idx(6),idx(6))})
 def type_name(t,i):
  if t==1:return type_refs[i]['name']
  if t==2:return types[i-1]['name']
  return f'table{t}:row{i}'
 members={}
 for i in range(1,rows.get(10,0)+1):
  a=row(10,i);parent=u(a,mr);t=[2,1,26,6,27][parent&7];members[i]=type_name(t,parent>>3)+'::'+ss(u(a+mr,S))
 method_rows=[]
 for i in range(1,rows.get(6,0)+1):
  a=row(6,i);v=u(a,4);name=ss(u(a+8,S));owner=next(t['name'] for k,t in enumerate(types) if t['method_start']<=i<(types[k+1]['method_start'] if k+1<len(types) else rows[6]+1));code=b''
  if v:
   p=rva(v)
   if b[p]&3==2:code=b[p+1:p+1+(b[p]>>2)]
   else:assert b[p]&3==3;head=4*(u(p,2)>>12);code=b[p+head:p+head+u(p+4,4)]
  method_rows.append({'token':0x06000000+i,'type':owner,'name':name,'rva':v,'il_bytes':len(code),'il_sha256':hashlib.sha256(code).hexdigest(),'code':code})
 def token_name(t):
  kind=t>>24;i=t&0xffffff
  if kind==10:return members[i]
  if kind==6:return method_rows[i-1]['type']+'::'+method_rows[i-1]['name']
  if kind==1:return type_refs[i]['name']
  return f'token0x{t:08x}'
 for m in method_rows:
  c=m.pop('code');a=0;calls=[];ins=[]
  while a<len(c):
   start=a;op=c[a];a+=1
   if op==0xfe:op=0xfe00+c[a];a+=1
   n=0
   if op in set(range(0xe,0x14))|{0x1f}|set(range(0x2b,0x38))|{0xde,0xfe12,0xfe19}:n=1
   elif op in {0x21,0x23}:n=8
   elif op in set(range(0xfe09,0xfe0f)):n=2
   elif op in {0x20,0x22,0x27,0x28,0x29,0x6f,0x70,0x71,0x72,0x73,0x74,0x75,0x79,0x7b,0x7c,0x7d,0x7e,0x7f,0x80,0x81,0x8c,0x8d,0x8f,0xa3,0xa4,0xa5,0xc2,0xc6,0xd0,0xdd,0xfe06,0xfe07,0xfe15,0xfe16,0xfe1c}|set(range(0x38,0x45)):n=4
   elif op==0x45:n=4+4*int.from_bytes(c[a:a+4],'little')
   assert a+n<=len(c),(m,hex(op),a,n)
   raw=c[a:a+n];a+=n
   entry={'offset':start,'opcode':f'{op:x}','operand_hex':raw.hex()};ins.append(entry)
   if op in [0x27,0x28,0x6f,0x73]:calls.append({'offset':start,'opcode':f'{op:x}','target':token_name(int.from_bytes(raw,'little'))})
  m['calls']=calls;m['instructions']=ins
 module=row(0,1);mi=u(module+2+S,G)
 return {'path':str(path),'sha256':hashlib.sha256(b).hexdigest(),'mvid':str(uuid.UUID(bytes_le=b[gu+16*(mi-1):gu+16*mi])),'assembly_refs':assemblies,'type_refs':type_refs,'type_defs':types,'methods':method_rows}
