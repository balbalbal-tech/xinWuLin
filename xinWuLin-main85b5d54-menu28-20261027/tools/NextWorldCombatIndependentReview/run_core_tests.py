#!/usr/bin/env python3
"""Portable core audit and deliberate null-guard mutation. No listeners or game execution."""
import argparse,datetime,json,os,pathlib,subprocess
R=pathlib.Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--dotnet',default=os.environ.get('DOTNET','dotnet'));a=ap.parse_args()
out=R/'verification-runs'/datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%dT%H%M%SZ');out.mkdir(parents=True)
env=os.environ|{'DOTNET_GENERATE_ASPNET_CERTIFICATE':'false','DOTNET_CLI_TELEMETRY_OPTOUT':'1'}
project=R/'IndependentCombatReview.csproj';dll=R/'build-artifacts/bin/Debug/net8.0/IndependentCombatReview.dll'
mutant=R/'build-artifacts/mutation-null-guards-removed';mutant.mkdir(parents=True,exist_ok=True)
for p in (R/'snapshots/scalar-identity-v2').glob('*.cs'):
 s=p.read_text()
 if p.name=='WorldCombatCore.cs':
  assert s.count('owner is null||handle is null||')==2
  s=s.replace('owner is null||handle is null||','')
 (mutant/p.name).write_text(s)
results=[]
for name,path,expected in [('fixed',R/'snapshots/scalar-identity-v2',[]),('deliberate-null-guard-removal',mutant,['no_null_authentication_bypass']),('fixed-restored',R/'snapshots/scalar-identity-v2',[])]:
 with (out/(name+'-build.log')).open('w')as f:
  subprocess.run([a.dotnet,'build',str(project),'--configfile',str(R/'NuGet.Config'),'--nologo','-m:1','--disable-build-servers','-p:UseSharedCompilation=false','-p:ReviewSnapshot='+str(path)],env=env,stdout=f,stderr=subprocess.STDOUT,check=True)
 p=subprocess.run([a.dotnet,str(dll),str(R/'config/monster1087-registry.v1.json')],env=env,capture_output=True,text=True)
 (out/(name+'-tests.json')).write_text(p.stdout)
 d=json.loads(p.stdout);failed=[x['name']for x in d['tests']if not x['passed']]
 assert failed==expected,(name,failed,expected)
 assert p.returncode==(1 if expected else 0)
 results.append({'name':name,'expectedFailures':expected,'actualFailures':failed,'tests':len(d['tests']),'exitCode':p.returncode})
receipt={'status':'PASS','runs':results,'mutationIsDeliberateNotHistoricalProduction':True,'usesFakeJournalAndGeometry':True,'realHostOrDurabilityVerified':False}
(out/'receipt.json').write_text(json.dumps(receipt,indent=2)+'\n');(R/'latest-verification.json').write_text(json.dumps({'path':str(out.relative_to(R)),'receipt':receipt},indent=2)+'\n');print(json.dumps(receipt))
