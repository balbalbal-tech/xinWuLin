#!/usr/bin/env python3
"""Read-only bundle consistency, not a new native/raw-metadata execution."""
from pathlib import Path
import json, hashlib, copy

ROOT=Path(__file__).resolve().parent
def need(ok, label):
    if not ok: raise ValueError(label)
def sha(b): return hashlib.sha256(b).hexdigest()
def load(name): return json.loads((ROOT/name).read_text())

def validate_records(expected, report, result, identity, log, other_log):
    need(result['native_original']['engine_exit']==0,'engine exit')
    need(result['native_original']['guard_exit']==1,'original guard failure retained')
    need(result['native_original']['actual_tool_terminal_exit']==1,'actual terminal failure retained')
    need(result['native_original']['status']=='FAILED' and result['native_original']['overall_success'] is False,'original FAILED retained')
    recovery=result['read_only_recovery']
    need(recovery['accepted'] is True and recovery['new_engine_or_CLR_execution'] is False and recovery['original_bytes_rewritten'] is False,'read-only correction')
    need(recovery['reproduced_rejection']['line']==85 and recovery['reproduced_rejection']['case']==20,'exact rejected case')
    ancestry=recovery['raw_exception_inheritance']
    allowed={'System.Text.Json.JsonException','System.Text.Json.JsonReaderException'}
    need(set(ancestry['allowed_types'])==allowed,'closed JSON classes')
    need(ancestry['dll_sha256']=='b810a20841133985c841f3ea382057f2086f197999784901026af0bc381480a8','raw ancestry module')
    need(ancestry['mvid']=='9b1f8ee7-b5b4-4b97-ab49-eceef598710c','raw ancestry mvid')
    need(ancestry['raw_local_inheritance_edges']==[{'type':'System.Text.Json.JsonReaderException','type_rid':51,'extends_type':'System.Text.Json.JsonException','extends_rid':40}],'raw ancestry edge')
    need(log==other_log,'same full logs')
    need(log==('\n'.join(expected['exact_log_lines'])+'\n').encode(),'strict full log')
    need(len(log.splitlines())==35,'35 full lines')
    need(report['scope']==expected['scope'] and report['status']==expected['success_status'],'fixture status')
    need(report['checks']==31 and len(report['results'])==31 and len(expected['cases'])==31,'31 records')
    positives=0
    for a,e in zip(report['results'],expected['cases']):
        for key in ['index','label','path','inputBytes','inputSha256','result','returnedBytes','returnedSha256']:
            need(a[key]==e[key],'case field '+key)
        if e['result']=='accepted':
            positives+=1
            need(a['exceptionType'] is None and a['exceptionMessage'] is None,'positive exception')
        elif e['failure']=='data':
            need(a['exceptionType']=='System.IO.InvalidDataException' and a['exceptionMessage']==e['exceptionMessage'],'data rejection')
        elif e['failure']=='json':
            need(a['exceptionType'] in allowed,'JSON subclass rejection')
        else:
            need(e['failure']=='utf8','known failure class')
            need(a['exceptionType'] in allowed or (a['exceptionType']=='System.IO.InvalidDataException' and a['exceptionMessage']=='ui_json_encoding:'+a['path']),'UTF8 rejection')
    need(positives==9,'9 positives')
    need(report['results'][6]['inputSha256']!=report['results'][7]['inputSha256'],'changed content admitted')
    need(report['preservedOriginalRechecked'] is True and report['error'] is None,'original restoration')
    for key in ['truncationRaceTested','prefabConstructed','gameUiOrMainConstructed','KPageUsableProven','authOrStoreProven','memoryPeHashOrActualMappedBackingPathProven']:
        need(report[key] is False,'honest scope '+key)
    modules=report['loadedModules']
    need([m['name'] for m in modules]==['LegacySkillJsonReadFixture','GodotSharp','GodotPlugins','System.Private.CoreLib','System.Text.Json'],'5 ordered modules')
    need(modules[0]['diskSha256']==identity['dll']['sha256'] and modules[0]['mvid']==identity['mvid'],'component raw/report binding')
    need(modules[4]['diskSha256']==ancestry['dll_sha256'] and modules[4]['mvid']==ancestry['mvid'],'JSON raw/report binding')
    need(identity['original_sources']==4 and identity['generated_sources']==8 and len(identity['documents'])==12,'4+8 PDB closure')
    need(identity['original_sources_embedded'] is False and identity['generated_sources_embedded'] is True,'embedding boundary')
    need(result['full_client']['status']=='COMPILE_ONLY_ACCEPTED' and result['full_client']['new_artifact_identity']['mvid']=='94990107-926a-4b40-b19b-ed70320c14ac','full Client compile identity')
    return 31

def main():
    ident=load('SOURCE-IDENTITY.json')
    for row in ident['files']:
        b=(ROOT/row['relative']).read_bytes()
        need(len(b)==row['bytes'] and sha(b)==row['sha256'],'actual snapshot '+row['relative'])
    cap=(ROOT/'project/client/UI/SourceUiResourceAssets.cs').read_text()
    old=cap.replace('    private const string LegacySkillFormPath="res://assets/ui/source/LegacySkillForm.json";\n','').replace('    private const int MaximumLegacySkillFormBytes=9*1024*1024;\n','').replace('string.Equals(path,LegacySkillFormPath,StringComparison.Ordinal)?MaximumLegacySkillFormBytes:MaximumJsonBytes','MaximumJsonBytes')
    need(sha(old.encode())==ident['production_before']['sha256'],'inverse exact production delta')
    need('SHA256' not in cap and '8994121' not in cap,'no production content pin')
    expected=load('EXPECTED.json');report=load('ACTUAL-BUSINESS.json');result=load('ACTUAL-RESULT.json');identity=load('ACTUAL-PE-PDB.json')
    logs=[(ROOT/n).read_bytes() for n in ['ACTUAL-NATIVE.log','ACTUAL-GODOT.log']]
    count=validate_records(expected,report,result,identity,*logs)
    need((ROOT/'ACTUAL-COMPILE.log').read_bytes()==b'','empty compile log')
    for doc in identity['documents']:
        if not doc['generated']:
            b=(ROOT/doc['path']).read_bytes()
            need(sha(b)==doc['sha256']==doc['recorded_checksum'],'source/PDB checksum')
    failures=[]
    mutations=[('guard0',lambda r,s,i,l:s['native_original'].__setitem__('guard_exit',0)),('overalltrue',lambda r,s,i,l:s['native_original'].__setitem__('overall_success',True)),('receipt_rewrite',lambda r,s,i,l:s['read_only_recovery'].__setitem__('original_bytes_rewritten',True)),('fakeclass',lambda r,s,i,l:r['results'][19].__setitem__('exceptionType','System.Exception')),('wrongdata',lambda r,s,i,l:r['results'][3].__setitem__('exceptionType','System.Text.Json.JsonReaderException')),('missingcase',lambda r,s,i,l:r['results'].pop()),('badvalue',lambda r,s,i,l:r['results'][0].__setitem__('returnedBytes',1)),('newmvid',lambda r,s,i,l:i.__setitem__('mvid','unbound')),('fakeinheritance',lambda r,s,i,l:s['read_only_recovery']['raw_exception_inheritance'].__setitem__('allowed_types',['System.Exception'])),('fullclientclaim',lambda r,s,i,l:s['full_client'].__setitem__('status','PASSED')),('Kclaim',lambda r,s,i,l:r.__setitem__('KPageUsableProven',True)),('latediagnostic',lambda r,s,i,l:l.__setitem__(0,l[0]+b'ERROR late\n')),('bothlatediagnostic',lambda r,s,i,l:l.__setitem__(slice(None),[x+b'ERROR late\n' for x in l]))]
    for name,mutate in mutations:
        r,s,i,l=copy.deepcopy((report,result,identity,logs));mutate(r,s,i,l)
        try:validate_records(expected,r,s,i,*l)
        except (ValueError,KeyError):failures.append(name)
        else:raise ValueError('negative model admitted '+name)
    full=load('FULLCLIENT-ACTUAL.json');meta=load('FULLCLIENT-METADATA.json')
    need(full['independent_actual_review']['verdict']=='ACCEPT_ACTUAL_FULLCLIENT_COMPILE_ONLY' and full['independent_actual_review']['original_review']['sha256']=='fb632afee7b2e7bf786e8b3befc82c64049065c7412de6afb21cfddcbf54a25a','independent actual review')
    need(full['status']=='COMPLETE_CLIENT_COMPILE_ONLY_ACCEPTED' and full['stage_exits']==[0,0] and full['guard_exit']==full['outer_exit']==0,'full compile exits')
    need(full['warnings']==full['errors']==0 and full['source_inputs']==1865 and full['changed_inputs']==1 and full['unchanged_inputs']==1864,'full compile scope')
    need(full['actual_final_pre_release_seconds']<=300 and full['actual_final_pre_release_seconds']>=full['recorded_elapsed_seconds'],'full final elapsed')
    need(full['held_receipt']==dict(release_ready=True,lock_held_at_receipt=True,lock_released=False,lock_file_closed=False),'honest held receipt')
    need(full['actual_terminal']['lock_released'] and full['actual_terminal']['lock_file_closed'] and full['actual_terminal']['receipt_sha256']==full['receipt']['sha256'],'actual terminal receipt binding')
    need(len(full['projects'])==4 and len(meta['assemblies'])==4 and len(meta['all_raw_script_paths'])==388,'full raw closure')
    need(full['projects'][0]['mvid']==result['full_client']['new_artifact_identity']['mvid'],'full result binding')
    for row in meta['selected_method_bindings']:
        if row['type']=='Jianxia2.Client.UI.SourceUiResourceAssets':need(row['sha256']==ident['production_after']['sha256'],'cap method source')
    need(len(meta['six_Stop_methods']['methods'])==6 and full['new_native_or_Main_UI_Auth_Directory_Store_Host_socket_execution'] is False,'inherited scope')
    print(json.dumps({'status':'PUBLICATION_BUNDLE_CONSISTENT_FULLCLIENT_COMPILE_ACCEPTED','checks':count,'negative_models':len(failures),'runtime_executed':False,'raw_PE_reader_reexecuted':False,'original_guard_exit':1}))

if __name__=='__main__': main()
