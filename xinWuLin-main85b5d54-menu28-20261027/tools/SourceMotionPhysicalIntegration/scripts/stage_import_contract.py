from pathlib import Path
import json,hashlib,shutil,xml.etree.ElementTree as E
W=Path.cwd();T=W/'new-world-source-motion-host-r2-20261026';D=T/'build/client';O=W/'new-world-combat-source-motion-r2-20261026';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert sha(O/'manifest.json')=='2ddb16ca4e43d214f1bf5fa10c01bef8d5687e7301981c0ccc4fa1e336d8684f'
for r in json.load(open(O/'manifest.json'))['entries']:assert sha(O/r['path'])==r['sha256']
for p in (O/'overlay/client').rglob('*.cs'):q=D/p.relative_to(O/'overlay/client');q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
p=D/'Client.csproj';tree=E.parse(p);root=tree.getroot();g=E.SubElement(root,'ItemGroup');E.SubElement(g,'Compile',Include='Business/NewWorldImportedMotionContract.cs');E.indent(tree);tree.write(p,encoding='utf-8',xml_declaration=True)
R=T/'results/import-contract';R.mkdir(exist_ok=True)
for p in (O/'evidence').iterdir():
 if p.is_file():shutil.copyfile(p,R/p.name)
(T/'results/import-contract-manifest.json').write_text(json.dumps(dict(status='PASS',manifestPath=str((O/'manifest.json').relative_to(W)),manifestSha256=sha(O/'manifest.json'),stagedFiles=[dict(path=str(p.relative_to(D)),sha256=sha(p)) for p in [D/'Business/NewWorldImportedMotionContract.cs',D/'World/ActorView.NewWorldSourceMotion.cs']],sourceAssetsChanged=False),indent=2)+'\n')
print('PASS exact frozen r2 two-file patch staged')
