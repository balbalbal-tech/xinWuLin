"""Verify published records/strict schemas only. No SDK/engine or runtime cleanup."""
from pathlib import Path
import difflib,hashlib,json,runpy
T=Path(__file__).resolve().parent
R=T.parents[1]
Q=R/'docs/qa/mobile-fuhu-waiting-gameui-20261112'
def digest(data):return hashlib.sha256(data).hexdigest()
def pairs(rows):
 out={}
 for k,v in rows:
  assert k not in out,'duplicate key';out[k]=v
 return out
def read(path):return json.loads(path.read_text(),object_pairs_hook=pairs,parse_constant=lambda v:(_ for _ in ()).throw(ValueError(v)))
def main():
 origins=read(Q/'EVIDENCE-PROJECTION.json')['files'];assert len({r['path'] for r in origins})==len(origins)
 for row in origins:
  data=(R/row['path']).read_bytes();assert len(data)==row['published_bytes'] and digest(data)==row['published_sha256']
  if row['transformation']=='byte-identical original':assert len(row['sources'])==1 and row['sources'][0]['bytes']==len(data) and row['sources'][0]['sha256']==digest(data)
 case=read(T/'CASES.json');oracle=runpy.run_path(str(T/'oracle.py'));business=read(Q/'BUSINESS-RESULT.json');result=oracle['business'](business)
 stdout=(Q/'NATIVE.stdout.log').read_bytes();engine=(Q/'NATIVE.engine.log').read_bytes();assert stdout==engine and len(stdout)==854
 lexical=oracle['logs'](stdout,engine);assert len(lexical['events'])==17
 contract=read(Q/'LOADED-CONTRACT.json');loaded=read(Q/'LOADED-IDENTITY.json')
 raw_contract=next(r for r in origins if r['path']==str((Q/'LOADED-CONTRACT.json').relative_to(R)))['sources'][0]
 assert loaded['contractSha256']==raw_contract['sha256'], 'historical hash belongs to original contract, not projection'
 assert loaded['gameUiModuleMvid']==contract['client_mvid'] and loaded['gameUiType']=='Jianxia2.Client.UI.GameUi'
 for key in ['casesStarted','memoryPeHashProven','actualBackingPathProvenForMappedModules']:assert loaded[key] is False
 assert len(loaded['assemblies'])==len(contract['assemblies'])==9
 for a,c in zip(loaded['assemblies'],contract['assemblies']):
  for left,right in [('name','name'),('FullName','full_name'),('mvid','mvid'),('contextType','context_type'),('deploymentPath','path'),('deploymentSha256','sha256'),('bytes','bytes'),('evidence','evidence')]:assert a[left]==c[right]
  assert a['rawLocation']==('' if c['evidence']=='controlled-deployment-map' else c['path'])
 probe=read(Q/'PROBE-METADATA.json');boot=read(Q/'BOOTSTRAP-METADATA.json')
 for metadata,originals in [(probe,2),(boot,1)]:
  assert metadata['original_sources']==originals and metadata['generated_sources']==8 and len(metadata['documents'])==originals+8
  for d in metadata['documents']:
   if d['generated']:continue
   name=Path(d['path']).name
   q=T/'project'/('bootstrap' if originals==1 else 'probe')/name
   assert q.stat().st_size==d['bytes'] and digest(q.read_bytes())==d['sha256']==d['recorded_checksum'] and d['recorded_algorithm']=='SHA256'
 assert probe['mvid']=='c07ee201-9fca-4bed-b4c6-d879892e19bf' and boot['mvid']=='f472f79d-1361-45cf-8a96-341ff60a1b64'
 for metadata in [probe,boot]:
  row=next(r for r in loaded['assemblies'] if r['name']==metadata['name']);assert row['mvid']==metadata['mvid'] and row['deploymentSha256']==metadata['dll']['sha256'] and row['bytes']==metadata['dll']['bytes']
 official=read(Q/'CURRENT-SOURCE-IDENTITY.json');source=read(T/'SOURCE-PINS.json');production=read(Q/'PRODUCTION-METADATA.json')
 assert source['base']==official['base'] and len(source['sources'])==len(official['source_rows'])==len(production['client_documents'])==20
 for row in source['sources']:
  actual=next(r for r in official['source_rows'] if r['repo_path']==row['repo_path']);assert actual['git_blob']==row['git_blob'] and actual['sha256']==row['sha256']==production['client_documents'][row['repo_path']]
 assert not official['path_collision_check']['tests_target_exists'] and not official['path_collision_check']['qa_target_exists'] and not official['path_collision_check']['tests_truncated'] and not official['path_collision_check']['qa_truncated']
 failed=(Q/'FAILED-A1.stdout.log').read_bytes();assert failed==(Q/'FAILED-A1.engine.log').read_bytes()
 labels=[x for group in case['groups'] for x in group['labels']]
 observed=[line.removeprefix('CHECK FUHU_WAIT_UI ') for line in failed.decode().splitlines() if line.startswith('CHECK FUHU_WAIT_UI ')]
 assert observed==labels[:6] and b'PASS FUHU_WAIT_UI' not in failed and b'FAIL FUHU_WAIT_UI System.IO.InvalidDataException: whole_current_button_hover_and_mouse' in failed
 f=read(Q/'FAILED-A1.json');assert f['native_exit']==1 and f['overall']=='FAILED' and not f['PASS'] and not f['business_report_written']
 old=(Q/'history/FuhuWaitingGameUiProbe.a2.cs').read_text();new=(T/'project/probe/FuhuWaitingGameUiProbe.cs').read_text()
 delta=''.join(difflib.unified_diff(old.splitlines(True),new.splitlines(True),fromfile='a2/project/probe/FuhuWaitingGameUiProbe.cs',tofile='a3/project/probe/FuhuWaitingGameUiProbe.cs'))
 assert delta==(Q/'A2-TO-A3.diff').read_text()
 summary=read(Q/'RESULT.json');assert summary['compile']['new_commands']==1 and not summary['compile']['Bootstrap_recompiled'] and summary['native']['exit']==0 and summary['native']['public_events']==6 and summary['native']['hover_proofs']==4 and not summary['portable_recipe_executed']
 assert (Q/'PROBE-COMPILE.log').read_bytes()==b''
 schema=runpy.run_path(str(T/'oracle_selftest.py'))['main']();assert schema['rejected_count']==26
 return dict(status='PUBLISHED_RECORDS_AND_SCHEMAS_VERIFIED_NOT_NEW_RUNTIME',origin_records=len(origins),loaded_rows=9,groups=3,CHECK=12,public_events=6,hover_proofs=4,projection=result,native_log_bytes_each=854,failed_prior_CHECK=6,source_paths_verified=20,synthetic_negative_cases=26,new_SDK_or_native_execution=False)
if __name__=='__main__':print(json.dumps(main(),indent=2))
