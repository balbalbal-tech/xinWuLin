import asyncio,json,struct,tempfile,hashlib,uuid
from pathlib import Path
from guide_codec import encode,decode,ZERO
from capability_redaction import Redactor,assert_redacted
from wire_observer import Observer
Q=Path(__file__).resolve().parent;checks=[]
def check(name,okay):checks.append({'name':name,'passed':bool(okay)});assert okay,name
fixture={'requestId':0x0102030405060708,'mapEpoch':9,'worldRevision':10,'operation':'Confirm','action':'Explore','targetEntityId':0,'token':'00112233-4455-6677-8899-aabbccddeeff'}
body=encode(fixture);oracle=json.loads((Q/'codec-oracle-result.json').read_text());check('actual_CSharp46B_Guid_NET_layout_matches_python',len(body)==46 and hashlib.sha256(body).hexdigest()==oracle['sha256']);check('binary_roundtrip',decode(body)==fixture)
for name,data in [('45bytes',body[:-1]),('47bytes',body+b'0'),('bad_operation',body[:24]+b'\xff'+body[25:]),('bad_action',body[:25]+b'\xff'+body[26:]),('zero_confirm_token',body[:30]+bytes(16))]:
 try:decode(data);good=False
 except (AssertionError,ValueError):good=True
 check('reject_'+name,good)
redactor=Redactor();redacted=redactor.redact({'prompt':{'token':fixture['token']},'view':{'submissionEvent':'ffeeddcc-bbaa-9988-7766-554433221100'}});assert_redacted(redacted);check('Guid_bearer_redacted_public_event_preserved',redacted['prompt']['token']=='[REDACTED]' and redacted['view']['submissionEvent']=='ffeeddcc-bbaa-9988-7766-554433221100')
try:assert_redacted({'nested':{'token':fixture['token']}});good=False
except AssertionError:good=True
check('plaintext_nested_Guid_rejected',good)
class Writer:
 def __init__(self):self.data=bytearray()
 def write(self,b):self.data.extend(b)
 async def drain(self):pass
async def test():
 with tempfile.TemporaryDirectory(prefix='guide-observer-') as tmp:
  class Args:out=tmp
  o=Observer(Args());frame=struct.pack('<HH',50,63022)+body;reader=asyncio.StreamReader();reader.feed_data(frame);reader.feed_eof();writer=Writer();await o.pipe(reader,writer,'c2s',1);check('actual_binary_frame_forwarded_byte_identical',writer.data==frame and o.snapshot['guideRequestCount']==1)
  response={'requestId':fixture['requestId'],'prompt':{'token':fixture['token']}};b=json.dumps(response).encode();frame=struct.pack('<HH',len(b)+4,63023)+b;reader=asyncio.StreamReader();reader.feed_data(frame);reader.feed_eof();writer=Writer();await o.pipe(reader,writer,'s2c',1);check('JSONreply_forwarded_byte_identical',writer.data==frame and o.snapshot['guideReplyCount']==1);check('binary_to_JSON_token_HMAC_alias_correlates',o.snapshot['guideRequests'][0]['payload']['tokenAlias']==o.snapshot['lastGuideReply']['prompt']['tokenAlias']);o.log.close();text=(Path(tmp)/'wire.jsonl').read_text();check('no_raw_Guid_or_encoded_binary_hex_written',fixture['token'] not in text and body.hex() not in text)
asyncio.run(test());print(json.dumps({'status':'PASS_PURE_GUIDE_BINARY_CODEC_AND_OBSERVER','checks':checks,'actualSharedOracle':oracle,'engineStarted':False,'listenersStarted':False},indent=2))
