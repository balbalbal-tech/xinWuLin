#!/usr/bin/env python3
"""Tamper with temporary evidence copies only; never mutate source ELF or frozen oracle."""
from pathlib import Path
import hashlib,json,shutil,subprocess,sys,tempfile
R=Path(__file__).resolve().parent;ROOT=R.parent;SOURCE=ROOT/'gs-slot3-readiness-20261013';ELF=ROOT/'gs-sync-static-20261013/SO2GameSvrD.unpacked.elf'
FILES=['verify_static.py','EVIDENCE.json','DIRECT_CALLS.json','SOURCE_ANCHORS.json','CONTRACT.json','RESET_REFERENCES.json','WIDTH_GOLDENS.json']
def h(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def rewrite(p,change):
 d=json.loads(p.read_text());change(d);p.write_text(json.dumps(d))
def main():
 before={str(p.relative_to(SOURCE)):h(p) for p in [SOURCE/x for x in FILES]+list((SOURCE/'asm').glob('*.asm'))}
 cases=[]
 with tempfile.TemporaryDirectory(prefix='slot3-static-negative-',dir=R) as tmp:
  for name in ['baseline','altered_asm_byte','contract_direct_width','contract_cache_width','altered_switch_entry','missing_owner_asm','missing_reset_references','altered_width_persistence']:
   d=Path(tmp)/name;d.mkdir();(d/'asm').mkdir()
   for x in FILES:shutil.copy2(SOURCE/x,d/x)
   for p in (SOURCE/'asm').glob('*.asm'):shutil.copy2(p,d/'asm'/p.name)
   if name=='altered_asm_byte':
    p=d/'asm/slot3.asm';s=p.read_text();assert '\t55 ' in s;p.write_text(s.replace('\t55 ','\t54 ',1))
   elif name=='contract_direct_width':rewrite(d/'CONTRACT.json',lambda x:x['stages'][1].update(source_bits=32))
   elif name=='contract_cache_width':rewrite(d/'CONTRACT.json',lambda x:x['stages'][0].update(cache_bits=32))
   elif name=='altered_switch_entry':rewrite(d/'EVIDENCE.json',lambda x:x['data_ranges'][0]['targets'].__setitem__(0,'0x5328b9'))
   elif name=='missing_owner_asm':(d/'asm/npc_owner_resolver.asm').unlink()
   elif name=='missing_reset_references':(d/'RESET_REFERENCES.json').unlink()
   elif name=='altered_width_persistence':rewrite(d/'WIDTH_GOLDENS.json',lambda x:x[3].update(repeat_on_next_visit_after_harness_drain=False))
   result=subprocess.run([sys.executable,str(d/'verify_static.py'),'--elf',str(ELF)],capture_output=True,text=True)
   expected=0 if name=='baseline' else 1;assert (result.returncode==0)==(expected==0),(name,result.returncode)
   cases.append({'case':name,'exit_code':result.returncode,'expected':'PASS' if name=='baseline' else 'rejected','last_error_line':result.stderr.strip().splitlines()[-1] if result.stderr else None})
 after={k:h(SOURCE/k) for k in before};assert before==after
 print(json.dumps({'result':'PASS','scope':'One clean baseline and seven artifact tamper negatives; temporary copies only, frozen source and oracle untouched; no SDK/GS execution.','cases':cases,'frozen_files_unchanged':True},indent=2))
if __name__=='__main__':main()
