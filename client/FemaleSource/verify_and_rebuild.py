"""Rebuild the finite female display model from inert, pinned Unity YAML.
No GS, original Lua, Unity assemblies, or network access is executed.
"""
from pathlib import Path
import hashlib,json,sys,tempfile

root=Path(__file__).resolve().parent
source=root/'Original'
production=root.parent/'assets/characters'
for entry in json.loads((root/'restored-source-manifest.json').read_text()):
    if entry.get('repository'):
        path=root/entry['local']
    elif entry['path'].startswith('client/assets/'):
        path=root.parent.parent/entry['path']
    else:
        path=source/entry.get('local',entry['path'])
    raw=path.read_bytes()
    assert hashlib.sha256(raw).hexdigest()==entry['sha256'],str(path)
    if 'gitBlob' in entry:
        assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==entry['gitBlob'],str(path)
sys.path.insert(0,str(root/'tools'))
from convert_characters import Export,guid_index
with tempfile.TemporaryDirectory(prefix='female-model-check-') as temp:
    out=Path(temp)
    exporter=Export(source,out,'player_unity_10212',guid_index(source))
    exporter.add_skeleton(source/'Assets/Resources/Model/skeleton_w1.prefab')
    for part in range(4):exporter.add_prefab_meshes(source/f'Assets/Resources/Model/mod_w1_1010_{part}.prefab')
    for alias,name in [('idle','s_stand1_w1'),('run','s_move_w1')]:exporter.add_animation(source/f'Assets/Resources/{name}.anim',alias)
    report=exporter.finish()
    assert report['skin_count']==4 and report['warnings']==[]
    assert all(a['tracks']==123 and not a['unmatched_paths'] for a in report['animations'].values())
    for entry in json.loads((root/'resource-closure.json').read_text())['player_unity_10212']:
        assert (out/entry['name']).read_bytes()==(production/entry['name']).read_bytes(),entry['name']
for entries in json.loads((root/'resource-closure.json').read_text()).values():
    for entry in entries:
        path=production/entry['name'];raw=path.read_bytes()
        assert len(raw)==entry['bytes'] and hashlib.sha256(raw).hexdigest()==entry['sha256'],entry['name']
print(json.dumps({'success':True,'skins':4,'idleTracks':123,'runTracks':123,'scope':'exact source and converted display closure; not engine visual QA'}))
