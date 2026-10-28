"""Bounded instruction slices. Disassemble ONE FDE in memory for alignment;
retain only requested small windows. Never execute/emulate native instructions.
"""
import hashlib,json,re,subprocess,sys
import recover as r

def make_slice(pc,before=35,after=15):
 a,z=next((a,z)for a,z in r.ranges if a<=pc<z)
 assert z-a<=65536, 'No large disassembly requests'
 asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(r.ELF)],text=True)
 asm=re.sub(r' <[^>]+>','',asm)
 groups=[]
 for line in asm.splitlines():
  p=line.split('\t')
  if len(p)<2 or not re.match(r'^\s*[0-9a-f]+:$',p[0]):continue
  if len(p)>2 and p[2].strip():groups.append([int(p[0].strip()[:-1],16),[]])
  assert groups
  groups[-1][1].append(line)
 i=next(i for i,g in enumerate(groups)if g[0]==pc)
 lo=max(0,i-before);hi=min(len(groups),i+after+1)
 first=groups[lo][0];end=groups[hi][0]if hi<len(groups)else z
 assert end-first<=4096,'Window exceeds 4KiB'
 body='\n'.join(l for g in groups[lo:hi]for l in g[1])+'\n'
 out=r.ROOT/'evidence/slices';out.mkdir(exist_ok=True)
 name=f'{pc:x}.asm';(out/name).write_text(f'# Bounded decoded slice; enclosing FDE {a:x}..{z:x}; not a full function\n'+body)
 raw=r.b[r.off(first):r.off(first)+end-first]
 return {'file':'slices/'+name,'focusPc':hex(pc),'start':hex(first),'endExclusive':hex(end),
 'bytes':len(raw),'sha256':hashlib.sha256(raw).hexdigest(),'sourceFde':[hex(a),hex(z)],
 'sourceFdeBytes':z-a,'sourceFdeSha256':hashlib.sha256(r.b[r.off(a):r.off(a)+z-a]).hexdigest(),
 'decodedFromFdeStart':True,'originalExecuted':False}

if __name__=='__main__':print(json.dumps([make_slice(int(s,16))for s in sys.argv[1:]],indent=2))
