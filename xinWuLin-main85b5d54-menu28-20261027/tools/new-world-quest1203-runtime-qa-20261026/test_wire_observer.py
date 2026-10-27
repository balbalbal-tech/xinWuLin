import asyncio,json,struct,tempfile
from pathlib import Path
from wire_observer import Observer
class Writer:
 def __init__(self):self.data=bytearray()
 def write(self,data):self.data.extend(data)
 async def drain(self):pass
async def main():
 with tempfile.TemporaryDirectory(prefix='combat-observer-') as directory:
  class Args:out=directory
  observer=Observer(Args());cases=[('c2s',63017,{'requestSequence':1,'entityId':100046423}),('s2c',63018,{'combatRevision':1,'page':0,'pages':7,'rows':[{'entityId':100046423,'hp':75}]}),('s2c',63019,{'requestSequence':1,'code':'Committed'}),('c2s',63020,{'requestId':2,'action':'Accept','capability':'SYNTHETIC_CAP'}),('s2c',63021,{'requestId':2,'phase':'Active','killCount':0,'capability':'SYNTHETIC_CAP'})]
  for direction,op,payload in cases:
   body=json.dumps(payload).encode();frame=struct.pack('<HH',len(body)+4,op)+body;reader=asyncio.StreamReader();reader.feed_data(frame);reader.feed_eof();writer=Writer();await observer.pipe(reader,writer,direction,1);assert writer.data==frame
  for key in ('combatAttackCount','combatHealthPageCount','combatResultCount','quest1202RequestCount','quest1202ResultCount'):assert observer.snapshot[key]==1
  req=observer.snapshot['quest1202Requests'][0]['payload'];res=observer.snapshot['lastQuest1202Result'];assert req['capability']==res['capability']=='[REDACTED]' and req['capabilityAlias']==res['capabilityAlias']
  observer.log.close();assert 'SYNTHETIC_CAP' not in (Path(directory)/'wire.jsonl').read_text()
 print(json.dumps({'status':'PASS_PURE_BYTE_IDENTICAL_COMBAT_OBSERVER','frames':5,'counterChecks':5,'capabilityAliasCorrelated':True,'noBearerWritten':True,'engineStarted':False,'listenersStarted':False},indent=2))
asyncio.run(main())
