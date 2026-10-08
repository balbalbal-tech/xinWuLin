#!/usr/bin/env python3
"""Single decode/concat/filter/encode of actual native samples, with editorial labels."""
import hashlib,json,pathlib,subprocess
ROOT=pathlib.Path(__file__).resolve().parents[1]
OUT=ROOT/'deliverables/luohan-whole-native-20261007';OUT.mkdir(exist_ok=True)
sha=lambda p:hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()
segments=[];filters=[];inputs=[];offset=0
for index,branch in enumerate([177,178],1):
 evidence=ROOT/f'client/QA/active-skill-results-20261007/whole-{branch}-native-r1';proof=json.loads((evidence/'native-video-proof.json').read_text());raw=evidence/'native-full-desktop.mp4';count=proof['selectedOriginalFrameCount']
 if sha(raw)!=proof['rawSha256']:raise RuntimeError('native source identity changed')
 if any(abs(t-n/30)>1e-5 for n,t in enumerate(proof['sourcePtsSeconds'])):raise RuntimeError('native cadence not verified')
 title=OUT/f'chapter-{branch}.txt';title.write_text(f"第{index}段：罗汉拳 7级　35 → {branch}"+("（替代177）" if branch==178 else "")+"\n真实墙钟录制｜NEW 时间/位置补偿｜子段原视觉未绑定｜原版完整技能：0",encoding='utf-8')
 font=ROOT/'client/assets/fonts/simhei.ttf';i=index-1;inputs+=['-i',str(raw)]
 filters.append(f"[{i}:v]trim=end_frame={count},setpts=N/(30*TB),crop=1180:738:92:156,pad=iw:ih+80:0:80:color=0x101820,drawtext=fontfile='{font}':textfile='{title}':fontsize=24:fontcolor=white:x=20:y=10:line_spacing=8[v{i}]")
 segments.append({'branch':branch,'rawSourceFile':raw.name,'rawSourceSha256':sha(raw),'sourceNativeFrameRange':[0,count-1],'outputFrameRange':[offset,offset+count-1],'outputStartSeconds':offset/30,'frameCount':count,'editorialTitle':title.read_text(),'nativeProofSha256':sha(evidence/'native-video-proof.json')});offset+=count
filters.append('[v0][v1]concat=n=2:v=1:a=0,settb=1/30,setpts=N[out]')
video=OUT/'luohan-level7-whole-cast-realtime-r2.mp4'
command=['ffmpeg','-v','error','-y']+inputs+['-filter_complex',';'.join(filters),'-map','[out]','-an','-c:v','libx264','-preset','medium','-crf','18','-pix_fmt','yuv420p','-level:v','4.1','-bf','0','-refs','1','-g','30','-threads','1','-enc_time_base','1:30','-fps_mode','passthrough','-bsf:v','setts=duration=1/(30*TB)','-use_editlist','0','-movflags','+faststart',str(video)]
subprocess.run(command,check=True)
probe=json.loads(subprocess.check_output(['ffprobe','-v','error','-count_frames','-select_streams','v:0','-show_entries','stream=width,height,level,nb_read_frames,duration,start_time,avg_frame_rate,r_frame_rate','-of','json',str(video)]))
pts=json.loads(subprocess.check_output(['ffprobe','-v','error','-select_streams','v:0','-show_frames','-show_entries','frame=best_effort_timestamp_time','-of','json',str(video)]))['frames']
if len(pts)!=offset or int(probe['streams'][0]['nb_read_frames'])!=offset or any(abs(float(f['best_effort_timestamp_time'])-i/30)>1e-5 for i,f in enumerate(pts)):raise RuntimeError('combined frame/timestamp mapping changed')
result={'success':True,'videoFile':video.name,'sha256':sha(video),'frameCount':offset,'ffprobe':probe,'segments':segments,'sourceViewportPixelsPlacement':{'x':0,'y':80,'width':1180,'height':738},'method':'Continuous decode of both native sources, one concat filter and one encoder; no concatenated encoded-stream parameter switch','encoder':{'threads':1,'bFrames':0,'referenceFrames':1,'keyframeInterval':30},'labelScope':'External editorial chapter labels; not original game UI or child skill visuals','sourceTiming':'Real wall-clock capture; each retained native sample mapped once in original order','addedFrames':0,'interpolatedFrames':0,'manufacturedHolds':0,'lossyEncoding':True,'pixelIdentityClaim':False,'originalFullyCompletedSkills':0,'pixelReview':'PENDING','supersedes':'15ec201ab32ac3ba36eddf0f2a26b6eff29fd606fa75b1ec865b3f6268a2aea7'}
(OUT/'combined-video-proof-r2.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps({'success':True,'frames':offset,'sha256':result['sha256'],'video':str(video)}))
