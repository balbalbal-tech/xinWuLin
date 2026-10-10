"""Prepare the exact bounded data-only SOURCE_ROOT for CombatTestHost.

Read a complete repository checkout and copy only fixed manifest paths into a
new directory. No account, save, build output, network or game process is used.
"""
from pathlib import Path
import argparse,hashlib,json,shutil

def digest(path):
    h=hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda:stream.read(1024*1024),b''):h.update(block)
    return h.hexdigest()

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('repo_root',type=Path)
    parser.add_argument('new_fixture_directory',type=Path)
    args=parser.parse_args()
    repo=args.repo_root.resolve(strict=True)
    destination=args.new_fixture_directory.resolve()
    if destination.exists():raise SystemExit('Refusing to overwrite an existing fixture or save directory.')
    if destination==repo or repo.is_relative_to(destination):raise SystemExit('Fixture destination cannot contain the repository.')
    manifest=repo/'docs/combat-test-server-20261010/ASSET_DEPENDENCIES.json'
    data=json.loads(manifest.read_text(encoding='utf-8'))
    assets=data['clientAssets']
    if len(assets)!=402:raise SystemExit('Expected exactly 402 client asset records.')
    allowed_server=(
        'server-business/ModernLua/data/npc-learning/',
        'server-business/Online/Adventure/Resources/',
        'server-business/Online/CombatTestMap/Resources/',
        'server-business/Online/CombatTestItems/Resources/',
    )
    server=data['serverFixtureFiles']
    if any(not row['path'].startswith(allowed_server) for row in server):raise SystemExit('Unexpected server fixture scope.')
    rows=assets+server
    expected={}
    for row in rows:
        name=row['path'];relative=Path(name)
        if relative.is_absolute() or '..' in relative.parts or name in expected:raise SystemExit('Invalid or duplicate fixture path: '+name)
        if row in assets and not name.startswith('client/assets/'):raise SystemExit('Unexpected client asset scope.')
        source=(repo/relative).resolve(strict=True)
        if not source.is_relative_to(repo) or not source.is_file():raise SystemExit('Fixture source escapes repository: '+name)
        if source.stat().st_size!=row['bytes'] or digest(source)!=row['sha256']:raise SystemExit('Missing or mismatched fixture source: '+name)
        expected[name]=row
    # All checks precede creating output; copying remains byte-preserving.
    destination.mkdir(parents=True,exist_ok=False)
    for name,row in expected.items():
        target=destination/name;target.parent.mkdir(parents=True,exist_ok=True)
        shutil.copyfile(repo/name,target)
        if target.stat().st_size!=row['bytes'] or digest(target)!=row['sha256']:raise SystemExit('Copied fixture mismatch: '+name)
    actual={p.relative_to(destination).as_posix() for p in destination.rglob('*') if p.is_file()}
    if actual!=set(expected):raise SystemExit('Fixture output contains an unexpected or missing file.')
    print(json.dumps({'passed':True,'files':len(actual),'clientAssets':len(assets),'serverResources':len(server),'bytes':sum(x['bytes'] for x in rows)},sort_keys=True))

if __name__=='__main__':main()
