#!/usr/bin/env python3
"""Static contract checks only. Does not execute client/GS or touch a runtime."""
import hashlib,json,re,struct
from pathlib import Path
P=Path(__file__).resolve().parent
C=json.loads((P/'MOVEMENT_WIRE_CONTRACT.json').read_text())
M=json.loads((P/'SOURCE_MANIFEST.json').read_text())
passed=[]
def ck(name,condition):
    if not condition: raise AssertionError(name)
    passed.append(name)
for f in M['files']:
    b=(P/'source'/f['path']).read_bytes()
    ck('sha256:'+f['path'],hashlib.sha256(b).hexdigest()==f['sha256'])
    ck('gitblob:'+f['path'],hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==f['git_blob_sha'])
ck('source count',len(M['files'])==29)
ck('packet direction uniqueness',len({(x['opcode'],x['direction']) for x in C['packets']})==28)
for x in C['packets']:
    for e in x['evidence']:
        lines=(P/'source'/e['file']).read_text().splitlines()
        a,b=e['lines'];ck(f"evidence:{x['opcode']}/{x['direction']}/{e['file']}:{a}-{b}",1<=a<=b<=len(lines))
        ck('pinned:'+e['url'],C['ref'] in e['url'])
def source(name):return (P/'source'/name).read_text()
def ordered(name,tokens):
    s=source(name);i=0
    for token in tokens:
        i=s.find(token,i);ck('source token:'+name+':'+token,i>=0);i+=len(token)
ordered('NetworkTransform.cs',['public void FromNetPacket','Read(out positionS)','Read(out position)','Read(out rotation)','Read(out speed)','Read(out speedY)','Read(out state)','Read(out subState)','Read(out enterState)','Read(out isSwimming)','Read(out int value)','Read(out Vector3 arg)'])
ordered('NetworkTransform.cs',['public void ToNetPacket','Write(positionS)','Write(position)','Write(rotation)','Write(speed)','Write(speedY)','Write(state)','Write(subState)','Write(enterState)','Write(isSwimming)','Write(path.Count)','Write(path[i])'])
ordered('NetworkPosition.cs',['public void ToNetPacket','Write(positionS)','Write(position)','Write(angleY)'])
ordered('PathMoveComponent.cs',['public void WriteToCreateUpdateMovePacket4Hero','Write(m_tgtPos)','Write(m_keepDist)','Write(m_iMovePathCount)','Write((uint)Math.Max(m_fMovePath.Count - (int)m_iMovePathCount, 0))','Write(m_fMovePath[i])'])
ordered('PathMoveComponent.cs',['public void ReadFromCreateUpdateMovePacket','Read(out m_facePos)','Read(out m_tgtPos)','Read(out m_keepDist)','Read(out m_iMovePathCount)','Read(out uint value)','Read(out Vector3 arg)'])
ordered('MoveProver.cs',['private void SendAllAllPathFrags','netPacket.Write(num)','netPacket.Write(MoveSpeedReal)','netPacket.Write(SpeedSyncInst)','netPacket.Write(allPathFrag2.pos)','netPacket.Write(allPathFrag2.dir)','netPacket.Write(allPathFrag2.costTime)'])
ordered('PlayerController.cs',['if (Hero.Instance.Guid == base.Guid)','else','m_RemotePlayerComponent = base.gameObject.AddComponent<RemotePlayerComponent>()'])
reg=source('GameSessionHandler.cs')
for op in [6,47,48,49,50,51,52,53,56,63,64,215,216,217,218,219,220,221]: ck('receiver opcode:'+str(op),f'handlers_[{op}] =' in reg)
ck('network transform fixed58',struct.calcsize('<9f2f2i??i')==58)
ck('network position28',struct.calcsize('<7f')==28)
ck('player path base24',struct.calcsize('<3ffII')==24)
ck('proof fragment28',struct.calcsize('<7f')==28)
by={(x['opcode'],x['direction']):x for x in C['packets']}
expected={(47,'C2S'):'52 + 12*N',(47,'S2C'):'60 + 12*N',(48,'C2S'):'32',(48,'S2C'):'40',(49,'C2S'):'29',(49,'S2C'):'36',(52,'C2S'):'63 + 12*N',(52,'S2C'):'71 + 12*N',(53,'C2S'):'33',(53,'S2C'):'41',(215,'S2C'):'68 + 12*N'}
for key,n in expected.items():ck('size:'+str(key),by[key]['payload_bytes']==n)
ck('49 direction difference',by[49,'C2S']['fields'][-1]['name']=='keepServerMoving' and all(f['name']!='keepServerMoving' for f in by[49,'S2C']['fields']))
ck('52 two booleans',all(sum('enterState' in f['name'] for f in by[52,d]['fields'])==2 for d in ['C2S','S2C']))
ck('guid8',C['definitions']['ObjGUID']['size']==8)
# Explicit LE target-profile byte examples; not captured historical traffic.
def vec(x,y,z):return struct.pack('<3f',x,y,z)
g=struct.pack('<Q',0x1234000b01020304)
ck('guid raw UID TID SID',g.hex()=='040302010b003412')
p=vec(1,0,2);d=vec(0,0,1);t=vec(5,0,6)
path=struct.pack('<I',7)+p+d+t+struct.pack('<fII',0.0,3,1)+t
ck('path c2s len one remaining point',len(path)==64)
ck('path c2s nonzero index',struct.unpack_from('<II',path,44)==(3,1))
stop=struct.pack('<I',7)+p+d+b'\0'
nt=vec(1,0,2)+vec(1,0,2)+vec(0,90,0)+struct.pack('<ffii??i',2,0,0,0,True,False,0)
manual=struct.pack('<I',7)+nt+b'\0'
ck('manual52 inner true outer false',manual[56]==1 and manual[-1]==0 and len(manual)==63)
np=p+p+struct.pack('<f',90)
manualstop=struct.pack('<I',7)+np+b'\1'
proof=struct.pack('<ffI',0.1,2.0,7)+p+d+struct.pack('<f',0.1)
ck('proof no count40',len(proof)==40)
# Contract-only conservative validators; these are NOT the historical server.
def frame(op,b):
    total=4+len(b)
    if not 4<=total<=65535: raise ValueError('frame length')
    return struct.pack('<HH',total,op)+b
for size in [65532,65536]:
    try: frame(47,b'\0'*size)
    except ValueError: ck('oversize frame rejected:'+str(size),True)
    else: ck('oversize frame rejected:'+str(size),False)
def safe_path_count(payload,base=52):
    if len(payload)<base: return False
    count=struct.unpack_from('<I',payload,base-4)[0]
    return count>0 and count<=(65535-4-base)//12 and len(payload)==base+count*12
ck('valid one point path',safe_path_count(path))
ck('truncated path rejected',not safe_path_count(path[:-1]))
ck('zero path rejected',not safe_path_count(path[:48]+struct.pack('<I',0)))
ck('huge count rejected',not safe_path_count(path[:48]+struct.pack('<I',0xffffffff)+path[52:]))
goldens=[]
for op,direction,b in [(47,'C2S',path),(47,'S2C',g+path),(49,'C2S',stop),(49,'S2C',g+stop[:-1]),(52,'C2S',manual),(52,'S2C',g+manual),(53,'C2S',manualstop),(53,'S2C',g+manualstop),(54,'C2S',proof),(56,'S2C',struct.pack('<IIf',7,99,2)),(57,'C2S',struct.pack('<II',7,99)),(64,'S2C',g+p+d)]:
    raw=frame(op,b);goldens.append(dict(opcode=op,direction=direction,payload_bytes=len(b),frame_bytes=len(raw),hex=raw.hex(),origin='synthetic static LE profile, not captured packet'))
(P/'SYNTHETIC_LE_GOLDENS.json').write_text(json.dumps(goldens,indent=2)+'\n')
result=dict(status='PASS',checks=len(passed),source_files=29,schemas=28,goldens=len(goldens),executed_client=False,executed_gs=False,runtime_modified=False,scope='source identity/order/field-length/synthetic byte invariants; not client/server interop',checks_passed=passed)
(P/'VERIFICATION.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k!='checks_passed'},indent=2))
