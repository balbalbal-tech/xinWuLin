#!/usr/bin/env python3
"""Independent bounded Python canonical-state oracle. No production/report input substitution."""
import hashlib,json,pathlib,struct,sys
out=pathlib.Path(sys.argv[1]);test=json.loads((out/'layout-results.json').read_text());cli=json.loads((out/'layout-cli-results.json').read_text())
def expected(rect,placed):
 left,top,right,bottom=rect;w=right-left+1;count=w*(bottom-top+1);digest=hashlib.sha256(b'GS-LAYOUT-HELD-v1\0'+struct.pack('<i',count))
 directions=[(0,1),(-1,1),(-1,0),(-1,-1),(0,-1),(1,-1),(1,0),(1,1)]
 def s16(v):return (v+32768)%65536-32768
 for i in range(count):
  b=bytearray(8072);e=[0]*8072
  def write(offset,data,ev):b[offset:offset+len(data)]=data;e[offset:offset+len(data)]=[ev]*len(data)
  def dword(offset,value,ev):write(offset,struct.pack('<I',value&0xffffffff),ev)
  def clear(offset,length,ev):write(offset,bytes(length),ev)
  e[8:296]=[3]*288
  dword(0,-1,2);dword(4,-1,2)
  for at in [0x1f80,0x1f70,0x1f74,0x1f78,0x1f7c]:dword(at,0,2)
  for at,n in [(0x128,0x20),(0x1170,0x200),(0x1370,0x200),(0x1570,0x200),(0x1770,0x800),(0x970,0x800)]:clear(at,n,2)
  if placed:
   x=left+i%w;y=top+i//w
   dword(4,((y<<16)|(x&65535)),6);dword(0x168,x<<9,6);dword(0x16c,y<<10,6)
   for slot,(dx,dy) in enumerate(directions):dword(0x148+4*slot,((y+dy)<<16)|((x+dx)&65535),6)
   for at,n in [(0x1170,0x200),(0x1370,0x200),(0x1570,0x200),(0x1770,0x800)]:clear(at,n,4)
   dword(0x1f7c,0,4);dword(0,i,7)
   for slot,(dx,dy) in enumerate(directions):
    xx=s16((x+dx)-left);yy=s16((y+dy)-top);value=yy*w+xx if 0<=xx<w and 0<=yy<=bottom-top else -1;dword(0x128+4*slot,value,8)
  data=bytearray(8072*6)
  for offset in range(8072):struct.pack_into('<iBB',data,offset*6,e[offset],int(e[offset] not in (0,3)),b[offset] if e[offset] not in (0,3) else 0)
  digest.update(data)
  for slot in range(6):
   identity=i*6+slot;digest.update(struct.pack('<iBBBBBiii',0,1,1,1,1,1,identity,identity*2,identity*2+1))
 return digest.hexdigest()
r=test['actual']['rect'];rect=tuple(r[x] for x in ['Left','Top','Right','Bottom']);cases=[]
for label,got,want in [('actual540',test['actual']['layout']['HeldState']['Sha256'],expected(rect,True)),('edited4',test['actual']['edited']['HeldState']['Sha256'],expected((76,85,77,86),True)),('partial540',cli['partial']['HeldState']['Sha256'],expected(rect,False))]:
 assert got==want,(label,got,want);cases.append({'case':label,'sha256':got})
(out/'held-summary-oracle.json').write_text(json.dumps({'passed':True,'checks':len(cases),'cases':cases},indent=2)+'\n')
print('GS_LAYOUT_HELD_ORACLE PASS checks='+str(len(cases)))
