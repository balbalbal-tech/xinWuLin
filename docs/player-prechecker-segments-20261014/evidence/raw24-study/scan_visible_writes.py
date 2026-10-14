#!/usr/bin/env python3
"""Lexical static candidate search, not symbolic execution or exhaustive alias proof."""
from pathlib import Path
from collections import deque
import hashlib,json,re
root=Path(__file__).resolve().parent
asm=Path('/tmp/jianxia-gs-owner-correction-study-20261014/full-static.asm')
q=deque(maxlen=25);got=0;linecount=0;exact=[];near=[];forms=[];basecalls=[];absolute=[]
targets={a:[] for a in ['6e7f4e','6d9762','6ce6a4','4dc0c2','4bf23c']}
rw=re.compile(r'\b(?:mov|add|sub|inc|dec|and|or|xor|xchg|stos).*PTR \[[^\]]+\+0x24\],')
rnear=re.compile(r'\b(?:mov|add|sub|inc|dec|and|or|xor|xchg|stos).*PTR \[[^\]]+\+0x(?:20|21|22|23|24|25|26|27)\],')
form=re.compile(r'\b(?:lea|add|sub)\s+[^,]+,.*(?:\+0x24\]|,0x24)')
call=re.compile(r'\bcall\s+([0-9a-f]+)\b')
for line in asm.open():
 linecount+=1
 if '# 1e8e4c8 ' in line:got+=1
 prior=list(q);recent=prior[-18:]
 if '+0x2' in line:
  if rw.search(line) and any('# 1e8e4c8 ' in x for x in prior):exact.append({'line':line.strip(),'context':prior+[line]})
  if rnear.search(line) and not re.search(r'\[r(?:bp|sp)',line) and any('# 1e8e4c8 ' in x for x in recent):near.append({'line':line.strip(),'context':recent+[line]})
  if form.search(line) and any('# 1e8e4c8 ' in x for x in recent):forms.append({'line':line.strip(),'context':recent+[line]})
 if 'call' in line:
  m=call.search(line)
  if m and m[1] in targets:targets[m[1]].append(line.strip())
  if len(prior)>=2 and '# 1e8e4c8 ' in prior[-2] and re.search(r'\bmov\s+rdi,rax',prior[-1]):basecalls.append({'line':line.strip(),'context':prior[-2:]+[line]})
 if re.search(r'# 1f67ec[0-7]\b',line):absolute.append(line.strip())
 q.append(line)
result={'sourceAssembly':str(asm),'sourceAssemblySha256':hashlib.sha256(asm.read_bytes()).hexdigest(),'physicalLines':linecount,'gotCommentReferences':got,'method':'text lexical candidate scan. Offset24 writes with global GOT mention in previous25 physical lines; nearby20..27 writes/address formation in previous18 lines; exact GOT->mov rdi,rax->call sequence; exact absolute RIP comments1f67ec0..7; named direct call targets. No transitive alias analysis.','exact24Candidates':exact,'near20To27Candidates':near,'address24FormationCandidates':forms,'wholeGlobalImmediateCallCandidates':basecalls,'absoluteAddressCommentCandidates':absolute,'directCalls':targets}
(root/'VISIBLE_WRITE_SEARCH.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({k:len(v) if isinstance(v,list) else v for k,v in result.items() if k not in ['method','sourceAssembly','sourceAssemblySha256','directCalls']}))
print(json.dumps(targets,indent=2))
