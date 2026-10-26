#!/usr/bin/env python3
"""QA byte-transparent loopback proxy. Never generates, edits or reorders game frames.
Drop control closes the test transport only; connection state remains product-owned.
No token/password is persisted. Root alone starts this during serial acceptance.
"""
import argparse,asyncio,json,struct,time,os
from pathlib import Path
class Observer:
 def __init__(self,args):
  self.args=args;self.out=Path(args.out);self.out.mkdir(parents=True,exist_ok=True);self.start=time.monotonic();self.seq=0;self.session=0;self.writers=set();self.last_drop=None;self.arm_disconnect=None;self.pending_travel_epoch=None
  self.snapshot={'seq':0,'session':0,'moveCount':0,'travelCount':0,'rejectedCount':0,'position':{},'moves':[],'lastReject':{},'connected':False}
  self.log=open(self.out/'wire.jsonl','w',buffering=1)
 def save(self):
  path=self.out/'wire-latest.json';temp=path.with_suffix('.tmp');temp.write_text(json.dumps(self.snapshot)+'\n');os.replace(temp,path)
 def record(self,direction,opcode,payload,session):
  self.seq+=1
  if opcode==63000: payload={k:v for k,v in payload.items() if k!='accessToken'};payload['accessToken']='[REDACTED]'
  if opcode==63006:payload={'mapEpoch':payload['mapEpoch'],'page':payload['page'],'pages':payload['pages'],'entityCount':len(payload['entities']),'portalCount':len(payload['portals'])}
  row={'seq':self.seq,'seconds':round(time.monotonic()-self.start,6),'session':session,'direction':direction,'opcode':opcode,'payload':payload}
  self.log.write(json.dumps(row,ensure_ascii=False)+'\n');self.snapshot['seq']=self.seq
  if direction=='s2c' and opcode in (63001,63003):self.snapshot['position']=payload.get('position') or {}
  if direction=='c2s' and opcode==63002:
   self.snapshot['moveCount']+=1;self.snapshot['moves']=(self.snapshot['moves']+[row])[-64:]
  if direction=='c2s' and opcode==63004:self.snapshot['travelCount']+=1
  if direction=='s2c' and opcode==63005:self.snapshot['rejectedCount']+=1;self.snapshot['lastReject']=payload
  self.save()
 async def pipe(self,reader,writer,direction,session):
  while True:
   try:header=await reader.readexactly(4)
   except asyncio.IncompleteReadError:return
   length,opcode=struct.unpack('<HH',header)
   if length<4:raise RuntimeError('invalid_frame')
   body=await reader.readexactly(length-4);payload=json.loads(body)
   self.record(direction,opcode,payload,session)
   if direction=='c2s' and opcode==63004:self.pending_travel_epoch=payload['mapEpoch']
   if direction=='s2c' and opcode==63003 and self.pending_travel_epoch is not None and payload['position']['mapEpoch']>self.pending_travel_epoch:
    self.pending_travel_epoch=None
    await asyncio.sleep(.25) # bounded transport latency exposes the real old-input transition window
   writer.write(header+body);await writer.drain()
   if direction=='c2s' and opcode==63002 and self.arm_disconnect is not None:
    self.snapshot['disconnectAcknowledged']=self.arm_disconnect;self.arm_disconnect=None;self.save()
    for stream in list(self.writers):stream.close()
    return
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
