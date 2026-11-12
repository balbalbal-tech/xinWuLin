"""Static evidence validation by default; optional preparation only. Never invokes SDK."""
from pathlib import Path
import argparse,hashlib,json
P=Path(__file__).resolve().parent
def h(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--prepare',type=Path);a=a.parse_args()
 identity=json.loads((P/'ACTUAL-IDENTITY.json').read_text());report=json.loads((P/'ACTUAL-REPORT.json').read_text())['actual'];expected=json.loads((P/'EXPECTED.json').read_text());metrics=json.loads((P/'ACTUAL-METRICS.json').read_text())
 for n,digest in identity['documents'].items():assert h(P/n)==digest
 assert report['checks']==expected['checks'] and len(report['checks'])==23 and report['negatives']==expected['negatives'] and len(report['negatives'])==9
 assert report['projectedIds']==[8,168,170] and report['guideKeys']==expected['guideKeys'] and len(report['transitions'])==6
 assert report['contactContains'] is True and report['contactSegment'] is True
 assert all(report[n] is False for n in ['fullCatalog','storePersisted','hostStarted','networkTested','playerEntry','nativeEngine'])
 assert report['loadedShared']['mvid']==identity['shared']['mvid'] and report['loadedShared']['sha256']==identity['shared']['sha256']
 assert (P/'ACTUAL-RUN.log').read_text().splitlines()==['CHECK '+n for n in expected['checks']]+['PASS FINITE MIXED CATALOG TRAVEL CPU ONLY']
 for s in metrics['stages']:assert s['exit_code']==0 and h(P/('ACTUAL-'+s['name'].upper()+'.log'))==s['log_sha256']
 assert metrics['independent_post_outer_empty_scans']==3 and metrics['guard_postflight_empty_scans']==2
 if a.prepare is not None:
  assert a.repo is not None;repo=a.repo.resolve();out=a.prepare.resolve();assert not out.exists();inputs=json.loads((P/'INPUTS.json').read_text());runtime={}
  for key,row in inputs.items():
   f=repo/row['repo_path'];b=f.read_bytes();assert len(b)==row['bytes'] and h(f)==row['sha256'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['git_blob'];runtime[key]=dict(path=str(f),bytes=row['bytes'],sha256=row['sha256'])
  for name,path in identity['production_sources'].items():assert h(repo/path)==identity['documents'][name]
  assert (repo/'shared/Jianxia2.Shared.csproj').is_file()
  out.mkdir();(out/'inputs.json').write_text(json.dumps(runtime,indent=2)+'\n')
  import xml.sax.saxutils as xml
  files=''.join('<Compile Include="'+xml.escape(str(P/n),{'"':'&quot;'})+'" />' for n in identity['documents'])
  shared=xml.escape(str(repo/'shared/Jianxia2.Shared.csproj'),{'"':'&quot;'})
  (out/'MixedTravelCpu.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>disable</ImplicitUsings><Nullable>enable</Nullable><LangVersion>12</LangVersion></PropertyGroup><ItemGroup>'+files+'<ProjectReference Include="'+shared+'" /></ItemGroup></Project>\n')
 print('STATIC EVIDENCE ACCEPTED; no SDK or runtime executed')
if __name__=='__main__':main()
