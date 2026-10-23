"""Local static input check; no ELF execution and no original bytes in output."""
import argparse,hashlib,json,pathlib,re,struct
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--selector',required=True);a=p.parse_args()
def read(path,limit):
 with open(path,'rb') as f:
  data=f.read(limit+1)
 if len(data)>limit:raise ValueError('budget')
 return data
b=read(a.elf,32*1024*1024)
if hashlib.sha256(b).hexdigest()!='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf':raise ValueError('ELF pin')
s=read(a.selector,65536).decode('utf-8');checks=1
for name,pointer,target,expected in [
 ('Cos',0x1e94dc8,0x1e94cc0,'b0adf8feaa4796cd6a98e2086a1080b604c4f7d43781481c7ef58b6f33d2befc'),
 ('Sin',0x1e94dc0,0x1e94bc0,'25847432cef7b298d7ca158abf6f64d3efc227498b106e6afca060f29ca258d8')]:
 if struct.unpack_from('<Q',b,pointer-0x600000)[0]!=target:raise ValueError('pointer')
 raw=b[target-0x600000:target-0x600000+256]
 if hashlib.sha256(raw).hexdigest()!=expected:raise ValueError('table pin')
 match=re.search(r'private static readonly int\[\] '+name+r' = \[([^\]]+)\]',s)
 if not match:raise ValueError('array')
 values=tuple(int(x) for x in match.group(1).split(','))
 if values!=struct.unpack('<64i',raw):raise ValueError('table mismatch')
 checks+=66
print(json.dumps({'checks':checks,'passed':True,'originalBinaryExecuted':False}))
