#!/usr/bin/env python3
"""Published mixed-provider source subset only; never executes original code."""
import argparse,copy,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/mixed-accept'
def need(value,message):
 if not value:raise ValueError(message)
def sha(data):return hashlib.sha256(data).hexdigest()
def source(elf,e):
 for row in e['regions']:
  b=bytes.fromhex(row['bytes']);need(elf.read(int(row['address'],16),len(b))==b,row['meaning'])
 for row in e['calls']:
  a=int(row['address'],16);b=elf.read(a,5);need(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(row['target'],16),'direct call')
 for row in e['functions']:need(sha(elf.read(int(row['address'],16),row['size']))==row['sha256'],'function hash')
 for row in e['indirectCalls']:need(row['bytes']=='ffd0' and elf.read(int(row['address'],16),2).hex()==row['bytes'],'source Release indirect site')
 for row in e['branches']:
  a=int(row['address'],16);n=row['size'];b=elf.read(a,n);offset=struct.unpack('<i' if n==6 else '<b',b[2:] if n==6 else b[1:])[0]
  need(a+n+offset==int(row['target'],16),'branch target')
 need(elf.read(0x4abb80,6).hex()=='c70000000000','explicit combined count0')
 need(elf.read(0x4abbc8,2).hex()=='7407','event0 exits without owning cleanup')
 need(elf.read(0x4abb06,13).hex()=='488b520448895008488345e80c','real packed12 source append')
 return {'ranges':len(e['regions']),'directCalls':len(e['calls']),'functionHashes':len(e['functions']),'indirectSites':len(e['indirectCalls']),'branches':len(e['branches'])}

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,required=True);p.add_argument('--published-root',type=Path,required=True);a=p.parse_args()
 e=json.loads((DOC/'source-evidence.json').read_text());origins=[]
 for row in e['publishedEvidence']:
  data=(a.published_root/row['path']).read_bytes();need(sha(data)==row['sha256'],'published evidence pin');origins.append(json.loads(data))
 for key in ['regions','calls','functions','indirectCalls','branches']:
  for row in e[key]:need(any(row in prior.get(key,[]) for prior in origins),'unchanged published evidence subset')
 need(sha(a.reader.read_bytes())==e['readerSha256'],'reader pin');spec=importlib.util.spec_from_file_location('gs_static_reader',a.reader);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
 need(m.PIN==e['elfSha256'],'ELF pin');elf=m.Elf(a.elf);result=source(elf,e)
 negatives=[('regions','bytes','90'),('calls','target','0x4abb42'),('functions','sha256','0'*64),('indirectCalls','bytes','ffd1'),('branches','target','0x4ab9ce')]
 for key,field,value in negatives:
  bad=copy.deepcopy(e);bad[key][0][field]=value
  try:source(elf,bad)
  except ValueError:pass
  else:raise ValueError('corrupt evidence accepted')
 result.update({'publishedEvidenceInputs':len(origins),'evidenceNegativeCases':len(negatives),'originalExecuted':False})
 print(json.dumps(result,sort_keys=True))
if __name__=='__main__':main()
