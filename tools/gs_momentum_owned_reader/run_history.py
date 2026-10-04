#!/usr/bin/env python3
"""Restore exact historical sources; do not repin any prior manifest."""
import argparse,hashlib,importlib.util,json,os,shutil,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/momentum-owned-reader/evidence'
def main():
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);p.add_argument('--elf',required=True,type=Path);p.add_argument('--packages',required=True,type=Path);p.add_argument('--loose-npcs',required=True,type=Path);a=p.parse_args();dest=a.output.resolve();dest.relative_to((ROOT/'runtime').resolve())
 if dest.exists():raise ValueError('fresh historical output required')
 manifest='docs/gs-foundation/ini-clear-recycle/evidence/delivery-whitelist.json';m=json.loads((ROOT/manifest).read_text());old=dest/'ini';paths={r['path'] for key in ['newFiles','changedFiles','dependencies'] for r in m[key]}|{manifest}
 before={'server/GS/MomentumGeneral/Recovered_MomentumGeneral.cs':E/'General.before.cs.txt','server/GS/MomentumSpecified/New_MomentumSpecified.cs':E/'Specified.before.cs.txt'}
 for rel in paths:q=old/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(before.get(rel,ROOT/rel),q)
 def run(cmd,name,cwd):
  r=subprocess.run([str(x) for x in cmd],cwd=cwd,text=True,capture_output=True);out=(r.stdout+r.stderr).replace(str(ROOT),'<staging>');(dest/(name+'.txt')).write_text(out);print(name+f' exit{r.returncode}:\n'+'\n'.join(out.rstrip().splitlines()[-6:]),flush=True)
  if r.returncode:raise ValueError(name)
 run([sys.executable,'-B','tools/gs_ini_clear_recycle/check_whitelist.py','--published-root',old],'strict-134-file-original-resource-snapshot',old)
 run([sys.executable,'-B','tools/gs_ini_clear_recycle/run_checks.py','--elf',a.elf.resolve(),'--packages',a.packages.resolve(),'--loose-npcs',a.loose_npcs.resolve()],'original-resource-and-nine-suites-both-configurations',old)
 bridge=old/'runtime/older-manifests'
 run([sys.executable,'-B','tools/gs_ini_clear_recycle/prepare_history.py','--output',bridge],'strict-102-file-specified-and-config-identity',old)
 run([sys.executable,'-B','tools/gs_momentum_specified/prepare_historical_general.py','--output',bridge/'specified/runtime/general-history'],'strict-32-file-general-identity',bridge/'specified')
 run(['sha256sum','-c','docs/gs-foundation/config-dotnet/FROZEN.sha256'],'strict-original-config-identity',bridge/'config')
 print('PASS: exact old134-file source snapshot and all old behavior both configurations; earlier102/32/Config strict identity bridges unchanged')
if __name__=='__main__':main()
