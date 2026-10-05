#!/usr/bin/env python3
"""Read-only exact finite source/evidence inventory; no native or managed execution."""
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-92980-contract/evidence'
MANIFEST=DOC+'/delivery-whitelist.json'
NEW={
'docs/gs-foundation/player-92980-contract/README.md',
DOC+'/contract.json',DOC+'/function-spans.json',DOC+'/dependency-pins.json',DOC+'/verification-summary.json',
'tools/gs_player_92980_contract/verify_elf.py','tools/gs_player_92980_contract/check_whitelist.py'}
def require(ok,message):
    if not ok:raise ValueError(message)
def sha(raw):return hashlib.sha256(raw).hexdigest()
def main():
    m=json.loads((ROOT/MANIFEST).read_text());deps=json.loads((ROOT/DOC/'dependency-pins.json').read_text())
    require(m['schemaVersion']==1 and m['newFiles']==sorted(NEW),'exact seven new paths')
    require(m['dependencyHashes']==deps and len(deps)==3,'three existing dependencies')
    require(m['limits']==dict(managedImplementation=False,managedBuilds=0,sharedProductionChanges=0,inventoryReduction=0,independentUnresolvedCount=12,prior910d0CleanupKnowledge='Unknown'),'static-only boundary')
    expected=NEW|set(deps);require(set(m['files'])==expected,'exact content whitelist')
    actual={p.relative_to(ROOT).as_posix() for p in ROOT.rglob('*') if p.is_file()};require(actual==expected|{MANIFEST},'no unlisted files/binaries/cache')
    for rel,row in m['files'].items():
        p=ROOT/rel;require(not p.is_symlink() and p.is_file(),'regular source file');raw=p.read_bytes()
        require(row==dict(bytes=len(raw),sha256=sha(raw)),'exact file size/hash '+rel)
        if rel in deps:require(row['sha256']==deps[rel],'unchanged dependency '+rel)
    print('PASS: 11 exact files; 7 new + 3 unchanged dependencies + manifest; zero managed code or shared delta')
if __name__=='__main__':main()
