#!/usr/bin/env python3
"""Regression fixture only: fresh isolated source candidate, never an existing save."""
import argparse, hashlib, json, pathlib, shutil
p=argparse.ArgumentParser();p.add_argument('--root',required=True,type=pathlib.Path);p.add_argument('--destination',required=True,type=pathlib.Path);p.add_argument('--source-root',required=True,type=pathlib.Path);a=p.parse_args()
root=a.root.resolve();dest=a.destination.resolve();source=a.source_root.resolve()
if dest.exists() or source.exists() or dest.is_relative_to(root) or source.is_relative_to(root):raise SystemExit('fresh external candidate/source paths required')
shutil.copytree(root,dest,ignore=shutil.ignore_patterns('bin','obj','.godot','.git','__pycache__'))
mf=dest/'config/ordinary-mp-domains.json';m=json.loads(mf.read_text());resources=root/'server-business/Online/CombatSkills/Resources'
if m['sourceProfile']!='original-gs':raise SystemExit('original test baseline required')
for entry in [m['helper']]+[r['source'] for r in m['rows']]:
 rel=pathlib.PurePosixPath(entry['localPath'])
 if rel.is_absolute() or '..' in rel.parts:raise SystemExit('source path')
 raw=(resources/rel).read_bytes()
 if hashlib.sha256(raw).hexdigest()!=entry['sha256'] or len(raw)!=entry['bytes']:raise SystemExit('baseline source pin')
 q=source/rel;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(raw)
row=next(r for r in m['rows'] if r['skillId']==107)['source'];f=source/row['localPath'];raw=f.read_bytes()
# Known regression input edit, not a production per-skill debit implementation.
old=b'{"cost_mana_point",{{1,4},{4,5},{5,5}}}';new=b'{"cost_mana_point",{{1,9},{4,5},{5,5}}}'
if raw.count(old)!=1:raise SystemExit('test input anchor')
raw=raw.replace(old,new);f.write_bytes(raw);row.update(bytes=len(raw),sha256=hashlib.sha256(raw).hexdigest(),gitBlob=hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest())
m['sourceProfile']='NEW-isolated-unpublished-cost9-test-derived-from-original-gs';mf.write_text(json.dumps(m,ensure_ascii=False,indent=2)+'\n')
print('PREPARED isolated cost9 candidate; original embedded Lua and all original outputs untouched; run actual updater --source-root --verify-host next')
