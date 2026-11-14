#!/usr/bin/env python3
"""Run only isolated envelope/DTO checks. Requires fixed source checkout and SDK8; no network or app startup."""
import argparse,hashlib,json,os,signal,subprocess,time,datetime
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--root',required=True);p.add_argument('--dotnet',required=True);a=p.parse_args();r=Path(a.root).resolve();sdk=Path(a.dotnet).resolve();out=r/'checks-new';out.mkdir(exist_ok=True)
def text(path):return (r/'source'/path).read_text()
def braced(s,marker):
 start=s.index(marker);i=s.index('{',start);depth=1;j=i+1
 while depth:
  depth+=(s[j]=='{')-(s[j]=='}');j+=1
 return s[start:j]
def record(s,marker):
 start=s.index(marker);return s[start:s.index(';',start)+1]
proto=text('shared/Protocol.cs');adv=text('shared/AdventureProtocol.cs');ae=text('client/Business/AdventureEnvelope.cs')
parts=['using System.Text.Json;\nusing System.Text.Json.Serialization.Metadata;\nnamespace Jianxia2.Shared {',braced(proto,'public static class WireJson'),braced(proto,'public record Versioned'),braced(proto,'public readonly record struct Vec3'),record(adv,'public sealed record AdventureCreationChoice'),braced(adv,'public sealed record AdventurePlayerSummary'),record(adv,'public sealed record AdventureVisibleNpc')]
for file,marker in [('SourceItemLocationContract.cs','public sealed record SourceItemLocationReceipt'),('MobileTaskCashContract.cs','public sealed record MobileTaskCashReceipt'),('SourceItemGrantContract.cs','public sealed record SourceItemGrantReceiptView')]:parts.append(record(text('shared/'+file),marker))
parts+=['}','namespace Jianxia2.Client.Business { internal static class AdventureEnvelope {',braced(ae,'internal static bool Object'),'internal static bool PlayerValid(Jianxia2.Shared.AdventurePlayerSummary? value) => throw new NotSupportedException("player/world branch outside envelope test");','}}']
(out/'Extracted.cs').write_text('\n'.join(parts)+'\n');(out/'Globals.cs').write_text('global using System; global using System.IO; global using System.Linq; global using System.Collections.Generic; global using System.Threading; global using System.Threading.Tasks;\n')
refs=sorted((sdk.parent/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert refs
files=[r/'source/shared'/n for n in ['StarterStoryProtocol.cs','TaskJournalProtocol.cs','Quest283Protocol.cs','Quest283StoryBridge.cs','OrdinaryStorageNpcIdentity.cs','FrameCodec.cs']]+[out/'Extracted.cs',out/'Globals.cs',r/'qa/Checks.cs']
inputs=files+refs+sorted((r/'source').rglob('*.cs'))+[r/'before/StarterStoryEnvelope.cs',r/'candidate/client/Business/StarterStoryEnvelope.cs'];pins={str(p.relative_to(r)) if p.is_relative_to(r) else 'sdk-ref/'+p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in inputs}
(r/'qa/PINS.json').write_text(json.dumps({'fixed_main':'1fd4153db4ac338fa267ed3fe2a130929643b1d0','inputs':pins},indent=2)+'\n')
env=dict(os.environ,DOTNET_GCHeapHardLimit='0x20000000',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1');start=time.monotonic();result={'started_utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'scope':'isolated complete StarterStoryEnvelope + actual DTOs/receipt helpers; extracted exact WireJson/Versioned/Vec3/DTOs/Object. Uncalled PlayerValid and source-world target constructor throw. No service, Store, Main, engine or compiled game/API output executed.','stages':[]}
def run(name,argv):
 t=time.monotonic();q=subprocess.Popen(argv,stdout=subprocess.PIPE,stderr=subprocess.PIPE,env=env,start_new_session=True)
 try:stdout,stderr=q.communicate(timeout=max(1,20-(time.monotonic()-start)));timeout=False
 except subprocess.TimeoutExpired:os.killpg(q.pid,signal.SIGKILL);stdout,stderr=q.communicate();timeout=True
 (out/(name+'.stdout')).write_bytes(stdout);(out/(name+'.stderr')).write_bytes(stderr)
 result['stages'].append({'name':name,'exit_code':q.returncode,'timeout':timeout,'elapsed_seconds':time.monotonic()-t,'stdout':stdout.decode(),'stderr':stderr.decode()})
 if q.returncode:raise RuntimeError(name+' failed')
try:
 for variant,source in [('before',r/'before/StarterStoryEnvelope.cs'),('after',r/'candidate/client/Business/StarterStoryEnvelope.cs')]:
  dest=out/(variant+'.dll');rsp=out/(variant+'.rsp');rsp.write_text('\n'.join(['-nologo','-nostdlib+','-langversion:latest','-nullable:enable','-target:exe','-parallel-','-out:'+str(dest)]+['-r:'+str(p) for p in refs]+list(map(str,files+[source]))))
  run(variant+'-compile',[str(sdk),str(sdk.parent/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(rsp)])
  dest.with_suffix('.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'}}}))
  run(variant+'-pure',[str(sdk),str(dest),variant])
except Exception as e:result['error']=str(e)
result['elapsed_seconds']=time.monotonic()-start;result['inputs_unchanged']=all(hashlib.sha256(p.read_bytes()).hexdigest()==pins[str(p.relative_to(r)) if p.is_relative_to(r) else 'sdk-ref/'+p.name] for p in inputs);(r/'qa/RESULT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result));raise SystemExit(1 if 'error' in result else 0)
