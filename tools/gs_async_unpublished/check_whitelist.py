#!/usr/bin/env python3
"""Verify frozen source payload and the zero-edit production boundary."""
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
DOC=ROOT/'docs/gs-foundation/async-unpublished-owner'
def main():
    w=json.loads((DOC/'whitelist.json').read_text()); expected=set(w['files'])
    actual={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file() and not any(x in p.relative_to(ROOT).parts for x in ['runtime','__pycache__','.git'])}
    if expected!=actual: raise ValueError('inventory mismatch: '+repr(sorted(expected^actual)))
    hashes={}
    for line in (DOC/'PAYLOAD.sha256').read_text().splitlines():
        h,p=line.split('  ',1); hashes[p]=h
    manifest='docs/gs-foundation/async-unpublished-owner/PAYLOAD.sha256'
    if set(hashes)!=expected-{manifest}: raise ValueError('manifest inventory')
    for path,h in hashes.items():
        if hashlib.sha256((ROOT/path).read_bytes()).hexdigest()!=h: raise ValueError('hash '+path)
    baseline=json.loads((DOC/'baseline.json').read_text())
    if baseline['sharedProductionChanges']!=0: raise ValueError('shared scope changed')
    for item in baseline['unchangedFiles']:
        if hashlib.sha256((ROOT/item['path']).read_bytes()).hexdigest()!=item['sha256']: raise ValueError('baseline delta '+item['path'])
        if hashlib.sha256((DOC/'before'/item['path']).read_bytes()).hexdigest()!=item['sha256']: raise ValueError('before delta '+item['path'])
    old={i['path'] for i in baseline['unchangedFiles']}
    additions=sorted(p for p in expected if p.startswith('server/') and p not in old)
    if additions!=['server/GS/AsyncStream/New_UnpublishedAsyncArena.cs']: raise ValueError('production additions')
    print(json.dumps(dict(files=len(expected),newProductionFiles=len(additions),sharedProductionChanges=0,manifestSha256=hashlib.sha256((DOC/'PAYLOAD.sha256').read_bytes()).hexdigest()),sort_keys=True))
if __name__=='__main__': main()
