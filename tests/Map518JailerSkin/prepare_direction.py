"""Verify source blobs, emit independent analytical expected matrices."""
from pathlib import Path
import base64,hashlib,json,math
root=Path(__file__).resolve().parents[2]
pins=json.loads((root/'docs/map518-client-direction-presentation-20261108/source-pins.json').read_text())
sources={}
for row in pins['files']:
 raw=base64.b64decode(row['rawBase64']);assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==row['gitBlob'];assert hashlib.sha256(raw).hexdigest()==row['sha256'];sources[row['path']]=raw.decode()
s=sources['LocatableController.cs']
for exact in ['m_realDir.y = 0f;', 'm_realQuat = Quaternion.LookRotation(m_realDir);', 'm_MeshObject.transform.rotation = AmendQuat * m_realQuat;', 'AmendQuat = Quaternion.Euler(60f, 0f, 0f);']:
 assert exact in s
assert 'recvPacket.Read(out m_netDirection);' in sources['Locatable.cs']
assert 'base.DirectionReal = unit.GetNetDirection();' in sources['UnitController.cs']
# Independent closed-form Rx(60) * Ry(atan2(x,z)), then D*M*D.
c=math.cos(math.pi/3);s=math.sin(math.pi/3);cases=[]
for d in [[0,0,1],[1,0,0],[0,0,-1],[-1,0,0],[3,17,4],[-4,-9,3]]:
 t=math.atan2(d[0],d[2]);a=math.cos(t);b=math.sin(t)
 m=[[a,0,b],[s*b,c,-s*a],[-c*b,s,c*a]]
 out=[[v*([1,1,-1][i])*([1,1,-1][j]) for j,v in enumerate(row)] for i,row in enumerate(m)]
 cases.append({'serverDirection':d,'expectedColumns':[[out[i][j] for i in range(3)] for j in range(3)]})
r={'cases':cases,'sourceSpawnOToDirectionEstablished':False,'spawnHeadingApplied':False,'mapOpened':False}
(Path(__file__).parent/'resources/direction-cases.json').write_text(json.dumps(r,indent=2)+'\n');print('Three original source blobs verified; six independent direction-vector fixtures emitted.')
