"""Reviewer-owned reader transcribed from GameSession/Handler and nested mobile source.
No import of candidate schema, fixture generator, or codec. Raw fixtures are only byte inputs.
"""
from pathlib import Path
import json,hashlib,struct
P=Path(__file__).parent;C=Path('/tmp/jianxia-mobile-movement-codec-candidate-20261014');S=Path('/tmp/jianxia-mobile-movement-contract-20261014')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
class R:
 def __init__(self,b):self.b=b;self.p=0
 def take(self,t):
  n=struct.calcsize('<'+t);assert self.p+n<=len(self.b);v=struct.unpack_from('<'+t,self.b,self.p);self.p+=n;return v[0] if len(v)==1 else v
 def vec(self):return dict(zip('XYZ',self.take('3f')))
 def guid(self):
  g=self.take('Q');return {'Raw':g,'Uid':g&0xffffffff,'TypeId':(g>>32)&65535,'ServerId':g>>48}
 def path(self):
  target=self.vec();keep=self.take('f');i=self.take('I');n=self.take('I');assert n<=(len(self.b)-self.p)//12
  return {'Target':target,'KeepDistance':keep,'CurrentPathIndex':i,'RemainingPoints':[self.vec() for _ in range(n)]}
 def nt(self):
  d={'PositionS':self.vec(),'Position':self.vec(),'RotationEuler':self.vec(),'Speed':self.take('f'),'SpeedY':self.take('f'),'State':self.take('i'),'SubState':self.take('i'),'EnterStateInner':self.take('B')!=0,'IsSwimming':self.take('B')!=0};n=self.take('i');assert 0<=n<=(len(self.b)-self.p)//12;d['Path']=[self.vec() for _ in range(n)];return d
 def np(self):return {'PositionS':self.vec(),'Position':self.vec(),'AngleYDegrees':self.take('f')}
def parse(c):
 b=bytes.fromhex(c['payloadHex']);r=R(b);op=c['opcode'];s=c['direction']=='ServerToClient';d={};name=None
 assert c['direction'] in ('ClientToServer','ServerToClient')
 assert 47<=op<=53 or op in ((6,56,63,64,215,216,217,218,219,220,221) if s else (7,54,57))
 if 47<=op<=53:
  d['ObjectGuid']=r.guid() if s else None
  if op!=50:d['SpeedSyncInst']=r.take('I')
  if op in (47,48,49):d.update(Position=r.vec(),Direction=r.vec())
  if op==47:d['Path']=r.path();name='PlayerPathStart'
  if op==48:d['CurrentPathIndex']=r.take('I');name='PlayerPathSync'
  if op==49:d['KeepServerMoving']=None if s else r.take('B')!=0;name='PlayerPathStop'
  if op==50:d.update(State=r.take('i'),SubState=r.take('i'));name='PlayerFlyState'
  if op==51:d['AngleYDegrees']=r.take('f');name='PlayerTurn'
  if op==52:d.update(Transform=r.nt(),EnterStateOuter=r.take('B')!=0);name='PlayerManualSync'
  if op==53:d.update(Position=r.np(),EnterStateOuter=r.take('B')!=0);name='PlayerManualStop'
 elif op==54:
  name='MovementProof';d.update(TotalCostTimeSeconds=r.take('f'),RealMoveSpeed=r.take('f'),SpeedSyncInst=r.take('I'));assert (len(b)-r.p)%28==0
  d['Fragments']=[{'Position':r.vec(),'Direction':r.vec(),'CostTimeSeconds':r.take('f')} for _ in range((len(b)-r.p)//28)]
 elif op==56:name='OwnerSpeedSync';d.update(SpeedSyncInst=r.take('I'),AckKey=r.take('I'),RealMoveSpeed=r.take('f'))
 elif op==57:name='OwnerSpeedAck';d.update(SpeedSyncInst=r.take('I'),AckKey=r.take('I'))
 elif op==6:name='MovementClockInit';d['ServerSystemTimeMilliseconds']=r.take('Q')
 elif op==7:name='MovementClockReport';d.update(FrameDeltaSeconds=r.take('f'),SurplusSeconds=r.take('f'),AdjustedServerTimeMilliseconds=r.take('Q'))
 else:
  d['ObjectGuid']=r.guid()
  if op==63:name='ObjectFace';d['Direction']=r.vec()
  elif op==218:
   discriminator=r.take('i');assert discriminator in (0,1)
   if discriminator==0:name='UnitKeepDistanceChange';d['KeepDistance']=r.take('f')
   else:name='UnitFacePositionChange';d['FacePosition']=r.vec()
  else:
   d.update(Position=r.vec(),Direction=r.vec())
   if op==64:name='ObjectRelocate'
   elif op==215:name='UnitPathStart';d.update(FacePosition=r.vec(),Path=r.path())
   elif op==216:name='UnitPathSync';d['CurrentPathIndex']=r.take('I')
   elif op==217:name='UnitPathStop'
   elif op==219:name='UnitTurnStart';d['TargetDirection']=r.vec()
   elif op==220:name='UnitTurnSync'
   elif op==221:name='UnitTurnStop'
   else:raise AssertionError(op)
 assert r.p==len(b)==c['payloadBytes']
 assert bytes.fromhex(c['frameHex'])==struct.pack('<HH',len(b)+4,op)+b
 return {'name':c['name'],'opcode':op,'direction':c['direction'],'messageType':name,'fields':d}
source=[]
for x in json.loads((S/'SOURCE_MANIFEST.json').read_text())['files']:
 p=S/'source'/x['path'];b=p.read_bytes();assert sha(p)==x['sha256'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==x['git_blob_sha'];source.append(x)
f=C/'tests/MobileMovementProtocol.SourceFixtures/source-fixtures.json';assert sha(f)=='68a5bea8d890612227769f95a36a1070003c89f7fcc8150921f3712eb1b2c5c3'
fixtures=json.loads(f.read_text());assert len(fixtures['cases'])==29 and len(set(x['name'] for x in fixtures['cases']))==29
expected=[parse(x) for x in fixtures['cases']]
(P/'INDEPENDENT_EXPECTED.json').write_text(json.dumps(expected,indent=2)+'\n')
# Int/float JSON syntax can differ; compare recursive types with numeric equality, never bool/int equality.
def compare(e,a,p='$'):
 assert not isinstance(e,bool) or isinstance(a,bool),(p,e,a)
 assert type(e)==type(a) or isinstance(e,float) and isinstance(a,int) or isinstance(e,int) and not isinstance(e,bool) and isinstance(a,float),(p,type(e),type(a))
 if isinstance(e,dict):
  assert e.keys()==a.keys(),(p,'keys',e.keys(),a.keys())
  return sum(compare(v,a[k],p+'.'+k) for k,v in e.items())
 if isinstance(e,list):
  assert len(e)==len(a),(p,'length')
  return sum(compare(v,w,p+f'[{i}]') for i,(v,w) in enumerate(zip(e,a)))
 assert e==a,(p,e,a);return 1
actuals=[]
for name in ['debug-decoded.json','release-decoded.json']:
 p=C/'artifacts'/name
 if p.exists():
  a=json.loads(p.read_text());n=compare(expected,a);actuals.append({'name':name,'sha256':sha(p),'cases':len(a),'scalarFields':n,'fullObjectComparison':True})
result={'pass':True,'sourceBlobs':len(source),'fixtures':29,'sourceFixtureSha256':sha(f),'expectedSha256':sha(P/'INDEPENDENT_EXPECTED.json'),'actualComparisons':actuals,'scope':'Independent source consumption/field validation; no SDK/Unity/GS execution'}
(P/'REVIEW_RESULT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
