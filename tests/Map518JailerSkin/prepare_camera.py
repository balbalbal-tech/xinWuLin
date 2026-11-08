"""Preserve the previously source-verified serialized 518 camera contract."""
import json,hashlib
from pathlib import Path
root=Path(__file__).resolve().parents[2];resources=root/'tests/Map518ClientRendering/resources'
m=json.loads((resources/'manifest.json').read_text());raw=(resources/'map.json').read_bytes();assert hashlib.sha256(raw).hexdigest()==m['files']['map.json']=='aef6b96fe8480c6d5676192ef19916333c2370e510e4e992f9c1b09301210904'
c=json.loads(raw)['camera'];assert c['orthographic'] and c['size']==2*m['sourceCamera']['orthographic size']==7
r={'camera':c,'sourceCameraId':m['sourceCameraId'],'sourceCameraRawSha256':m['sourceCameraRawSha256'],'cameraSizeAlreadyFullHeight':True,'runtimeCameraPoliciesApplied':False,'mapOpened':False,'visualAccepted':False}
(Path(__file__).parent/'resources/camera-binding.json').write_text(json.dumps(r,indent=2)+'\n');print('Original serialized camera size/pose/clipping contract verified.')
