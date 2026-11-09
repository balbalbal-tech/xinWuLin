"""Static branch decision witness only; does not execute original GS."""
import json,re
from pathlib import Path
here=Path(__file__).resolve().parent
asm=(here.parent/'state-effect-finalization-boundary-20261108/710f22.asm').read_text()
ins={}
for line in asm.splitlines():
 m=re.match(r'^\s*([0-9a-f]+):\s+(?:(?:[0-9a-f]{2})\s+)+\s*([a-z][a-z0-9]*)\s*(.*)$',line)
 if m: ins[int(m[1],16)]=(m[2],m[3])
keys=sorted(ins);nxt=dict(zip(keys,keys[1:]))
rules=json.loads((here.parent/'absorb-attenuation-source-20261108/RESOURCE_MAPPING.json').read_text())
ruleids={r['id'] for r in rules['rows']}
assert ruleids=={100,101,102,103,104,68,75}
witness=[]
for effect in (369,445,446):
 assert not 578<=effect<=641
 assert effect not in {68,103,102,104,293,100,372,76,126,282}
 assert effect not in ruleids
 pc=0x711419;path=[];comparison=None
 while pc!=0x712aee:
  assert len(path)<80
  path.append(hex(pc));op,arg=ins[pc]
  if op=='cmp':
   assert arg.startswith('eax,0x'); comparison=effect-int(arg.split(',')[1],16)
  elif op in ('je','jg','jge','jmp'):
   take=op=='jmp' or (op=='je' and comparison==0) or (op=='jg' and comparison>0) or (op=='jge' and comparison>=0)
   if take: pc=int(arg,16);continue
  else: raise AssertionError((hex(pc),op,arg))
  pc=nxt[pc]
 witness.append({'effect_id':effect,'switch_path':path+['0x712aee'],'rule_absent_in_fixed_seven_rows':True})
assert 'je     712dc6' in asm
print(json.dumps({'scope':'Static switch routing; valid pointers and fixed seven-rule owner required, not live NPC activation','witnesses':witness},indent=2))
