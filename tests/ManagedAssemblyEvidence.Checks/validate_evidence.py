#!/usr/bin/env python3
"""Read-only publication consistency. Does not compile, run .NET, or inspect an in-memory PE."""
import copy, hashlib, json, re
from pathlib import Path
ROOT=Path(__file__).resolve().parent
def need(ok,label):
    if not ok: raise ValueError(label)
def sha(b):return hashlib.sha256(b).hexdigest()
def validate(a,r,labels):
    need(a['scope']=='NEW_UNSIGNED_MANAGED_IDENTITY_ONLY','scope')
    need(a['compile_exit']==a['managed_exit']==a['actual_runner_terminal_exit']==a['read_only_outer_exit']==0,'actual exits')
    need(a['ordered_check_count']==19 and a['original_process_groups_closed']==[True,True],'count/groups')
    need(a['portable_msbuild_wrapper_executed'] is False and a['independent_raw_PE_PDB_reader_executed'] is False,'unexecuted boundaries')
    need(a['native16_or_Godot_proven'] is False and a['production_modified'] is False,'no native promotion')
    need(a['bookkeeping_error_preserved']['exit']==127 and a['bookkeeping_error_preserved']['runtime_retry'] is False,'bookkeeping failure retained')
    need(r['schema']=='managed-assembly-evidence-checks-v1' and r['status']=='PASS','report status')
    for key in ['load_input_hash_is_loaded_memory_hash','loaded_memory_image_hash_proven','mapped_backing_path_proven','native16_or_Godot_executed']:
        need(r[key] is False,'boundary '+key)
    rows=r['checks']
    need([x['label'] for x in rows]==labels and len(rows)==19,'ordered labels')
    need(r['load_input_sha256']==a['dll']['sha256'] and r['load_input_bytes']==a['dll']['bytes'],'stream supplied bytes')
    need(rows[0]['evidence']=={'actual_location':''},'actual stream Location')
    identity=rows[1]['evidence'];mvid=a['observed_loaded_mvid'];name=a['observed_loaded_full_name']
    for i in [1,2,3,17]:
        e=rows[i]['evidence']
        need(e['Status']=='LOADED_METADATA_AND_DECLARED_FILE_ACCEPTED','accepted record')
        need(e['LoadedFullName']==e['DeclaredFileFullName']==name and e['LoadedMvid']==e['DeclaredFileMvid']==mvid,'metadata')
        need(e['DiskHashIsLoadedMemoryHash'] is False and e['MappedBackingPathProven'] is False,'hash provenance')
    need(identity['LoadedLocation']=='' and identity['LoadedLocationEmpty'] is True,'empty retained')
    need(identity['DeclaredFileSha256']==a['dll']['sha256'],'disk hash')
    need(rows[2]['evidence']['LoadedLocation']=='<run-root>/ManagedAssemblyEvidence.Checks.dll','path-loaded actual location')
    codes=['disk_sha_mismatch','loaded_mvid_mismatch','loaded_full_name_mismatch','loaded_location_differs',
      'declared_file_unreadable_or_invalid','declared_path_not_absolute','declared_path_not_canonical',
      'expected_size_bound','expected_size_bound','disk_size_mismatch','expected_sha_format',
      'declared_file_unreadable_or_invalid','disk_size_mismatch']
    for row,code in zip(rows[4:17],codes):
        d=row['evidence'];e=d['evidence']
        need(d['code']==code and e['Status']=='LOADED_METADATA_OBSERVED_DISK_UNCHECKED','negative code')
        need(e['LoadedFullName']==name and e['LoadedMvid']==mvid and e['DiskHashIsLoadedMemoryHash'] is False,'failed evidence retained')
    changed=rows[17]['evidence']
    need(changed['DeclaredFileSha256']==a['changed_declared_copy']['sha256']!=a['dll']['sha256'],'different disk hash')
    need(changed['DeclaredFileBytes']==a['dll']['bytes']+1 and changed['LoadedLocation']=='','append distinction')
    need(a['compiler_stdout_bytes']==a['compiler_stderr_bytes']==a['managed_stderr_bytes']==0,'empty diagnostic logs')
def main():
    a=json.loads((ROOT/'ACTUAL.json').read_text());r=json.loads((ROOT/'observed-result.json').read_text())
    labels=json.loads((ROOT/'EXPECTED.json').read_text())['ordered_labels']
    for row in a['compiled_sources']:
        b=(ROOT/row['path']).read_bytes();need(len(b)==row['bytes'] and sha(b)==row['sha256'],'exact tested source')
    program=(ROOT/'Program.cs').read_text()
    need(re.findall(r'(?:Pass|Reject)\("([^"]+)"',program)==labels,'source label order')
    validate(a,r,labels)
    mutations=[
      ('compile_nonzero',lambda a,r:a.__setitem__('compile_exit',1)),
      ('runtime_nonzero',lambda a,r:a.__setitem__('managed_exit',1)),
      ('native_promotion',lambda a,r:a.__setitem__('native16_or_Godot_proven',True)),
      ('memory_promotion',lambda a,r:r.__setitem__('loaded_memory_image_hash_proven',True)),
      ('stream_hash_promotion',lambda a,r:r.__setitem__('load_input_hash_is_loaded_memory_hash',True)),
      ('wrapper_promotion',lambda a,r:a.__setitem__('portable_msbuild_wrapper_executed',True)),
      ('missing_case',lambda a,r:r['checks'].pop()),
      ('case_order',lambda a,r:r['checks'].reverse()),
      ('Location_hidden',lambda a,r:r['checks'][0]['evidence'].__setitem__('actual_location','guessed.dll')),
      ('mvid_changed',lambda a,r:r['checks'][1]['evidence'].__setitem__('LoadedMvid','00000000-0000-0000-0000-000000000000')),
      ('hash_changed',lambda a,r:r.__setitem__('load_input_sha256','0'*64)),
      ('wrong_rejection',lambda a,r:r['checks'][4]['evidence'].__setitem__('code','anything')),
      ('append_is_original',lambda a,r:r['checks'][17]['evidence'].__setitem__('DeclaredFileSha256',a['dll']['sha256'])),
      ('disk_is_memory',lambda a,r:r['checks'][1]['evidence'].__setitem__('DiskHashIsLoadedMemoryHash',True)),
      ('bookkeeping_hidden',lambda a,r:a['bookkeeping_error_preserved'].__setitem__('exit',0))]
    for name,change in mutations:
        x,y=copy.deepcopy((a,r));change(x,y)
        try:validate(x,y,labels)
        except (ValueError,KeyError):pass
        else:raise ValueError('negative publication model admitted '+name)
    print(json.dumps({'status':'PUBLICATION_CONSISTENT_NEW_MANAGED19','retained_actual_checks':19,
      'negative_reader_models':len(mutations),'SDK_CLR_Godot_executed':False,
      'raw_PE_PDB_or_memory_reader_executed':False,'portable_msbuild_wrapper_executed':False}))
if __name__=='__main__':main()
