#!/usr/bin/env python3
"""Fixture freeze validation plus hand-asserted branch/order/byte landmarks.
Regeneration alone is not a production test. These checks do not run candidate code.
"""
import gzip,hashlib,json
from pathlib import Path
from spec_oracle import run,hx
P=Path(__file__).resolve().parent
raw=gzip.decompress((P/'oracle-fixtures.json.gz').read_bytes());payload=json.loads(raw);cases=payload['cases'];by={c['id']:c for c in cases}
f=json.loads((P/'ORACLE_FREEZE.json').read_text());assert hashlib.sha256(raw).hexdigest()==f['uncompressed_sha256'];assert len(cases)==f['cases']
checks=[]
def check(name,b):assert b,name;checks.append(name)
def ev(id):return by[id]['expected']['events']
def readaddr(id):return [int(e['address'],16) for e in ev(id) if e['event']=='read']
def cfinal(id):return bytes.fromhex(by[id]['expected']['checker_hex'])
def initial(id):return bytes.fromhex(by[id]['checker_hex'])
def pkt(id):return [e['packet_hex'] for e in ev(id) if e['event'] in ('direct130b20','aoi64844a')]
for c in cases:
 check('regeneration:'+c['id'],run(c)==c['expected'])
 check('full448:'+c['id'],len(bytes.fromhex(c['checker_hex']))==448 and len(bytes.fromhex(c['expected']['checker_hex']))==448 and all(len(bytes.fromhex(e['checker_hex']))==448 for e in c['expected']['events']))
 if c['class']=='normal-stable' and c['operation'] not in ('slot9','tick_slot9','tick_empty8'):
  check('adapter-readonly:'+c['id'],c['checker_hex']==c['expected']['checker_hex'] and all(e['checker_hex']==c['checker_hex'] for e in c['expected']['events']))
check('outer_negative_link_exact_one_read',readaddr('outer_link_-1')==[0x2002fc])
check('outer_negative_npc_index_still_reads_global_pool',readaddr('outer_npc_index_-1')==[0x2002fc,0x200178,0x1e8e4c8,0x42a9e8])
check('outer_npc_index0_is_valid',by['outer_npc_zero_index_is_valid']['expected']['return']=={'outcome':'Resolved','npc':hx(0x600000)})
check('outer_gate_read_order',readaddr('outer_link_0')==[0x2002fc,0x200178,0x1e8e4c8,0x42a9e8,0x500008,0x500000,0x510008])
check('outer_bound_owner_reread',readaddr('outer_rereads_bound_owner')==[0x2002fc,0x210178,0x1e8e4c8,0x42a9e8,0x500008,0x500000,0x510010])
check('whole_negative_index_reads_got_before_leaf',readaddr('whole_index_-1')==[0x600138,0x60013c,0x1e8e4c8,0x42a9e0])
check('non_player_bit_is_exact',readaddr('whole_flag_00000100')==[0x600138] and by['whole_flag_00000100']['expected']['return']==hx(0))
check('self_complete_read_order',readaddr('builder_self_count3')==[0x600008,0x600138,0x600138,0x60013c,0x1e8e4c8,0x42a9e0,0x700008,0x700000,0x710000,0x800178,0x1e8e4c8,0x430b20,0x600138,0x60013c,0x1e8e4c8,0x42a9e0,0x700008,0x700000,0x710000,0x8002fc])
check('aoi_no_self_reads',readaddr('builder_aoi_count3')==[0x600008])
check('known_packet3_golden',pkt('builder_self_count3')==['341400000098badcfe7200cdab7200ffff00000080'])
check('known_packet5_golden',pkt('builder_aoi_count5')==['341c00000098badcfe7200cdab7200ffff00000080ffff000072003412'])
check('rawid_not_signed_or_index',pkt('builder_rawid_ffffffff')[0][10:18]=='ffffffff')
check('firstowner_zero_no_sender',readaddr('self_first_owner178_0')[-1]==0x800178 and not pkt('self_first_owner178_0'))
check('firstowner_negative_passes',[e['event'] for e in ev('self_first_owner178_-1')][-1]=='direct130b20')
check('second_link_negative_passes',ev('self_second_link_-1')[-1]['link']==-1)
check('three_flags_and_two_ownerchains',readaddr('builder_self_count3').count(0x600138)==3 and readaddr('builder_self_count3').count(0x60013c)==2)
check('sender_capture_before_second_owner',readaddr('self_sender_captured_before_second_global_changes')[11]==0x430b20 and readaddr('self_sender_captured_before_second_global_changes')[15]==0x43a9e0 and ev('self_sender_captured_before_second_global_changes')[-1]['sender']==hx(0x900001))
check('second_owner_distinct_identity',ev('self_second_resolver_different_owner_and_negative_link')[-1]['link']==-17)
check('secondowner_null_requests_2fc',readaddr('self_flag_disappears_at_second_whole_no_null_gate')[-1]==0x2fc and by['self_flag_disappears_at_second_whole_no_null_gate']['expected']['error']=='NEW_UNMAPPED_READ')
check('rawid_before_pair_copy',pkt('raw_id_read_before_active_pair_copy')[0][18:26]=='efbe5476')
check('pair_copy_before_flag',pkt('active_pairs_copied_before_self_gate')[0][18:26]=='7200cdab')
check('argument_count_not_reread',len(bytes.fromhex(pkt('builder_uses_count_argument_not_live_byte')[0]))==21 and cfinal('builder_uses_count_argument_not_live_byte')[0x1bc]==5)
for n in range(6):
 id=f'tick8_signed_count_raw{n}';a=initial(id);b=cfinal(id)
 check('tick8_count_only_clear_and_slot:'+str(n),b[0xa0:0xa4]==(9).to_bytes(4,'little') and b[0x1bc]==0 and a[:0xa0]==b[:0xa0] and a[0xa4:0x1bc]==b[0xa4:0x1bc] and a[0x1bd:]==b[0x1bd:])
 if n:
  check('tick8_builder_sees_live_count:'+str(n),all(bytes.fromhex(e['checker_hex'])[0x1bc]==n for e in ev(id)))
check('tick8_got_failure_after_advance',cfinal('tick_empty8_globalfunction_fault_keeps_count')[0xa0:0xa4]==b'\x09\0\0\0' and cfinal('tick_empty8_globalfunction_fault_keeps_count')[0x1bc]==3)
check('sender_minus1_does_not_roll_back',cfinal('tick8_sender_minus1_still_clears_count')[0x1bc]==0)
check('filter_does_not_prevent_drain_clear',cfinal('tick8_filtered_builder_normal_return_clears_count')[0x1bc]==0 and not pkt('tick8_filtered_builder_normal_return_clears_count'))
check('aoi_whole_mutation_not_checker_alias',initial('aoi_whole_boundary_mutable_packet')==cfinal('aoi_whole_boundary_mutable_packet') and ev('aoi_whole_boundary_mutable_packet')[-1]['packet_hex_after_boundary'].startswith('ee'))
check('slot9_null_no_raw_reads',not ev('slot9_null_npc_no_reads'))
check('slot9_full_still_double_reads_dirty',readaddr('slot9_all_dirty_count5')[-2:]==[0x600804,0x600804])
check('slot9_prefix_two_commits_before_fault',cfinal('slot9_source_fault_after_two_commits')[0x1bc]==2 and cfinal('slot9_source_fault_after_two_commits')[0x168:0x16e]==b'\x01\0\x02\0\0\0')
check('slot9_reverted_second_read_appends',cfinal('slot9_dirty_second_read_reverts_still_appends')[0x1bc]==1 and cfinal('slot9_dirty_second_read_reverts_still_appends')[0x1a8:0x1ac]==b'\x72\0\0\0')
check('tick9_real_body_wraps0_self',cfinal('tick9_real_dirty_prefix_wrap0_self')[0xa0:0xa4]==b'\0'*4 and ev('tick9_real_dirty_prefix_wrap0_self')[-1]['event']=='direct130b20' and cfinal('tick9_real_dirty_prefix_wrap0_self')[0x1bc]==0)
for split in ['source.inputs.jsonl.gz','source.expected.jsonl.gz']:
 records=[json.loads(s) for s in gzip.decompress((P/split).read_bytes()).splitlines()];check('mechanical_split_count:'+split,len(records)==len(cases))
 for c,r in zip(cases,records):
  want={k:v for k,v in c.items() if k!='expected'} if 'inputs' in split else {'id':c['id'],**{k:v for k,v in c['expected'].items() if k not in ['reference_constructed_packets','constructed_packet_note']}}
  assert r==want
result={'status':'PASS','cases':len(cases),'checks':len(checks),'hand_asserted_source_landmarks':len([s for s in checks if not s.startswith(('regeneration:','full448:','adapter-readonly:'))]),'scope':'Source-spec regeneration/freeze and manually selected branch/read-order/packet-byte checks. NOT a C# candidate run or native GS execution.','native_executed_or_emulated':False,'sdk_used':False,'production_changed':False}
(P/'ORACLE_VERIFICATION.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
