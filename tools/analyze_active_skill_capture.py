from pathlib import Path
import subprocess,json,re,hashlib,sys,statistics
import numpy as np
from PIL import Image
p=Path(sys.argv[1]).resolve() # explicit retained native-capture evidence directory
j=subprocess.run(['ffprobe','-v','error','-show_frames','-show_streams','-show_format','-select_streams','v:0','-of','json',str(p/'native-window.mkv')],capture_output=True,text=True,check=True)
(p/'ffprobe.json').write_text(j.stdout);j=json.loads(j.stdout);w,h=j['streams'][0]['width'],j['streams'][0]['height'];pts=[float(x['best_effort_timestamp_time']) for x in j['frames']]
raw=[int(x) for x in re.findall(r'demuxer -> .*?pkt_pts:(\d+)',(p/'ffmpeg.log').read_text())]
assert len(raw)==len(pts)
obs=json.loads((p/'server-observations.json').read_text());ev=json.loads((p/'validated-live-events.json').read_text());trace=[json.loads(l)for l in (p/'engine-frame-timing.jsonl').read_text().splitlines()]
indices=set()
for e in ev:
 if e['Kind']=='Hurt':
  center=min(range(len(raw)),key=lambda i:abs(raw[i]/1e6-e['ServerTimeMs']/1e3));indices.update(range(max(0,center-2),min(len(raw),center+25)))
proc=subprocess.Popen(['ffmpeg','-v','error','-i',str(p/'native-window.mkv'),'-f','rawvideo','-pix_fmt','rgb24','-'],stdout=subprocess.PIPE)
rows=[];out=p/'boundary-frames';out.mkdir(exist_ok=True)
for i,t in enumerate(pts):
 b=proc.stdout.read(w*h*3);assert len(b)==w*h*3
 ar=np.frombuffer(b,dtype=np.uint8).reshape(h,w,3);regions={'effect':ar[320:540,665:815,:],'actors':ar[250:480,490:705,:],'targetHpPanel':ar[332:353,40:230,:]}
 white=regions['effect'];count=int(((white.min(2)>215)&((white.max(2).astype(int)-white.min(2))<12)).sum())
 row={'index':i,'pts':t,'rawTimestampUs':raw[i],'fullHash':hashlib.sha256(b).hexdigest(),'roiHash':{k:hashlib.sha256(v.tobytes()).hexdigest()for k,v in regions.items()},'effectWhitePixelCount':count};rows.append(row)
 if i in indices:Image.fromarray(ar).save(out/f'frame-{i:04d}.png')
assert proc.wait()==0
(p/'decoded-frame-metrics.json').write_text(json.dumps(rows,indent=2)+'\n')
gaps=[(b-a)/1000 for a,b in zip(raw,raw[1:])];result={'frames':len(rows),'durationSeconds':float(j['format']['duration']),'rawCaptureIntervalMs':{'min':min(gaps),'median':statistics.median(gaps),'max':max(gaps)},'containerTimestampQuantizationMaxMs':max(abs((x-raw[0])/1000-y*1000)for x,y in zip(raw,pts)),'fullUniqueImages':len(set(x['fullHash']for x in rows)),'consecutiveSameImages':sum(a['fullHash']==b['fullHash']for a,b in zip(rows,rows[1:])),'sourceDllSha256':json.loads((p/'native-capture-report.json').read_text())['clientDllSha256'],'captureSha256':hashlib.sha256((p/'native-window.mkv').read_bytes()).hexdigest(),'limits':['Raw X11 timestamps are capture times, not shader particle ages or GPU present fences.','Encoded Matroska PTS round to milliseconds; raw microsecond packet timestamps are retained one-to-one.','UI callback observations are separate from actual first changed pixels; use boundary-frames for visible onset intervals.','Full unique images can reflect unrelated movement; per-effect-region hashes and pixel inspection are recorded separately.']}
(p/'capture-sampling-report.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
for e in ev:
 if e['Kind']=='Hurt':
  center=min(range(len(raw)),key=lambda i:abs(raw[i]/1e6-e['ServerTimeMs']/1e3));print('Hurt',e['EventId'],[(x['index'],x['pts'],x['effectWhitePixelCount']) for x in rows[max(0,center-2):center+8]])
