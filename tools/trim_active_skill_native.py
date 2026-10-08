#!/usr/bin/env python3
"""Trim a retained native capture by exact decoded frame indexes; never interpolate.
Usage: trim_active_skill_native.py input.mkv output.mp4 first_index last_index
Output includes source provenance, timestamp correspondence, and first/last decoded PNGs.
"""
from pathlib import Path
import sys,json,hashlib,subprocess
source=Path(sys.argv[1]).resolve();output=Path(sys.argv[2]).resolve();first,last=map(int,sys.argv[3:5])
if output.exists():raise SystemExit('output already exists; keep earlier evidence and choose a new filename')
def probe(path):return json.loads(subprocess.run(['ffprobe','-v','error','-show_frames','-show_streams','-show_format','-select_streams','v:0','-of','json',str(path)],capture_output=True,text=True,check=True).stdout)
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
original=probe(source);frames=original['frames']
if not 0<=first<=last<len(frames):raise SystemExit('frame interval outside capture')
output.parent.mkdir(parents=True,exist_ok=True)
start_pts=float(frames[first]['best_effort_timestamp_time'])
end_pts=float(frames[last+1]['best_effort_timestamp_time']) if last+1<len(frames) else float(original['format']['duration'])
command=['ffmpeg','-v','error','-ss',str(start_pts),'-i',str(source),'-t',str(end_pts-start_pts),'-an','-c:v','libx264','-crf','18','-preset','fast','-threads','2','-bf','0','-pix_fmt','yuv420p','-fps_mode','passthrough','-enc_time_base','1:1000','-video_track_timescale','1000000','-movflags','+faststart',str(output)]
subprocess.run(command,check=True)
encoded=probe(output);actual=encoded['frames'];expected=frames[first:last+1]
if len(actual)!=len(expected):raise RuntimeError('frame count changed during encode')
base=float(expected[0]['best_effort_timestamp_time']);errors=[abs(float(a['best_effort_timestamp_time'])-(float(e['best_effort_timestamp_time'])-base))for a,e in zip(actual,expected)]
if max(errors)>.0011:raise RuntimeError('unexpected timestamp shift')
for label,index in [('first',0),('last',len(actual)-1)]:
 subprocess.run(['ffmpeg','-v','error','-i',str(output),'-vf',f'select=eq(n\\,{index})','-frames:v','1',str(output.with_name(output.stem+'-'+label+'.png'))],check=True)
report={'sourceFile':source.name,'sourceSha256':sha(source),'sourceFirstFrameIndex':first,'sourceLastFrameIndex':last,'sourcePtsStartSeconds':base,'sourcePtsLastSeconds':float(expected[-1]['best_effort_timestamp_time']),'sourceFrameCount':len(expected),'outputFile':output.name,'outputSha256':sha(output),'outputBytes':output.stat().st_size,'outputFrameCount':len(actual),'outputDurationSeconds':float(encoded['format']['duration']),'timestampErrorMaxSeconds':max(errors),'nativeSampleOrderingPreserved':True,'interpolationUsed':False,'syntheticRepeatFramesAdded':False,'videoEncoding':'H264 CRF18 yuv420p; lossy encoding from native samples, not pixel-lossless','headTailPixelReview':'Required separately on emitted PNGs and actual output clip'}
output.with_suffix('.provenance.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report,indent=2))
