from pathlib import Path
import struct,hashlib,json,zlib,configparser,collections
import os
OUT=Path(os.environ.get('GS_SPAWN_AUDIT_DIR',str(Path(__file__).resolve().parent)))
if not os.environ.get('GS_MAPS_PAK'):
 raise SystemExit('Provide the original maps_s.pak through GS_MAPS_PAK or verify_priority.py --maps-pak.')
PAK=Path(os.environ['GS_MAPS_PAK'])
b=PAK.read_bytes();assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()=='ef81bca6a2989c585b2456036b11f3bec0ad2337'
count,index,data,crc=struct.unpack_from('<4I',b,4); assert len(b)==index+16*count and zlib.crc32(b[index:])==crc
entries={x[0]:x for x in struct.iter_unpack('<4I',b[index:])};assert len(entries)==count

def hashpath(path):
 h=0
 for i,c in enumerate(path):
  if 65<=c<=90:c+=32
  elif c==47:c=92
  c=c if c<128 else c-256
  h=(h+(i+1)*c)&0xffffffff
  if h>=0x8000000b:h-=0x8000000b
  h=(-17*h)&0xffffffff
 return h^0x12345678

def decompress(src,expected):
 pos=0;bits=0;out=bytearray();last=1
 def byte():
  nonlocal pos
  v=src[pos];pos+=1;return v
 def bit():
  nonlocal bits
  bits=bits*2 if bits&0x7f else byte()*2+1
  return (bits>>8)&1
 while True:
  while bit():out.append(byte())
  off=1
  while True:
   off=off*2+bit()
   assert off<=0x1000002
   if bit():break
  if off==2:off=last
  else:
   off=((off-3)*256+byte())&0xffffffff
   if off==0xffffffff:break
   off+=1;last=off
  length=bit()*2+bit()
  if length==0:
   length=1
   while True:
    length=length*2+bit(); assert length<=expected
    if bit():break
   length+=2
  length+=(1 if off>0xd00 else 0)+1
  assert off<=len(out) and length<=expected-len(out)
  for _ in range(length):out.append(out[-off])
 assert pos==len(src) and len(out)==expected
 return bytes(out)

def decode(src,size,flags):
 method=flags&0xf0000000
 if method==0:assert len(src)==size;return src
 if method==0x20000000:return decompress(src,size)
 assert method==0x10000000
 n,off=struct.unpack_from('<II',src);out=b''
 for i in range(n):
  p,s,f=struct.unpack_from('<III',src,off+i*12);out+=decode(src[p:p+(f&0x7ffffff)],s,f)
 assert len(out)==size;return out

members={}
def read(path,save=False):
 p=path.encode('gbk') if isinstance(path,str) else path; e=entries.get(hashpath(p))
 if e is None:return None
 k,o,s,f=e;raw=decode(b[o:o+(f&0x7ffffff)],s,f)
 record=dict(path=p.decode('gbk'),pathHex=p.hex(),fileId=k,archiveOffset=o,decodedSize=s,sizeFlags=f,sha256=hashlib.sha256(raw).hexdigest(),gitBlob=hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest())
 members[p.decode('gbk')]=record
 if save:
  fn='member_'+format(k,'08x')
  (OUT/'raw'/fn).write_bytes(raw);record['rawFile']='raw/'+fn
 return raw

def ini(raw):
 d={};section=None
 for no,line in enumerate(raw.decode('gbk').splitlines(),1):
  line=line.strip()
  if not line or line.startswith(';'):continue
  if line.startswith('[') and line.endswith(']'):section=line[1:-1];d.setdefault(section,{})
  elif '=' in line and section is not None:
   k,v=line.split('=',1);d[section][k.strip()]=(v.strip(),no)
 return d

if __name__=='__main__':
 print('entries',count)
 for path in ['\\maps\\map_list.ini','\\maps\\worldset_1.ini','\\maps\\江南区\\泉州府西.ini','\\maps\\江南区\\泉州府西Npc_S.dat','\\maps\\江南区\\泉州府西.wor','\\maps\\江南区\\泉州.ini','\\maps\\江南区\\泉州Npc_S.dat','\\maps\\江南区\\泉州.wor']:
  raw=read(path,True);print(path,len(raw) if raw else None, members.get(path))
  if raw and path.endswith(('.ini','.wor')):print(raw.decode('gbk',errors='replace'))
 (OUT/'archive-members.json').write_text(json.dumps(members,ensure_ascii=False,indent=2))
