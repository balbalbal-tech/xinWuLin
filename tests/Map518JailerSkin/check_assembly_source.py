"""Verify the original mobile controller and exact exported socket provenance."""
from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2]
doc=root/'docs/map518-jailer-source-assembly-20261108'
pin=json.loads((doc/'SOURCE.json').read_text());raw=(doc/'CreatureController.cs.txt').read_bytes()
assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==pin['gitBlob']=='69ecdd898da7ca27065cd2ab31b180933487e3d6'
assert hashlib.sha256(raw).hexdigest()==pin['sha256']
s=raw.decode();start=s.index('private void LoadWeaponR(');end=s.index('public void SetColider(',start);method=s[start:end]
for line in ['base.allGOs.TryGetValue("$youshou", out var value)','AddressableManager.Instance.Instantiate(resourceDBPath, value.gameObject','obj.transform.localPosition = Vector3.zero;','obj.transform.localRotation = Quaternion.identity;']:
 assert line in method
resources=Path(__file__).parent/'resources';g=json.loads((resources/'npc_10092.gltf').read_text())
nodes=[n for n in g['nodes'] if n.get('extras',{}).get('sourceTransformPathId')==pin['socketSourceTransformPathId']]
assert len(nodes)==1 and nodes[0]['name']==pin['socketName']=='$youshou'
proof=json.loads((resources/'source-proof.json').read_text())['models'][0]['source']
assert proof['legacyAnimation']['defaultClip']=='stand' and proof['legacyAnimation']['playAutomatically'] is True
assert {a['name'] for a in g['animations']}=={'stand','relax'}
assert all(a['extras']['sourceWrapMode']==2 and a['extras']['loop'] for a in g['animations'])
print('Pinned original mobile controller, exact socket and legacy playback source verified.')
