"""Fresh small UI stage; no original stage or resource files are overwritten."""
from pathlib import Path
import argparse, hashlib, json, shutil

root = Path(__file__).resolve().parents[2]
here = Path(__file__).parent
base = root.parent / 'map-current-ui-direct-stage-20261108'

def digest(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--stage', type=Path, required=True)
    args = parser.parse_args()
    stage = args.stage.resolve()
    assert stage.parent == root.parent and not stage.exists(), 'fresh sibling stage only'
    # Keep the original preparation reserve; thin references do not relax it.
    assert shutil.disk_usage(stage.parent).free > 2 * 1024**3 + 150 * 1024**2
    old = json.loads((base / 'receipt.json').read_text())
    passed = json.loads((base / 'PASS.json').read_text())
    assert passed['checks'] == 42 and passed['actualCurrentView'] and not passed['mainInvoked']
    assert len(old['currentSources']) == 21 and not old['olderMainIncluded']
    assert set(p.name for p in (root/'client/UI').glob('ConfiguredWorldMapView*.cs')) == {
        Path(p).name for p in old['currentSources'] if Path(p).name.startswith('ConfiguredWorldMapView')}
    for rel, sha in old['currentSources'].items():
        assert digest(base/'source'/rel) == sha, ('old source receipt', rel)
    for rel, sha in old['assetChecksums'].items():
        assert digest(base/'assets'/rel) == sha, ('asset identity', rel)
    # Snapshot the entire completed stage, not merely the linked directories.
    old_pins = {str(p.relative_to(base)): digest(p) for p in base.rglob('*') if p.is_file()}
    stage.mkdir()
    (stage/'assets').symlink_to(base/'assets', target_is_directory=True)
    (stage/'assemblies').symlink_to(base/'assemblies', target_is_directory=True)
    current = {}
    for rel in old['currentSources']:
        assert 'Main' not in Path(rel).name
        src = root/rel
        dst = stage/'source'/rel
        dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(src, dst)
        current[rel] = digest(src)
    for name in ['Map518ClientMountAdmission.csproj', 'Probe.tscn', 'project.godot']:
        shutil.copyfile(base/name, stage/name)
    shutil.copyfile(here/'Probe.cs', stage/'Probe.cs')
    for name in ['user-data', 'user-config', 'user-cache']:
        (stage/name).mkdir(); (stage/name/'.gdignore').touch()
    receipt = {'currentSources': current, 'assetChecksums': old['assetChecksums'], 'olderMainIncluded': False,
               'immutableBase': str(base), 'immutableBaseFiles': old_pins,
               'probeSha256': digest(stage/'Probe.cs'), 'newPhysicalBytesLimit': 30 * 1024**2,
               'projectUnchanged': digest(stage/'Map518ClientMountAdmission.csproj') == digest(base/'Map518ClientMountAdmission.csproj')}
    (stage/'receipt.json').write_text(json.dumps(receipt, indent=2)+'\n')
    print(json.dumps({'currentSourceFiles': len(current), 'freshStage': str(stage), 'baseUnchanged': True}))

if __name__ == '__main__':
    main()
