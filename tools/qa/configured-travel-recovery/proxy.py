"""Loopback-only fault fixture. Never logs join payloads or access tokens."""
import asyncio,json,struct,sys,time
from pathlib import Path
root=Path(sys.argv[1]);listen=int(sys.argv[2]);upstream=int(sys.argv[3]);events=[];connections=0;dropped=False

def save(name,value):
 p=root/name;t=p.with_suffix(p.suffix+'.tmp');t.write_text(json.dumps(value,indent=2));t.replace(p)
def note(event,**values):
 events.append(dict(event=event,time=time.monotonic(),**values));save('transport-events.json',events)
async def accept(reader,writer):
 global connections,dropped
 connections+=1;number=connections
 rr,rw=await asyncio.open_connection('127.0.0.1',upstream);note('connected',connection=number)
 async def pump(source,target,direction):
  global dropped
  try:
   while True:
    header=await source.readexactly(4);size,opcode=struct.unpack('<HH',header)
    if size<4:raise ValueError('invalid frame length')
    payload=await source.readexactly(size-4)
    if direction=='client' and opcode==63004:
     data=json.loads(payload);note('travel-request',connection=number,mapEpoch=data['mapEpoch'],revision=data['revision'],portalKey=data['portalKey'])
    if direction=='server' and opcode==63003:
     position=json.loads(payload)['position'];note('state',connection=number,position=position)
     if not dropped and position['clientMapId']==8 and position['mapEpoch']==12 and position['revision']==22:
      persisted=json.loads((root/'save/new-configured-world.character.json').read_text())['position']
      if persisted!=position:raise ValueError('response is not the exact already-persisted position')
      dropped=True;save('dropped-committed-state.json',dict(connection=number,opcode=opcode,receivedPosition=position,persistedPosition=persisted,forwarded=False))
      note('drop-and-close',connection=number,position=position)
      writer.close();rw.close();return
    target.write(header+payload);await target.drain()
    if direction=='server' and opcode==63003:note('state-forwarded',connection=number,position=position)
  except (asyncio.IncompleteReadError,ConnectionError):pass
  finally:target.close()
 try:
  results=await asyncio.gather(pump(reader,rw,'client'),pump(rr,writer,'server'),return_exceptions=True)
  for result in results:
   if isinstance(result,BaseException):save('proxy-failure.json',{'reason':repr(result)});raise result
 finally:
  writer.close();rw.close();note('closed',connection=number)
async def main():
 server=await asyncio.start_server(accept,'127.0.0.1',listen);save('proxy-ready.json',{'listen':'127.0.0.1','port':listen,'upstream':upstream})
 async with server:await server.serve_forever()
asyncio.run(main())
