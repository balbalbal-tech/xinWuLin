#!/usr/bin/env python3
"""Read pinned original bytes only. No original executable/library is loaded."""
import argparse,copy,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]; DOC=ROOT/'docs/gs-foundation/acceptor-startup'
def check(elf,c):
 for r in c['instructions']+c['identity']:
  expected=bytes.fromhex(r['bytes']);assert elf.read(int(r['address'],16),len(expected))==expected,r
 for r in c['functions']:
  a,b=int(r['start'],16),int(r['endExclusive'],16);assert hashlib.sha256(elf.read(a,b-a)).hexdigest()==r['sha256'],r
 for r in c['calls']:
  a=int(r['address'],16);code=elf.read(a,5);assert code[0]==0xe8 and a+5+struct.unpack('<i',code[1:])[0]==int(r['target'],16),r
 for r in c['imports']:
  a=int(r['plt'],16);code=elf.read(a,6);got=int(r['got'],16);assert code[:2]==b'\xff\x25' and a+6+struct.unpack('<i',code[2:])[0]==got and elf.relocations[got]['symbol']==r['symbol'],r
 assert struct.unpack('<4Q',elf.read(0x1c20740,32))==(0,0x1c20a60,0x4ab2f8,0x4ab472)
 assert struct.unpack('<Q',elf.read(0x1c20a68,8))[0]==0x135d580
 assert elf.read(0x135d580,len(b'23KG_SocketServerAcceptor\0'))==b'23KG_SocketServerAcceptor\0'
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,required=True);a=p.parse_args();assert a.elf
 c=json.loads((DOC/'source-checks.json').read_text());assert hashlib.sha256(a.reader.read_bytes()).hexdigest()==c['readerSha256']
 spec=importlib.util.spec_from_file_location('pinned_acceptor_reader',a.reader);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);elf=m.Elf(a.elf);check(elf,c)
 negative=[]
 for section,key,new in [('instructions','bytes','90'),('calls','target','0x0'),('functions','sha256','0'*64),('imports','symbol','wrong_import'),('identity','bytes','ff')]:
  altered=copy.deepcopy(c);altered[section][0][key]=new
  try:check(elf,altered)
  except AssertionError:negative.append(section)
  else:raise AssertionError('altered evidence unexpectedly accepted: '+section)
 abi=json.loads((DOC/'linux-abi.json').read_text());assert hashlib.sha256(Path(abi['systemPath']).read_bytes()).hexdigest()==abi['systemSha256']
 for path,h in abi['headers'].items():assert hashlib.sha256(Path(path).read_bytes()).hexdigest()==h
 report={'instructionSpans':len(c['instructions']),'boundedFunctionHashes':len(c['functions']),'directCalls':len(c['calls']),'PLTGOTBindings':len(c['imports']),'RTTIRegions':len(c['identity']),'rejectedCorruptEvidence':negative,'systemHeaders':len(abi['headers']),'elfSha256':c['elfSha256'],'originalExecuted':False}
 (DOC/'evidence').mkdir(exist_ok=True);(DOC/'evidence/source-validation.json').write_text(json.dumps(report,indent=2)+'\n');print('PASS '+json.dumps(report))
if __name__=='__main__': main()
