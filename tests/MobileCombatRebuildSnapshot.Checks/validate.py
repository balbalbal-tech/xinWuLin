"""Read-only source and retained managed-evidence checker. No build, runtime, lock, socket or write."""
from pathlib import Path
import difflib,hashlib,json,xml.etree.ElementTree as ET

def validate_matrix_status(matrix):
    assert matrix['status']=='MANAGED_AND_FULLCLIENT_RESULTS_VERIFIED_FIXED_CAA26E19_BASE','top-level managed/fullClient summary state'
    assert matrix['whole_client_compile']['status']=='ACTUAL_RESTORE_BUILD_GUARD_OUTER_ZERO_INDEPENDENTLY_ACCEPTED','nested fullClient state'
    assert matrix['publication']==dict(status='FIXED_BASE_VERIFIED_AWAITING_COORDINATOR_COMMIT',base_commit='caa26e19ce4b61a5bfc523d89e91afd11f2595f9',evidence='PUBLICATION-BASE.json',commit=None),'fixed publication base, not an already published cache commit'

def validate_publication_base(binding,fullclient):
    assert binding['status']=='FIXED_CAA26E19_PUBLICATION_BASE_SOURCE_RELATION_VERIFIED'
    assert binding['repository']=='balbalbal-tech/xinWuLin' and binding['branch']=='main'
    assert binding['base_commit']=='caa26e19ce4b61a5bfc523d89e91afd11f2595f9'
    assert binding['base_tree']=='e9b2c5d635dfc1440e444f3d8e17123c1fec3de4' and binding['base_parent']=='498f811f9965a30f074a9be12f818b81c9c5051f'
    delta=binding['production_delta'];assert delta['path']=='client/Business/BusinessMain.MobileCombatRebuild.cs' and delta['added_lines']==delta['deleted_lines']==4
    assert delta['before']==dict(sha256='266fe9f9f1708647e194f805976365369254eb4290f1596ccb6d61508dd758b8',git_blob='9d25c000463cdee2e9cbda4a26bb6db921614f77',bytes=8713)
    assert delta['after']==dict(sha256='27ad9af7ca91e36f3720c5351dc65f4864cb14e815078dc5557469e2fc970e02',git_blob='01073b0da44210d46653b2dc62e9edb707124178',bytes=8890)
    assert binding['preserved_NPC']==dict(path='client/Business/New_ConfiguredWorldMain.cs',sha256=fullclient['integration_base']['tested_NPC_Main_sha256'],git_blob='a4aa5f854628794582fc97ea2edb591846fde851',bytes=63823)
    assert binding['preserved_cap']==dict(path='client/UI/SourceUiResourceAssets.cs',sha256=fullclient['integration_base']['tested_cap_sha256'],git_blob='b777f420184de098c48fcc77be3c9cce8e4af00f',bytes=2275)
    graph=binding['graph_relation'];assert (graph['inputs'],graph['unchanged_inputs'],graph['changed_inputs'])==(1865,1864,1) and graph['sole_changed_path']==delta['path']
    assert graph['tested_graph_equals_fixed_base_plus_cache_delta'] is True and graph['all_three_local_graphs_rehashed'] is True
    assert binding['new_tests_and_QA_paths_absent_at_fixed_base'] is True
    hist=binding['historical_execution'];assert hist['fullclient_artifact']=='FULLCLIENT-ACTUAL.json' and hist['tested_base_kind']==fullclient['integration_base']['kind']
    assert hist['historical_pending_fields_are_execution_time_context'] is True and hist['fullclient_was_not_rerun_on_published_commit'] is True and hist['new_managed_or_fullclient_runtime'] is False
    assert binding['publication']==dict(status='FIXED_BASE_VERIFIED_AWAITING_COORDINATOR_COMMIT',commit=None,future_HEAD_or_graph_change_requires_revalidation=True)

T=Path(__file__).resolve().parent
repo=T.parent.parent
sha=lambda b:hashlib.sha256(b).hexdigest()
identity=json.loads((T/'SOURCE-IDENTITY.json').read_text())
assert identity['status']=='EXACT_SOURCE_MANAGED_AND_FULLCLIENT_IDENTITIES_VERIFIED'
for variant in identity['variants']:
    for row in variant['sources']:
        data=(repo/row['path']).read_bytes()
        assert len(data)==row['bytes'] and sha(data)==row['sha256']
    assert variant['actual_compiled'] is True
    artifact=json.loads((T/'ACTUAL-ARTIFACT-IDENTITIES.json').read_text())['components'][variant['variant']]
    assert variant['actual_dll_sha256']==artifact['dll']['sha256']
    assert variant['actual_pdb_sha256']==artifact['pdb']['sha256']
    assert variant['actual_mvid']==artifact['mvid']
    assert variant['actual_embedded_source_identity']==artifact['embedded_sources']==variant['sources']
    assert artifact['pdb_guid']==artifact['codeview_guid']
    assert len(artifact['type_boundary']['methods'])==6
    assert artifact['type_boundary']['rendered_reference_field']==(variant['variant']=='candidate')
before=(T/'source/BusinessMain.MobileCombatRebuild.BeforeChange.cs').read_text()
after=(repo/'client/Business/BusinessMain.MobileCombatRebuild.cs').read_text()
expected=before
for a,b in [
    ('private object? _mobileCombatRebuildToken, _mobileCombatRebuildPriorState;', 'private object? _mobileCombatRebuildToken, _mobileCombatRebuildPriorState, _mobileCombatRebuildRenderedState;'),
    ('_mobileCombatRebuildToken = _mobileCombatRebuildPriorState = null;', '_mobileCombatRebuildToken = _mobileCombatRebuildPriorState = _mobileCombatRebuildRenderedState = null;'),
    ('if (_mobileCombatRebuildSignature == signature) return;', 'if (_mobileCombatRebuildSignature == signature && ReferenceEquals(_mobileCombatRebuildRenderedState, lesson)) return;'),
    ('_mobileCombatRebuildSignature = signature;', '_mobileCombatRebuildSignature = signature; _mobileCombatRebuildRenderedState = lesson;'),
]:
    assert expected.count(a)==1
    expected=expected.replace(a,b)
assert after==expected
suffix='        _ui.ShowMobileCombatRebuild(snapshot, token, projection, generation'
assert before[before.index(suffix):]==after[after.index(suffix):]
rel='client/Business/BusinessMain.MobileCombatRebuild.cs'
patch=''.join(difflib.unified_diff(before.splitlines(keepends=True),after.splitlines(keepends=True),fromfile='a/'+rel,tofile='b/'+rel))
assert patch==(T/'PRODUCTION.diff').read_text()
for project,production in [(T/'MobileCombatRebuildSnapshot.Checks.csproj',repo/rel),(T/'BeforeChange/BeforeChangeRebuildSnapshot.Checks.csproj',T/'source/BusinessMain.MobileCombatRebuild.BeforeChange.cs')]:
    tree=ET.parse(project);paths={(project.parent/node.attrib['Include']).resolve()for node in tree.findall('.//Compile')}
    assert paths=={(T/'Program.cs').resolve(),(T/'GlobalUsings.cs').resolve(),production.resolve()}
    assert tree.findtext('.//EnableDefaultCompileItems')=='false'
    assert not tree.findall('.//PackageReference') and not tree.findall('.//ProjectReference')
expected=json.loads((T/'EXPECTED.json').read_text());matrix=json.loads((T/'RESULT-MATRIX.json').read_text())
assert len(matrix['baseline_expected_gap'])==1 and len(matrix['candidate_assertions'])==26
for key,domain in [('baseline','baseline_expected_gap'),('candidate','candidate_assertions')]:
    labels=[s for s in expected[key]if s.startswith('CHECK ')]
    assert [x['label']for x in matrix[domain]]==labels
    assert all(x['status']=='ACTUAL_PASS'and x['actual_pass'] is True for x in matrix[domain])
    observed=(T/('ACTUAL-'+key+'-run.log')).read_text()
    assert observed=='\n'.join(expected[key])+'\n'
validate_matrix_status(matrix)
binding=json.loads((T/'PUBLICATION-BASE.json').read_text());fullclient_bytes=(T/'FULLCLIENT-ACTUAL.json').read_bytes()
validate_publication_base(binding,json.loads(fullclient_bytes))
assert binding['historical_execution']['fullclient_artifact_sha256']==sha(fullclient_bytes)
execution=json.loads((T/'EXECUTION-STATUS.json').read_text())
assert execution['status']=='ACTUAL_MANAGED_AND_FULLCLIENT_ACCEPTED_FIXED_CAA26E19_BASE'
assert [s['name']for s in execution['stages']]==['baseline-csc','baseline-run','candidate-csc','candidate-run']
for stage in execution['stages']:
    data=(T/('ACTUAL-'+stage['name']+'.log')).read_bytes()
    assert stage['status']=='ACTUAL_EXIT_ZERO' and stage['exit_code']==0
    assert len(data)==stage['actual_log_bytes'] and sha(data)==stage['actual_log_sha256']
    if stage['name'].endswith('-csc'):assert data==b''
assert execution['full_client_compile']=='FULLCLIENT-ACTUAL.json' and execution['portable_projects_run'] is False and execution['publication_base']=='PUBLICATION-BASE.json'
assert execution['outer_verification']['actual_exec_poll_bound'] is True
assert execution['outer_verification']['independent_actual_cleanup_bound'] is True
assert execution['managed_actual_independent_review']['status']=='ACCEPTED'
assert execution['final_pre_release_elapsed_seconds']<execution['limits']['whole_seconds']
import runpy
runpy.run_path(str(T/'validate_fullclient.py'),run_name='__main__')
print('PASS source/diff/portable-graph and retained managed 26 + separate before-change expected-gap 1; full Client compile-only independently accepted, fixed caa26e19 publication base verified; historical candidate execution unchanged')
