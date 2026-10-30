import pathlib,json,hashlib,base64
R=pathlib.Path('recovery-2350'); D=R/'wild-return-home-release'
inputs=['server/wild-return-home/PUBLICATION_MANIFEST.json','client/wild-return-peer-review/PUBLICATION_MANIFEST.json','client/ordinary-return-home-design/PUBLICATION_MANIFEST.json','client/wild-return-home-evidence/PUBLICATION_MANIFEST.json','store/wild-return-home-audit/MAIN_PUBLICATION_MANIFEST.json','store/wild-return-home-audit/HOST_PUBLICATION_MANIFEST.json']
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
(D/'INPUTS.json').write_text(json.dumps(dict(status='VERIFIED_BOUNDED_RETURN_HOME_NOT_YET_PUBLISHED',inputs=receipts,duplicateTargets=duplicates,uniqueInputFiles=len(rows)),indent=2)+'\n')
(D/'README.md').write_text("""# NEW自动获取目标leash归位：限定范围最终增量

基线main ca3f48047fbf6cac2aa0656cd8c480e8ac780585。仅4个Host产品（3改1新），已发布Client74f5不变；Host358fc414f370c52812683786204f96cc94133ddc7b5060dfca9a1b110d1d5689。完整构建173.96秒/0W0E、86闭包与实际helper一致。

只在现NEW map3/1183/4058自动策略中，未被玩家正伤接管、且是唯一反击条目的怪被玩家距sourcehome>12m解除后，沿真实native每200ms≤0.4m返家；终态实际resolved距原home≤0.0001，Moving=false，到达重新2秒抑制。无需新客户端协议/技能/动画/群体来源，不改HP/伤害/奖励/源spawn/schema/factory identity。原server.bat -DisableOrdinaryProximity仍关闭自动策略及此自动归位；Windows BAT执行未新增验证。

正伤手动接管不重置仍活动条目的原cooldown；返家中击别的怪会给原怪一次同owner/gen/alive的合法stop，原manual多怪链不cap。scope/death/gen退休不向新生命写旧pose。既有Store Resume本来清pose回sourcehome，不把断线重置归功于新返家，也不从持久偏离pose猜自动intent。

实际生产Main152/28.725秒通过：合法生产02同角色分支，玩家Attack0，原634自动25敌击后玩家75/怪100，原ground逃离后20个同epoch返家步，到sourcehome，实际run/facing→idle队列清空，2.213秒无追加。Store92根/40pose-only/无Resume-after-peak、HP/XP/任务/source保持；UI只读80样本中18组真正权威和display同时向home缩短，排除旧追击队列误认。

真实Host独立fresh可信API角色（不是Main）other3 9/13.29秒、same2 7/17.55秒、直接返家中断线reconnect1 7/12.54秒通过；共23，不与独审重复计。pure smoke10与独立39另属纯覆盖。same2是自动交战时正伤使归位资格失效，不是已退休返家同目标正伤；后者不冒称保留已退休cooldown。

所有失败保留：other1错DLL未执行；other2原观察器分页清表异常；same1严格runtime_pose拒；scope1原portal_contact_required拒且无转epoch；return-same1拦截前置不成立、未发Attack。最终helper按完整header/scope页组原子发布快照，不改产品CAS、不延时窗。没有return-same2运行。

NOT_COVERED：返家途中合法Travel、返家途中击同怪、返家途中玩家死亡、实际新generation替换、实际native阻路。后两项及scope失败守卫有纯/静态覆盖，不能冒称真实Host/Main。父任务批准按本小批范围结束，不为标签绕门槛、改速/时钟或造假状态。

INPUTS固定6个原包SHA；原包历史pending由此最终结论覆盖但文件原字节保持。所有payload目标去重，完整源码/失败日志/测试源码保留；无token/lease/存档或原GS/Lua/APK执行，无Git写入。
""")
for name in ['README.md','INPUTS.json','aggregate.py']:
 x=row('docs/qa/wild-return-home-release/'+name,str(D/name));rows[x['path']]=x
files=list(rows.values());m=dict(status='VERIFIED_BOUNDED_RETURN_HOME_NOT_YET_PUBLISHED',productionCount=4,defaultActivation=True,files=files)
(D/'PUBLICATION_MANIFEST.json').write_text(json.dumps(m,indent=2)+'\n')
(D/'PAYLOAD.json').write_text(json.dumps(dict(files=[dict(x,base64=base64.b64encode(pathlib.Path(x['source']).read_bytes()).decode()) for x in files]),indent=2)+'\n')
print(json.dumps(dict(files=len(files),bytes=sum(x['bytes'] for x in files),duplicates=duplicates,inputCounts=[x['files'] for x in receipts])))
