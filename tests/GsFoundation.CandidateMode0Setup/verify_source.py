#!/usr/bin/env python3
"""Static byte proofs of fixed mode/timeout/state/cleanup boundary only."""
import argparse,copy,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/candidate-mode0-setup'
def check(elf,c):
 for r in c['instructions']:
  b=bytes.fromhex(r['bytes']);assert elf.read(int(r['address'],16),len(b))==b,r
 for r in c['functions']+[c['callSiteBlock']]:
  a,b=int(r['start'],16),int(r['endExclusive'],16);assert hashlib.sha256(elf.read(a,b-a)).hexdigest()==r['sha256'],r
 for r in c['calls']:
  a=int(r['address'],16);b=elf.read(a,5);assert b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(r['target'],16),r
 j=c['mode0Jump'];t=int(j['table'],16);b=elf.read(t+j['index']*4,4);assert b.hex()==j['bytes'] and t+struct.unpack('<i',b)[0]==int(j['destination'],16)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,required=True);a=p.parse_args();assert a.elf
 c=json.loads((DOC/'source-checks.json').read_text());assert hashlib.sha256(a.reader.read_bytes()).hexdigest()==c['readerSha256'];s=importlib.util.spec_from_file_location('pinned_source_reader',a.reader);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);elf=m.Elf(a.elf);check(elf,c)
 rejected=[]
 for group,key,value in [('instructions','bytes','90'),('functions','sha256','0'*64),('calls','target','0x0')]:
  wrong=copy.deepcopy(c);wrong[group][0][key]=value
  try:check(elf,wrong)
  except AssertionError:rejected.append(group)
  else:raise AssertionError('corrupt evidence accepted')
 wrong=copy.deepcopy(c);wrong['mode0Jump']['destination']='0x4a7725'
 try:check(elf,wrong)
 except AssertionError:rejected.append('mode0Jump')
 else:raise AssertionError('wrong mode branch accepted')
 report={'instructionSpans':len(c['instructions']),'boundedFunctionHashes':len(c['functions']),'callerBlockHashes':1,'directCalls':len(c['calls']),'mode0JumpProved':True,'rejectedCorruptEvidence':rejected,'elfSha256':c['elfSha256'],'originalExecuted':False};(DOC/'evidence').mkdir(exist_ok=True);(DOC/'evidence/source-validation.json').write_text(json.dumps(report,indent=2)+'\n');print('PASS '+json.dumps(report))
if __name__=='__main__':main()
