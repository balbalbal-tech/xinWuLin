from pathlib import Path
import hashlib,struct,json,subprocess,re,sys,os
ROOT=Path(__file__).resolve().parent
INPUT=Path(os.environ.get('GS_AI_INPUT_DIR',str(ROOT.parent/'cloudlane-task-native-inventory')))
ELF=INPUT/'derived.data' # Existing authorized input only; never auto-download.
b=ELF.read_bytes(); assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ph=struct.unpack_from('<Q',b,32)[0];sz,n=struct.unpack_from('<HH',b,54)
segs=[struct.unpack_from('<IIQQQQQQ',b,ph+i*sz) for i in range(n)]
frames=(ELF.parent/'frames.txt').read_text(); ranges=sorted(set((int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)))
def off(va):
 for t,fl,o,v,_,fs,ms,al in segs:
  if t==1 and v<=va<v+fs:return o+va-v
 raise ValueError(hex(va))
def pin(va):
 a,z=next((a,z) for a,z in ranges if a<=va<z); data=b[off(a):off(a)+z-a]
 asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(ELF)],text=True)
 asm=re.sub(r' <[^>]+>','',asm).replace(str(ELF),'hash-verified-derived-ELF')
 (ROOT/'evidence'/f'{a:x}.asm').write_text(asm)
 return dict(start=hex(a),endExclusive=hex(z),bytes=len(data),sha256=hashlib.sha256(data).hexdigest(),fileOffset=hex(off(a)))
def xrefs(target):
 out=[]
 for t,fl,o,v,_,fs,ms,al in segs:
  if t!=1 or not fl&1:continue
  part=b[o:o+fs];start=0
  while True:
   i=part.find(b'\xe8',start)
   if i<0 or i+5>len(part):break
   start=i+1
   if v+i+5+struct.unpack_from('<i',part,i+1)[0]==target:
    f=next(((a,z) for a,z in ranges if a<=v+i<z),None)
    out.append(dict(call=hex(v+i),hex=part[i:i+5].hex(),containingFde=[hex(x) for x in f] if f else None,verifiedInstruction=False))
 return out
if __name__=='__main__':
 mode=sys.argv[1];vs=[int(x,16) for x in sys.argv[2:]]
 if mode=='pin':print(json.dumps([pin(v) for v in vs],indent=2))
 elif mode=='xrefs':print(json.dumps({hex(v):xrefs(v) for v in vs},indent=2))
