import pathlib,json,hashlib,sys
run=pathlib.Path(sys.argv[1]); out=pathlib.Path(sys.argv[2])
def read(n):return json.loads((run/n).read_text())
main=read('main-result.json');wire=read('traffic-observer.json');assert wire['complete']
frames=[e for e in wire['events'] if e.get('direction')=='host-to-client' and 'opcode' in e]
blocks=[]
for i,e in enumerate(frames):
 if e['opcode']==63030:
  after=frames[i+1:i+15];codes=[x['opcode'] for x in after];assert codes==[63029]*6+[63057]*6+[63021,63003],codes
  blocks.append({'resultRelayAt':e['at'],'followingOpcodes':codes,'firstHealthRelayAt':after[0]['at'],'lastHealthRelayAt':after[5]['at']})
assert len(blocks)==4 and len(main['requests'])==4
hits=[e for e in main['events'] if e['kind']=='death-baseline-hit-committed'];assert [e['value']['Hp']['Hp'] for e in hits]==[75,50,25,0]
assert all(e['value']['Hp']['Generation']==1 for e in hits)
respawn=next(e for e in main['events'] if e['kind']=='death-baseline-natural-respawn');hp=respawn['value']['Hp'];assert hp['Hp']==100 and hp['Generation']==2 and hp['TargetRevision']==6
result={'scope':'read-only original actual Main/transparent relay evidence; frame opcodes prove write order, accepted Main Health ledger proves reported HP; not raw decoded payload capture','run':str(run),'mainPassed':main['passed'],'checks':len(main['checks']),'seconds':main['seconds'],'clockCaveat':'Main and relay use independent monotonic starts; do not subtract their timestamps','inputs':[{'path':str(run/n),'sha256':hashlib.sha256((run/n).read_bytes()).hexdigest()} for n in ['main-result.json','traffic-observer.json']],'attackBlocks':blocks,'acceptedHpTransitions':[{'mainAt':e['at'],'hp':e['value']['Hp']} for e in hits],'respawn':{'mainAt':respawn['at'],'hp':hp,'mapEpoch':respawn['value']['Position']['MapEpoch'],'observedDelaySeconds':respawn['value']['elapsedSinceObservedHp0']},'sourceContract':'SOURCE_CONTRACT.json','productionChanged':False,'newEngineRuns':0}
out.write_text(json.dumps(result,indent=2)+'\n');print('PASS four ordered Result/6Health/6Pose blocks, accepted HP100→0→gen2HP100',out)
