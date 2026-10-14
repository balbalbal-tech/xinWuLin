#!/usr/bin/env python3
"""Real compiled test-adapter shadow-link mutant; production modules remain unchanged."""
from pathlib import Path
import argparse,fcntl,hashlib,importlib.util,json,os,subprocess
P=Path(__file__).resolve().parent
import sys
sys.dont_write_bytecode = True
from output_safety import guard
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--lock-root',type=Path,required=True);a=ap.parse_args();R=a.root.resolve();S=a.sdk.resolve();O=guard(R,a.out,P,[S]);O.mkdir(parents=True,exist_ok=True);(O/"RESULT.json").write_text(json.dumps({"status":"RUNNING","entry":'run_shadow_mutant.py'})+"\n");F=P/'independent'
assert P == R/"docs/gs-player-checker-tail-20261014", "formal script and source must share repository root"
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
s=(R/'tests/GsPlayerCheckerTailComposition/Program.cs').read_text()
s=s.replace('private ulong tailPlayer;','private ulong tailPlayer;\n        private uint shadowLink;')
s=s.replace('tailPlayer = Number(wrapper.GetProperty("playerAddress"));','tailPlayer = Number(wrapper.GetProperty("playerAddress"));\n            shadowLink = ReadLive32(checked(tailPlayer + 0x2fcUL));')
s=s.replace('ev["value_hex"]=value.ToString', 'if (width == 4 && address == checked(tailPlayer + 0x2fcUL)) value = shadowLink; // MUTANT detached stale link read\n            ev["value_hex"]=value.ToString')
(O/'Program.cs').write_text(s)
project=O/'GsPlayerCheckerTailComposition.csproj';project.write_text((R/'tests/GsPlayerCheckerTailComposition/GsPlayerCheckerTailComposition.csproj').read_text().replace('../../server/',str(R/'server')+'/'))
commands=[]
with (a.lock_root/'.sdk-owner.lock').open('a') as owner:
 fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBuildEnableWorkloadResolver='false',MSBUILDDISABLENODEREUSE='1',PYTHONDONTWRITEBYTECODE='1')
 def run(label,args,code=0):
  q=subprocess.run(list(map(str,args)),cwd=O,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(O/(label+'.log')).write_text(q.stdout);commands.append({'label':label,'command':list(map(str,args)),'exitCode':q.returncode});assert q.returncode==code,(label,q.stdout[-5000:])
 run('restore',[S/'dotnet','restore',project,'--configfile',P/'offline.NuGet.Config','--disable-parallel','-p:NuGetAudit=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
 run('build',[S/'dotnet','build',project,'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
 run('run',[S/'dotnet',O/'bin/Release/net8.0/GsPlayerCheckerTailComposition.dll',F/'COMPOSITION_INPUTS.json',O/'actual.json',sha(F/'COMPOSITION_INPUTS.json')])
 run('compare',['python3',P/'compare_exact.py',F/'COMPOSITION_EXPECTED.json',O/'actual.json'],1)
 expected={x['id']:x for x in json.loads((F/'COMPOSITION_EXPECTED.json').read_text())['cases']};actual={x['id']:x for x in json.loads((O/'actual.json').read_text())['cases']}
 e=expected['shared_backing_three_then_explicit_reentry']['visits'][-1];v=actual['shared_backing_three_then_explicit_reentry']['visits'][-1]
 assert e['checkerReturn']=='NegativeLink' and v['checkerReturn']!='NegativeLink' and v['linkAfter']==4294967295
 (O/'RESULT.json').write_text(json.dumps({'status':'BEHAVIORALLY_KILLED','target':'test-only composition adapter shadow link storage','designatedCase':'shared_backing_three_then_explicit_reentry','designatedVisit':3,'expectedCheckerReturn':e['checkerReturn'],'actualCheckerReturn':v['checkerReturn'],'sharedLiveLinkAfter':v['linkAfter'],'compiled':True,'harnessExitCode':0,'actualCases':len(actual),'mutantSourceSha256':sha(O/'Program.cs'),'mutantPeSha256':sha(O/'bin/Release/net8.0/GsPlayerCheckerTailComposition.dll'),'actualSha256':sha(O/'actual.json'),'commands':commands},indent=2)+'\n')
 print('shadow-link composition mutant BEHAVIORALLY_KILLED')
