#!/usr/bin/env python3
"""Serial real loopback suite. Use only while holding the parent's .NET window."""
import argparse,json,os,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/mixed-accept/evidence'
def main():
 p=argparse.ArgumentParser();p.add_argument('--configuration',choices=['Debug','Release'],required=True);p.add_argument('--label',default='first');a=p.parse_args()
 dotnet=os.environ.get('DOTNET','dotnet');rows=[]
 for stage,args in [('build',['build','tests/GsFoundation.MixedAccept/GsFoundation.MixedAccept.Tests.csproj','-c',a.configuration,'-m:1','-p:UseSharedCompilation=false']),('run',[f'runtime/gs-foundation/mixed-accept/bin/tests/{a.configuration}/net8.0/GsFoundation.MixedAccept.Tests.dll'])]:
  proc=subprocess.run([dotnet]+args,cwd=ROOT,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=180)
  (DOC/f'{a.label}-{a.configuration}-{stage}.txt').write_text(proc.stdout)
  row={'stage':stage,'configuration':a.configuration,'exit':proc.returncode,'tail':proc.stdout.strip().splitlines()[-12:]};rows.append(row);print(json.dumps(row),flush=True)
  (DOC/f'{a.label}-{a.configuration}-results.json').write_text(json.dumps(rows,indent=2)+'\n')
  if proc.returncode:raise SystemExit(proc.returncode)
if __name__=='__main__':main()
