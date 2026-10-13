#!/usr/bin/env python3
"""Copy only this module/test source into NEW disposable negative-test staging."""
import argparse,pathlib,shutil
p=argparse.ArgumentParser();p.add_argument('--repository',type=pathlib.Path,required=True);p.add_argument('--staging',type=pathlib.Path,required=True);a=p.parse_args()
root=a.repository.resolve();out=a.staging.resolve();assert root!=out
for relative in ['server/GS/Slot7RelationCaller','tests/GsSlot7RelationCaller']:
 for source in (root/relative).glob('*'):
  if source.is_file() and source.suffix in ['.cs','.csproj']:
   dest=out/source.relative_to(root);dest.parent.mkdir(exist_ok=True,parents=True);shutil.copyfile(source,dest)
(out/'.slot7-negative-staging').touch()
print('Prepared only module/test sources, no binary or oracle copy. Run reproduce-tests.sh with GS_REPOSITORY_ROOT pointing here before negatives.')
