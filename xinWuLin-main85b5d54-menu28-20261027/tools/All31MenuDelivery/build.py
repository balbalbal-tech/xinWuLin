from pathlib import Path
import json,hashlib,re
D=Path(__file__).resolve().parent;rows=[];checks=[]
for name in ['Start-MobileTestMenu.ps1','Start-MobileEquipmentCrossMapMenu.ps1']:
 b=D/'base/scripts'/name;s=b.read_text();base=s
 branch="""    if ($Key -ceq 'All31Combat') {
        if ($ReuseClientBuild) { throw 'NEW全31战斗不接受旧客户端复用开关，请正常构建。' }
        Write-Host '27：NEW全31地图战斗＋地图1任务1201/1202/1203；临时规则，不是原GS完整恢复。'
        Write-Host '独立9007，runtime/saves-new-world-all31-combat-v1；必须两端都选27，不读取或迁移旧档。'
        & (Join-Path $Root 'scripts/Start-ConfiguredWorld.ps1') -Target $Target -All31Combat
        return
    }
"""
 marker="    if ($Key -ceq 'ConfiguredWorld') {";assert s.count(marker)==1;s=s.replace(marker,branch+marker,1)
 if name=='Start-MobileTestMenu.ps1':
  marker="    if ($choice -ceq '26' -or $choice -ceq 'ConfiguredWorld') { return 'ConfiguredWorld' }";s=s.replace(marker,marker+"\n    if ($choice -ceq '27' -or $choice -ceq 'All31Combat') { return 'All31Combat' }",1)
  s=s.replace("    Write-Host 'NEW 配置世界（26）'", "    Write-Host 'NEW 配置世界（26；战斗试验27）'",1)
  marker="    Write-Host '旧存档不迁移、不合并。";i=s.index(marker);s=s[:i]+"    Write-Host '27. NEW全31地图战斗＋地图1任务1201/1202/1203 [All31Combat]；独立9007与runtime/saves-new-world-all31-combat-v1。'\n    Write-Host '   6088源允许战斗候选，9源受保护实体仅显示；临时HP/伤害/复活规则。1203仅显式地点确认，不执行原陪同战斗剧情。'\n"+s[i:]
  s=s.replace('NEW第26项独立使用9007。','NEW第26/27项独立使用9007，二者不能同时占用该端口。')
 else:
  marker="        '26' { return 'ConfiguredWorld' }";s=s.replace(marker,marker+"\n        '27' { return 'All31Combat' }\n        'All31Combat' { return 'All31Combat' }",1)
  s=s.replace('26进入NEW配置世界，M打开完整旧菜单','26进入只读NEW世界，27进入NEW全31战斗，M打开完整旧菜单')
  marker="    Write-Host 'M：完整旧测试菜单";i=s.index(marker);s=s[:i]+"    Write-Host '27：NEW全31地图战斗＋地图1任务1201/1202/1203；独立9007与saves-new-world-all31-combat-v1，不迁移旧档。'\n    Write-Host '27使用临时战斗/任务规则；1203为明确的地点确认替代，不执行原陪同战斗剧情。'\n"+s[i:]
 # Correct stale labels only: actual default was already31/road168170 before this menu delta.
 s=s.replace('29 maps','31 maps').replace('已接入29图','已接入31图（29张原导航＋168/170 NEW点式道路）').replace('runtime/new-configured-world-v1-save','runtime/new-configured-world-road168-170-v1-save').replace('与new-configured-world-v1-save','与new-configured-world-road168-170-v1-save')
 out=D/'overlay/scripts'/name;out.parent.mkdir(parents=True,exist_ok=True);out.write_text(s)
 assert branch in s and s.index(branch)<s.index(marker) if name=='Start-MobileTestMenu.ps1' else branch in s
 # Legacy exact preset definitions/selection/default and reuse logic preserved.
 if name=='Start-MobileTestMenu.ps1':
  assert s[s.index('function Get-MobileTestPresetDefinitions'):s.index('function Resolve-MobileTestChoice')]==base[base.index('function Get-MobileTestPresetDefinitions'):base.index('function Resolve-MobileTestChoice')]
  assert "$defaultKey = if ($null -ne $last) { $last } else { 'JiayeTiming' }" in s
  assert "Save-MobileTestServerSelection $Root $Key" in s[s.index(branch)+len(branch):]
 else:assert "'' { return 'Legacy' }" in s and "'1' { return 'Legacy' }" in s
 assert s.count('-Target $Target -All31Combat')==1 and 'Remove-Item' not in s
 checks.append({'path':'scripts/'+name,'earlyIndependent27Branch':True,'legacyDefaultsAndPresetDefinitionsUnchanged':True,'stale31LabelsCorrected':True,'windowsExecution':'NOT_RUN'})
 x=out.read_bytes();rows.append({'path':'scripts/'+name,'sourcePath':str(out),'bytes':len(x),'sha256':hashlib.sha256(x).hexdigest(),'baseSha256':hashlib.sha256(b.read_bytes()).hexdigest()})
(D/'checks.json').write_text(json.dumps({'status':'PASS_STATIC_ONLY','checks':checks,'WindowsPowerShell':'NOT_RUN','existingBatsUnmodified':True,'baseGit':'445022bcaef95735f706a373f5c6e4fe390af35f'},indent=2)+'\n')
for n in ['build.py','checks.json','verified-main-preimages.json']:
 p=D/n;b=p.read_bytes();rows.append({'path':'tools/All31MenuDelivery/'+n,'sourcePath':str(p),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()})
(D/'manifest.json').write_text(json.dumps({'status':'STATIC_ONLY_PENDING_PRODUCT_ENGINE_ACCEPTANCE','files':rows,'windowsExecution':'NOT_RUN','noGitWrite':True},indent=2)+'\n');print('PASS 2 menu deltas; original BATs unchanged')
