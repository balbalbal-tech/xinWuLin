"""NEW partial phase1 only. No PlayerAttack/Travel. Protocol metadata pending => no sockets."""
from pathlib import Path
import json,hashlib,math,time,types
D=Path(__file__).resolve().parent
PROTOCOL_METADATA_SHA='PENDING'
HOST_SHA='PENDING'
HOST_MVID='PENDING'
LEGACY=D/'field_wire.py'
LEGACY_SHA='6bcccd9ca6da37595cb0f74652e6c99e6ce8871c4aab3dbfbc99300d50dc4f18'
TARGET=100035706
OBSERVATIONS=[]

def admit(path):
 if PROTOCOL_METADATA_SHA=='PENDING':raise RuntimeError('phase1_actual_protocol_metadata_and_quantized_native_endpoint_PENDING_no_socket')
 b=Path(path).read_bytes();assert hashlib.sha256(b).hexdigest()==PROTOCOL_METADATA_SHA
 info=json.loads(b);assert info['actualHost']['sha256']==HOST_SHA and info['actualHost']['mvid']==HOST_MVID
 assert info['phase1']['targetEntity']==TARGET and info['phase1']['quantizedPrefixNativeReverified'] and info['phase1']['actualProactiveBundleHealthBindingVerified']
 assert info['phase1']['fullPrefixAllOther29SenseClearance']>6 and info['phase1']['zeroAttackAndTravel']
 assert hashlib.sha256(LEGACY.read_bytes()).hexdigest()==LEGACY_SHA
 legacy=types.ModuleType('pinned_field_wire');exec(compile(LEGACY.read_text(),str(LEGACY),'exec'),legacy.__dict__)
 return info,legacy

def guarded_client(legacy):
 class C(legacy.Client):
  def send(self,op,p):
   assert op not in (63028,63004),'phase1 forbids PlayerAttack and Travel'
   if not hasattr(self,'send_trace'):self.send_trace=[]
   payload=json.loads(json.dumps(p))
   if op==63000:payload['accessToken']='<redacted>'
   self.send_trace.append({'time':time.monotonic(),'opcode':op,'payload':payload})
   return super().send(op,p)
 return C

def run_phase(port,save,metadata):
 info,legacy=admit(metadata);Client=guarded_client(legacy)
 c=Client(port,(Path(save)/'all31manuallevel.access-token').read_text().strip(),info);checks=[];samples=[];OBSERVATIONS.append({'client':c,'checks':checks,'samples':samples})
 def record(s):checks.append(s)
 def invariant(frame):
  assert c.position['clientMapId']==93 and c.health_complete
  assert all(h['hp']==100 for h in c.health.values()),'no player hit damaged any source actor'
  original={r['entityId']:r for r in c.member['fullSourceRows']}
  for r in frame['poses']:
   if r['entityId']!=TARGET:assert not r['moving'] and r['x']==original[r['entityId']]['x']and r['z']==original[r['entityId']]['z'],'unexpected other actor acquired'
  assert all(q['entityId']==TARGET for q in frame['cues'])
  assert all(m['state']['cause']['entityId']==TARGET for m in c.player_messages if m['code']=='ContactDamage')
 def wait(predicate,seconds,label):
  until=time.monotonic()+seconds
  while time.monotonic()<until:
   frame=c.poll();invariant(frame);samples.append({'at':time.monotonic(),'position':c.position.copy(),'player':c.player.copy(),'targetPose':next(r for r in frame['poses']if r['entityId']==TARGET),'cues':frame['cues']})
   if predicate(frame):return frame
   time.sleep(.04)
  raise AssertionError(label)
 def approach():
  m={};exec(compile((D/'route_check.py').read_text(),str(D/'route_check.py'),'exec'),m)
  m['move_bound'](c,info['phase1']['approachRoute'])
 try:
  assert c.join['accepted'] and c.entry_count==1 and c.player['hp']==100 and c.player['lifeSequence']==1
  record('real Join complete full roster finalACK and fresh health100 life1')
  route=info['phase1']['approachRoute'];assert math.hypot(c.position['x']-route['start']['x'],c.position['z']-route['start']['z'])<.001
  base=legacy.semantic(Path(save));start=time.monotonic()
  while time.monotonic()<start+.6:
   f=c.poll();invariant(f);assert c.player['hp']==100 and not f['cues'];time.sleep(.04)
  record('actual safe source entry outside all30 senses no damage')
  approach();record('two real authority Move endpoints match native prefix no Travel')
  source=info['phase1']['originalSource']
  wait(lambda f:any(r['entityId']==TARGET and math.hypot(r['x']-source['x'],r['z']-source['z'])>.05 for r in f['poses']),4,'706 never chased')
  record('original706 authoritative chase displacement without player hit')
  f=wait(lambda f:any(q['entityId']==TARGET for q in f['cues']),5,'no source windup')
  q=next(q for q in f['cues']if q['entityId']==TARGET);assert q['windupMilliseconds']==500 and c.player['hp']==100
  record('existing500ms windup cue precedes actual damage')
  wait(lambda f:c.player['hp']<100,5,'no actual contact damage');assert c.player['hp']==90 and c.player['healthRevision']==2 and c.player['cause']['entityId']==TARGET
  record('real source706 windup health100to90 revision2 no PlayerAttack')
  wait(lambda f:c.player['hp']==0,30,'no natural source-only death');death=c.player.copy();assert death['deathNonce'] and death['lifeSequence']==1
  record('only706 natural repeated one-use impacts reach death with actual nonce')
  start=time.monotonic();count=sum(m['code']=='ContactDamage'for m in c.player_messages)
  while time.monotonic()<start+.7:
   f=c.poll();invariant(f);assert c.player['hp']==0 and c.player['lifeSequence']==1;time.sleep(.04)
  assert sum(m['code']=='ContactDamage'for m in c.player_messages)==count
  record('dead old life has no additional damage or implicit health reset')
  legacy.revive(c);assert c.player['lifeSequence']==2 and c.player['hp']==100 and c.entry_count==2
  record('existing nonce Revive full new roster ACK actual newlife2 HP100')
  c.send(63041,dict(version=2,mode=info['playerHealthMode'],requestId=2,scope=death['scope'],worldRevision=c.position['revision'],lifeSequence=death['lifeSequence'],healthRevision=death['healthRevision'],deathNonce=death['deathNonce']))
  _,rejected=c.until(lambda op,p:op==63042 and p.get('requestId')==2);assert not rejected['accepted'] and c.player['hp']==100 and c.player['lifeSequence']==2
  record('old nonce and old life command rejected without changing newlife')
  start=time.monotonic()
  while time.monotonic()<start+.7:
   f=c.poll();invariant(f);assert c.player['hp']==100 and c.player['lifeSequence']==2;time.sleep(.04)
  record('safe revived entry no old-life late contact damage')
  approach();wait(lambda f:c.player['hp']<100,8,'newlife lost proactive binding');assert c.player['hp']==90 and c.player['lifeSequence']==2
  record('rebuilt current-owner controller reacquires706 and damages newlife')
  assert legacy.semantic(Path(save))==base and all(x['opcode']not in (63028,63004)for x in c.send_trace)
  record('all gameplay sourceHP quest inventory XP unchanged and zeroAttack zeroTravel trace')
  assert checks==json.loads((D/'expected-checks.json').read_text())
  return {'scope':'PARTIAL_PHASE1_NO_PLAYER_HIT_LIFE_ONLY','checks':checks,'samples':samples,'sendTrace':c.send_trace,'received':c.events,'expiryTested':False,'transferTested':False,'reopenTested':False,'WindowsGPU':False}
 finally:c.close()
if __name__=='__main__':
 import argparse
 parser=argparse.ArgumentParser(description='Explicit fresh-server partial proactive706 raw test. Requires separately verified actual protocol metadata and original assets; does not start a server.')
 for key in ['metadata','metadata-sha256','host-sha256','host-mvid','save-directory','evidence-out']:parser.add_argument('--'+key,required=True)
 parser.add_argument('--port',type=int,required=True);parser.add_argument('--allow-fresh-live-test',action='store_true',required=True)
 args=parser.parse_args();assert 1024<=args.port<=65535
 for digest in [args.metadata_sha256,args.host_sha256]:assert len(digest)==64 and all(c in '0123456789abcdef'for c in digest)
 output=Path(args.evidence_out);assert not output.exists(),'evidence path must be fresh'
 PROTOCOL_METADATA_SHA=args.metadata_sha256;HOST_SHA=args.host_sha256;HOST_MVID=args.host_mvid
 evidence=run_phase(args.port,Path(args.save_directory),Path(args.metadata))
 with output.open('x',encoding='utf-8')as f:json.dump(evidence,f,ensure_ascii=False,separators=(',',':'))
 print('PASS partial13 only; expiry, transfer, reopen and Windows/GPU not tested')
