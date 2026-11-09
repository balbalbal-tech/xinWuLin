from pathlib import Path
import hashlib, json, os, shutil, sys
stage = Path(sys.argv[1]).resolve()
receipt = json.loads((stage/'receipt.json').read_text())
base = Path(receipt['immutableBase'])
current = {}
for p in base.rglob('*'):
    if p.is_file():
        with p.open('rb') as f:
            current[str(p.relative_to(base))] = hashlib.file_digest(f, 'sha256').hexdigest()
assert current == receipt['immutableBaseFiles'], 'completed stage/resources/dependencies must remain byte-identical'
sizes = {}
for candidate in stage.parent.glob('map-coordinate-native-thin-stage*-20261109'):
    size = 0
    for directory, dirs, files in os.walk(candidate, followlinks=False):
        for name in files:
            p = Path(directory)/name
            if not p.is_symlink(): size += p.stat().st_size
    sizes[candidate.name] = size
size = sum(sizes.values())
assert size <= receipt['newPhysicalBytesLimit'], (size, 'all attempts together <=30MiB')
assert shutil.disk_usage(stage).free >= 2 * 1024**3, '2GiB retained'
result = {'completedBaseByteIdentical': True, 'allAttemptFileBytes': size, 'stages': sizes, 'limitBytes': receipt['newPhysicalBytesLimit']}
(stage/'post-run-integrity.json').write_text(json.dumps(result, indent=2)+'\n')
print(json.dumps(result))
