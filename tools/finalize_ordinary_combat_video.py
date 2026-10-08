#!/usr/bin/env python3
"""Encode every continuously captured real viewport frame at its observed timing."""
from pathlib import Path
import hashlib,json,subprocess,sys
out=Path(sys.argv[1]).resolve();report=json.loads((out/'runner-report.json').read_text());live=json.loads((out/'report.json').read_text());frames=json.loads((out/'frame-times.json').read_text())
assert report['passed'] and report['rendered'] and report['clientExitCode']==0 and live['passed']
assert len(frames)>=24 and all(b['seconds']>a['seconds'] for a,b in zip(frames,frames[1:])), 'continuous increasing real viewport samples required'
assert all((out/'frames'/r['file']).is_file() for r in frames)
assert any(e['StageSkillId'] in (177,178) and e['Kind'] in ('Damage','Miss') for e in live['events'])
listing=['ffconcat version 1.0']
for index,frame in enumerate(frames):
 path=out/'frames'/frame['file'];listing += ["file '"+str(path).replace("'","'\\''")+"'",'option framerate 1000']
 duration=frames[index+1]['seconds']-frame['seconds'] if index+1<len(frames) else min(.1,frames[-1]['seconds']-frames[-2]['seconds'])
 listing.append(f'duration {duration:.6f}')
concat=out/'real-viewport-frames.ffconcat';concat.write_text('\n'.join(listing)+'\n')
video=out/'ordinary-luohan-training-realtime.mp4'
command=['ffmpeg','-v','error','-y','-f','concat','-safe','0','-i',str(concat),'-an','-vf','pad=ceil(iw/2)*2:ceil(ih/2)*2','-c:v','libx264','-preset','fast','-crf','20','-pix_fmt','yuv420p','-enc_time_base','1:1000','-fps_mode','vfr','-movflags','+faststart',str(video)]
subprocess.run(command,check=True)
probe=json.loads(subprocess.check_output(['ffprobe','-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=width,height,nb_read_frames,duration,avg_frame_rate','-of','json',str(video)]))
count=int(probe['streams'][0]['nb_read_frames']);assert count==len(frames),(count,len(frames))
assert video.stat().st_size<18*1024*1024,'owner attachment limit'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
proof={'passed':True,'file':video.name,'sha256':sha(video),'bytes':video.stat().st_size,'sourceFrameCount':len(frames),'deliveredFrameCount':count,
 'sourceDurationSeconds':frames[-1]['seconds']-frames[0]['seconds'],'ffprobe':probe,'firstFrameUtc':frames[0]['wallUtc'],'lastFrameUtc':frames[-1]['wallUtc'],
 'binaries':report['binaries'],'continuousGameplayCapture':True,'viewportOnly':True,'authenticationAndTerminalFrames':False,'interpolation':False,
 'timing':'Every real FramePostDraw sample retained; VFR uses observed wall-clock intervals, millisecond encoder time base. No synthetic intermediate frames.',
 'scope':'NEW ordinary local GS35 L1 training, finite practice target/gas. Original male1 action and defender hurt; child177/178 logical results only, child VFX incomplete.',
 'frameTimingSha256':sha(out/'frame-times.json'),'liveReportSha256':sha(out/'report.json'),'pixelInspection':'pending','finalizerSha256':sha(Path(__file__))}
(out/'video-proof.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2));print(json.dumps({'passed':True,'frames':count,'bytes':proof['bytes'],'duration':probe['streams'][0].get('duration'),'video':str(video)}))
