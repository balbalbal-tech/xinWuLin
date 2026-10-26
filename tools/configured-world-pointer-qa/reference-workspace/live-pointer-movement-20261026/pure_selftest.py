from pathlib import Path
import json,sys,asyncio,struct,importlib.util,subprocess,os
q=Path(__file__).resolve().parent;r=q.parent;p=json.loads((q/'qa/plan.json').read_text());d=q/'pure/selftest';d.mkdir(exist_ok=True)
# No sockets/listeners: bounded in-memory stream verifies byte transparency/redaction.
spec=importlib.util.spec_from_file_location('observer',q/'wire_observer.py');mod=importlib.util.module_from_spec(spec);spec.loader.exec_module(mod)
class Args:out=str(d/'observer')
class Writer:
 def __init__(self):self.data=bytearray()
 def write(self,b):self.data.extend(b)
 async def drain(self):pass
async def test():
 o=mod.Observer(Args());rd=asyncio.StreamReader();wr=Writer();payload=json.dumps({'version':1,'profile':'new-configured-world-v1','accessToken':'SELFTEST_TOKEN_NOT_REAL'}).encode();frame=struct.pack('<HH',len(payload)+4,63000)+payload;rd.feed_data(frame);rd.feed_eof();await o.pipe(rd,wr,'c2s',1);o.log.close();assert bytes(wr.data)==frame;log=(d/'observer/wire.jsonl').read_text();assert 'SELFTEST_TOKEN_NOT_REAL' not in log and '[REDACTED]' in log
asyncio.run(test())
m=p['maps'][0];start=m['spawn'];end=m['anchor'];outside=m['boundary']['outside']
def pos(point,rev):return dict(clientMapId=25,runtimeMapId=1000025,mapEpoch=2,revision=rev,**point)
wire=[dict(direction='s2c',opcode=63001,payload={'position':pos(start,2)}),dict(direction='c2s',opcode=63002,payload={'mapEpoch':2,'revision':2,'targetX':end['x'],'targetZ':end['z']}),dict(direction='s2c',opcode=63003,payload={'position':pos(start,3)}),dict(direction='s2c',opcode=63003,payload={'position':pos(end,3)})]
(d/'wire.jsonl').write_text(''.join(json.dumps(x)+'\n' for x in wire))
for name,point,expected in [('valid',end,0),('invalid',outside,1)]:
 trace={'samples':[{'mapId':25,'hero':[start['x'],0,-start['z']],'heroInstanceId':1,'t':0},{'mapId':25,'hero':[point['x'],0,-point['z']],'heroInstanceId':1,'t':1}]};(d/(name+'.json')).write_text(json.dumps(trace));env=os.environ.copy();env['DOTNET_ROOT']=str(r/'recovery-20261024/sdk')
 result=subprocess.run([str(r/'recovery-20261024/sdk/dotnet'),str(q/'pure/bin/Release/net8.0/PointerPlan.dll'),str(r),'verify',str(d/(name+'.json')),str(d/'wire.jsonl')],stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,env=env,timeout=60);(d/(name+'-audit.json')).write_text(result.stdout);assert result.returncode==expected,(name,result.stdout)
print(json.dumps({'status':'PASS','pureOnly':True,'inMemoryProxyByteIdentity':True,'tokenRedaction':True,'auditAcceptsKnownLegalFixture':True,'auditRejectsKnownOutsideFixture':True,'engineStarted':False,'listenersStarted':False},indent=2))
