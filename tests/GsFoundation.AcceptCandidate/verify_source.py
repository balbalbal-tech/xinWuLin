#!/usr/bin/env python3
import argparse,copy,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/accept-candidate'
def check(elf,c):
 for r in c['instructions']:
  b=bytes.fromhex(r['bytes']);assert elf.read(int(r['address'],16),len(b))==b,r
 for r in c['functions']:
  a,b=int(r['start'],16),int(r['endExclusive'],16);assert hashlib.sha256(elf.read(a,b-a)).hexdigest()==r['sha256'],r
 for r in c['calls']:
  a=int(r['address'],16);b=elf.read(a,5);assert b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(r['target'],16),r
 for r in c['imports']:
  a=int(r['plt'],16);b=elf.read(a,6);g=int(r['got'],16);assert b[:2]==b'\xff\x25' and a+6+struct.unpack('<i',b[2:])[0]==g and elf.relocations[g]['symbol']==r['symbol'],r
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,required=True);a=p.parse_args();assert a.elf
 c=json.loads((DOC/'source-checks.json').read_text());assert hashlib.sha256(a.reader.read_bytes()).hexdigest()==c['readerSha256'];s=importlib.util.spec_from_file_location('pinned_reader',a.reader);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);elf=m.Elf(a.elf);check(elf,c)
 rejected=[]
 for section,key,v in [('instructions','bytes','90'),('functions','sha256','0'*64),('calls','target','0x0'),('imports','symbol','wrong')]:
  wrong=copy.deepcopy(c);wrong[section][0][key]=v
  try:check(elf,wrong)
  except AssertionError:rejected.append(section)
  else:raise AssertionError('accepted corrupted '+section)
 abi=json.loads((DOC/'linux-abi.json').read_text());assert hashlib.sha256(Path(abi['systemPath']).read_bytes()).hexdigest()==abi['systemSha256']
 for path,h in abi['headers'].items():assert hashlib.sha256(Path(path).read_bytes()).hexdigest()==h
 report={'instructionSpans':len(c['instructions']),'boundedFunctionHashes':len(c['functions']),'directCalls':len(c['calls']),'PLTGOTBindings':len(c['imports']),'systemHeaders':len(abi['headers']),'rejectedCorruptEvidence':rejected,'elfSha256':c['elfSha256'],'originalExecuted':False};(DOC/'evidence').mkdir(exist_ok=True);(DOC/'evidence/source-validation.json').write_text(json.dumps(report,indent=2)+'\n');print('PASS '+json.dumps(report))
if __name__=='__main__':main()
