import asyncio,json,struct,tempfile,time
from pathlib import Path
from wire_observer import Observer
class Writer:
 def __init__(self):self.data=bytearray()
 def write(self,data):self.data.extend(data)
 async def drain(self):pass
async def main():
 with tempfile.TemporaryDirectory(prefix='motion-observer-') as directory:
  class Args:out=directory
  o=Observer(Args());o.motion_batch_delay={'nonce':17,'seconds':.05};frames=[]
  health=json.loads(next((Path(__file__).resolve().parents[1]/'new-world-all31-combat-host-20261026/results/client-fixtures').glob('health-map2-*.json')).read_text())[0]
  for op,payload in ((63030,{'requestSequence':1,'code':'Committed'}),(63029,health)):
   body=json.dumps(payload).encode();frames.append(struct.pack('<HH',len(body)+4,op)+body)
  reader=asyncio.StreamReader();reader.feed_data(b''.join(frames));reader.feed_eof();writer=Writer();start=time.monotonic();task=asyncio.create_task(o.pipe(reader,writer,'s2c',1));await asyncio.sleep(.02)
  assert not writer.data and o.snapshot['motionBatchDelayHeld']==17 and o.snapshot['combatHealthPageCount']==0
  await task;assert time.monotonic()-start>=.05 and writer.data==b''.join(frames) and o.snapshot['motionBatchDelayReleased']==17 and o.snapshot['combatHealthPageCount']==1
  o.log.close();events=[json.loads(x) for x in (Path(directory)/'transport-events.jsonl').read_text().splitlines()];assert [x['event'] for x in events]==['held','released']
 print(json.dumps({'status':'PASS_PURE_MOTION_ORDER_PRESERVING_LATENCY','heldBeforeDelivery':True,'subsequentHealthNotReordered':True,'allBytesIdentical':True,'explicitReleaseEvidence':True,'engineStarted':False,'listenersStarted':False},indent=2))
asyncio.run(main())
