#!/usr/bin/env python3
"""QA byte-identical loopback proxy. Never generates or edits game frames.
Explicit scoped latency may defer one NPC frame; unrelated traffic keeps flowing.
Drop control closes the test transport only; connection state remains product-owned.
No access/menu/interaction/read token is persisted; per-process HMAC aliases retain reuse/rotation evidence across sessions. Root alone starts this during serial acceptance.
"""
import argparse,asyncio,json,struct,time,os,hashlib,hmac
from pathlib import Path
class Observer:
 def __init__(self,args):
  self.args=args;self.out=Path(args.out);self.out.mkdir(parents=True,exist_ok=True);self.start=time.monotonic();self.seq=0;self.session=0;self.writers=set();self.last_drop=None;self.arm_disconnect=None;self.pending_travel_epoch=None;self.npc_result_delay=None;self.npc_read_delay=None
  self.snapshot={'seq':0,'session':0,'moveCount':0,'travelCount':0,'rejectedCount':0,'position':{},'moves':[],'lastReject':{},'connected':False}
  self.token_alias_key=os.urandom(32) # Never persisted; stable across all sessions of this observer.
  self.snapshot.update(npcOpenCount=0,npcReadCount=0,npcResultCount=0,npcRequests=[],npcResults=[],lastNpcResult={},tokenAliasAlgorithm='HMAC-SHA256-ephemeral-observer-key')
  self.log=open(self.out/'wire.jsonl','w',buffering=1)
 def save(self):
  path=self.out/'wire-latest.json';temp=path.with_suffix('.tmp');temp.write_text(json.dumps(self.snapshot)+'\n');os.replace(temp,path)
 def record(self,direction,opcode,payload,session):
  self.seq+=1
  def redact(value):
   if isinstance(value,dict):
    result={}
    for key,item in value.items():
     if key.casefold() in {'accesstoken','menutoken','interactiontoken','readtoken'}:
      result[key]='[REDACTED]'
      result[key+'Present']=bool(item)
      if item:result[key+'Alias']='token:'+hmac.new(self.token_alias_key,str(item).encode(),hashlib.sha256).hexdigest()
     else:result[key]=redact(item)
    return result
   if isinstance(value,list):return [redact(item) for item in value]
   return value
  payload=redact(payload)
  if opcode==63006:
   # Identities/generation are authority evidence; no model/secret data is needed.
   payload={'mapEpoch':payload['mapEpoch'],'page':payload['page'],'pages':payload['pages'],
     'entities':[{'entityId':r['entity']['entityId'],'sourceId':r['entity']['sourceId'],'prototypeId':r['entity']['prototypeId'],'clientMapId':r['entity']['clientMapId'],'role':r['entity']['role'],'generation':r['generation'],'alive':r['alive']} for r in payload['entities']],
     'portalCount':len(payload['portals'])}
  row={'seq':self.seq,'seconds':round(time.monotonic()-self.start,6),'session':session,'direction':direction,'opcode':opcode,'payload':payload}
  self.log.write(json.dumps(row,ensure_ascii=False)+'\n');self.snapshot['seq']=self.seq
  if direction=='s2c' and opcode in (63001,63003):self.snapshot['position']=payload.get('position') or {}
  if direction=='c2s' and opcode==63002:
   self.snapshot['moveCount']+=1;self.snapshot['moves']=(self.snapshot['moves']+[row])[-64:]
  if direction=='c2s' and opcode==63004:self.snapshot['travelCount']+=1
  if direction=='c2s' and opcode in (63008,63009):
   self.snapshot['npcOpenCount' if opcode==63008 else 'npcReadCount']+=1;self.snapshot['npcRequests']=(self.snapshot['npcRequests']+[row])[-128:]
  if direction=='s2c' and opcode==63010:
   self.snapshot['npcResultCount']+=1;self.snapshot['lastNpcResult']=payload;self.snapshot['npcResults']=(self.snapshot['npcResults']+[row])[-128:]
  if direction=='s2c' and opcode==63005:self.snapshot['rejectedCount']+=1;self.snapshot['lastReject']=payload
  self.save()
 async def pipe(self,reader,writer,direction,session):
  # Delay only the selected application frame, not this direction's reader or
  # opposite-direction traffic. Delayed tasks share the frame write lock;
  # no frame can interleave bytes. Explicitly permits unrelated frames to pass.
  lock=asyncio.Lock();pending=set()
  async def send(frame):
   async with lock:writer.write(frame);await writer.drain()
  async def delayed(frame,key,delay,sequence):
   await asyncio.sleep(delay['seconds'])
   await send(frame)
   self.snapshot[key+'Released']=delay['nonce'];self.save()
   with open(self.out/'transport-events.jsonl','a') as log:log.write(json.dumps({'event':'released','kind':key,'nonce':delay['nonce'],'wireSeq':sequence,'session':session})+'\n')
  try:
   while True:
    try:header=await reader.readexactly(4)
    except asyncio.IncompleteReadError:break
    length,opcode=struct.unpack('<HH',header)
    if length<4:raise RuntimeError('invalid_frame')
    body=await reader.readexactly(length-4);payload=json.loads(body)
    self.record(direction,opcode,payload,session)
    if direction=='c2s' and opcode==63004:self.pending_travel_epoch=payload['mapEpoch']
    delay=self.npc_result_delay if direction=='s2c' and opcode==63010 else self.npc_read_delay if direction=='c2s' and opcode==63009 else None
    if delay is not None:
     if direction=='s2c':self.npc_result_delay=None;key='npcResultDelay'
     else:self.npc_read_delay=None;key='npcReadDelay'
     self.snapshot[key+'Held']=delay['nonce'];self.save()
     with open(self.out/'transport-events.jsonl','a') as log:log.write(json.dumps({'event':'held','kind':key,'nonce':delay['nonce'],'wireSeq':self.seq,'seconds':delay['seconds'],'opcode':opcode,'session':session,'scope':'one_application_frame_only_other_traffic_unblocked'})+'\n')
     task=asyncio.create_task(delayed(header+body,key,delay,self.seq));pending.add(task)
     continue
    if direction=='s2c' and opcode==63003 and self.pending_travel_epoch is not None and payload['position']['mapEpoch']>self.pending_travel_epoch:
     self.pending_travel_epoch=None
     await asyncio.sleep(.25) # bounded travel transition window; never the 31s NPC delay
    await send(header+body)
    if direction=='c2s' and opcode==63002 and self.arm_disconnect is not None:
     self.snapshot['disconnectAcknowledged']=self.arm_disconnect;self.arm_disconnect=None;self.save()
     for stream in list(self.writers):stream.close()
     return
   if pending:await asyncio.gather(*pending)
  finally:
   for task in pending:
    if not task.done():task.cancel()
   if pending:await asyncio.gather(*pending,return_exceptions=True)
 async def client(self,reader,writer):
  upstream=None;tasks=[]
  try:
   remote,upstream=await asyncio.open_connection('127.0.0.1',self.args.server_port)
   self.session+=1;session=self.session;self.writers.update((writer,upstream));self.snapshot.update(session=session,connected=True);self.save()
   tasks=[asyncio.create_task(self.pipe(reader,upstream,'c2s',session)),asyncio.create_task(self.pipe(remote,writer,'s2c',session))]
   await asyncio.wait(tasks,return_when=asyncio.FIRST_COMPLETED)
  except (ConnectionError,OSError,asyncio.IncompleteReadError) as exc:print(type(exc).__name__,flush=True)
  finally:
   for task in tasks:task.cancel()
   if tasks:await asyncio.gather(*tasks,return_exceptions=True)
   for stream in (writer,upstream):
    if stream is not None:stream.close();self.writers.discard(stream)
   self.snapshot['connected']=False;self.save()
 async def control(self):
  while True:
   await asyncio.sleep(.01)
   path=self.out/'control.json'
   if not path.exists():continue
   try:request=json.loads(path.read_text())
   except (ValueError,OSError):continue
   for field,attribute in [('npcResultDelay','npc_result_delay'),('npcReadDelay','npc_read_delay')]:
    delay=request.get(field)
    if isinstance(delay,dict) and delay.get('nonce')!=self.snapshot.get(field+'Armed'):
     seconds=float(delay.get('seconds',0));assert 0<seconds<=32
     setattr(self,attribute,{'nonce':delay['nonce'],'seconds':seconds});self.snapshot[field+'Armed']=delay['nonce'];self.save()
   arm=request.get('armDisconnectOnNextMove')
   if arm is not None and arm!=self.snapshot.get('disconnectArmed'):
    self.arm_disconnect=arm;self.snapshot['disconnectArmed']=arm;self.save()
   drop=request.get('disconnect')
   if drop is not None and drop!=self.last_drop:
    self.last_drop=drop
    for stream in list(self.writers):stream.close()
    self.snapshot['disconnectAcknowledged']=drop;self.save()
 async def run(self):
  server=await asyncio.start_server(self.client,'127.0.0.1',self.args.listen_port)
  self.save();print('POINTER_OBSERVER_READY',flush=True)
  async with server:await asyncio.gather(server.serve_forever(),self.control())
def main():
 p=argparse.ArgumentParser();p.add_argument('--listen-port',type=int,required=True);p.add_argument('--server-port',type=int,required=True);p.add_argument('--out',required=True);a=p.parse_args();assert a.listen_port!=a.server_port
 asyncio.run(Observer(a).run())
if __name__=='__main__':main()
