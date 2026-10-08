"""Build a distinct female training display using original, pinned Unity curves.
The NEW training attack selects this source clip; original skill/weapon binding
is not inferred. Frozen ordinary female creation assets are never overwritten.
"""
from pathlib import Path
import hashlib, json, shutil, sys, tempfile

root = Path(__file__).resolve().parent
client = root.parents[1]
female = client / 'FemaleSource'
destination = root / 'converted'
destination.mkdir(exist_ok=True)

def identity(path, entry):
    raw = path.read_bytes()
    assert hashlib.sha256(raw).hexdigest() == entry['sha256'], str(path)
    if entry.get('gitBlob'):
        assert hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest() == entry['gitBlob'], str(path)

originals = json.loads((female/'restored-source-manifest.json').read_text())
for entry in originals:
    if entry.get('repository'):
        path = female / entry['local']
    elif entry['path'].startswith('client/assets/'):
        path = client.parent / entry['path']
    else:
        path = female / 'Original' / entry.get('local', entry['path'])
    identity(path, entry)
attack = json.loads((root/'source-manifest.json').read_text())
identity(root/attack['local'], attack)

sys.path.insert(0, str(female/'tools'))
from convert_characters import Export, guid_index
with tempfile.TemporaryDirectory(prefix='female-training-conversion-') as temporary:
    source = Path(temporary)/'source'
    shutil.copytree(female/'Original', source)
    shutil.copy2(root/attack['local'], source/attack['path'])
    export = Export(source, destination, 'player_unity_10212_training', guid_index(source))
    export.add_skeleton(source/'Assets/Resources/Model/skeleton_w1.prefab')
    for part in range(4):
        export.add_prefab_meshes(source/f'Assets/Resources/Model/mod_w1_1010_{part}.prefab')
    for alias, name in [('idle','s_stand1_w1'), ('run','s_move_w1'), ('attack','act_j1_w1')]:
        export.add_animation(source/f'Assets/Resources/{name}.anim', alias)
    report = export.finish()
    assert report['skin_count'] == 4 and report['vertices'] == 746
    assert report['warnings'] == [], report['warnings']
    assert all(value['tracks'] == 123 and value['unmatched_paths'] == [] for value in report['animations'].values())
    assert not report['animations']['attack']['loop']
    report['selectionPolicy'] = 'NEW starter273 training display selects original act_j1_w1; original default-skill and weapon selection not claimed'
    report['engineVerified'] = False
    (root/'conversion-report.json').write_text(json.dumps(report, indent=2)+'\n')

closure=[]
for path in sorted(destination.rglob('*')):
    if not path.is_file(): continue
    raw=path.read_bytes()
    closure.append({'name':str(path.relative_to(destination)), 'bytes':len(raw), 'sha256':hashlib.sha256(raw).hexdigest(), 'gitBlob':hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()})
(root/'resource-closure.json').write_text(json.dumps(closure, indent=2)+'\n')
print(json.dumps({'passed':True,'skins':4,'vertices':746,'animations':report['animations'],'bytes':sum(e['bytes'] for e in closure),'engineVerified':False}))
