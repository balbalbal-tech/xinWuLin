#!/usr/bin/env python3
"""Bounded operand search. Candidate references do not establish enclosing function names."""
import argparse,collections,importlib.util,json,re,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
spec=importlib.util.spec_from_file_location('boundary',Path(__file__).with_name('verify_elf.py'));v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--reader',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();elf=v.load_reader(a.reader).Elf(a.elf)
proc=subprocess.Popen(['objdump','-d','-M','intel','--insn-width=16',str(a.elf)],stdout=subprocess.PIPE,text=True);q=collections.deque(maxlen=6);got=[];player=[]
for line in proc.stdout:
 m=re.match(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s+(.+)$',line)
 if not m:continue
 va=int(m[1],16);h=bytes.fromhex(m[2]);op=re.sub(r'\s*<.*?>','',m[3]).strip();q.append(dict(address=va,bytes=h.hex(),operation=op))
 if re.search(r'#\s+1e8a078\b',line):got.append(list(q))
 if 0x4d0000<=va<0x4f4000 and re.search(r'\b0x350\b',line):player.append(list(q))
v.require(proc.wait()==0,'objdump failure')
for group in got+player:
 for row in group:v.require(elf.read(row['address'],len(bytes.fromhex(row['bytes'])))==bytes.fromhex(row['bytes']),'disassembler bytes')
v.require(len(got)==2 and len(player)==5,'scoped reference count changed')
out=json.dumps(dict(elfSha256=v.PIN,emptyStorageGotReferences=got,scoped350References=player,scope=[0x4d0000,0x4f4000],warning='Literal operands only. Not an exhaustive Player field-use inventory, full CFG audit, or proof of enclosing source function names.'),indent=2)+'\n';dest=v.E/'scoped-xrefs.json'
if a.write:dest.write_text(out)
else:v.require(dest.read_text()==out,'scoped xrefs differ')
print('PASS: 2 executable-section empty-storage GOT references and 5 literal +0x350 operands in [0x4d0000,0x4f4000); bytes checked')
