#!/usr/bin/env python3
"""Copy only verification sources into a fresh disposable directory; no builds."""
from pathlib import Path
import argparse,shutil
p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);a=p.parse_args()
repo=Path(__file__).resolve().parents[2];out=a.output.resolve()
assert not out.exists(), 'Use a fresh staging directory'
assert out != repo and repo not in out.parents, 'Place disposable staging outside the source tree'
subtrees=['server/GS/IndexedAttributeHelpers','tests/GsIndexedAttributeHelpers','server/GS/Slot0AttributeCaller','server/GS/ScalarPairAttributeHelpers','server/GS/AttributePackets','server/GS/CacheReset','tests/GsSlot0AttributeCaller','tests/GsScalarPairAttributeHelpers','tests/GsAttributePackets','tests/GsCacheReset']
for subtree in subtrees:
 assert (repo/subtree).is_dir(),subtree
for subtree in subtrees:shutil.copytree(repo/subtree,out/subtree)
(out/'.slot0-negative-staging').write_text('Disposable source copies for slot0 semantic mutation tests.\n')
print(out)
