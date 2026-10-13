#!/usr/bin/env python3
"""Human-specified small integration goldens, independent of implementation outputs."""
import json,pathlib
from verify_oracle import rows,invariants
H=pathlib.Path(__file__).resolve().parent

def main():
    cs={};ex={}
    for g in ['source','instrumentation']:
        for c,e in zip(rows(H/f'{g}.inputs.jsonl.gz'),rows(H/f'{g}.expected.jsonl.gz'),strict=True):invariants(c,e);cs[c['id']]=c;ex[e['id']]=e
    def events(id):return [x for s in ex[id]['steps'] for x in s['events']]
    def sends(id):return [x for x in events(id) if x['event']=='direct130b20']
    assert len(sends('budget100_filtered_body_prefix_later_heads'))==96
    assert len(sends('aoi_self_identity_and_secondary_gates'))==4
    assert sends('aoi_self_identity_and_secondary_gates')[0]['link']==-1
    assert len(sends('neighbors_repeat_zero_and_negative'))==12
    assert len(sends('every_nonzero_slot_routes_pending_to_self'))==11
    assert [x['length'] for x in events('slot0_all_five_packet_lengths') if x['event']=='aoi64844a']==[13,17,21,25,29]
    x=sends('capture_sender_then_link_reread_both_lists')
    assert [s['link'] for s in x]==[-71,-72,-73]
    assert [int(s['sender'],16) for s in x]==[0x90000c,0x90000d,0x90000e]
    e=[x for x in events('aoi_ignores_command_and_rereads_function') if x['event']=='aoi64844a'][0]
    assert int(e['command'],16)==0x412950
    assert len(sends('aoi_ignores_command_and_rereads_function'))==1
    for id in ['NEW_nonnull_modifier_retains_sent_prefix','NEW_changed_global_owner_retains_prefix','NEW_read_fault_after_one_aoi_send']:
        assert len(sends(id))==1
    assert len(sends('NEW_budget_zero_later_head_fault'))==100
    assert len(sends('NEW_sender_throw_after_one_aoi_send'))==2 and sends('NEW_sender_throw_after_one_aoi_send')[1]['fault']=='NEW_BOUNDARY_THROW'
    # All 100 bodies consumed before r8 player-head fault; normal counterpart reaches BOTH r8 heads.
    ev=events('budget100_filtered_body_prefix_later_heads')
    ra=0x320000000
    heads=[x for x in ev if x['event']=='read' and int(x['address'],16) in [ra+8*0x1f88+0xc8+8,ra+8*0x1f88+0xf8+8]]
    assert len(heads)==6
    fault=[x for x in events('NEW_budget_zero_later_head_fault') if x.get('fault')=='NEW_INJECTED_READ_FAULT'];assert len(fault)==1 and int(fault[0]['address'],16)==ra+8*0x1f88+0xc8+8
    report={'status':'PASS','scope_goldens':{'filtered100_bodies_sends':96,'self_identity_gate_sends':4,'repeat_neighbors_sends':12,'all_nonzero_slot_self34':9,'slot0_lengths':[13,17,21,25,29],'captured_sender_link_probe':True,'ignored_aoi_command_probe':True,'nonnull_owner_rawfault_successful_prefix':1,'budget0_later_head_fault_after_sends':100,'actual_backing_observation_required':True},'new_actual_read':False}
    (H/'SCOPE_GOLDENS.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report,indent=2))
if __name__=='__main__':main()
