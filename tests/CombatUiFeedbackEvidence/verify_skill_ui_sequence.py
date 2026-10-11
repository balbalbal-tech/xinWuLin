"""Validate the six actual viewport groups in SkillUiRebuildProbe evidence."""
import sys
if sys.flags.optimize:
    raise RuntimeError('optimized_python_forbidden')

VIEWPORTS = [(1440,900),(1280,800),(1280,720),(1920,1080),(1024,768),(1440,900)]
COMPACT = 'compact_toolbar_protects_gameplay_area'
SINGLE_LABELS = [
    'all_server_learned_rows_reachable',
    'unadapted_skill_detail_does_not_claim_original_visuals',
    'gs35_detail_names_exact_male_and_rabbit_visual_scope',
    'gs35_detail_preserves_other_model_and_unverified_target_limits',
    'gs36_detail_states_exact_verified_visual_scope',
]

def validate(assertions):
    block=[]
    for i in range(1,10):
        block.extend([f'original_slot_in_safe_viewport_{i}',f'unbound_slot_disabled_{i}',f'original_slot_minimum_hit_area_{i}'])
        if i>1:block.append(f'compact_single_row_order_{i}')
    block.append(COMPACT)
    assert len(block)==36
    indices=[i for i,v in enumerate(assertions) if v==COMPACT]
    assert len(indices)==6, 'exact_six_viewport_groups'
    rows=[]
    for ordinal,(end,viewport) in enumerate(zip(indices,VIEWPORTS)):
        start=end-35
        assert start>=0 and assertions[start:end+1]==block, 'complete_ordered_slot_group'
        if ordinal==0:
            assert assertions[start-1]=='nine_slots_reuse_one_loaded_legacy_main_view', 'initial_viewport_group_anchor'
        else:
            label=f'resize_preserves_original_slot_identities_({viewport[0]}, {viewport[1]})'
            assert assertions.count(label)==1 and assertions[end+1]==label, 'viewport_resize_association'
            previous_end=indices[ordinal-1]
            assert start==previous_end+(1 if ordinal==1 else 2), 'contiguous_viewport_groups'
        rows.append({'ordinal':ordinal,'width':viewport[0],'height':viewport[1],'assertionStart':start,'assertionEnd':end})
    for label in SINGLE_LABELS:
        assert assertions.count(label)==1, label
    return rows

def validate_stage(record, log, hard_scan):
    assert record['status']=='PASS' and record['launched'] and record['exitCode']==0, 'stage_failed'
    assert record['naturalReleaseBeforeCleanup'] and not record.get('forcedCleanupRequested'), 'stage_not_naturally_released'
    assert record['reason'] is None and record['firstError'] is None and record['firstHardLogDiagnostic'] is None, 'stage_error_record'
    assert not hard_scan(log), 'hard_log_error'
    assert record['checks']==sum(line.startswith(('CHECK ','PASS ')) for line in log.splitlines()), 'stage_assertion_count'

def validate_producer(producer, expected_sha, expected_mvid):
    assert producer['Sha256']==expected_sha, 'producer_sha_changed'
    assert producer['Mvid']==producer['DiskMvid']==expected_mvid, 'producer_mvid_changed'
