"""In-memory actual observer framing, quest counters, alias redaction and app-only latency."""
import asyncio,json,struct,tempfile
from pathlib import Path
from wire_observer import Observer
class Writer:
 def __init__(self):self.data=bytearray()
 def write(self,b):self.data.extend(b)
 async def drain(self):pass
async def main():
 with tempfile.TemporaryDirectory(prefix='quest1201-observer-test-') as tmp:
  class Args:out=tmp
  o=Observer(Args())
  def frame(op,p):
   b=json.dumps(p).encode();return struct.pack('<HH',len(b)+4,op)+b
  payload={'requestId':1,'status':'PageIssued','page':{'deliveryId':'FAKE_DELIVERY','completionNonce':'FAKE_NONCE'},'snapshot':{'capability':{'action':'Accept','opaqueToken':'FAKE_CAP'}}};f=frame(63016,payload);r=asyncio.StreamReader();r.feed_data(f);r.feed_eof();w=Writer();await o.pipe(r,w,'s2c',1);assert w.data==f
  assert o.snapshot['questResultCount']==1 and o.snapshot['lastQuestResult']['page']['completionNonce']=='[REDACTED]'
  assert o.snapshot['lastQuestResult']['snapshot']['capability']['action']=='Accept'
  o.quest_result_delay={'nonce':88,'seconds':.03};r=asyncio.StreamReader();other=frame(63003,{'position':{'mapEpoch':2}});r.feed_data(f+other);r.feed_eof();w=Writer();t=asyncio.create_task(o.pipe(r,w,'s2c',1));await asyncio.sleep(.005);assert w.data==other;await t;assert w.data==other+f
  assert o.snapshot['questResultDelayHeld']==o.snapshot['questResultDelayReleased']==88
  req=frame(63014,{'requestId':2,'deliveryId':'FAKE_DELIVERY','completionNonce':'FAKE_NONCE','capability':'FAKE_CAP'});r=asyncio.StreamReader();r.feed_data(req);r.feed_eof();w=Writer();await o.pipe(r,w,'c2s',1);assert w.data==req and o.snapshot['questRequestCount']==1
  assert o.snapshot['questRequests'][0]['payload']['completionNonceAlias']==o.snapshot['lastQuestResult']['page']['completionNonceAlias']
  o.log.close();assert 'FAKE_' not in (Path(tmp)/'wire.jsonl').read_text()
 print(json.dumps({'status':'PASS_PURE_OBSERVER_ONLY','byteIdenticalForwarding':True,'questCountersAndAliases':True,'conditionNonceNeverPersisted':True,'otherFramesNotBlockedByQuestDelay':True,'socketsStarted':False,'engineStarted':False},indent=2))
asyncio.run(main())
