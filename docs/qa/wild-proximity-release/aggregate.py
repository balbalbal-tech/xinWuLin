import pathlib,json,hashlib,base64
R=pathlib.Path('recovery-2350'); D=R/'wild-proximity-release-final'
inputs=['server/wild-proximity-pilot/PUBLICATION_MANIFEST.json','store/wild-proximity-audit/HOST_PUBLICATION_MANIFEST.json','store/wild-proximity-audit/BASELINE_PUBLICATION_MANIFEST.json','client/wild-monster-source-audit/PUBLICATION_MANIFEST.json','client/wild-proximity-peer-review/PUBLICATION_MANIFEST.json','client/wild-ai-baseline-run1/baseline-evidence/PUBLICATION_MANIFEST.json','server/wild-proximity-audit/PUBLICATION_MANIFEST.json','client/wild-ai-pilot-run1/pilot-evidence/PUBLICATION_MANIFEST.json','store/wild-proximity-audit/PILOT_MAIN_PUBLICATION_MANIFEST.json']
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
(D/'INPUTS.json').write_text(json.dumps(dict(status='VERIFIED_DEFAULT_OFF_FOUNDATION_NOT_YET_PUBLISHED',inputs=receipts,duplicateTargets=duplicates,uniqueInputFiles=len(rows)),indent=2)+'\n')
(D/'README.md').write_text('''# NEW map3 无赖主动获取：最终证据汇总（尚未发布）

本包是默认关闭的内部基础增量，不改变正常入口行为。原1183 sense未知；新增6m近距获取是NEW临时规则，不宣称恢复原GS AI。只作用原map3/1183/4058四十个来源实例，不变出生点、人口、伤害、攻击距离或12m续追leash。

已验证：纯组件34检查；真实Host三分支 off10/on17/manual11（共38，不与独审重复计数）；Store对应根审计；六源独立审查。旧Host真实Main基线完成原创建、到map3、两段被动等待及一次显式攻击反击，失败QA尝试如实保留。新增策略实际 Main 145检查/28.913秒通过，原Client3e55与Host6add；完整relay全程玩家Attack0，来源634实际追击后造成唯一25伤害（玩家75/怪100），原ground逃至home21.309m后3.013秒无追加伤害。Store独审26个safeJSON前缀不变，69根中唯一enemyhit root37保持所有非life字段，XP0/无奖。此段为最终时序结论，覆盖旧foundation README当时的Main pending，不修改历史原文。

Host opt-in只在trusted factory显式传Pilot；默认null。未修改launcher/BAT、客户端/协议、root schema/marker。factory Identity仍仅表示持久数据契约；运行策略必须额外记录Profile与HostOnly来源。敌方伤害不产生XP/任务奖励，自动最多一条仅在整个反击表为空时获取，不限制原手动多怪反击。

原材料中曾有早期2/4条讨论，已被最终max1/空表规则取代；历史原文不改。完整Roster ACK保障来自真实Host调用顺序，不是纯组件自行验证。所有原包与失败记录保持原字节，INPUTS列明来源及hash，payload按目标路径去重。

Host源6冻结，Host SHA256 6addbb686cafdbb7b2bb7a176579a338c4524a99117cdb4adcd7707c021415df；实际Main已复用Client3e55且明确trusted Pilot；正常默认仍null，是否激活另由父任务决定。Main未测death/revive/respawn，不用Host范围冒称Main已测。复现依赖按各原包README；实际Host helper含本地闭包路径，不假称无依赖可直接运行。聚合脚本从工作区根运行，不执行游戏或Git。
''')
for name in ['README.md','INPUTS.json','aggregate.py']:
 x=row('docs/qa/wild-proximity-release/'+name,str(D/name));rows[x['path']]=x
files=list(rows.values());m=dict(status='VERIFIED_DEFAULT_OFF_FOUNDATION_NOT_YET_PUBLISHED',productionCount=6,defaultActivation=False,files=files)
(D/'PUBLICATION_MANIFEST.json').write_text(json.dumps(m,indent=2)+'\n')
(D/'PAYLOAD.json').write_text(json.dumps(dict(files=[dict(x,base64=base64.b64encode(pathlib.Path(x['source']).read_bytes()).decode()) for x in files]),indent=2)+'\n')
print(json.dumps(dict(files=len(files),bytes=sum(x['bytes'] for x in files),duplicates=duplicates,inputCounts=[x['files'] for x in receipts])))
