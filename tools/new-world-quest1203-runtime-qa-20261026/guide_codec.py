"""Exact NEW63022 wire codec; no original protocol claim. Never persist binary token bytes."""
import struct,uuid
MODE='NEW-worlddb-quest1203-explicit-guide2-test-v1'
POLICY='NEW-quest1203-guide2-explicit-confirm-v1'
SOURCE='eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0'
OPERATIONS={'Read':0,'Open':1,'Confirm':2,'Cancel':3};ACTIONS={'Accept':0,'Explore':1,'Submit':2};ZERO='00000000-0000-0000-0000-000000000000'
def shape(p):
 assert p['requestId']>0 and p['mapEpoch']>0 and p['worldRevision']>0
 op=p['operation'];action=p['action'];target=p['targetEntityId'];token=uuid.UUID(p['token'])
 assert op in OPERATIONS and action in ACTIONS
 if op in ('Read','Cancel'):assert action=='Accept' and target==0 and token.int==0
 else:
  assert target=={'Accept':100013420,'Explore':0,'Submit':100013548}[action]
  assert (token.int!=0)==(op=='Confirm')
def encode(p):
 shape(p);return struct.pack('<qqqBBI',p['requestId'],p['mapEpoch'],p['worldRevision'],OPERATIONS[p['operation']],ACTIONS[p['action']],p['targetEntityId'])+uuid.UUID(p['token']).bytes_le

def decode(body):
 assert len(body)==46,'guide_exact46bytes'
 request,epoch,revision,op,action,target=struct.unpack('<qqqBBI',body[:30]);p={'requestId':request,'mapEpoch':epoch,'worldRevision':revision,'operation':next((k for k,v in OPERATIONS.items() if v==op),'Invalid'),'action':next((k for k,v in ACTIONS.items() if v==action),'Invalid'),'targetEntityId':target,'token':str(uuid.UUID(bytes_le=body[30:]))};shape(p);return p
