"""Read-only terminal actual wire/root audit. Never sends frames or reads lease files."""
import json,pathlib,hashlib,math,sys,re
MODE='NEW-configured-root-inventory-readonly-v1'
EMPTY=hashlib.sha256(b'{}').hexdigest()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def audit(rows,client,save):
 checks=[]
 def require(name,ok):
  if not ok:raise AssertionError(name)
  checks.append(name)
 def selected(direction,opcode):return [r for r in rows if r.get('direction')==direction and r.get('opcode')==opcode]
 require('wire monotonic complete sequence',bool(rows) and [r['sequence'] for r in rows]==list(range(1,len(rows)+1)))
 require('no observation decode failures',not any('observationError' in r for r in rows))
 joins=selected('client-to-host',63000);joined=selected('host-to-client',63001)
 require('one explicit inventory join',len(joins)==1 and joins[0].get('inventoryReadMode')==MODE)
 require('one accepted exact inventory capability',len(joined)==1 and joined[0]['fields'].get('accepted') is True and joined[0]['fields'].get('inventoryReadMode')==MODE)
 connection=joined[0]['fields']['guideConnectionGeneration'];initial=joined[0]['fields']['position']
 require('actual positive connection fresh map1',type(connection) is int and connection>0 and initial['clientMapId']==1 and initial['mapEpoch']>0)
 require('no ordinary attack or portal travel',not selected('client-to-host',63028) and not selected('client-to-host',63004))
 requests=selected('client-to-host',63051);replies=selected('host-to-client',63052)
 require('exact three requests and three replies',len(requests)==len(replies)==3)
 ids=[r['fields'].get('requestId') for r in requests];require('unique monotonic positive request IDs',all(type(x)is int and x>0 for x in ids) and ids==sorted(set(ids)))
 roster=selected('host-to-client',63006);require('roster exists',bool(roster));pages=roster[-1]['fields']['pages'];epoch=initial['mapEpoch']
 acks=[r for r in selected('client-to-host',63007) if r['fields']['mapEpoch']==epoch and r['sequence']<requests[0]['sequence']]
 require('all roster pages ACK before first inventory',sorted({r['fields']['page'] for r in acks})==list(range(pages)))
 require('each ACK follows actual same-epoch page',all(any(p['fields']['mapEpoch']==epoch and p['fields']['page']==a['fields']['page'] and p['sequence']<a['sequence'] for p in roster) for a in acks))
 pairs=[]
 for i,request in enumerate(requests):
  q=request['fields'];matches=[r for r in replies if r['fields'].get('requestId')==q['requestId']]
  require('request mode/version '+str(i),q.get('version')==1 and q.get('mode')==MODE)
  require('unique later reply '+str(i),len(matches)==1 and matches[0]['sequence']>request['sequence'])
  response=matches[0];r=response['fields'];owner=q['owner'];scope=r['scope'];page=r['page']
  require('reply shape complete empty '+str(i),r.get('version')==1 and r.get('mode')==MODE and r.get('status')=='Page' and r.get('code')=='ok' and page=={'totalEntries':0,'partIndex':0,'partCount':1,'entriesCount':0})
  require('request owner echoed exactly '+str(i),r['requestOwner']==owner)
  require('same admitted live owner '+str(i),owner['connectionGeneration']==scope['connectionGeneration']==connection and owner['mapId']==scope['mapId']==1 and owner['mapEpoch']==scope['mapEpoch']==epoch and owner['characterId']==scope['characterId'])
  states=[x['fields']['position'] for x in rows if x['sequence']<request['sequence'] and x['direction']=='host-to-client' and x['opcode'] in (63001,63003) and 'position' in x.get('fields',{})]
  require('request uses actual current world revision '+str(i),bool(states) and owner['worldRevision']==states[-1]['revision'] and scope['worldRevision']==owner['worldRevision'])
  require('actual empty inventory digest '+str(i),scope['inventorySha256']==EMPTY)
  pairs.append((request,response,scope))
 require('first refresh same durable root',pairs[0][2]==pairs[1][2])
 require('third reply newer root not relabelled',pairs[2][2]['storeRevision']>pairs[0][2]['storeRevision'] and pairs[2][2]['aggregateSha256']!=pairs[0][2]['aggregateSha256'])
 moves=selected('client-to-host',63002);require('exact one real world move between reads',len(moves)==1 and pairs[1][1]['sequence']<moves[0]['sequence']<requests[2]['sequence'])
 move=moves[0]['fields'];require('move bound to prior world scope',move['mapEpoch']==epoch and move['revision']==requests[1]['fields']['owner']['worldRevision'])
 arrival=[x['fields']['position'] for x in selected('host-to-client',63003) if moves[0]['sequence']<x['sequence']<requests[2]['sequence']]
 require('actual terminal position before reopen',bool(arrival) and arrival[-1]['revision']>move['revision'] and arrival[-1]['mapEpoch']==epoch and math.hypot(arrival[-1]['x']-move['targetX'],arrival[-1]['z']-move['targetZ'])<=.08)
 require('reopen scope equals terminal world',pairs[2][2]['worldRevision']==arrival[-1]['revision'])
 root=pathlib.Path(save)/'aggregate';commits=sorted(root.glob('commit-*.json'));require('exact genesis entry arrival three commits',len(commits)==3)
 previous='0'*64;states=[];commitValues=[]
 for i,path in enumerate(commits):
  require('commit filename and no symlink '+str(i),path.name==f'commit-{i:016d}.json' and not path.is_symlink())
  c=json.loads(path.read_text());require('commit chain '+str(i),c['sequence']==i and c['previousCommitSha256']==previous);previous=sha(path)
  digest=c['aggregateSha256'];require('content-addressed aggregate filename '+str(i),bool(re.fullmatch('[0-9a-f]{64}',digest)) and c['aggregateFile']=='state-'+digest+'.json')
  f=root/c['aggregateFile'];require('aggregate bytes exact '+str(i),not f.is_symlink() and sha(f)==digest);s=json.loads(f.read_text())
  require('stored revision and actual empty inventory '+str(i),s['storeRevision']==i and s['inventory']=={} and c['inventorySha256']==EMPTY)
  map_ok=(set(s['mapHashes'])==(set() if i==0 else {'1'}))
  for mapid,mapsha in s['mapHashes'].items():
   if not re.fullmatch('[0-9a-f]{64}',mapsha):map_ok=False;break
   f=root/('map-'+mapsha+'.json')
   if f.is_symlink() or not f.is_file() or sha(f)!=mapsha:map_ok=False;break
  require('all referenced map payloads exact '+str(i),map_ok);states.append(s);commitValues.append(c)
 for i,(_,_,scope) in enumerate(pairs):
  index=scope['storeRevision'];require('wire root backed by persistent aggregate '+str(i),type(index)is int and 0<=index<len(states) and commitValues[index]['aggregateSha256']==scope['aggregateSha256'] and states[index]['characterId']==scope['characterId'] and states[index]['connectionGeneration']==scope['connectionGeneration'] and states[index]['position']['mapId']==scope['mapId'] and states[index]['position']['mapEpoch']==scope['mapEpoch'] and states[index]['position']['revision']==scope['worldRevision'])
 require('final durable position is actual arrival',states[-1]['position']['revision']==arrival[-1]['revision'] and math.hypot(states[-1]['position']['x']-arrival[-1]['x'],states[-1]['position']['z']-arrival[-1]['z'])<.0001)
 require('client reports actual distinct Main case',client['status']=='PASS' and len(client['checks'])==22)
 require('client first refreshed reopened scopes match wire',all(next(o for o in client['observations'] if o['stage']==stage)['AggregateSha256']==pairs[i][2]['aggregateSha256'] for i,stage in enumerate(['first-confirmed','refreshed-confirmed','reopened-after-movement'])))
 return {'status':'PASS_ACTUAL_INVENTORY_WIRE_AND_ROOT_NOT_GUI_ALONE','checks':checks,'requestIds':ids,'inventorySha256':EMPTY,'rootRevisions':[p[2]['storeRevision'] for p in pairs],'zeroAttack':True,'moveSequence':moves[0]['sequence'],'persistedCommits':3}
if __name__=='__main__':
 wire=pathlib.Path(sys.argv[1]);rows=[json.loads(x) for x in wire.read_text().splitlines()];client=json.loads(pathlib.Path(sys.argv[2]).read_text());result=audit(rows,client,sys.argv[3]);result['wireSha256']=sha(wire);print(json.dumps(result))
