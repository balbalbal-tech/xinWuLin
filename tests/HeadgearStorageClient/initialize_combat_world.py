#!/usr/bin/env python3
"""Legitimate full-flag cold initialization of an unchanged earned storage-only fixture.
The save is copied once; only the actual production host may write it afterward.
"""
from pathlib import Path
import datetime,hashlib,json,os,re,shutil,socket,struct,subprocess,sys,time,uuid
ROOT=Path(__file__).resolve().parents[2]
assert len(sys.argv)==6 and sys.argv[5]=='--lease-granted'
output,toolfile,source,destination=map(lambda s:Path(s).resolve(),sys.argv[1:5])
assert not output.exists() and not destination.exists()
assert destination.parent.parent==Path('/tmp')
output.mkdir(parents=True);tools=json.loads(toolfile.read_text());manifest=json.loads((source/'fixture.json').read_text());auth=json.loads((source/'auth.json').read_text())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert sha(source/'save/business-world.json')==manifest['save']['sha256']
assert sha(Path(tools['native']))==tools['nativeSha256']
original=json.loads((source/'save/business-world.json').read_text());assert original.get('ActiveSkillWorld') is None and not original['ActiveSkills']
shutil.copytree(source,destination)
for p in destination.rglob('*'):os.chmod(p,0o700 if p.is_dir() else 0o600)
os.chmod(destination,0o700);save=destination/'save/business-world.json';assert sha(save)==manifest['save']['sha256']
env={**os.environ,**tools['environment']};command=[tools['dotnet'],str(ROOT/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'),'--maps',tools['maps'],'--data-dir',str(destination/'save'),'--port','0','--enable-starter-story','--enable-ordinary-storage','--enable-ordinary-combat','--starter-town-teacher-policy','new-local-teacher-anti-enthrallment0-v1']
for option,path in {'--business-data':'server-business/ModernLua/data/npc-learning','--adventure-navigation':'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz','--starter-story-data':'server-business/Online/StarterStory/Resources','--city-tour-data':'server-business/Online/CityTour/Resources','--starter-training-data':'server-business/Online/StarterTraining/Resources','--starter-town-data':'server-business/Online/StarterTown/Resources','--ordinary-growth-data':'server-business/ModernLua/data/player-growth','--ordinary-growth-experience-data':'server-business/Online/WantedCombat/ExperienceSources','--novice-hunting-data':'server-business/Online/NoviceHunting/Resources','--ordinary-crafting-data':'server-business/Online/OrdinaryCrafting/Resources'}.items():command.extend([option,str(ROOT/path)])
class Wire:
 def __init__(self,port):self.s=socket.create_connection(('127.0.0.1',port),timeout=15)
 def read(self,n):
  out=b''
  while len(out)<n:
   p=self.s.recv(n-len(out));assert p;out+=p
  return out
 def call(self,opcode,value):
  q={'version':1,'requestId':uuid.uuid4().hex,**value};b=json.dumps(q,separators=(',',':')).encode();self.s.sendall(struct.pack('<HH',len(b)+4,opcode)+b)
  while True:
   n,op=struct.unpack('<HH',self.read(4));reply=json.loads(self.read(n-4))
   if reply.get('requestId')==q['requestId']:return op,reply
proof={'passed':False,'inputSaveSha256':sha(save),'fullFlags':True,'ordinarySkillOwnersBefore':0,'ordinarySkillOwnersAfter':0,'saveEditedByHarness':False,'originalGsExecuted':False};host=None
try:
 for stage in range(2):
  log=output/f'host-{stage}.log'
  with log.open('w') as stream:
   host=subprocess.Popen(command,cwd=ROOT,env=env,stdout=stream,stderr=subprocess.STDOUT)
   deadline=time.monotonic()+60;port=None
   while time.monotonic()<deadline:
    assert host.poll() is None,'host_exited'
    match=re.search(r'business-ui listening 127\.0\.0\.1:(\d+)',log.read_text())
    if match:port=int(match[1]);break
    time.sleep(.1)
   assert port is not None,'host_not_ready';wire=Wire(port)
   try:
    _,reply=wire.call(1001,{'username':auth['username'],'password':auth['password']});assert reply['success']
    _,reply=wire.call(1012,{'characterId':auth['characterId']});assert reply['success']
    op,state=wire.call(2430,{});assert op==2431 and state['enabled'] and not state['learned'] and state['code']=='ordinary_combat_male1_only'
    for skill in [None,36]:
     q={'generation':state['generation'],'movementSession':state['movementSession'],'positionRevision':state['positionRevision']}
     if skill is not None:q['lessonSkillId']=skill
     before=save.read_bytes();op,reply=wire.call(2432,q);assert op==2434 and not reply['accepted'] and reply['code']=='ordinary_combat_male1_only' and before==save.read_bytes()
    wire.call(1014,{});wire.call(1004,{})
   finally:wire.s.close()
   host.terminate()
   try:host.wait(timeout=15)
   except subprocess.TimeoutExpired:host.kill();host.wait(timeout=5)
   host=None
  after=json.loads(save.read_text());assert after.get('ActiveSkillWorld') is not None and not after['ActiveSkills']
  assert {k:v for k,v in after.items() if k!='ActiveSkillWorld'}=={k:v for k,v in original.items() if k!='ActiveSkillWorld'},'unexpected_save_domain_delta'
  if stage==0:initialized=save.read_bytes()
  else:assert initialized==save.read_bytes(),'cold_host_changed_initialized_baseline'
 manifest['save']['sha256']=sha(save);manifest['save']['byteLength']=save.stat().st_size;manifest['exportedAtUtc']=datetime.datetime.now(datetime.timezone.utc).isoformat()
 manifest['ready']['resumeOrdinaryCombatEnabled']=True
 manifest['authority']+=' Full ordinary-combat world initialized by normal merged-host startup, authenticated female lesson refusal and second cold verification. No save editing or skill grant.'
 (destination/'fixture.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n');os.chmod(destination/'fixture.json',0o600)
 proof.update({'passed':True,'initializedSaveSha256':sha(save),'onlyGlobalWorldInitialization':True,'sameCommittedBytesAfterSecondColdHost':True,'firstAndSecondLessonRejectedBothStarts':True,'femalePlayerActorInventoryAndEarnedHistoryUnchanged':True,'noHeadgearUse':all(p.get('HeadgearUse') is None for p in after['AdventurePlayers'].values()),'hostSha256':sha(ROOT/'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll')})
finally:
 if host is not None and host.poll() is None:host.terminate();host.wait(timeout=15)
 (output/'initialization-proof.json').write_text(json.dumps(proof,indent=2)+'\n')
print('FULL_FLAG_FEMALE_FIXTURE_INITIALIZED_WITHOUT_SAVE_EDITS')
