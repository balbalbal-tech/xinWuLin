#!/usr/bin/env python3
"""Finalize an existing native capture without replaying gameplay or inventing frames."""
import datetime,hashlib,json,pathlib,re,subprocess,sys
sha=lambda p:hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()
def frame_pts(path):
 data=json.loads(subprocess.check_output(['ffprobe','-v','error','-select_streams','v:0','-show_frames','-show_entries','frame=best_effort_timestamp_time','-of','json',str(path)]))
 return [float(f['best_effort_timestamp_time']) for f in data['frames']]
def finalize(out,branch,metadata=None):
 out=pathlib.Path(out);metadata=dict(metadata or {})
 runner=json.loads((out/'runner-report.json').read_text());frames=json.loads((out/'frame-times.json').read_text());events=json.loads((out/'validated-live-events.json').read_text())
 if not runner['success']:raise RuntimeError('real-server run did not pass')
 raw=out/'native-full-desktop.mp4';pts=frame_pts(raw)
 match=re.search(r'Duration: N/A, start: ([0-9]+\.[0-9]+)',(out/'native-capture.log').read_text())
 if not match:raise RuntimeError('original native start timestamp missing')
 epoch=float(match[1]);last_scene=datetime.datetime.fromisoformat(frames[-1]['wallUtc']).timestamp();count=sum(epoch+t<=last_scene for t in pts)
 if count<60 or any(b<=a for a,b in zip(pts,pts[1:])):raise RuntimeError('native frame order/bounds invalid')
 cadence_error=max(abs(t-n/30) for n,t in enumerate(pts))
 if cadence_error>1e-5:raise RuntimeError('source is not the requested30Hz native cadence; retain original timestamps with a reviewed alternative')
 video=out/f'luohan-level7-{branch}-realtime.mp4'
 # Input rate is a metadata hint for the already-proven identical native cadence.
 # Passthrough retains every original sample. No B frames/edit-list truncation:
 # default MP4 edit-list rounding otherwise hides a legitimate terminal sample.
 command=['ffmpeg','-v','error','-y','-r','30','-i',str(raw),'-vf',f'trim=end_frame={count},setpts=PTS-STARTPTS,crop=1180:738:92:156','-an','-c:v','libx264','-preset','medium','-crf','18','-pix_fmt','yuv420p','-level:v','4.1','-bf','0','-fps_mode','passthrough','-use_editlist','0','-movflags','+faststart',str(video)]
 subprocess.run(command,check=True)
 # Preserve the original full sample duration (also verified by the following
 # native sample). This repairs MP4 tail metadata without touching H264 payload.
 timed=video.with_name(video.stem+'-timed.mp4')
 subprocess.run(['ffmpeg','-v','error','-y','-i',str(video),'-c:v','copy','-bsf:v','setts=duration=1/(30*TB)','-use_editlist','0','-movflags','+faststart',str(timed)],check=True)
 timed.replace(video)
 final_pts=frame_pts(video)
 if len(final_pts)!=count or any(abs(a-b)>1e-5 for a,b in zip(final_pts,pts[:count])):raise RuntimeError('delivery changed original samples/timestamps')
 probe=json.loads(subprocess.check_output(['ffprobe','-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=width,height,nb_frames,nb_read_frames,duration,start_time,level,r_frame_rate,avg_frame_rate','-of','json',str(video)]))
 if int(probe['streams'][0]['nb_read_frames'])!=count:raise RuntimeError('delivery frame count mismatch')
 if sorted(set(e['StageSkillId'] for e in events if e['Kind']=='StageDispatched'))!=[branch]:raise RuntimeError('wrong actual child branch')
 rendered=[]
 for e in events:
  observed=next((f for f in frames if f['eventId']>=e['EventId']),None)
  if observed is not None:
   seconds=datetime.datetime.fromisoformat(observed['wallUtc']).timestamp()-epoch
   rendered.append({'eventId':e['EventId'],'kind':e['Kind'],'stage':e['StageSkillId'],'viewportFrameIndex':observed['frameIndex'],'renderObservedUtc':observed['wallUtc'],'videoSeconds':seconds,'nativeFrameIndexAtOrAfter':next((n for n,t in enumerate(pts[:count]) if t>=seconds),count-1)})
 metadata.update(success=True,branch=branch,clock='Actual system wall clock; no fixed-time host',rawSourceStartEpoch=epoch,rawFrameCount=len(pts),selectedOriginalFrameCount=count,viewportTiming=runner['renderTimingOnly'],
  captureStartCondition='First actual post-login FramePostDraw timing record exists',crop={'x':92,'y':156,'width':1180,'height':738},
  cutRule='Retain only native samples at original X11 epoch+PTS <= final game FramePostDraw UTC. Excludes post-exit terminal.',
  noInterpolation=True,noManufacturedDuplicates=True,noManufacturedHolds=True,sourceCaptureFpsRequest=30,sourceCadenceMaxTimestampErrorSeconds=cadence_error,sourcePtsSeconds=pts[:count],deliveredPtsSeconds=final_pts,sampleDurationSeconds=1/30,renderedEventFrames=rendered,frameWallEpoch=[epoch+t for t in pts[:count]],
  serverEvents=[{'eventId':e['EventId'],'kind':e['Kind'],'stage':e['StageSkillId'],'serverEpochMs':e['ServerTimeMs'],'videoSeconds':e['ServerTimeMs']/1000-epoch,'hpAfter':e['HpAfter']} for e in events],
  rawSha256=sha(raw),videoFile=video.name,videoSha256=sha(video),ffprobe=probe,clientDllSha256=runner['clientDllSha256'],hostDllSha256=runner['hostDllSha256'],authoritativeResult=runner['durableAuthority'],
  originalFullyCompletedSkills=0,visualLimit='177/178 are logical stages with common target reactions; original child visual binding remains unknown',pixelInspection='PENDING',finalizerSourceSha256=sha(__file__))
 (out/'native-video-proof.json').write_text(json.dumps(metadata,ensure_ascii=False,indent=2)+'\n');return metadata
if __name__=='__main__':
 result=finalize(pathlib.Path(sys.argv[1]),int(sys.argv[2]));print(json.dumps({'success':True,'branch':result['branch'],'frames':result['selectedOriginalFrameCount'],'video':result['videoFile']}))
