#!/usr/bin/env python3
"""Materializes hand-selected static paths, not an instruction emulator or caller implementation.
Each sequence of compare/read/append outcomes below is explicitly chosen from source branches.
No candidate C#, GS process, SDK, owner pool, Host or network code is read or invoked.
"""
from pathlib import Path
import json
BASE=Path(__file__).resolve().parent
cases=[]
def case(name,caches,count,player=0,npc=True):
 c={'name':name,'initial':{'checker_fill':'a5','npc_present':npc,'pending_count':count,'slot9_cache_words':[f'{v:04x}' for v in caches],'player_mask':f'{player:08x}'},'trace':[],'expected':{'pending_count':count,'cache_word_updates':{},'new_pairs':[],'other_checker_bytes':'unchanged'}}
 if npc:c['trace'].append({'event':'player_mask','return_raw32':f'{player:08x}'})
 if npc and player:c['trace'].append({'event':'owner_resolver','return':'opaque/null; ignored; normal return'})
 cases.append(c);return c
def get(c,i,stage,value):
 c['trace'].append({'event':'getter','stage':stage,'index':f'{0x191+i:x}','return_raw32':f'{value&0xffffffff:08x}'})
def eq(c,i,value):get(c,i,'compare',value)
def change(c,i,first,second,accepted):
 get(c,i,'compare',first);get(c,i,'append-reread',second)
 c['trace'].append({'event':'append5330c8','selector':f'{0x72+i:x}','value_raw32':f'{second&0xffffffff:08x}','return':1 if accepted else 0})
 if accepted:
  c['expected']['cache_word_updates'][f'{0x168+2*i:x}']=f'{second&0xffff:04x}'
  c['expected']['new_pairs'].append({'slot':c['expected']['pending_count'],'type':f'{0x72+i:04x}','value':f'{second&0xffff:04x}'})
  c['expected']['pending_count']+=1
def end(c,reason):c['trace'].append({'event':'return','reason':reason});c['expected']['return_contract']='void; reason is oracle diagnostic, not native return value'
def s16(v):return v if v<0x8000 else v-0x10000
c=case('null_npc_no_reads',[0]*10,3,npc=False);end(c,'null-npc')
words=[0,1,0x7fff,0x8000,0xffff,0x1234,0xfffe,0x8001,0x7f,0xff80]
c=case('full_but_all_signed_equal_no_helper',words,5)
for i,v in enumerate(words):eq(c,i,s16(v))
end(c,'loop-complete')
c=case('player_owner_result_null_does_not_gate',[0]*10,0,player=0x200)
for i in range(10):eq(c,i,0)
end(c,'loop-complete')
c=case('changed_value_uses_second_read',[0]*10,0);change(c,0,1,2,True)
for i in range(1,10):eq(c,i,0)
end(c,'loop-complete')
c=case('second_read_matches_old_cache_still_append',[0]*10,0);change(c,0,1,0,True)
for i in range(1,10):eq(c,i,0)
end(c,'loop-complete')
c=case('getter_upper16_not_truncated_for_compare',[0]*10,0);change(c,0,0x10000,0x20000,True)
for i in range(1,10):eq(c,i,0)
end(c,'loop-complete')
c=case('unsigned_ffff_differs_from_signed_cache',[0xffff]+[0]*9,0);change(c,0,0xffff,0xffff,True)
for i in range(1,10):eq(c,i,0)
end(c,'loop-complete')
c=case('full_at_entry_still_double_reads_first_difference',[0]*10,5);change(c,0,1,2,False);end(c,'helper-return-zero')
c=case('capacity_boundary_keeps_successful_prefix',[0]*10,4);eq(c,0,0);change(c,1,41,42,True);eq(c,2,0);change(c,3,87,88,False);end(c,'helper-return-zero')
c=case('ten_changes_first_visit_stops_at_sixth',[0]*10,0)
for i in range(6):change(c,i,i+1,i+1,i<5)
end(c,'helper-return-zero')
c=case('next_visit_restarts_zero_after_external_normal_drain',[1,2,3,4,5,0,0,0,0,0],0)
c['precondition_note']='Previous five pending entries have been normally drained by CheckerDrain; stale physical pair bytes are retained. This fixture starts a new slot9 call, not an internal continuation.'
for i in range(5):eq(c,i,i+1)
for i in range(5,10):change(c,i,i+1,i+1,True)
end(c,'loop-complete')
c=case('persistent_unsigned_high_values_can_starve_tail',[0xffff]*5+[0]*5,0)
for i in range(6):change(c,i,0xffff,0xffff,i<5)
end(c,'helper-return-zero')
c['repeat_note']='After an external normal drain resets only count, this same initial slot9 cache state recurs. Repeating this exact trace is valid; index6..9 remain unread, and index5 never commits. No fairness/progress claim is justified.'
# These are structure assertions only, not execution of a caller reference model.
for c in cases:
 assert len(c['initial']['slot9_cache_words'])==10
 assert c['expected']['pending_count']<=5
 assert len(c['expected']['new_pairs'])==c['expected']['pending_count']-c['initial']['pending_count']
 for e in c['trace']:
  if e['event']=='getter':assert 0x191<=int(e['index'],16)<=0x19a
  if e['event']=='append5330c8':assert 0x72<=int(e['selector'],16)<=0x7b
payload={'schema':'slot9-static-trace-proposals-v1','origin':'Hand-selected paths from original ELF branches, signed-width operations and helper contract; no production implementation or native execution','boundary':'Top-level caller boundary trace. owner_resolver denotes the whole external 0x5ffb94 call, including its internal re-check; it is not replaced by a cached first player result. Append/return markers are logical test observations, not new native APIs.','cases':cases}
(BASE/'TRACE_SCENARIOS.json').write_text(json.dumps(payload,ensure_ascii=False,indent=2)+'\n')
print(f'{len(cases)} static path fixtures written; no caller/GS execution')
