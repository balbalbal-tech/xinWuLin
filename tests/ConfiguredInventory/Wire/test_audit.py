"""Synthetic parser/auditor tests, not live Main or server evidence."""
import pathlib,tempfile,json,hashlib,copy,sys
sys.dont_write_bytecode=True
from audit import audit,MODE,EMPTY
from proxy import describe
H=lambda b:hashlib.sha256(b).hexdigest()
def fixture(root):
 a=root/'aggregate';a.mkdir();digests=[];prev='0'*64
 mapbytes=b'{"testOnly":true}';mapsha=H(mapbytes);(a/('map-'+mapsha+'.json')).write_bytes(mapbytes)
 for i in range(3):
  position={'mapId':1,'mapEpoch':1,'revision':1 if i<2 else 2,'x':0 if i<2 else .75,'z':0}
  data=json.dumps({'storeRevision':i,'inventory':{},'characterId':'char','connectionGeneration':3,'position':position,'mapHashes':{} if i==0 else {'1':mapsha}},sort_keys=True).encode();digest=H(data);digests.append(digest);(a/('state-'+digest+'.json')).write_bytes(data)
  c={'sequence':i,'previousCommitSha256':prev,'aggregateSha256':digest,'aggregateFile':'state-'+digest+'.json','inventorySha256':EMPTY};data=json.dumps(c,sort_keys=True).encode();p=a/f'commit-{i:016d}.json';p.write_bytes(data);prev=H(data)
 rows=[]
 def add(direction,op,fields=None,**extra):rows.append(dict(sequence=len(rows)+1,direction=direction,opcode=op,**({'fields':fields} if fields is not None else {}),**extra))
 C='client-to-host';S='host-to-client';pos={'clientMapId':1,'mapEpoch':1,'revision':1,'x':0,'z':0}
 add(C,63000,inventoryReadMode=MODE);add(S,63001,{'accepted':True,'inventoryReadMode':MODE,'guideConnectionGeneration':3,'position':pos})
 add(S,63006,{'pages':1,'page':0,'mapEpoch':1});add(C,63007,{'page':0,'mapEpoch':1})
 observations=[]
 for i in range(3):
  if i==2:
   add(C,63002,{'revision':1,'mapEpoch':1,'targetX':.75,'targetZ':0});add(S,63003,{'position':dict(pos,revision=2,x=.75)})
  owner={'characterId':'char','connectionGeneration':3,'mapId':1,'mapEpoch':1,'worldRevision':1 if i<2 else 2}
  scope=dict(owner,storeRevision=1 if i<2 else 2,aggregateSha256=digests[1 if i<2 else 2],inventorySha256=EMPTY)
  add(C,63051,{'version':1,'mode':MODE,'requestId':i+1,'owner':owner})
  add(S,63052,{'version':1,'mode':MODE,'requestId':i+1,'status':'Page','code':'ok','requestOwner':owner,'scope':scope,'page':{'totalEntries':0,'partIndex':0,'partCount':1,'entriesCount':0}})
  observations.append({'stage':['first-confirmed','refreshed-confirmed','reopened-after-movement'][i],'AggregateSha256':scope['aggregateSha256']})
 return rows,{'status':'PASS','checks':list(range(22)),'observations':observations}
def main():
 checks=[]
 with tempfile.TemporaryDirectory(prefix='bag-audit-pure-') as td:
  root=pathlib.Path(td);rows,client=fixture(root);valid=audit(rows,client,root);checks.append('synthetic complete three-root audit')
  cases={
   'replayed request ID':lambda r:r[6]['fields'].__setitem__('requestId',1),
   'unknown join capability':lambda r:r[1]['fields'].__setitem__('inventoryReadMode','other'),
   'wrong owner echo':lambda r:r[5]['fields'].__setitem__('requestOwner',dict(r[5]['fields']['requestOwner'],characterId='other')),
   'partial page not empty':lambda r:r[5]['fields']['page'].__setitem__('partCount',2),
   'future world revision':lambda r:r[5]['fields']['scope'].__setitem__('worldRevision',99),
   'wrong inventory digest':lambda r:r[5]['fields']['scope'].__setitem__('inventorySha256','0'*64),
   'late roster ACK':lambda r:r[3].__setitem__('opcode',1),
   'outstanding wrong endpoint':lambda r:r[9]['fields']['position'].__setitem__('x',.2),
   'old root relabel':lambda r:r[11]['fields']['scope'].__setitem__('aggregateSha256',r[5]['fields']['scope']['aggregateSha256']),
   'wrong map epoch':lambda r:r[10]['fields']['owner'].__setitem__('mapEpoch',2),
   'observed decode failure':lambda r:r[5].__setitem__('observationError','ValueError'),
  }
  for name,mutate in cases.items():
   bad=copy.deepcopy(rows);mutate(bad)
   try:audit(bad,client,root)
   except (AssertionError,KeyError):checks.append('reject '+name)
   else:raise AssertionError('accepted '+name)
  p=root/'aggregate'/('state-'+rows[5]['fields']['scope']['aggregateSha256']+'.json');original=p.read_bytes();p.write_bytes(original+b' ')
  try:audit(rows,client,root)
  except AssertionError:checks.append('reject persistent state tamper')
  else:raise AssertionError('accepted tamper')
  p.write_bytes(original)
 for opcode in (63051,63052):
  value={'version':1,'mode':MODE,'requestId':1,'secret':'must-not-persist','owner':{'characterId':'char','secret':'hidden'},'page':{'totalEntries':1,'partIndex':0,'partCount':1,'entries':[{'rawKey':'secret-item','quantity':1}]}}
  summary=describe('client-to-host',opcode,json.dumps(value).encode());assert 'secret' not in json.dumps(summary);checks.append('observer allowlist '+str(opcode))
 assert describe('client-to-host',123,b'\xff\x00')['inspection']=='opaque_not_interpreted';checks.append('unknown binary untouched metadata')
 assert 'token' not in json.dumps(describe('client-to-host',63000,b'{"token":"secret"}'));checks.append('join credential excluded')
 return {'status':'PASS_SYNTHETIC_ONLY','checks':checks,'validAuditCheckCount':len(valid['checks'])}
if __name__=='__main__':print(json.dumps(main(),indent=2))
