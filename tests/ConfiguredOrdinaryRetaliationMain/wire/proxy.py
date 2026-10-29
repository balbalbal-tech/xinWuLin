"""Cold two-connection serial TCP observer. Never creates or modifies gameplay frames.
Parent runner must own lifecycle/budgets/dual locks and distinct fresh Host root.
Only allowlisted protocol fields are persisted; no join token/raw payload bytes.
"""
import asyncio,json,pathlib,struct,time,argparse,hashlib
TARGET=100013186
MAX_FRAMES=8192
MAX_LOG=4*1024*1024
OBSERVED_JSON_OPCODES=frozenset({63000,63001,63002,63003,63004,63005,63006,63007,63028,63029,63030,63033,63051,63052,63053,63054,63055,63056})
FIELDS=('ordinaryPlayerLifeMode','ordinaryPlayerLifeCharacterId','ordinaryPlayerLifeConnectionGeneration','ordinaryReactionMode','ordinaryReactionCharacterId','connectionGeneration','hp','reactionSequence','targetCharacterId','directionX','directionZ','version','mode','requestId','status','inventoryReadMode','guideConnectionGeneration','requestSequence','mapId','mapEpoch','worldRevision','entityId','generation','targetRevision','code','accepted','reason','revision','clientMapId','x','z','moving','page','pages','totalRows','combatRevision','final','part','parts','targetX','targetZ','snapshotSha256','checkpoint','combatInstanceId','registrySha256','mapSubsetSha256')

def describe(direction,opcode,payload):
 if opcode not in OBSERVED_JSON_OPCODES:return {'direction':direction,'opcode':opcode,'payloadBytes':len(payload),'inspection':'opaque_not_interpreted'}
 value=json.loads(payload.decode('utf-8'))
 if not isinstance(value,dict):raise ValueError('JSON object required')
 # Join payload is deliberately summarized without inspecting credential fields.
 if opcode==63000:return {'direction':direction,'opcode':opcode,'joinObserved':True,'inventoryReadMode':value.get('inventoryReadMode')}
 summary={k:value[k] for k in FIELDS if k in value and isinstance(value[k],(str,int,float,bool,type(None)))}
 if isinstance(value.get('position'),dict):summary['position']={k:v for k,v in value['position'].items() if k in ('clientMapId','runtimeMapId','mapEpoch','revision','x','z')}
 if opcode in (63033,63051,63052):
  allowed=('characterId','connectionGeneration','connection','mapId','mapEpoch','worldRevision','storeRevision','aggregateSha256','inventorySha256')
  for name in ('owner','requestOwner','scope'):
   if isinstance(value.get(name),dict):summary[name]={k:v for k,v in value[name].items() if k in allowed and isinstance(v,(str,int,float,bool,type(None)))}
  if isinstance(value.get('page'),dict):
   page=value['page'];summary['page']={k:page[k] for k in ('totalEntries','partIndex','partCount') if k in page}
   summary['page']['entriesCount']=len(page['entries']) if isinstance(page.get('entries'),list) else None
 if opcode in (63054,63055,63056):
  scope_keys=('characterId','connectionGeneration','mapId','runtimeMapId','mapEpoch','instanceId')
  state_keys=('worldRevision','storeRevision','aggregateSha256','lifeSequence','healthRevision','hp','maxHp','phase')
  def scope(v):return {k:v[k] for k in scope_keys if k in v}
  def nonce(v):
   n=v.get('deathNonce','')
   if not isinstance(n,str):raise ValueError('nonce shape')
   return {'deathNonceLength':len(n),'deathNonceSha256':hashlib.sha256(n.encode()).hexdigest()}
  def state(v):return dict({k:v[k] for k in state_keys if k in v},scope=scope(v['scope']),**nonce(v))
  if isinstance(value.get('scope'),dict):summary['scope']=scope(value['scope'])
  for k in ('lifeSequence','healthRevision'):
   if k in value:summary[k]=value[k]
  if 'deathNonce' in value:summary.update(nonce(value))
  for k in ('state','previous'):
   if isinstance(value.get(k),dict):summary[k]=state(value[k])
  if isinstance(value.get('damage'),dict):summary['damage']={k:value['damage'][k] for k in ('eventSequence','attackerEntityId','attackerGeneration','attackerRevision','damage') if k in value['damage']}
 if opcode==63029:
  summary['targetRows']=[{k:r[k] for k in ('entityId','generation','lifeId','targetRevision','hp','maxHp') if k in r} for r in value.get('rows',[]) if r.get('entityId')==TARGET]
 if opcode==63006:
  summary['targetEntities']=[dict({k:r['entity'][k] for k in ('entityId','sourceId','prototypeId','modelId','x','y','z','role') if k in r['entity']},generation=r.get('generation'),alive=r.get('alive')) for r in value.get('entities',[]) if isinstance(r.get('entity'),dict) and r['entity'].get('entityId')==TARGET]
 return dict(direction=direction,opcode=opcode,fields=summary)

async def main(args):
 path=pathlib.Path(args.output);assert not path.exists(),'fresh log required'
 started=time.monotonic();records=0;log_bytes=0;claimed=0
 done=asyncio.get_running_loop().create_future();serial=asyncio.Lock()
 with path.open('x',encoding='utf-8') as log:
  def record(row):
   nonlocal records,log_bytes
   records+=1;row=dict(sequence=records,elapsed=time.monotonic()-started,**row);line=json.dumps(row,ensure_ascii=False,separators=(',',':'))+'\n';log_bytes+=len(line.encode())
   if records>MAX_FRAMES or log_bytes>MAX_LOG:raise RuntimeError('observer budget')
   log.write(line);log.flush()
  async def accept(client_reader,client_writer):
   nonlocal claimed
   claimed+=1;cid=claimed
   if cid>2:client_writer.close();await client_writer.wait_closed();return
   async with serial:
    upstream=None;tasks=[]
    try:
     host_reader,upstream=await asyncio.open_connection('127.0.0.1',args.host_port)
     async def relay(reader,writer,direction):
      while True:
       try:header=await reader.readexactly(4)
       except asyncio.IncompleteReadError as e:
        if e.partial:raise RuntimeError('partial header')
        return
       size,opcode=struct.unpack('<HH',header)
       if not 4<=size<=65535:raise RuntimeError('frame size')
       payload=await reader.readexactly(size-4)
       try:description=describe(direction,opcode,payload)
       except (ValueError,UnicodeError,TypeError,KeyError) as e:
        record({'connectionId':cid,'direction':direction,'opcode':opcode,'payloadBytes':len(payload),'observationError':type(e).__name__})
        writer.write(header+payload);await writer.drain()
        raise RuntimeError('observed_json_decode_failed:opcode='+str(opcode)+':bytes='+str(len(payload))+':'+type(e).__name__) from None
       record(dict(connectionId=cid,**description));writer.write(header+payload);await writer.drain()
     tasks=[asyncio.create_task(relay(client_reader,upstream,'client-to-host')),asyncio.create_task(relay(host_reader,client_writer,'host-to-client'))]
     finished,_=await asyncio.wait(tasks,return_when=asyncio.FIRST_COMPLETED)
     for task in finished:task.result()
    except BaseException as e:
     if not done.done():done.set_exception(e)
    finally:
     for task in tasks:
      if not task.done():task.cancel()
     if tasks:await asyncio.gather(*tasks,return_exceptions=True)
     client_writer.close()
     if upstream:upstream.close()
     try:await client_writer.wait_closed()
     except (ConnectionError,OSError):pass
     if upstream:
      try:await upstream.wait_closed()
      except (ConnectionError,OSError):pass
    if cid==2 and not done.done():done.set_result(None)
  server=await asyncio.start_server(accept,'127.0.0.1',args.listen_port,limit=131072)
  print(json.dumps({'observerReady':True,'port':args.listen_port,'target':TARGET,'connections':2}),flush=True)
  async with server:await asyncio.wait_for(done,timeout=180)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--listen-port',type=int,required=True);p.add_argument('--host-port',type=int,required=True);p.add_argument('--output',required=True);a=p.parse_args()
 if a.listen_port==a.host_port or not all(1024<=v<=65535 for v in (a.listen_port,a.host_port)):raise ValueError('distinct private ports required')
 asyncio.run(main(a))
