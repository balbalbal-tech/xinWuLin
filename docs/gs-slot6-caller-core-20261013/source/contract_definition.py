"""Reviewed source declarations for slot6. No target or production execution."""

def contract():
    # order, selector, cache, cache bits, compare normalization, source base/offset,
    # source normalization, cache read, comparison, source sites, helper site, cache store
    declarations = [
        (1,0x1c,0x134,32,'raw32','owner',0x6820,'raw32',0x531002,0x531012,[0x53100c,0x53101a],0x53102c,0x532eef),
        (2,0x60,0x140,32,'raw32','owner',0x8718c,'raw32',0x531042,0x531052,[0x53104c,0x53105a],0x53106c,0x532fa0),
        (3,0x59,0x138,16,'zero_extend_u16','owner',0x6828,'low16',0x53108f,0x531099,[0x531082,0x5310a1],0x5310b6,0x532fc5),
        (4,0x5a,0x13a,16,'zero_extend_u16','owner',0x6828,'logical_high16',0x5310db,0x5310e5,[0x5310cc,0x5310ed],0x531104,0x532fd7),
        (5,0x5b,0x13c,16,'zero_extend_u16','owner',0x682c,'low16',0x531129,0x531133,[0x53111d,0x531143],0x531157,0x532fe9),
        (6,0x5c,0x13e,16,'zero_extend_u16','owner',0x682c,'logical_high16',0x53117e,0x531188,[0x531170,0x531198],0x5311ae,0x532ffb),
        (7,0x61,0x144,16,'sign_extend_i16_to_raw32','owner',0x87198,'min_i32(trunc_zero_i32_div60,32000)',0x5311fd,0x531205,[0x5311c4],0x531219,0x53300d),
        (8,0x69,0x146,16,'sign_extend_i16_to_raw32','owner',0x3a8,'raw32',0x531239,0x531241,[0x53122f,0x531249],0x53125b,0x53301f),
        (9,0x70,0x148,32,'raw32','npc',0x7e8,'raw32',0x531287,0x53128d,[0x53127b],0x5312a1,0x53302f),
    ]
    stages=[]
    branches=[(0x531014,0x53103e,0x531038,0x5312af),(0x531054,0x53107e,0x531078,0x5312b2),(0x53109b,0x5310c8,0x5310c2,0x5312b5),(0x5310e7,0x531116,0x531110,0x5312b8),(0x53113a,0x531169,0x531163,0x5312bb),(0x53118f,0x5311c0,0x5311ba,0x5312be),(0x531208,0x53122b,0x531225,0x5312c1),(0x531243,0x531269,0x531267,0x5312c4),(0x531290,0x5312c5,0x5312ad,0x5312c5)]
    for row,branch in zip(declarations,branches):
        order,selector,cache,bits,norm,base,offset,expr,cr,cmp,sites,helper,store=row
        equal,target,failure,stop=branch
        getter=0x4e291a if order in (5,6) else 0x4d483a if order==9 else None
        stages.append(dict(order=order,selector=hex(selector),cache_offset=hex(cache),cache_bits=bits,cache_comparison=norm,
            source_base=base,source_offset=hex(offset),source_load_bits=32,source_expression=expr,
            source_getter=hex(getter) if getter else None,source_compare_site=hex(sites[0]),
            source_mismatch_reread_site=hex(sites[1]) if len(sites)>1 else None,
            source_reread_on_mismatch=len(sites)>1,cache_read_va=hex(cr),comparison_va=hex(cmp),
            source_before_cache=order>=3,equal_branch_va=hex(equal),equal_target_va=hex(target),
            helper_call_va=hex(helper),helper_target='0x532e00',helper_cache_store_va=hex(store),
            helper_failure_branch_va=hex(failure),helper_failure_exit_va=hex(stop),
            tail_unconditional=order==9,accepted_normal_counts=list(range(3 if order<=2 else 5)),
            wire_types=[hex(t) for t in ([0x1d,0x1c] if order==1 else [0x5f,0x60] if order==2 else [selector])],
            helper_write_order='high type16, high value16, count+1, cache32, low type16, low value16, count+1' if order<=2 else f'cache{bits}, type16, value16, count+1'))
    return dict(entry='0x530fb6',function_end_exclusive='0x5312c7',capture_end_exclusive='0x5312c8',slot=6,
        npc_null_guard=False,checker_owner_read=False,
        owner_prelude=dict(flag_call_va='0x530fd5',flag_target='0x4b9eee',flag_offset='0x138',flag_mask='0x200',
            resolver_call_va='0x530fea',resolver_target='0x5ffb94',resolver_rereads_flag=True,
            index_offset='0x13c',global_got='0x1e8e4c8',global_pool_offset='0x12a9e0',pool_resolver='0x4d4f3c',
            owner_null_compare_va='0x530ff3',owner_null_branch_va='0x530ff8',owner_null_target='0x5312c5',
            null_owner_skips_all_nine_stages=True,lookup_index_signed=True,index_zero_valid=True),
        stages=stages,
        getter_closure=dict(owner_packed=dict(entry='0x4e291a',end_exclusive='0x4e292e',bytes=20,load_va='0x4e2926',
            source='owner+0x682c DWORD',direct_calls=0,indirect_calls=0,conditional_branches=0,null_guard=False),
            npc_attribute=dict(entry='0x4d483a',end_exclusive='0x4d4854',load_va='0x4d484f',index='0x18a',base='NPC+0x1c0',source='NPC+0x7e8 DWORD',bounds_check=False),
            unresolved_callee_bodies=[]),
        arithmetic=dict(stage=7,signed_input_bits=32,multiply_constant_raw32='0x88888889',multiply_signed=True,
            multiply_va='0x5311d1',high_plus_input_va='0x5311d3',arithmetic_shift=5,subtract_sign=True,
            equivalent='trunc_toward_zero(signed32(input) / 60)',upper_clamp=32000,lower_clamp=None,
            input_read_count=1,recompute_on_mismatch=False),
        helper=dict(entry='0x532e00',end_exclusive='0x5330b1',count_offset='0x1bc',count_bits=8,count_signed=True,
            pending_offset='0x1a8',physical_pairs=5,table_va='0x136dbb8',table_entries=85,selector_base='0x1c',
            default_target='0x533037',double_rule='5 - signed8(count) > 2',single_rule='signed8(count) <= 4',
            failure_return=0,success_return=1,failure_no_object_writes=True,
            unsafe_counts='raw 0x80..0xff pass signed guards and can address before pending; outside normal domain'),
        reset=dict(full='0x52f3a2',full_values={'0x134':0,'0x138':0,'0x13a':0,'0x13c':0,'0x13e':0,'0x140':0,'0x144':0,'0x146':2,'0x148':0},
            partial='0x52fab2',partial_preserves_all_nine_caches=True),
        return_contract='No uniform caller return assignment; residual RAX is not a stable success boolean.',
        readiness=dict(complete_isolated_caller=True,source_getter_blockers=[],production_implemented=False,
            real_new_identity_equivalence_proven=False,native_memory_loads_are_callbacks=False,
            host_scheduler_transport_integrated=False,scope='all nine source-closed stages plus same-source owner resolver, helper532e00 and documented NEW read ports'))
