import json,statistics,math,pathlib,sys
root=pathlib.Path(__file__).parent
out={}
for name in sys.argv[1:]:
 d=json.loads((root/(name+'.json')).read_text());frames=[f for f in d['frames'] if .6<f['time']<7.8 and f['networkMoving']];samples=[]
 for s in d['samples']:
  if s['Moving'] and .6<s['time']<7.8 and (not samples or s['Position']!=samples[-1]['Position']):samples.append(s)
 gaps=[b['time']-a['time'] for a,b in zip(samples,samples[1:])];v=[f['distance']/f['delta'] for f in frames]
 out[name]={'frames':len(frames),'zeroFrames':d['zeroDisplacementWhileServerMoving'],'idleFrames':d['idleFramesWhileServerMoving'],'settled':d['settled'],'packetPositionGapMean':statistics.mean(gaps),'packetPositionGapMax':max(gaps),'packetPositionGapsOver150ms':sum(g>.15 for g in gaps),'renderSpeedMean':statistics.mean(v),'renderSpeedStd':statistics.pstdev(v),'renderSpeedMin':min(v),'renderSpeedMax':max(v),'cameraMaxXZLag':max(math.hypot(f['x']-f['cameraX'],f['z']-f['cameraZ']) for f in frames),'sourceClips':sorted(set(f.get('sourceClip','not_recorded') for f in frames))}
print(json.dumps(out,indent=2))
