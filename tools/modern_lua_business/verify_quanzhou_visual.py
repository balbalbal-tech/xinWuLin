#!/usr/bin/env python3
"""Verify original Quanzhou/NPC resource bytes and the isolated loader scene.
Headless loading is not a screenshot or authenticated game integration test.
"""
import argparse,hashlib,json,os,pathlib,subprocess
p=argparse.ArgumentParser();p.add_argument('--dotnet',type=pathlib.Path,required=True);p.add_argument('--godot',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
r=pathlib.Path(__file__).resolve().parents[2];out=a.output.resolve()
if out.exists():raise SystemExit('fresh output required')
out.mkdir(parents=True)
closure=json.loads((r/'docs/server-behavior/quanzhou-asset-closure.json').read_text());assert closure['verifiedFiles']==len(closure['files'])==895 and closure['mapTextures']==887
for f in closure['files']:
 name=f['path'];assert name.startswith('client/assets/') and '..' not in pathlib.PurePosixPath(name).parts
 b=(r/name).read_bytes();assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256'],name
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==f['gitBlob'],name
assert sum(f['bytes'] for f in closure['files'])==74751853
font=r/'client/assets/fonts/simhei.ttf';assert hashlib.sha256(font.read_bytes()).hexdigest()=='aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8'
baseline=json.loads((r/'docs/server-behavior/quanzhou-unchanged-code.json').read_text())
for f in baseline:
 b=(r/f['path']).read_bytes();assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==f['sha'],f['path']
env={**os.environ,'DOTNET_ROOT':str(a.dotnet.resolve().parent),'DOTNET_CLI_HOME':str(out/'dotnet-home'),'DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1','XDG_CACHE_HOME':str(out/'cache'),'XDG_CONFIG_HOME':str(out/'config'),'XDG_DATA_HOME':str(out/'data'),'QUANZHOU_VISUAL_OUTPUT':str(out)}
env['PATH']=str(a.dotnet.resolve().parent)+os.pathsep+env.get('PATH','')
for k in ['XDG_CACHE_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME']:pathlib.Path(env[k]).mkdir()
def run(cmd,name):
 q=subprocess.run([str(x) for x in cmd],cwd=r,env=env,capture_output=True,text=True,timeout=240);(out/(name+'.log')).write_text(q.stdout+q.stderr)
 if q.returncode:raise SystemExit(name+' failed; see local log')
 return q.stdout
version=run([a.godot.resolve(),'--version'],'version').strip();assert version=='4.6.3.stable.mono.official.7d41c59c4'
run([a.dotnet.resolve(),'build',r/'client/Jianxia2.Client.csproj','-t:Rebuild','-m:1','--nologo'],'rebuild')
run([a.godot.resolve(),'--headless','--audio-driver','Dummy','--quit-after','30','--path',r/'client','res://QA/QuanzhouVisualAudit.tscn'],'headless')
loaded=json.loads((out/'loaded.json').read_text());assert loaded['map']==10025 and loaded['sourceSprites']==5475 and loaded['sourceTileCells']==113321 and loaded['batches']==6965 and loaded['tilemapBatches']==1490
assert loaded['groundSampled'] and loaded['gsCanonicalAnchor']['transformApplied'] is False and loaded['realPixelScreenshotVerified'] is False
files=['client/QA/QuanzhouVisualAudit.cs','client/QA/QuanzhouVisualAudit.tscn','tools/modern_lua_business/verify_quanzhou_visual.py']
report=dict(godotVersion=version,verifiedOriginalResources=895,resourceBytes=74751853,mapTextures=887,borrowedOriginalFontVerified=True,unchangedOriginalFiles=baseline,headless=loaded,sourceFiles={f:hashlib.sha256((r/f).read_bytes()).hexdigest() for f in files},actualPixels='See QUANZHOU_VISUAL_AUDIT.md and separately inspected native PNG hashes; not inferred from headless loading')
(out/'acceptance.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(report,ensure_ascii=False,indent=2))
