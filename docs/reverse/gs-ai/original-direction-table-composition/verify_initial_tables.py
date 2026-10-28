from pathlib import Path
import argparse,struct,json,hashlib,subprocess,re
P=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--elf',type=Path,required=True);ap.add_argument('--output',type=Path);args=ap.parse_args()
 s=json.loads((P/'initial-tables.json').read_text());b=args.elf.read_bytes()
 assert sha(b)==s['derivedElfSha256'] and b[:6]==b'\x7fELF\x02\x01' and struct.unpack_from('<HH',b,16)==(2,62)
 ph=struct.unpack_from('<Q',b,32)[0];size,n=struct.unpack_from('<HH',b,54);segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*size)for i in range(n)]
 def offset(a,n):
  hits=[(o+a-v,flags)for kind,flags,o,v,unused,fs,ms,align in segments if kind==1 and v<=a and a+n<=v+fs]
  assert len(hits)==1 and hits[0][1]&2 # writable file-backed data, not claimed immutable
  return hits[0][0]
 syms=subprocess.check_output(['readelf','-Ws',str(args.elf)],text=True);rels=subprocess.check_output(['readelf','-rW',str(args.elf)],text=True)
 expected=[('Sin',0x1e8a8b0,0x1e94dc0,0x1e94bc0),('Cos',0x1e8c050,0x1e94dc8,0x1e94cc0)]
 assert len(s['tables'])==2
 for t,(name,got,symbol,array) in zip(s['tables'],expected):
  assert (t['name'],t['gotAddress'],t['symbolAddress'],t['tableAddress'])==(name,got,symbol,array)
  assert t['symbolBytes']==8 and t['tableBytes']==256 and len(t['values'])==64
  po=offset(symbol,8);o=offset(array,256);assert po==t['pointerFileOffset'] and o==t['tableFileOffset']
  assert struct.unpack_from('<Q',b,po)[0]==array and sha(b[po:po+8])==t['pointerSha256']
  assert struct.pack('<64i',*t['values'])==b[o:o+256] and sha(b[o:o+256])==t['tableSha256']
  assert re.search(rf'{symbol:016x}\s+8\s+OBJECT\s+GLOBAL\s+DEFAULT\s+32\s+g_n{name}\n',syms)
  assert re.search(rf'^{got:016x}\s+\S+\s+R_X86_64_GLOB_DAT\s+{symbol:016x}\s+g_n{name} \+ 0$',rels,re.M)
  assert not re.search(rf'^{symbol:016x}\s',rels,re.M)
 symEvidence='\n'.join(x for x in syms.splitlines()if x.endswith(' g_nSin')or x.endswith(' g_nCos'))+'\n'
 relEvidence='\n'.join(x for x in rels.splitlines()if 'g_nSin'in x or'g_nCos'in x)+'\n'
 assert symEvidence==(P/'evidence/symbols.txt').read_text() and relEvidence==(P/'evidence/relocations.txt').read_text()
 r=dict(status='PASS',elfType='EXEC',fileBackedWritableInitialData=True,tableValues=128,tableBytes=512,pointerBytes=16,gotSymbolRelocations=2,originalExecuted=False,runtimeImmutabilityClaimed=False,productionAdapterProvided=False)
 out=json.dumps(r,indent=2)+'\n'
 if args.output:args.output.write_text(out)
 print(out,end='')
if __name__=='__main__':main()
