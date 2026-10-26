#!/usr/bin/env python3
"""Root-run loopback byte-transparent observer; no injected frames or transport delays."""
import argparse,asyncio,json,struct,time,os
from pathlib import Path
from roster_audit import RosterAudit,unique_json
class Observer:
 def __init__(self,args):
  self.args=args;self.out=Path(args.out);self.out.mkdir(parents=True,exist_ok=True);self.plan=json.loads(Path(args.plan).read_text());self.batch=next(b for b in self.plan['batches'] if b['id']==args.batch);self.audit=RosterAudit(self.plan,self.batch['route']);self.errors=[];self.session=0;self.seq=0;self.active=False;self.log=(self.out/'wire.jsonl').open('w',buffering=1);self.start=time.monotonic()
 def save(self):
  snap=self.audit.snapshot()|{'status':'FAIL' if self.errors else 'PASS' if self.audit.snapshot()['allPlannedMapsComplete'] else 'RUNNING','errors':self.errors,'batchId':self.args.batch,'sessions':self.session,'byteTransparent':True,'tokenPersisted':False};p=self.out/'wire-latest.json';tmp=p.with_suffix('.tmp');tmp.write_text(json.dumps(snap,ensure_ascii=False)+'\n');os.replace(tmp,p)
 def record(self,direction,opcode,payload):
  self.seq+=1
  safe=payload if opcode!=63000 else {'version':payload.get('version'),'profile':payload.get('profile'),'catalogSha256':payload.get('catalogSha256'),'accessToken':'[REDACTED]'}
  self.log.write(json.dumps({'seq':self.seq,'seconds':time.monotonic()-self.start,'session':self.session,'direction':direction,'opcode':opcode,'payload':safe},ensure_ascii=False)+'\n')
  if not self.errors:
   try:self.audit.feed(direction,opcode,payload)
   except Exception as exc:self.errors.append({'seq':self.seq,'type':type(exc).__name__,'reason':str(exc)})
  self.save()
 async def pipe(self,r,w,direction):
  while True:
   try:h=await r.readexactly(4)
   except asyncio.IncompleteReadError:return
   length,opcode=struct.unpack('<HH',h)
   if length<4:raise ValueError('invalid_frame_size')
   body=await r.readexactly(length-4);payload=unique_json(body);self.record(direction,opcode,payload);w.write(h+body);await w.drain()
 async def client(self,r,w):
  if self.active or self.session: self.errors.append({'reason':'unexpected_second_connection'});self.save();w.close();return
  self.active=True;self.session+=1;up=None;tasks=[]
  try:
   rr,up=await asyncio.open_connection('127.0.0.1',self.args.server_port);tasks=[asyncio.create_task(self.pipe(r,up,'c2s')),asyncio.create_task(self.pipe(rr,w,'s2c'))];done,_=await asyncio.wait(tasks,return_when=asyncio.FIRST_COMPLETED)
   for t in done:
    if t.exception():raise t.exception()
  except Exception as exc:self.errors.append({'reason':str(exc),'type':type(exc).__name__})
  finally:
   for t in tasks:t.cancel()
   if tasks:await asyncio.gather(*tasks,return_exceptions=True)
   for stream in [w,up]:
    if stream is not None:stream.close()
   self.active=False;self.save()
 async def run(self):
  server=await asyncio.start_server(self.client,'127.0.0.1',self.args.listen_port);self.save();print('POPULATION_OBSERVER_READY',flush=True)
  async with server:await server.serve_forever()
def main():
 p=argparse.ArgumentParser();p.add_argument('--listen-port',type=int,required=True);p.add_argument('--server-port',type=int,required=True);p.add_argument('--out',required=True);p.add_argument('--plan',required=True);p.add_argument('--batch',required=True);a=p.parse_args();assert 1024<=a.listen_port<=65535 and 1024<=a.server_port<=65535 and a.listen_port!=a.server_port;asyncio.run(Observer(a).run())
if __name__=='__main__':main()
