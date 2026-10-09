import json,math,pathlib,sys
r=pathlib.Path(__file__).parent
result={}
for name in sys.argv[1:]:
 frames=json.loads((r/(name+'.json')).read_text());result[name]={}
 for body in [1011,10212]:
  f=[x for x in frames if x['body']==body and 1<x['time']<11.8];same=[];wraps=0;maxstreak=streak=0
  for a,b in zip(f,f[1:]):
   frozen=max(abs(x-y) for x,y in zip(a['foot'],b['foot']))<1e-6;same.append(frozen);streak=streak+1 if frozen else 0;maxstreak=max(maxstreak,streak)
   if b['phase']<a['phase']-.2:wraps+=1
  persecond=[]
  for sec in range(1,11):
   segment=[x for x in f if sec<=x['time']<sec+1];spread=max(math.dist(a['foot'][:3],b['foot'][:3]) for a in segment for b in segment);persecond.append(spread)
  result[name][str(body)]={'frames':len(f),'frozenFootFrames':sum(same),'frozenFraction':sum(same)/len(same),'longestFrozenSeconds':maxstreak/60,'phaseWraps':wraps,'allPlaying':all(x['playing'] for x in f),'clips':sorted(set(x['clip'] for x in f)),'loopModes':sorted(set(x['loop'] for x in f)),'footSpreadEachSecond':persecond}
print(json.dumps(result,indent=2))
