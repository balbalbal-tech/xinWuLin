#!/usr/bin/env python3
"""Only reads pinned ELF bytes and the installed system ABI declarations."""
import argparse,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/setup-clock-linux-x64'
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,default=ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--record',action='store_true');a=p.parse_args();assert a.elf
 c=json.loads((DOC/'source-checks.json').read_text());assert hashlib.sha256(a.reader.read_bytes()).hexdigest()==c['readerSha256']
 spec=importlib.util.spec_from_file_location('send_pinned_reader',a.reader);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);elf=m.Elf(a.elf)
 for r in c['instructions']:
  wanted=bytes.fromhex(r['bytes']);assert elf.read(int(r['address'],16),len(wanted))==wanted,r
 for r in c['functions']:
  start,end=int(r['start'],16),int(r['endExclusive'],16);assert hashlib.sha256(elf.read(start,end-start)).hexdigest()==r['sha256'],r
 for r in c['calls']:
  va=int(r['address'],16);code=elf.read(va,5);assert code[0]==0xe8 and va+5+struct.unpack('<i',code[1:])[0]==int(r['target'],16),r
 for r in c['imports']:
  got=int(r['got'],16);assert elf.relocations[got]['symbol']==r['symbol'],r
 abi=json.loads((DOC/'linux-abi.json').read_text());assert hashlib.sha256(Path(abi['systemPath']).read_bytes()).hexdigest()==abi['systemSha256']
 for path,expected in abi['headers'].items():assert hashlib.sha256(Path(path).read_bytes()).hexdigest()==expected,path
 report={'instructionSpans':len(c['instructions']),'functionHashes':len(c['functions']),'directCalls':len(c['calls']),'importBindings':len(c['imports']),'systemHeaders':len(abi['headers']),'elfSha256':c['elfSha256'],'originalExecuted':False}
 if a.record:(DOC/'evidence/source-validation.json').write_text(json.dumps(report,indent=2)+'\n')
 print('PASS '+json.dumps(report))
if __name__=='__main__':main()
