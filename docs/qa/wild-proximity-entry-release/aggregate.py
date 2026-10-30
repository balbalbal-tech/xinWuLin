import pathlib,json,hashlib,base64
R=pathlib.Path('recovery-2350'); D=R/'wild-proximity-entry-release'
inputs=['server/wild-proximity-entry/PUBLICATION_MANIFEST.json','client/wild-proximity-entry-review/PUBLICATION_MANIFEST.json','ui-wild-ai-production-entry-audit/PUBLICATION_MANIFEST.json','client/wild-ai-production-run1/production-evidence/PUBLICATION_MANIFEST.json','store/wild-production-entry-audit/PUBLICATION_MANIFEST.json']
rows={}; receipts=[]; duplicates=[]
def row(path,source):
 b=pathlib.Path(source).read_bytes();return dict(path=path,source=source,bytes=len(b),sha256=hashlib.sha256(b).hexdigest(),gitBlob=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest())
for p in inputs:
 raw=(R/p).read_bytes(); d=json.loads(raw); fs=d if isinstance(d,list) else d['files'];receipts.append(dict(source=str(R/p),sha256=hashlib.sha256(raw).hexdigest(),files=len(fs)))
 for f in fs:
  x=row(f['path'],f['source']); assert x['sha256']==f['sha256'], f
  for k in ['bytes','gitBlob']:
   if k in f:assert x[k]==f[k],f
  assert not pathlib.PurePosixPath(x['path']).is_absolute() and '..' not in pathlib.PurePosixPath(x['path']).parts
  if x['path'] in rows:
   assert rows[x['path']]['sha256']==x['sha256'],x
   duplicates.append(x['path'])
  else:rows[x['path']]=x
(D/'INPUTS.json').write_text(json.dumps(dict(status='VERIFIED_PRODUCTION_ENTRY_CLI_NOT_YET_PUBLISHED',inputs=receipts,duplicateTargets=duplicates,uniqueInputFiles=len(rows)),indent=2)+'\n')
(D/'README.md').write_text("""# NEW map3/1183 正常入口增量：生产CLI验证通过（尚未发布）

仅两个现有产品文件：Start-ConfiguredWorld.ps1、New_ConfiguredWorldEntry.cs。依赖上一轮已验证的六源内部近距获取基础；不重复纳入其源或证据。正常 server.bat 已有参数转发，无需新增或更改BAT。

普通 Server/CharacterDirectory/ManualLevel、非Field/独立Generic默认选择固定NEW map3/1183 profile；`server.bat -DisableOrdinaryProximity` 关闭。直接Host CLI未给该选项仍关闭。CLI未知profile/重复参数/非法组合拒绝。仅map3/prototype1183/model4058原40实例，不变源分布、HP/伤害/技能/射程/冷却/leash或存档schema/factory identity；原sense未知，不是原GS AI恢复。

真实测试运行 dotnet 原Host Program → BusinessEntry → Entry.Parse/RunAsync，未用HostOnly强制factory。生产Bootstrap fresh空目录由原Creator实际建角，随后原guide25→3；从同02合法生产save分别字节克隆off/on。无旧QA envelope导入、marker伪造或HP编辑。

四个Main首跑31/38/100/145检查通过，耗时10.681/16.617/35.765/28.405秒；启动完整31资源检查+Bootstrap/listener分别9.931/9.541/6.728/6.830秒，未放宽20秒窗口，SIGTERM全部exit0。关闭分支近距被动、实际一次玩家Attack后反击；开启分支全程relay Attack0，634真实权威追击/run→25敌击，玩家75/怪100，ground逃home21.309m后3.008秒无追加。Store审计源前缀/同角色和非life状态不变、无XP或任务奖，UI独审原cue/heading。不同层证明不累加为重复游戏覆盖。

Host4c98d4b74f79db0617c62eac5ff3f9c115a08a638a407da39288d2dd0a7195cb、Client3e55a75911e4e853bf1dd4a22079bef8177935c31909e387cc8ca801351b5fff。生产代码完整构建0W0E，实际Entry Parse16、PS源静态6、独立源/Store/UI审查通过。Windows server.bat与PowerShell执行/AST均NOT_RUN：Linux实际生产CLI验证不能冒称Windows执行；关闭PS映射只有源审查与对应CLI行为证明。

旧入口15包README当时写验证中，此最终结论仅覆盖时序，不改旧来源记录。内部225包仍保持默认关闭历史事实；本增量才改变正常PS默认选择。源2之外3633基线文件不变。INPUTS固定每个原包hash；payload逐目标去重，不含凭据/lease/可写存档。
""")
for name in ['README.md','INPUTS.json','aggregate.py']:
 x=row('docs/qa/wild-proximity-entry-release/'+name,str(D/name));rows[x['path']]=x
files=list(rows.values());m=dict(status='VERIFIED_PRODUCTION_ENTRY_CLI_NOT_YET_PUBLISHED',productionCount=2,defaultActivation=True,files=files)
(D/'PUBLICATION_MANIFEST.json').write_text(json.dumps(m,indent=2)+'\n')
(D/'PAYLOAD.json').write_text(json.dumps(dict(files=[dict(x,base64=base64.b64encode(pathlib.Path(x['source']).read_bytes()).decode()) for x in files]),indent=2)+'\n')
print(json.dumps(dict(files=len(files),bytes=sum(x['bytes'] for x in files),duplicates=duplicates,inputCounts=[x['files'] for x in receipts])))
