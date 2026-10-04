#!/usr/bin/env python3
import argparse,hashlib,json,re,sys,importlib.util
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('gs_prefix_elf_reader',ROOT/'tools/gs_network/verify_elf.py');reader=importlib.util.module_from_spec(spec);sys.modules[spec.name]=reader;spec.loader.exec_module(reader);Elf=reader.Elf
CONTRACT=ROOT/'docs/gs-foundation/player-construction-prefix/evidence/prefix-contract.json'
def verify(elf,full_hash=True):
 c=json.loads(CONTRACT.read_text())
 if full_hash and hashlib.sha256(elf.data).hexdigest()!=c['elfSha256']:raise ValueError('ELF identity')
 for r in c['spans']:
  if hashlib.sha256(elf.read(r['start'],r['endExclusive']-r['start'])).hexdigest()!=r['sha256']:raise ValueError('source range '+r['name'])
 for r in c['calls']+[c['nextCall']]:
  raw=elf.read(r['site'],5)
  if raw[0]!=0xe8 or r['site']+5+int.from_bytes(raw[1:],'little',signed=True)!=r['target']:raise ValueError('direct call')
 for w in c['witnesses']:
  if elf.read(w['site'],len(bytes.fromhex(w['hex'])))!=bytes.fromhex(w['hex']):raise ValueError('instruction '+w['name'])
 facts=(ROOT/'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs').read_text()
 rows=[tuple(int(x,0) for x in m) for m in re.findall(r'new\((\d+),(0x[0-9a-f]+),(0x[0-9a-f]+),(0x[0-9a-f]+),(\d+)\)',facts)]
 if len(rows)!=33:raise ValueError('facts length')
 for i,r in enumerate(c['calls']):
  if rows[i][:4]!=(i,r['site'],r['target'],r['thisOffset']):raise ValueError('source position drift')
 if [r[-1] for r in rows]!=c['representedExtents']:raise ValueError('represented extent drift')
 return c
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();c=verify(Elf(a.elf));print(f"PASS: {len(c['spans'])} source spans,33 actual prefix calls,next call and{len(c['witnesses'])} witnesses")
