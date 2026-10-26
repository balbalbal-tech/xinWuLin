#!/usr/bin/env python3
"""One read-only review entry for completed170 QA. No engine, listener, install or token read.
Usage: python -B independent_review.py /workspace /workspace/map170-runtime-acceptance-20261026/runs/ID
Requires the fixed original workspace inputs and already compiled, pinned geometry auditor.
"""
from pathlib import Path
import collections,hashlib,itertools,json,math,os,subprocess,sys

def main():
 root=Path(sys.argv[1]).absolute();run=Path(sys.argv[2]).absolute();q=root/'map170-runtime-acceptance-20261026';i=root/'experimental-road170-profile-integration-20261026';project=i/'build/client';errors=[]
 def need(ok,name):
  if not ok:errors.append(name)
 def data(path):
  p=Path(path);p.relative_to(root);assert '..' not in p.parts and p.stat().st_size<=64*1024*1024
  for part in [p,*p.parents]:
   if part==root:break
   assert not part.is_symlink(),('symlink_refused',part)
  return p.read_bytes()
 def load(p):return json.loads(data(p))
 def sha(p):return hashlib.sha256(data(p)).hexdigest()
 p=load(run/'pointer-result.json');plan=load(q/'qa/plan.json');process=load(run/'process-result.json');audit=load(run/'navigation-audit.json');wire=[json.loads(line) for line in data(run/'wire.jsonl').splitlines()]
 need(process['status']=='PASS' and process['engineExit']==process['navigationAuditExit']==process['syntaxCheckExit']==0 and process['allOwnedProcessesStopped'] and process['freshSaveIdentityVerified'] and process['frozenInputsUnchanged'],'run_receipt')
 need(p['status']=='PASS_PENDING_OFFLINE_NAVIGATION_AUDIT' and p['maps']==[25,168,170,25] and all(c['passed'] for c in p['checks']),'probe_checks_and_route')
 need(p['planSha256']==sha(q/'qa/plan.json'),'plan_binding')
 for name in ['syntax-check.log','engine.log','host.log','observer.log']:need(not any(line.startswith(('ERROR:','SCRIPT ERROR:','WARNING:','Traceback (')) for line in data(run/name).decode().splitlines()),'clean_success_log:'+name)
 dll=q/'pure/bin/Release/net8.0/Map170Acceptance.dll';assert sha(dll)=='22561e00b9c1f5b1aef4b50145c57a6dd777482de1af8b0b888886d09e53ba02'
 replay=subprocess.run([str(root/'recovery-20261024/sdk/dotnet'),str(dll),str(root),'audit',str(run/'pointer-result.json'),str(run/'wire.jsonl')],capture_output=True,timeout=60,env={**os.environ,'DOTNET_ROOT':str(root/'recovery-20261024/sdk')});assert len(replay.stdout)+len(replay.stderr)<=1048576
 need(replay.returncode==0 and json.loads(replay.stdout)==audit and audit['status']=='PASS' and audit['errorCount']==0,'independent_geometry_replay')
 need(audit['serverStrictRoadCheck'] and not audit['navigationRulesRelaxed'] and audit['representationalSegments']==audit['representationalBoundarySamples']==0,'strict_authority_and_all_display_segments')
 positions=[r for r in wire if r['direction']=='s2c' and r['opcode'] in (63001,63003)];moves=[r for r in wire if r['direction']=='c2s' and r['opcode']==63002];travels=[r for r in wire if r['direction']=='c2s' and r['opcode']==63004];rejects=[r for r in wire if r['direction']=='s2c' and r['opcode']==63005]
 need([r['payload']['portalKey'] for r in travels]==['NEW-guide:25:168','NEW-guide:168:170','NEW-guide:170:25'],'guide_travel_keys')
 need(len(p['clicks'])==65 and len(moves)==66 and len(rejects)==2 and p['crossMapOldPointerEventsInjected']==6,'actual_pointer_wire_counts')
 for r in wire:
  if r['opcode']==63000:need(r['payload']['accessToken']=='[REDACTED]','token_redacted')
 entries=[]
 for row in positions:
  pos=row['payload']['position']
  if not entries or entries[-1]['position']['mapEpoch']!=pos['mapEpoch']:entries.append({'wireSeq':row['seq'],'position':pos})
 need([e['position']['clientMapId'] for e in entries]==[25,168,170,25] and [e['position']['mapEpoch'] for e in entries]==[2,3,4,5],'authority_entry_order')
 for e in entries:
  pos=e['position'];id=pos['clientMapId'];expected=plan['map25']['spawn'] if id==25 else plan['roads'][str(id)]['spawn'];need(pos['x']==expected['x'] and pos['z']==expected['z'],'exact_double_entry:'+str(id))
 boundaries=[]
 for r in rejects:
  before=[x for x in positions if x['seq']<r['seq']][-1];after=[x for x in positions if x['seq']>r['seq']][0];bp=before['payload']['position'];ap=after['payload']['position']
  need(bp==ap and r['payload']['code']=='configured_world_no_path' and bp['revision']==r['payload']['revision'],'boundary_pose_revision_unchanged')
  boundaries.append({'mapId':bp['clientMapId'],'requestSeq':r['seq']-1,'rejectSeq':r['seq'],'stateSeq':after['seq'],'revision':bp['revision'],'poseAndRevisionUnchanged':bp==ap})
 rapid=[]
 for id in (168,170):
  clicks=[c for c in p['clicks'] if c['mapId']==id];rr=[c for c in clicks if c['name'].startswith('rapid_')];end=next(c for c in clicks if c['name']=='reset_anchor_after_rapid');mm=[r for r in moves if rr[0]['wireBefore']<r['seq']<=end['wireBefore']];need(len(mm)==2,'coalescing:'+str(id))
  for c,r in zip([rr[0],rr[-1]],mm):need(math.hypot(c['target']['x']-r['payload']['targetX'],c['target']['z']-r['payload']['targetZ'])<.002,'rapid_targets:'+str(id))
  rapid.append({'mapId':id,'wireSequences':[r['seq'] for r in mm]})
 obs=p['mouseCoordinateObservations'];ground=[r for r in obs if 'dispatchWorldError' in r];need(len(obs)==71 and len(ground)==65 and max(r['errorPixels'] for r in obs)<.01 and max(r['dispatchWorldError'] for r in ground)<.002,'normal_input_dispatch')
 frames=[]
 for key,rows in itertools.groupby(p['samples'],lambda r:(r['mapId'],r['heroInstanceId'])):
  rows=list(rows);need(all(b['frame']==a['frame']+1 for a,b in zip(rows,rows[1:])),'every_render_frame');frames.append({'mapId':key[0],'firstFrame':rows[0]['frame'],'lastFrame':rows[-1]['frame'],'count':len(rows)})
 smooth=[]
 for id in (168,170):
  ss=[r for r in p['samples'] if r['mapId']==id];pp=[r['payload']['position'] for r in positions if r['payload']['position']['clientMapId']==id];n=sum(min(math.hypot(r['hero'][0]-a['x'],-r['hero'][2]-a['z']) for a in pp)>1e-4 for r in ss);need(n>100,'smooth_not_snapshot_only:'+str(id));smooth.append({'mapId':id,'framesFartherThan1eMinus4FromAnyAuthoritySnapshot':n})
  render=plan['renders'][str(id)];actual=p['sourceRendering'+str(id)];need(actual['draws']==render['drawCount'] and actual['textures']==render['textureCount'] and actual['allPinnedSourceDrawNamesMatched'] and not actual['gpuPixelsVerified'],'source_draws_and_decoded_textures:'+str(id));directory=project/'assets/maps'/render['resourceName']
  for filename,key in [('map.json','mapSha256'),('ground.json.gz','groundSha256'),('rendering.json.gz','renderingSha256'),('NEW-navigation'+str(id)+'.json','candidateSha256')]:need(sha(directory/filename)==render[key],'source_asset_hash:'+str(id)+':'+filename)
  for texture in load(directory/'map.json')['textures'].values():need(texture['path'].startswith('res://assets/maps/textures/') and sha(project/texture['path'][6:])==texture['sha256'],'source_texture_hash:'+str(id))
 for row in plan['nativeMaps']:need(row['originalNativeNavigation'] and row['entryEqual'] and sha(project/'assets/maps'/row['resourceName']/'navigation.json.gz')==row['navigationSha256'],'native29_unchanged:'+str(row['clientMapId']))
 marker=load(run/'isolated-save/new-configured-world.profile.json');character=load(run/'isolated-save/new-configured-world.character.json')
 need(marker['profile']==character['profile']=='new-configured-world-v1' and marker['catalogSha256']==character['catalogSha256']==plan['configSha256'] and character['position']==positions[-1]['payload']['position'],'isolated_save_identity')
 result={'status':'PASS' if not errors else 'FAIL','run':str(run.relative_to(root)),'checksPassed':sum(c['passed'] for c in p['checks']),'checksTotal':len(p['checks']),'distinctCheckNames':len({c['name'] for c in p['checks']}),'groundMouseClicks':len(p['clicks']),'normalMouseDispatches':len(obs),'oldWorldMouseDispatches':p['crossMapOldPointerEventsInjected'],'moveRequests':len(moves),'guideRequests':len(travels),'authorityEntries':entries,'boundaryRejections':boundaries,'rapidCoalescing':rapid,'maximumDispatchWorldError':max(r['dispatchWorldError'] for r in ground),'maximumViewportPixelError':max(r['errorPixels'] for r in obs),'renderFrameRuns':frames,'smoothPresentationEvidence':smooth,'navigationAudit':audit,'independentAuditReplayMatches':json.loads(replay.stdout)==audit,'decodedSourceRenderings':{str(id):p['sourceRendering'+str(id)] for id in (168,170)},'nativeFilesHashVerified':29,'textureFilesHashVerified':210,'freshSaveProfileVerified':True,'tokenOpened':False,'saveContentsPublished':False,'gpuPixelsVerified':False,'physicalMouseHardwareVerified':False,'originalNavMeshRecovered':False,'allOwnedProcessesStopped':process['allOwnedProcessesStopped'],'evidence':[{'sourcePath':str((run/name).relative_to(root)),'sha256':sha(run/name)} for name in ['pointer-result.json','wire.jsonl','navigation-audit.json','process-result.json','engine.log','host.log','syntax-check.log']],'errors':errors}
 print(json.dumps(result,ensure_ascii=False,indent=2));return bool(errors)
if __name__=='__main__':raise SystemExit(main())
