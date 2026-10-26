"""In-memory protocol forwarding and recursive capability redaction; never starts a socket."""
import asyncio,importlib.util,json,struct
from pathlib import Path
Q=Path(__file__).absolute().parent;O=Q/'static-evidence/observer-selftest';O.mkdir(parents=True,exist_ok=True)
spec=importlib.util.spec_from_file_location('observer',Q/'wire_observer.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class Args:out=str(O)
class Writer:
 def __init__(self):self.data=bytearray()
 def write(self,b):self.data.extend(b)
 async def drain(self):pass
async def main():
 observer=m.Observer(Args());sent=[]
 for session,opcode,token in [(1,63000,'FAKE_ACCESS_TEST_ONLY'),(1,63010,'FAKE_MENU_TOKEN_A'),(1,63009,'FAKE_MENU_TOKEN_A'),(2,63009,'FAKE_MENU_TOKEN_A'),(2,63010,'FAKE_MENU_TOKEN_B')]:
  payload={'accessToken':token} if opcode==63000 else {'menuToken':token,'nested':{'interactionToken':token,'list':[{'readToken':token}]}}
  body=json.dumps(payload).encode();frame=struct.pack('<HH',len(body)+4,opcode)+body;r=asyncio.StreamReader();r.feed_data(frame);r.feed_eof();w=Writer();await observer.pipe(r,w,'s2c' if opcode==63010 else 'c2s',session);assert w.data==frame;sent.append(frame)
 # In-memory proof: a scoped NPC Read delay cannot stall subsequent unrelated
 # valid roster acknowledgement traffic. No live or synthetic heartbeat sent.
 def frame(op,payload):
  body=json.dumps(payload).encode();return struct.pack('<HH',len(body)+4,op)+body
 held=frame(63009,{'menuToken':'FAKE_DELAY_TOKEN'});other=frame(63007,{'mapEpoch':1,'page':0})
 observer.npc_read_delay={'nonce':777,'seconds':.03};r=asyncio.StreamReader();r.feed_data(held+other);r.feed_eof();w=Writer()
 t=asyncio.create_task(observer.pipe(r,w,'c2s',3));await asyncio.sleep(.005)
 assert w.data==other,'unrelated_application_frame_was_blocked'
 await t;assert w.data==other+held,'delayed_frame_bytes_changed'
 assert observer.snapshot['npcReadDelayHeld']==observer.snapshot['npcReadDelayReleased']==777
 observer.log.close();text=(O/'wire.jsonl').read_text();assert 'FAKE_' not in text
 rows=[json.loads(line) for line in text.splitlines()];a=rows[1]['payload']['menuTokenAlias'];assert rows[2]['payload']['menuTokenAlias']==rows[3]['payload']['menuTokenAlias']==a and rows[4]['payload']['menuTokenAlias']!=a
 assert rows[1]['payload']['nested']['interactionTokenAlias']==a and rows[1]['payload']['nested']['list'][0]['readTokenAlias']==a
 assert rows[1]['payload']['menuToken']=='[REDACTED]' and rows[0]['payload']['accessToken']=='[REDACTED]'
 print(json.dumps({'status':'PASS_PURE_IN_MEMORY_ONLY','byteIdenticalFrames':len(sent),'recursiveTokenRedaction':True,'stableAcrossSessionsWithinObserver':True,'rotationChangesAlias':True,'aliasKeyPersisted':False,'scopedDelayDoesNotBlockUnrelatedFrames':True,'socketsStarted':False,'engineStarted':False},indent=2))
asyncio.run(main())
