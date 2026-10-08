#!/usr/bin/env python3
"""Keep all original continuous native viewport samples before the final game frame."""
from pathlib import Path
import datetime,hashlib,json,re,subprocess,sys,struct
out=Path(sys.argv[1]).resolve();runner=json.loads((out/'runner-report.json').read_text());live=json.loads((out/'report.json').read_text());timing=json.loads((out/'frame-times.json').read_text());region=json.loads((out/'capture-region.json').read_text())
assert runner['passed'] and runner['clientExitCode']==0 and runner['ownedProcessesTerminal']
assert all(x['timingOnly'] and not x['imagesCaptured'] for x in timing)
def pts(path):
 return [float(f['best_effort_timestamp_time']) for f in json.loads(subprocess.check_output(['ffprobe','-v','error','-select_streams','v:0','-show_frames','-show_entries','frame=best_effort_timestamp_time','-of','json',str(path)]))['frames']]
raw=out/'native-viewport.mp4';source=pts(raw);assert all(b>a for a,b in zip(source,source[1:]))
match=re.search(r'Duration: N/A, start: ([0-9]+\.[0-9]+)',(out/'native-capture.log').read_text());assert match,'native capture epoch missing'
epoch=float(match[1]);end=datetime.datetime.fromisoformat(timing[-1]['wallUtc']).timestamp();count=sum(epoch+t<=end for t in source);assert count>=60
video=out/'ordinary-luohan-training-realtime.mp4'
# Godot's actual viewport texture excludes symmetric stretch letterboxing.
# Read the exact image dimensions; do not resize or invent scene pixels.
header=(out/'04-accepted-cast.png').read_bytes()[:24];assert header[:8]==b'\x89PNG\r\n\x1a\n'
width,height=struct.unpack('>II',header[16:24]);assert width<=region['width'] and height<=region['height']
crop={'x':(region['width']-width)//2,'y':(region['height']-height)//2,'width':width,'height':height}
# Odd client/viewport differences put the extra stretch pixel at the trailing edge.
# Keep all viewport pixels and pad a single black row for the even H.264 canvas.
crop['trailingLetterboxX']=region['width']-width-crop['x'];crop['trailingLetterboxY']=region['height']-height-crop['y']
subprocess.run(['ffmpeg','-v','error','-y','-i',str(raw),'-an','-vf',f"trim=end_frame={count},setpts=PTS-STARTPTS,crop={width}:{height}:{crop['x']}:{crop['y']}:exact=1,pad=ceil(iw/2)*2:ceil(ih/2)*2",'-c:v','libx264','-threads','2','-preset','fast','-crf','20','-pix_fmt','yuv420p','-bf','0','-fps_mode','passthrough','-enc_time_base','demux','-movflags','+faststart',str(video)],check=True)
final=pts(video);assert len(final)==count and all(abs(a-source[0]-b)<.001 for a,b in zip(source[:count],final));assert video.stat().st_size<18*1024*1024
probe=json.loads(subprocess.check_output(['ffprobe','-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=width,height,nb_read_frames,duration,avg_frame_rate,r_frame_rate','-of','json',str(video)]))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
proof={'passed':True,'file':video.name,'sha256':sha(video),'bytes':video.stat().st_size,'sourceNativeFrameCount':len(source),'deliveredFrameCount':count,'sourceRenderSamples':len(timing),'ffprobe':probe,
 'captureRegion':region,'viewportCrop':crop,'viewportSizeSource':'actual04-accepted-cast.png Godot viewport texture; centered stretch letterboxing removed, odd remainder at trailing edge','encodingPadding':{'right':width%2,'bottom':height%2},'nativeCaptureStartEpoch':epoch,'finalGameplayFrameUtc':timing[-1]['wallUtc'],'trimRule':'Keep every original native viewport sample with epoch+PTS <= final gameplay FramePostDraw. Capture was stopped before logout.',
 'binaries':runner['binaries'],'continuousGameplayCapture':True,'viewportOnly':True,'authenticationAndTerminalFrames':False,'interpolation':False,'generatedFrames':False,
 'scope':'NEW ordinary local GS35L1 practice. Original male1 action and defender hurt; child177/178 logical outcomes only, child VFX incomplete.',
 'nativeCaptureSha256':sha(raw),'frameTimingSha256':sha(out/'frame-times.json'),'liveReportSha256':sha(out/'report.json'),'pixelInspection':'pending','finalizerSha256':sha(Path(__file__))}
(out/'video-proof.json').write_text(json.dumps(proof,ensure_ascii=False,indent=2));print(json.dumps({'passed':True,'frames':count,'bytes':proof['bytes'],'video':str(video),'ffprobe':probe}))
