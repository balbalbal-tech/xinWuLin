"""Synthetic expectations test only, never a fabricated actual runtime report."""
from pathlib import Path
import json,copy,runpy
C=Path(__file__).resolve().parent
def main():
 a=runpy.run_path(str(C/'oracle.py'));cases=json.loads((C/'CASES.json').read_text());labels=[x for g in cases['groups'] for x in g['labels']]
 report=dict(scope=a['SCOPE'],cases=3,checks=labels,mousePairs=1,casts=[],projections=[],visibleEvidence=[],hiddenEvidence=[],hoverProofs=[],inputRoute={},actualStagePackets=False,actualClock=False,actualRootChant=False,fullMain=False,serverAdmission=False,persistence=False)
 for i,(state,wait) in enumerate(zip(a['STATES'],a['WAITS'])):
  context=a['WARNING'] if i==3 else '新受控owner。' if i==8 else a['CONTEXT'];helper='\n'+a['WAIT'] if wait else '';slot='快捷2 · 伏虎气功 · 1级\n'+context+helper+'\n'+a['DENY']
  p=dict(zip(['Active','CastSerial','CastInstance','DurationMs','RemainingMs','controlledReady','controlledRootChant'],state));p.update(suppliedLearned=None if i==3 else 1,phase=a['PHASES'][i],actualAwaitingStage=a['AWAITING'][i],context=context,actualHelperText=helper,slotText=slot);report['projections'].append(p)
  if i==3:
   p['slotText']=report['projections'][2]['slotText']
   report['hiddenEvidence'].append(dict(projection=4,hudVisible=False,buttonVisible=False,hintVisible=False,castableCount=0,castCount=0,retainedSlotText=p['slotText']))
   continue
  report['visibleEvidence'].append(dict(projection=i+1,expectedWait=wait,contains=context if i==8 else None,slot=slot,displayed=slot,fullGlyphCount=sum(not c.isspace() for c in slot),fontSize=16,panelX=10,panelY=20,panelWidth=480,panelHeight=200,currentButton=9 if i==8 else 8,exactHover=True,completeGlyphGeometryChecked=True))
 rows=[dict(Kind='motion' if k=='motion' else 'button',X=50,Y=50,GlobalX=50,GlobalY=50,WindowId=1,Button=0 if k=='motion' else 1,Pressed=k=='down') for k in a['ROUTE']];report['inputRoute']=dict(api='Input.ParseInputEvent',osInput=False,submitted=rows,observed=copy.deepcopy(rows))
 for i,count in enumerate([1,2,5,6]):report['hoverProofs'].append(dict(target='/root/$Icon/MobileCombatCast46',targetId=9 if i==3 else 8,roleId='1412776099439374',viewport=2,hintViewport=2,rootWindow=2,windowId=1,submittedCount=count,observedCount=count,x=50,y=50,mouseX=50,mouseY=50))
 a['business'](report);log=('Godot Engine v4.6.3.stable.mono.official.7d41c59c4 - https://godotengine.org\n\n'+'\n'.join(cases['ordered_log'])+'\n').encode();a['logs'](log,log);rejected=[]
 def bad(name,change):
  r=copy.deepcopy(report);change(r)
  try:a['business'](r)
  except (AssertionError,KeyError,ValueError):rejected.append(name)
  else:raise AssertionError('accepted '+name)
 bad('wrong helper text',lambda r:r['projections'][0].update(actualHelperText=''))
 bad('hidden waiting text',lambda r:r['visibleEvidence'][0].update(displayed='no wait'))
 bad('zero duration as waiting',lambda r:r['projections'][2].update(actualAwaitingStage=True))
 bad('warning wrong Ready premise',lambda r:r['projections'][3].update(controlledReady=True))
 bad('notReady grants learned level',lambda r:r['projections'][3].update(suppliedLearned=1))
 bad('notReady HUD remains visible',lambda r:r['hiddenEvidence'][0].update(hudVisible=True))
 bad('notReady stale panel remains visible',lambda r:r['hiddenEvidence'][0].update(hintVisible=True))
 bad('hidden slot rewritten as warning',lambda r:r['projections'][3].update(slotText=a['WARNING']))
 bad('RootChant suppressed premise lost',lambda r:r['projections'][4].update(controlledRootChant=False))
 bad('old button survives replacement',lambda r:r['visibleEvidence'][7].update(currentButton=8))
 bad('unexpected cast',lambda r:r['casts'].append(46))
 bad('incomplete glyph coverage',lambda r:r['visibleEvidence'][0].update(fullGlyphCount=0))
 bad('viewport overflow',lambda r:r['visibleEvidence'][0].update(panelWidth=1500))
 bad('missing input',lambda r:r['inputRoute']['observed'].pop())
 bad('changed input',lambda r:r['inputRoute']['observed'][0].update(X=51))
 bad('mouse differs from input',lambda r:r['hoverProofs'][0].update(mouseX=51))
 bad('missing rehover proof',lambda r:r['hoverProofs'].pop(2))
 bad('rehover wrongly changes owner',lambda r:r['hoverProofs'][2].update(targetId=9))
 bad('rehover count is stale',lambda r:r['hoverProofs'][2].update(submittedCount=4,observedCount=4))
 bad('claimed actual stage' ,lambda r:r.update(actualStagePackets=True))
 bad('missing label',lambda r:r['checks'].pop())
 for name,left,right in [('late diagnostic',log+b'DIAG FUHU_WAIT_UI pointer {}\n',log),('late warning',log+b'WARNING: synthetic\n',log),('late error',log,log+b'ERROR: synthetic\n'),('mismatched complete logs',log,log.replace(b'CHECK FUHU',b'BAD FUHU',1)),('dual cap',log+b'\n'*65537,log)]:
  try:a['logs'](left,right)
  except (AssertionError,ValueError):rejected.append(name)
  else:raise AssertionError('accepted '+name)
 return {'status':'SYNTHETIC_PYTHON_SCHEMA_ONLY_NOT_NATIVE','positive':True,'rejected_count':len(rejected),'rejected':rejected,'new_Dll_loaded':False}
if __name__=='__main__':print(json.dumps(main(),indent=2))
