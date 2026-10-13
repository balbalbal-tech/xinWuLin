"""Read-only PE/CLI MethodDef identity parser. No SDK, reflection or code execution."""
import struct,uuid,hashlib
from pathlib import Path

def read_assembly(path):
 b=Path(path).read_bytes(); pe=struct.unpack_from('<I',b,0x3c)[0]
 assert b[pe:pe+4]==b'PE\0\0'
 n=struct.unpack_from('<H',b,pe+6)[0]; optn=struct.unpack_from('<H',b,pe+20)[0]; opt=pe+24
 magic=struct.unpack_from('<H',b,opt)[0]; dirs=opt+(112 if magic==0x20b else 96)
 sections=[]
 for i in range(n):
  o=opt+optn+40*i; vs,va,sz,raw=struct.unpack_from('<IIII',b,o+8); sections.append((va,sz,raw))
 def rva(v):
  for va,sz,raw in sections:
   if va<=v<va+sz: return raw+v-va
  raise ValueError(hex(v))
 cli=rva(struct.unpack_from('<I',b,dirs+14*8)[0]); md=rva(struct.unpack_from('<I',b,cli+8)[0]);assert b[md:md+4]==b'BSJB'
 vl=struct.unpack_from('<I',b,md+12)[0]; at=md+16+((vl+3)//4)*4; streams=struct.unpack_from('<H',b,at+2)[0];at+=4;ss={}
 for _ in range(streams):
  off,sz=struct.unpack_from('<II',b,at); at+=8;end=b.index(0,at);name=b[at:end].decode();at+=(end-at+1+3)//4*4;ss[name]=(md+off,sz)
 st=ss['#Strings'][0];guid=ss['#GUID'][0]; tab=ss.get('#~',ss.get('#-'))[0]
 hs=b[tab+6]; valid=struct.unpack_from('<Q',b,tab+8)[0]; at=tab+24; rows={}
 for t in range(64):
  if valid&(1<<t): rows[t]=struct.unpack_from('<I',b,at)[0];at+=4
 def idx(t): return 2 if rows.get(t,0)<65536 else 4
 def coded(bits,ts): return 2 if max(rows.get(t,0) for t in ts)<(1<<(16-bits)) else 4
 S=4 if hs&1 else 2;G=4 if hs&2 else 2;B=4 if hs&4 else 2
 sizes={0:2+S+G*3,1:coded(2,[0,26,35,1])+S*2,2:4+S*2+coded(2,[2,1,27])+idx(4)+idx(6),3:idx(4),4:2+S+B,5:idx(6),6:8+S+B+idx(8)}
 starts={}
 for t in range(7): starts[t]=at;at+=rows.get(t,0)*sizes[t]
 def integer(at,n): return int.from_bytes(b[at:at+n],'little')
 def string(i):
  z=b.index(0,st+i); return b[st+i:z].decode()
 module=starts[0]; mi=integer(module+2+S,G); mvid=str(uuid.UUID(bytes_le=b[guid+16*(mi-1):guid+16*mi]))
 types=[]
 for i in range(rows.get(2,0)):
  at=starts[2]+i*sizes[2]; name=string(integer(at+4,S));ns=string(integer(at+4+S,S));meth=integer(at+sizes[2]-idx(6),idx(6))
  types.append({'fullName':ns+'.'+name if ns else name,'methodStart':meth})
 result=[]
 for i in range(rows.get(6,0)):
  at=starts[6]+i*sizes[6]; v=integer(at,4); name=string(integer(at+8,S));owner=next(t['fullName'] for k,t in enumerate(types) if t['methodStart']<=i+1<(types[k+1]['methodStart'] if k+1<len(types) else rows[6]+1))
  if not v: continue
  raw=rva(v); lead=b[raw]
  if lead&3==2: start=raw+1;length=lead>>2
  else:
   assert lead&3==3; flags=integer(raw,2);start=raw+4*(flags>>12);length=integer(raw+4,4)
  code=b[start:start+length]
  result.append({'type':owner,'name':name,'flags':integer(at+6,2),'token':0x06000000+i+1,'rva':v,'code':code,'rawIlSha256':hashlib.sha256(code).hexdigest()})
 return {'sha256':hashlib.sha256(b).hexdigest(),'mvid':mvid,'methods':result}

def verify_instruction_encoding(method,dump):
 """Bind dump offsets/opcodes/immediates/branches to original MethodDef bytes.
 Member/string token resolution is reviewed in the actual deterministic dumper;
 token bytes remain independently bound by the MethodDef hash.
 """
 one={'call':0x28,'ret':0x2a,'br.s':0x2b,'brfalse.s':0x2c,'brtrue.s':0x2d,'beq.s':0x2e,'bgt.s':0x30,'ble.s':0x31,'blt.s':0x32,'br':0x38,'beq':0x3b,'switch':0x45,'ldind.u1':0x47,'ldind.i4':0x4a,'stind.i1':0x52,'stind.i4':0x54,'stind.i8':0x55,'add':0x58,'sub':0x59,'and':0x5f,'shr.un':0x64,'conv.i8':0x6a,'conv.u8':0x6e,'ldstr':0x72,'newobj':0x73,'throw':0x7a,'stobj':0x81,'conv.ovf.u2.un':0x87,'conv.ovf.u2':0xb6,'conv.u2':0xd1,'conv.u1':0xd2,'add.ovf':0xd6,'mul.ovf':0xd8,'sub.ovf':0xda,'ldarg.s':0x0e,'ldarga.s':0x0f,'ldloc.s':0x11,'ldloca.s':0x12,'stloc.s':0x13,'ldc.i4.s':0x1f,'ldc.i4':0x20,'ldc.i8':0x21}
 for stem,start,n in [('ldarg.',2,4),('ldloc.',6,4),('stloc.',10,4),('ldc.i4.',0x16,9)]:
  one.update({stem+str(i):start+i for i in range(n)})
 sizes={'call':4,'ldstr':4,'newobj':4,'stobj':4,'ldarg.s':1,'ldarga.s':1,'ldloc.s':1,'ldloca.s':1,'stloc.s':1,'ldc.i4.s':1,'ldc.i4':4,'ldc.i8':8}
 code=method['code'];at=0
 for ins in dump['instructions']:
  assert ins['offset']==at,('IL encoding gap',dump['signature'],at,ins)
  op=ins['opcode'];operand=ins['operand']
  if op=='initobj':assert code[at:at+2]==b'\xfe\x15';at+=2;n=4
  else:
   assert op in one,('Unknown verifier opcode',op)
   assert code[at]==one[op],('Opcode/raw mismatch',op,at,code[at]);at+=1;n=sizes.get(op,0)
  if op=='switch':
   count=int.from_bytes(code[at:at+4],'little');end=at+4+4*count
   vals=[end+int.from_bytes(code[at+4+4*i:at+8+4*i],'little',signed=True) for i in range(count)]
   assert vals==operand;at=end;continue
  if op.startswith(('br','beq','bgt','ble','blt')):
   n=1 if op.endswith('.s') else 4
   assert operand==at+n+int.from_bytes(code[at:at+n],'little',signed=True)
  elif op in ['ldarg.s','ldarga.s','ldloc.s','ldloca.s','stloc.s']:
   assert operand==int.from_bytes(code[at:at+n],'little')
  elif op in ['ldc.i4.s','ldc.i4','ldc.i8']:
   assert operand==int.from_bytes(code[at:at+n],'little',signed=True)
  at+=n
 assert at==len(code),('IL byte coverage mismatch',at,len(code))
 return len(code)
