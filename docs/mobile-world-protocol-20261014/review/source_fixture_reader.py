"""Independent reviewer transcribes primitive consumption directly from 44 fresh C# sources.
No import or evaluation of candidate, schema generator, or fixture writer. Candidate member names
are only output selectors. Inputs are preexisting frozen binary fixtures. No SDK/runtime execution.
"""
from pathlib import Path
import struct, json, hashlib, argparse
S=Path('/tmp/jianxia-mobile-world-contract-20261014')
C=Path('/tmp/jianxia-mobile-world-codec-candidate-20261014')
O=Path(__file__).parent
FMTS={'u8':'B','i8':'b','u16':'H','i16':'h','u32':'I','i32':'i','u64':'Q','i64':'q','f32':'f','f64':'d','bool':'B'}
class Reader:
 def __init__(self,b):self.b=b;self.p=0;self.events=[]
 def take(self,n):
  assert 0<=n<=len(self.b)-self.p, ('truncated',self.p,n,len(self.b))
  v=self.b[self.p:self.p+n];self.p+=n;return v
 def get(self,path,t):
  start=self.p
  if t in FMTS:
   v=struct.unpack('<'+FMTS[t],self.take(struct.calcsize('<'+FMTS[t])))[0]
   if t=='bool':v=v!=0
  elif t=='var':
   v=0;k=0
   while True:
    b=self.take(1)[0];v+=(b&127)<<(k*7);k+=1
    assert k<=5 and v<=0xffffffff
    if b<128:break
  elif t in ('str16','bytes16','str7'):
   n=self.number('u16' if t!='str7' else 'var')
   b=self.take(n)
   v=(b.hex() if t=='bytes16' else b.decode('utf-8')) if n else None
  else:raise ValueError(t)
  if path is not None:self.events.append(dict(path=path,kind=t,value=v,offset=start,bytes=self.p-start))
  return v
 def number(self,t):return self.get(None,t)
 def seq(self,path,count_type,fn):
  n=self.get(path+'.Count',count_type)
  for i in range(n):fn(self,path+f'[{i}]')
 def arr(self,path,n,t):
  for i in range(n):self.get(path+f'[{i}]',t)
 def vec(self,path,n=3):
  for a in 'XYZW'[:n]:self.get(path+'.'+a,'f32')
 def fields(self,path,s):
  for tok in s.split():
   n,t=tok.split(':');self.get(path+'.'+n if path else n,t)
def scalar(t):return lambda r,p:r.get(p,t)
def fields(s):return lambda r,p:r.fields(p,s)
def strpair(r,p):r.fields(p,'Key:str16 Value:str16')
def pair(r,p):r.fields(p,'First:u32 Second:u32')
def keydouble(r,p):r.fields(p,'Key:u32 Value:f64')
def item(r,p):
 r.fields(p,'SerialNumber:u32 Guid:u32 TypeId:u32 Count:u32 Owner:u32 Creator:u32')
 mask=r.get(p+'.Status','u32')
 if mask&1:r.get(p+'.ExpireTime','i64')
 if mask&2:r.get(p+'.ConsumableUseCount','u32')
 if mask&4:r.get(p+'.TransactionCount','u32')
 if mask&8:r.seq(p+'.StringArgs','u8',strpair)
 if mask&16:
  r.fields(p,'ForgeLevel:u32 ForgePoint:u32 Durability:u32 DurabilityMax:u32')
  r.seq(p+'.DurableStatus','u8',scalar('u16'));r.seq(p+'.Attributes','u8',keydouble);r.seq(p+'.RandomAttributes','u8',keydouble)
  r.get(p+'.UnlockHole','bool');r.seq(p+'.StarGems','u8',fields('Key:u8 Value:u32'))
 if mask&(1<<8):
  r.fields(p,'RareBookLevel:u32 RareBookExp:u64');r.seq(p+'.RareBookAddition','u8',pair);r.seq(p+'.RareBookQuality','u8',pair);r.seq(p+'.RareBookEssentials','u8',scalar('u32'))
 if mask&(1<<10):
  r.seq(p+'.ZhengWuAttribute','u8',scalar('u32'));r.seq(p+'.ZhengWuCount','u8',scalar('u8'));r.seq(p+'.ZhengWuExp','u8',scalar('u32'))
 if mask&(1<<11):r.fields(p,'DurabilityAgain11:u32 DurabilityMaxAgain11:u32')
 if mask&(1<<13):
  r.fields(p,'DurabilityAgain13:u32 DurabilityMaxAgain13:u32 GuMuHunger:u32');r.seq(p+'.GuMuAbility','u8',scalar('u32'));r.seq(p+'.GuMuRate','u8',scalar('u32'))
 if mask&(1<<14):
  r.fields(p,'TianYiLevel:u32 TianYiFailCount:u32');r.seq(p+'.TianYiAttrs','u8',fields('Key:u16 Value:u8'))
 if mask&(1<<15):r.get(p+'.SwordLevel','u32')
 # Literal original nonnumeric branch order:17,16,20,21,18,19,22,23.
 if mask&(1<<17):r.fields(p,'MartenLevel:u32 MartenSpirituality:u32 MartenTrainingDegree:u32 MartenQuality:u32 MartenHunger:u32 MartenHungerTime:u32 MartenHungerTipsTime:u32 MartenSpellId:u32')
 if mask&(1<<16):
  r.fields(p,'GlyphsLevel:u32 GlyphsQuality:u32');r.seq(p+'.GlyphsAttrIds','u8',scalar('u32'))
 if mask&(1<<20):r.seq(p+'.MountEquipAttrs','u8',fields('First:u32 Second:u32 Third:u8'))
 if mask&(1<<21):r.get(p+'.FengShiFuId','u32')
 if mask&(1<<18):r.seq(p+'.LingShi','u8',lingshi)
 if mask&(1<<19):
  r.fields(p,'LingQi:u32 LingShiAttrType:u32 LingLv:u32');r.seq(p+'.LingShiRatios','u8',scalar('f64'))
 if mask&(1<<22):
  r.fields(p,'ElementSealLevel:u32 ElementSealRefineLevel:u32 ElementSealRefineRate:u32');r.seq(p+'.ElementZAttrIds','u8',scalar('u32'));r.seq(p+'.ElementFAttrIdAndLevels','u8',pair)
 if mask&(1<<23):
  r.get(p+'.SeaPearlRefineTime','u32');r.seq(p+'.SeaPearlIds','u8',scalar('u32'));r.seq(p+'.SeaPearlIdAndLevels','u8',pair)
def lingshi(r,p):
 r.fields(p,'Id:u32 LingQi:u32 PropertyText:str16 Level:u32');r.seq(p+'.Attributes','u8',scalar('f64'))
def slot(r,p):r.get(p+'.Slot','u32');item(r,p+'.Item')
def buff(r,p):r.fields(p,'BuffKey:u32 CasterGuid.Raw:u64 SpellInstanceGuid:u64 SpellId:u32 SpellLevel:u32 EffectIndex:u32 IsInAura:bool Duration:u64 SurplusTime:u64 ExtraArgs:str16')
def cooldown(r,p):r.fields(p,'CooldownKey:u32 RecoveryTime:u64 StorageMax:u32 ElapsedStartTime:i64 MoreCount:f32 CdTime:i32 CdPctTime:i32 ExtraMax:f32 ExtraRecover:f32')
def groups(r,p):
 for i in range(3):r.seq(p+f'.Groups[{i}].Cooldowns','u16',cooldown)
def path(r,p,face):
 if face:r.vec(p+'.FacePosition')
 r.vec(p+'.TargetPosition');r.fields(p,'KeepDistance:f32 MovePathIndex:u32');r.seq(p+'.Points','u32',lambda r,p:r.vec(p))
def locatable(r,p):
 r.get(p+'.InstanceGuidConsumedDiscarded.Raw','u64');r.vec(p+'.Position');r.vec(p+'.Direction');r.fields(p,'ModelId:u32 SpawnElapsedMilliseconds:u32 LifeTimeMilliseconds:i32')
 if r.get(p+'.MasterGuid.Raw','u64'):r.get(p+'.MasterName','str16')
 if r.get(p+'.AttachGuid.Raw','u64'):r.get(p+'.AttachNode','str16')
def unit(r,p):
 r.fields(p,'CharPrototypeId:u32 IsDead:bool IsInCombat:bool')
 if r.get(p+'.Move.IsMoving','bool'):path(r,p+'.Move',True)
 if r.get(p+'.Move.IsTurning','bool'):r.vec(p+'.Move.TargetDirection')
 r.seq(p+'.Buffs','u16',buff);groups(r,p+'.CooldownGroups')
def player(r,p):
 r.fields(p,'Slogan:str16 Name:str16 CreateConfigId:u32 GuildId:u32 GuildName:str16 GuildTitle:i8 GuildNickname:str16')
 if r.get(p+'.HasPlayerNavPath','bool'):path(r,p+'.PlayerNavPath',False)
 r.seq(p+'.VisibleEquipment','u16',slot)
 active=r.get(p+'.Interactive.IsInteracting','bool');r.get(p+'.Interactive.LastInteractingTime','u64')
 if active:r.fields(p+'.Interactive','ActionId:u32 IsFollower:bool OtherGuid.Raw:u64 TextAppearance:str16')
 r.get(p+'.EquippedTitleId','u32')
 if r.get(p+'.TitleUsesNickname','bool'):r.get(p+'.TitleNickname','str16')
def qcondition(r,p):
 r.get(p+'.ConditionType','u32');r.seq(p+'.ConditionIds','var',scalar('u32'));r.get(p+'.ConditionNum','u64');r.seq(p+'.ConditionArgs','var',scalar('u32'));r.seq(p+'.ConditionFlags','var',scalar('bool'));r.fields(p+'.NavInfo','ObjectType:u32 ObjectId:u32')
def quest(r,p):
 q=p+'.QuestProp';r.fields(q,'DiscardedFirst:u32 QuestTypeId:u32');m=r.get(q+'.Status','u32');r.fields(q,'AcceptTime:i64 ExpireTime:i64')
 r.seq(q+'.ConditionProgress','u8',fields('Progress:i64 UserData:i64'));r.seq(q+'.Arguments','u8',fields('Key:u8 Value:i64'));r.seq(q+'.StringArguments','u8',strpair)
 if not m&0x10000:return
 q=p+'.PrivateTail'
 if m&0x20000:r.seq(q+'.Conditions','u8',qcondition)
 if m&0x40000:
  r.seq(q+'.ChequeRewards','u16',fields('ChequeType:u8 ChequeValue:u64 IsExtra:bool Chance:f32'))
  r.seq(q+'.ItemRewards','u16',fields('ItemTypeId:u32 ItemCount:u32 ReqCareer:u32 ReqGender:u32 IsExtra:bool IsBinding:bool Chance:f32'))
 if m&0x80000:r.arr(q+'.BeforeDialogues',5,'u32');r.arr(q+'.AfterDialogues',5,'u32')
 if m&0x100000:r.get(q+'.SubClass','u32')
 if m&0x200000:r.fields(q+'.Verifier','ObjectType:u32 ObjectId:u32')
def hero(r,p):
 q=p+'.Inventory';r.fields(q,'BagCapacity:u32 BankCapacity:u32 LifeBagCapacity:u32 SeaPearlBagCapacity:u32 ElementSealBagCapacity:u32')
 for name in ('Equipment','Bag','Bank','LifeBag','SeaPearlBag','ElementSealBag','WardrobeBag'):r.seq(q+'.'+name,'u16',slot)
 r.seq(p+'.Quests.Quests','u16',quest);r.seq(p+'.Quests.WatchedStatuses','u16',fields('QuestTypeId:u32 QuestStatus:i8'));r.seq(p+'.UnlockedFunctions','u16',scalar('u32'))
 r.seq(p+'.HeroBuffs','u16',buff);groups(r,p+'.HeroCooldownGroups')
 r.seq(p+'.Modifiers','u16',fields('SpellId:u32 CastCostHP:i64 CastCostHPPct:f32 CastCostMP:i64 CastCostMPPct:f32 CastDist:f32 CastDistPct:f32 MissileSpeed:f32 CastSpeed:f32 EffectRange0:f32 EffectRange1:f32 EffectLevel:i32'))
 r.seq(p+'.Replacements','u16',fields('Discarded0:u32 Discarded1:u32 Discarded2:u32'));r.get(p+'.IsStealthLogin','bool')
def preview(r,p):r.fields(p,'PlayerId:u32 Nickname:str7 CharTypeId:u32 CreateConfigId:u32 Career:u8 Gender:u8 Experience:i64 Level:u32 VipLevel:u32 CreateTime:i64 LastOnlineTime:i64 EffectItems:str7 LastMapId:u32')
def parse(f,b,hero_guid):
 r=Reader(b);op=f['opcode'];kind=None
 if op==82:
  guid=r.get('Guid.Raw','u64');tid=(guid>>32)&65535
  kind='Creature' if tid==10 else 'Hero' if tid==11 and guid==hero_guid else 'Player' if tid==11 else None
  assert kind is not None
  n32,n64=(25,24) if kind=='Creature' else (38,80)
  r.arr('Body.Values32',n32,'i32');r.arr('Body.Values64',n64,'i64');locatable(r,'Body.Locatable');unit(r,'Body.Unit')
  if kind=='Creature':r.fields('Body.Creature','SpawnId:u32 NameOverride:str16')
  else:player(r,'Body.Player')
  if kind=='Hero':hero(r,'Body.Hero')
 elif op in (42,43,44):
  r.fields('','HeroGuid.Raw:u64 InstanceGuid.Raw:u64')
  if op==42:r.vec('Position');r.vec('Direction')
  if op==44:r.vec('LoadPosition',4)
 elif op==83:r.get('Raw','u64')
 elif op in (1,2,33,34,37):r.get('$','i32' if op in (1,2,34) else 'u32')
 elif op in (31,35,45):pass
 elif op==22:r.fields('','DeviceModel:str16 OperatingSystem:str16 GraphicsDeviceName:str16 GraphicsDeviceVersion:str16 Platform:str16 ChannelType:u32 LanguageType:i32 GsId:u32 AccountId:u32 Token:bytes16 AccountSession:str16 IsReconnect:bool')
 elif op==23:r.fields('','DiscardedAccountField:u32 Error:i32 ErrorText:str16 ReconnectToken:bytes16')
 elif op==27:r.fields('','Name:str16 CreateConfigId:u32')
 elif op==28:
  assert r.number('i32')==0;r.get('PlayerId','u32')
  if r.p<len(b):r.get('AreaId','u32')
 elif op==32:
  i=0
  while r.p<len(b):preview(r,f'[{i}]');i+=1
 else:raise AssertionError(op)
 assert r.p==len(b),(f['name'],r.p,len(b))
 return {'name':f['name'],'opcode':op,'kind':kind,'sha256':hashlib.sha256(b).hexdigest(),'bytes':r.p,'fields':r.events}
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--out',type=Path,default=O);args=ap.parse_args();args.out.mkdir(exist_ok=True,parents=True)
 index=json.loads((S/'source-index.json').read_text());sources=[]
 for x in index:
  b=(S/'source'/x['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==x['sha256'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==x['git_blob_sha1'];sources.append({'path':x['path'],'sha256':x['sha256'],'git_blob_sha1':x['git_blob_sha1']})
 p=C/'tests/MobileWorldProtocol/fixtures';m=json.loads((p/'manifest.json').read_text());cases=[]
 for f in m['fixtures']:
  b=(p/f['file']).read_bytes();assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256'];z=parse(f,b,int(m['ids']['hero'],16));assert z['kind']==f['kind'];cases.append(z)
 result={'schema':'independent-world-source-fields-v1','sourceRef':m['ref'],'scope':'wire consumption and consumed-field semantics only; no Unity/GS execution, no candidate code executed','sources':sources,'cases':cases}
 (args.out/'SOURCE_FIELD_EXPECTED.json').write_text(json.dumps(result,indent=2,ensure_ascii=False)+'\n')
 summary={'pass':True,'sourceFiles':len(sources),'fixtures':len(cases),'consumedFieldAssertions':sum(len(x['fields']) for x in cases),'fixtureBytes':sum(x['bytes'] for x in cases),'expectedSha256':hashlib.sha256((args.out/'SOURCE_FIELD_EXPECTED.json').read_bytes()).hexdigest()}
 (args.out/'SOURCE_READER_RESULT.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps(summary))
if __name__=='__main__':main()
