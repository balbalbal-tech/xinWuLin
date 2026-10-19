param([string]$SourceRoot=(Split-Path (Split-Path $PSScriptRoot -Parent) -Parent),[string]$MenuPath='',[string]$BaselineRoot='')
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$value,[string]$label){if(-not $value){throw $label};$script:checks++;Write-Output "PASS $label"}
if(-not $MenuPath){$MenuPath=Join-Path $SourceRoot 'scripts/Start-MobileTestMenu.ps1'}
$tokens=$null;$errors=$null;$ast=[System.Management.Automation.Language.Parser]::ParseFile($MenuPath,[ref]$tokens,[ref]$errors)
Check ($errors.Count -eq 0) 'actual menu parses'
foreach($name in @('Get-MobileTestPresetDefinitions','Get-MobileTestGroupHeading','Get-MobileTestPresets','Read-MobileTestServerSelection','Save-MobileTestServerSelection','Resolve-MobileTestChoice','Resolve-MobileRemoteClientBuildChoice','Invoke-MobileTestPreset')){
 $fn=$ast.Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name},$true)
 Check ($null -ne $fn) "actual function $name"
 . ([scriptblock]::Create($fn.Extent.Text))
}
$defs=@(Get-MobileTestPresetDefinitions);Check (($defs.Key -join ',') -ceq 'Field,Weituo,IronSpear,Daxumi,WeaponSupply,FuhuTiming,LuohanTiming,JiayeTiming,WeaponInstance,SourceLoop,BasicAttack,CombinedCombat,EquipmentCombat,RemoteCombat,RemoteJiaye,RemoteFuhu,LuohanStop,PracticeStop,MultiCornerCrossMap,FemaleEquipment,FemaleEquipmentTwoPlayer,BladeActionDemo,BladeRootCombat,BladeRootField,BladeRootEndurance') 'exact known enum only'
$server=@(Get-MobileTestPresets $SourceRoot 'Server');$client=@(Get-MobileTestPresets $SourceRoot 'Client')
Check (($server|ForEach-Object {@($_.Preset.EnabledSwitches).Count}) -join ',' -ceq '15,16,17,18,18,20,21,23,22,23,5,26,20,6,9,12,6,12,1,2,2,2,2,2,2') 'counts come from actual helpers'
Check (@($server.Preset.SaveFolder | Select-Object -Unique).Count -eq 25) 'twenty-five distinct saves'
for($i=0;$i -lt $server.Count;$i++){
 Check ($server[$i].Preset.Name -ceq $client[$i].Preset.Name -and $server[$i].Preset.SaveFolder -ceq $client[$i].Preset.SaveFolder -and ($server[$i].Preset.EnabledSwitches -join ',') -ceq ($client[$i].Preset.EnabledSwitches -join ',') -and ($server[$i].Preset.BoundedPortalLifetime -eq ($i -lt 19 -or $i -in @(21,22,23,24))) -and -not $client[$i].Preset.BoundedPortalLifetime) "paired exact helper $($server[$i].Key)"
}
Check ($server[3].Preset.EnabledSwitches -contains 'MobileCombatDaxumi' -and $server[3].Preset.EnabledSwitches -notcontains 'MobileWeaponSupply' -and $server[4].Preset.EnabledSwitches -contains 'MobileWeaponSupply' -and $server[4].Preset.EnabledSwitches -notcontains 'MobileCombatDaxumi') 'Daxumi and bow supply stay separate'
Check (@($server[0..4]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileCombatFuhuTiming'}).Count -eq 0 -and $server[5].Preset.EnabledSwitches -contains 'MobileCombatFuhu' -and $server[5].Preset.EnabledSwitches -contains 'MobileCombatFuhuTiming') 'first five unchanged and sixth retains Fuhu timing'
Check (@($server[0..5]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileCombatLuohanTiming'}).Count -eq 0 -and $server[6].Preset.EnabledSwitches -contains 'MobileCombatLuohanTiming' -and $server[6].Preset.EnabledSwitches -contains 'MobileCombatFuhuTiming') 'seventh retains Luohan and Fuhu timing without modifying first six'
Check (@($server[0..6]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileCombatSecond' -or $_.Preset.EnabledSwitches -contains 'MobileCombatJiayeTiming'}).Count -eq 0 -and $server[7].Preset.EnabledSwitches -contains 'MobileCombatSecond' -and $server[7].Preset.EnabledSwitches -contains 'MobileCombatJiayeTiming') 'Second and JiayeTiming added only in new eighth profile'
Check (@($server[0..7]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileWeaponInstance'}).Count -eq 0 -and $server[8].Preset.EnabledSwitches -contains 'MobileWeaponInstance' -and $server[8].Preset.EnabledSwitches -contains 'MobileWeaponSupply' -and $server[8].Preset.EnabledSwitches -notcontains 'MobileCombatSecond' -and $server[8].Preset.EnabledSwitches -notcontains 'MobileCombatJiayeTiming') 'ninth instance profile preserves first eight and its exact Luohan parent'
Check (($server[9].Preset.EnabledSwitches -join ',') -ceq ($server[7].Preset.EnabledSwitches -join ',') -and $server[9].Preset.SaveFolder -cne $server[7].Preset.SaveFolder -and $server[9].Preset.EnabledSwitches -notcontains 'MobileWeaponInstance' -and $server[9].Preset.EnabledSwitches -notcontains 'MobileCombatDaxumi') 'tenth SourceLoop copies actual Jiaye capabilities into a new save'
Check ((Resolve-MobileTestChoice '10' 'JiayeTiming') -ceq 'SourceLoop') 'new tenth selector exact enum'
Check (($server[10].Preset.EnabledSwitches -join ',') -ceq 'MobileManualLevelUp,MobileStarter261,MobileCombatPractice,MobileCombatDensity,MobileCombatBasicAttack' -and @($server[0..9]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileCombatBasicAttack'}).Count -eq 0) 'eleventh BasicAttack exact five capabilities without changing ten older profiles'
Check ((Resolve-MobileTestChoice '11' 'JiayeTiming') -ceq 'BasicAttack') 'new eleventh selector exact enum'
$combinedExpected=@($server[7].Preset.EnabledSwitches)+@('MobileCombatDaxumi','MobileWeaponInstance','MobileCombatBasicAttack')
Check (($server[11].Preset.EnabledSwitches -join ',') -ceq ($combinedExpected -join ',') -and @($combinedExpected|Select-Object -Unique).Count -eq 26) 'twelfth CombinedCombat exact existing Jiaye plus three capabilities'
Check ((Resolve-MobileTestChoice '12' 'JiayeTiming') -ceq 'CombinedCombat') 'new twelfth selector exact enum'
Check ((Resolve-MobileTestChoice '13' 'JiayeTiming') -ceq 'EquipmentCombat' -and $server[12].Preset.EnabledSwitches -contains 'MobileEquipmentCombat' -and $server[12].Preset.EnabledSwitches -notcontains 'MobileCombatFuhu') 'new thirteenth exact GS35-only profile'
Check ((Resolve-MobileTestChoice '14' 'JiayeTiming') -ceq 'RemoteCombat' -and ($server[13].Preset.EnabledSwitches -join ',') -ceq 'MobileManualLevelUp,MobileStarter261,MobileCombatPractice,MobileCombatDensity,MobileCombatLuohanTiming,MobileRemoteCombatPreview') 'fourteenth exact six remote capabilities'
Check (@($server[0..12]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileRemoteCombatPreview'}).Count -eq 0) 'old thirteen do not silently enable remote preview'
Check ((Resolve-MobileRemoteClientBuildChoice '') -ceq 'Build' -and (Resolve-MobileRemoteClientBuildChoice '1') -ceq 'Build' -and (Resolve-MobileRemoteClientBuildChoice '2') -ceq 'Reuse' -and $null -eq (Resolve-MobileRemoteClientBuildChoice 'Q')) 'remote build reuse or cancel selection'
$caught=$false;try{$null=Resolve-MobileRemoteClientBuildChoice '3'}catch{$caught=$true};Check $caught 'unknown remote build choice stops'
Check ($server[13].Detail.Contains('观察者可保持1级不准备') -and $server[13].Detail.Contains('无药品/枪弓补给')) 'remote menu states optional preparation and unavailable supplies'
$remoteJiayeExpected=@($server[13].Preset.EnabledSwitches)+@('MobileCombatSecond','MobileCombatJiayeTiming','MobileRemoteCombatJiayePreview')
Check ((Resolve-MobileTestChoice '15' 'JiayeTiming') -ceq 'RemoteJiaye' -and ($server[14].Preset.EnabledSwitches -join ',') -ceq ($remoteJiayeExpected -join ',') -and @($remoteJiayeExpected|Select-Object -Unique).Count -eq 9) 'fifteenth adds exact three to old remote six in a separate save'
Check ($server[14].Detail.Contains('施法者必须实际学35再学36，观察者无需学') -and $server[14].Label.Contains('第14项的36扩展')) 'new remote menu clearly distinguishes caster learning and old35 option'
Check (@($server[0..13]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileRemoteCombatJiayePreview'}).Count -eq 0) 'first fourteen never implicitly enable remote36'
$remoteFuhuExpected=@($server[14].Preset.EnabledSwitches)+@('MobileCombatFuhu','MobileCombatFuhuTiming','MobileRemoteCombatFuhuPreview')
Check ((Resolve-MobileTestChoice '16' 'JiayeTiming') -ceq 'RemoteFuhu' -and ($server[15].Preset.EnabledSwitches -join ',') -ceq ($remoteFuhuExpected -join ',') -and @($remoteFuhuExpected|Select-Object -Unique).Count -eq 12) 'sixteenth exact remote15 plus three capabilities'
Check ($server[15].Detail.Contains('含35/36/46，不含其他技能同步') -and $server[15].Detail.Contains('观察者无需学') -and $server[15].Label.Contains('当前推荐')) 'new three-skill instructions have explicit finite scope'
Check (@($server[0..14]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileRemoteCombatFuhuPreview'}).Count -eq 0) 'first fifteen never implicitly enable remote46'
$practiceStopExpected='MobileManualLevelUp,MobileStarter261,MobileCombatPractice,MobileCombatDensity,MobileCombatSecond,MobileCombatFuhu,MobileCombatFuhuTiming,MobileCombatLuohanTiming,MobileCombatLuohanStop,MobileCombatJiayeStop,MobileCombatFuhuStop,MobileCombatJiayeTiming'
Check ((Resolve-MobileTestChoice '18' 'JiayeTiming') -ceq 'PracticeStop' -and ($server[17].Preset.EnabledSwitches -join ',') -ceq $practiceStopExpected) 'eighteenth exact twelve owner-stop dependencies'
Check ($server[17].Preset.SaveFolder -ceq 'runtime/saves-mobile-practice-stop-20261017-v1' -and $server[17].Detail.Contains('单客户端') -and $server[17].Detail.Contains('无远端同步')) 'new three-owner scope and isolated save explicit'
Check ((Resolve-MobileTestChoice '19' 'JiayeTiming') -ceq 'MultiCornerCrossMap' -and ($server[18].Preset.EnabledSwitches -join ',') -ceq 'MobileMultiCornerPath') 'nineteenth exact route capability only'
Check ($server[18].Preset.SaveFolder -ceq 'runtime/saves-mobile-multicorner-crossmap-menu-20261018-v1' -and $server[18].Detail.Contains('两个客户端均启用新路径') -and $server[18].Detail.Contains('无需旧cap观察者选项')) 'nineteenth fresh save and ordinary dual-new-cap guidance'
Check (@($server[0..17]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileMultiCornerPath'}).Count -eq 0) 'old eighteen remain path-cap off'
Check ((Resolve-MobileTestChoice '20' 'JiayeTiming') -ceq 'FemaleEquipment' -and (Resolve-MobileTestChoice 'FemaleEquipment' 'Field') -ceq 'FemaleEquipment' -and $server[19].Switch -ceq 'FemaleEquipmentMap25') 'twentieth selects only the existing single-player female equipment branch'
Check ($server[19].Preset.SaveFolder -ceq 'runtime/saves-mobile-female-equipment-map25-v1' -and $server[19].Preset.RuntimeProfile -ceq 'new-mobile-female-equipment-map25-v1' -and ($server[19].Preset.EnabledSwitches -join ',') -ceq 'FemaleProfile,FemaleEquipment' -and -not $server[19].Preset.EquipmentCrossMap -and -not $server[19].Preset.BoundedPortalLifetime) 'female metadata has exact two capabilities existing isolated save and no portal'
Check ($server[19].Detail.Contains('各一次') -and $server[19].Detail.Contains('无攻击/技能、跨图或多人') -and $server[19].Detail.Contains('2米')) 'female instructions describe actual range once supply and finite presentation scope'
Check ((Resolve-MobileTestChoice '21' 'JiayeTiming') -ceq 'FemaleEquipmentTwoPlayer' -and (Resolve-MobileTestChoice 'FemaleEquipmentTwoPlayer' 'Field') -ceq 'FemaleEquipmentTwoPlayer' -and $server[20].Switch -ceq 'FemaleEquipmentTwoPlayerMap25') 'twenty-first selects only the validated female pair branch'
Check ($server[20].Preset.SaveFolder -ceq 'runtime/saves-mobile-two-female-equipment-map25-v1' -and $server[20].Preset.RuntimeProfile -ceq 'new-mobile-two-female-equipment-map25-v1' -and ($server[20].Preset.EnabledSwitches -join ',') -ceq 'FemaleProfile,FemaleEquipment' -and -not $server[20].Preset.EquipmentCrossMap -and -not $server[20].Preset.BoundedPortalLifetime) 'female pair reuses exact two auth capabilities independent pair save and no portal'
Check ($server[20].Detail.Contains('两不同账号/角色') -and $server[20].Detail.Contains('每端一位远端') -and $server[20].Detail.Contains('第二复用') -and $server[20].Detail.Contains('无攻击/技能或跨图')) 'female pair guidance has explicit accounts capacity reuse and finite domain'
Check ((Resolve-MobileTestChoice '22' 'JiayeTiming') -ceq 'BladeActionDemo' -and (Resolve-MobileTestChoice 'BladeActionDemo' 'Field') -ceq 'BladeActionDemo' -and $server[21].Switch -ceq 'BladeActionDemo') 'twenty-second selects the isolated action demo branch only'
Check ($server[21].Preset.SaveFolder -ceq 'runtime/saves-mobile-blade-action-demo-20261018-v2' -and $server[21].Preset.RuntimeProfile -ceq 'new-mobile-blade-action-demo-25-8-v2' -and ($server[21].Preset.EnabledSwitches -join ',') -ceq 'MobileMultiCornerPath,BladeActionDemo' -and $server[21].Preset.EquipmentCrossMap) 'Blade metadata matches the independent route/demo save and runtime'
Check ($server[21].Detail.Contains('不造成伤害') -and $server[21].Detail.Contains('先按I装备本档戒刀') -and $server[21].Detail.Contains('真实无赖目标') -and $server[21].Detail.Contains('只开一个客户端') -and $server[21].Detail.Contains('无需升级或学习六技')) 'Blade guidance states real knife target and single-client action-only prerequisites'
Check ($server[21].Detail.Contains('旧屠魔v1档保留') -and $server[21].Detail.Contains('须原版本读取') -and $server[21].Detail.Contains('K明确选刀法')) 'v2 guidance requires explicit action choice and separate old-save handling'
Check (@($server[0..20]|Where-Object {$_.Preset.EnabledSwitches -contains 'BladeActionDemo'}).Count -eq 0) 'previous twenty-one never implicitly enable BladeAction'
Check ((Resolve-MobileTestChoice '23' 'JiayeTiming') -ceq 'BladeRootCombat' -and $server[22].Switch -ceq 'BladeRootCombat') 'twenty-third selects only independent root combat'
Check ($server[22].Preset.SaveFolder -ceq 'runtime/saves-mobile-blade-root-combat-20261018-v1-catalog18' -and $server[22].Preset.RuntimeProfile -ceq 'new-mobile-blade-root-combat-25-8-v1' -and ($server[22].Preset.EnabledSwitches -join ',') -ceq 'MobileMultiCornerPath,BladeRootCombat') 'root combat has exact independent identity and flags'
Check ($server[22].Detail.Contains('单主根试验战斗') -and $server[22].Detail.Contains('原机制未完整') -and $server[22].Detail.Contains('只开一个客户端') -and $server[22].Detail.Contains('按技能要求装备本档戒刀、飞鱼手或锡杖') -and $server[22].Detail.Contains('真实无赖目标') -and $server[22].Detail.Contains('追加一次1910伤害') -and $server[22].Detail.Contains('父技能仅耗蓝一次6') -and $server[22].Detail.Contains('未执行击退/子168/missile58')) 'root combat instructions explain finite scope and actual prerequisites'
Check (@($server[0..21]|Where-Object {$_.Preset.EnabledSwitches -contains 'BladeRootCombat'}).Count -eq 0) 'previous twenty-two never silently enable combat'
Check ((Resolve-MobileTestChoice '24' 'JiayeTiming') -ceq 'BladeRootField' -and $server[23].Switch -ceq 'BladeRootField') 'twenty-fourth selects independent field root combat'
Check ($server[23].Preset.SaveFolder -ceq 'runtime/saves-mobile-blade-root-field-20261018-v1-catalog18' -and $server[23].Preset.RuntimeProfile -ceq 'new-mobile-blade-root-field-25-8-v1' -and ($server[23].Preset.EnabledSwitches -join ',') -ceq 'MobileMultiCornerPath,BladeRootField') 'field exact independent identity and flags'
Check ($server[23].Label.Contains('野外29人形怪单主根试验') -and $server[23].Detail.Contains('切换目标不自动攻击') -and $server[23].Detail.Contains('非完整AI或29并发压测') -and $server[23].Detail.Contains('第23项保持单怪独立档')) 'field finite scope and manual targeting instructions'
Check (@($server[0..22]|Where-Object {$_.Preset.EnabledSwitches -contains 'BladeRootField'}).Count -eq 0) 'previous twenty-three never enable field'
Check ((Resolve-MobileTestChoice '25' 'JiayeTiming') -ceq 'BladeRootEndurance' -and $server[24].Switch -ceq 'BladeRootEndurance') 'twenty-fifth selects independent endurance'
Check ($server[24].Preset.SaveFolder -ceq 'runtime/saves-mobile-blade-root-endurance-20261018-v1-catalog18' -and $server[24].Preset.RuntimeProfile -ceq 'new-mobile-blade-root-endurance-25-8-v1' -and ($server[24].Preset.EnabledSwitches -join ',') -ceq 'MobileMultiCornerPath,BladeRootEndurance') 'endurance exact separate identity and flags'
Check ($server[24].Label.Contains('单个耐打目标×10') -and $server[24].Detail.Contains('NEW基准144×10') -and $server[24].Detail.Contains('不改变第23单怪或第24野外29目标血量') -and $server[24].Detail.Contains('只开一个客户端')) 'endurance finite NEW policy and old profile boundaries'
Check (@($server[0..23]|Where-Object {$_.Preset.EnabledSwitches -contains 'BladeRootEndurance'}).Count -eq 0) 'previous twenty-four never enable endurance'


$repeatedText=Get-Content (Join-Path $SourceRoot 'scripts/Start-MobileRepeatedLocal.ps1') -Raw
Check ($repeatedText.Contains('[switch]$BladeActionDemo') -and $repeatedText.Contains("if (`$BladeActionDemo) { `$MarkerProfile = 'new-mobile-blade-action-demo-25-8-v2'; `$SaveFolder = 'runtime/saves-mobile-blade-action-demo-20261018-v2' }")) 'menu metadata refers to the actual live launcher marker and save'
$luohanStopExpected='MobileManualLevelUp,MobileStarter261,MobileCombatPractice,MobileCombatDensity,MobileCombatLuohanTiming,MobileCombatLuohanStop'
Check ((Resolve-MobileTestChoice '17' 'JiayeTiming') -ceq 'LuohanStop' -and (Resolve-MobileTestChoice 'LuohanStop' 'Field') -ceq 'LuohanStop' -and ($server[16].Preset.EnabledSwitches -join ',') -ceq $luohanStopExpected) 'seventeenth exact six owner35 capabilities'
Check ($server[16].Preset.SaveFolder -ceq 'runtime/saves-mobile-luohan-stop-20261017-v1' -and $server[16].Label -ceq '罗汉自身施法结束包验证' -and $server[16].Detail.Contains('单客户端专项') -and $server[16].Detail.Contains('0/166/300ms') -and $server[16].Detail.Contains('400/900ms')) 'new owner35 menu preserves timing and single-client scope'
Check (@($server[0..15]|Where-Object {$_.Preset.EnabledSwitches -contains 'MobileCombatLuohanStop'}).Count -eq 0) 'old sixteen never implicitly enable owner197'
foreach($group in @(@{Number=1;Heading='专项测试（1–11）'},@{Number=12;Heading='综合测试（12）'},@{Number=13;Heading='装备专项（13）'},@{Number=14;Heading='双人同步（14–16）'},@{Number=17;Heading='自身结束包专项（17–18）'},@{Number=19;Heading='两图移动（19）'},@{Number=20;Heading='女角色装备（20）'},@{Number=21;Heading='双女换装互看（21）'},@{Number=22;Heading='单人动作演示（22）'},@{Number=23;Heading='单主根试验战斗（23）'},@{Number=24;Heading='野外人形怪单主根试验（24）'},@{Number=25;Heading='单个耐打目标（25）'})){
 Check ((Get-MobileTestGroupHeading $group.Number) -ceq $group.Heading) "display group $($group.Number)"
}
Check (@((2..11)+@(15,16,18)|Where-Object {(Get-MobileTestGroupHeading $_) -cne ''}).Count -eq 0) 'headings do not split old grouped entries'
$menuText=Get-Content $MenuPath -Raw
Check ($menuText.Contains("else { 'JiayeTiming' }") -and $menuText.Contains('Get-MobileTestGroupHeading ($i+1)') -and $menuText.Contains('快速定位：综合测试12；双人同步14–16；两图移动19；女角色装备20；双女互看21；屠魔＋无怖动作演示22；单主根试验战斗23；野外29人形怪单主根试验24；单个耐打目标25；专项1–11、13、17–18。')) 'first default and display-only group integration remain explicit'
Check ((Resolve-MobileTestChoice '' 'JiayeTiming') -ceq 'JiayeTiming') 'first recommendation explicit Enter'
Check ((Resolve-MobileTestChoice '' 'Daxumi') -ceq 'Daxumi') 'previous server choice can be the prompt default'
Check ((Resolve-MobileTestChoice '4' 'WeaponSupply') -ceq 'Daxumi' -and (Resolve-MobileTestChoice 'WeaponSupply' 'Field') -ceq 'WeaponSupply') 'number and exact enum select known item'
Check ($null -eq (Resolve-MobileTestChoice 'Q' 'WeaponSupply')) 'Q cancels'
foreach($bad in @('0','26','weaponsupply','WeaponSupply;exit','--mobile-combat-fuhu-timing')){
 $caught=$false;try{$null=Resolve-MobileTestChoice $bad 'Field'}catch{$caught=$true};Check $caught "reject choice $bad"
}
$work=Join-Path ([IO.Path]::GetTempPath()) ('mobile-menu-'+[Guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory (Join-Path $work 'scripts') -Force
try{
 foreach($entry in $defs){Copy-Item (Join-Path (Join-Path $SourceRoot 'scripts') $entry.Helper) (Join-Path $work 'scripts')}
 Check ($null -eq (Read-MobileTestServerSelection $work)) 'missing selection remains absent'
 Save-MobileTestServerSelection $work 'Daxumi';Check ((Read-MobileTestServerSelection $work) -ceq 'Daxumi') 'dedicated runtime file roundtrip'
 Save-MobileTestServerSelection $work 'LuohanStop';Check ((Read-MobileTestServerSelection $work) -ceq 'LuohanStop' -and (Resolve-MobileTestChoice '' (Read-MobileTestServerSelection $work)) -ceq 'LuohanStop') 'new explicit server selection roundtrip without changing initial default'
 $selection=Join-Path $work 'runtime/mobile-test-launcher-selection.json'
 foreach($bad in @('[]','null','{"Version":1,"ServerPreset":"Unknown"}','{"Version":1,"ServerPreset":"weaponsupply"}','{"Version":true,"ServerPreset":"Field"}','{"Version":1.0,"ServerPreset":"Field"}','{"Version":1,"ServerPreset":"Field","SaveFolder":"x"}','{"version":1,"ServerPreset":"Field"}','{"Version":1,"ServerPreset":true}')){
  Set-Content -LiteralPath $selection $bad;$caught=$false;try{$null=Read-MobileTestServerSelection $work}catch{$caught=$true};Check $caught "strict selection $bad"
 }
 Set-Content -LiteralPath $selection '{"Version":1,"ServerPreset":"TumoDemo"}'
 $oldSelectionHash=(Get-FileHash $selection).Hash
 Check ($null -eq (Read-MobileTestServerSelection $work) -and (Get-FileHash $selection).Hash -ceq $oldSelectionHash) 'exact old v1 selection explains fresh v2 and remains untouched'
 Check ((Resolve-MobileTestChoice '' 'JiayeTiming') -ceq 'JiayeTiming') 'old v1 selection never silently selects v2'
 Save-MobileTestServerSelection $work 'Field'
 $prior=(Get-FileHash $selection).Hash;$caught=$false;try{Save-MobileTestServerSelection $work 'Invalid'}catch{$caught=$true};Check ($caught -and (Get-FileHash $selection).Hash -ceq $prior) 'unknown enum cannot overwrite last selection'
 # Actual production dispatch with a no-game launcher double. All helper bytes are original.
 @'
param([string]$Target,[switch]$FieldCombatPreset,[switch]$WeituoCombatPreset,[switch]$IronSpearCombatPreset,[switch]$DaxumiCombatPreset,[switch]$WeaponSupplyCombatPreset,[switch]$FuhuTimingCombatPreset,[switch]$LuohanTimingCombatPreset,[switch]$JiayeTimingCombatPreset,[switch]$WeaponInstanceCombatPreset,[switch]$SourceLoopCombatPreset,[switch]$BasicAttackCombatPreset,[switch]$CombinedCombatPreset,[switch]$EquipmentCombatPreset,[switch]$RemoteCombatPreset,[switch]$RemoteJiayeCombatPreset,[switch]$RemoteFuhuCombatPreset,[switch]$LuohanStopCombatPreset,[switch]$PracticeStopCombatPreset,[switch]$MultiCornerCrossMapPreset,[switch]$FemaleEquipmentMap25,[switch]$FemaleEquipmentTwoPlayerMap25,[switch]$BladeActionDemo,[switch]$BladeRootCombat,[switch]$BladeRootField,[switch]$BladeRootEndurance,[switch]$SkipClientBuild)
$PSBoundParameters | ConvertTo-Json -Compress | Set-Content (Join-Path (Split-Path $PSScriptRoot -Parent) 'call.json')
'@ | Set-Content -LiteralPath (Join-Path $work 'scripts/Start-MobileRepeatedLocal.ps1')
 $old=Join-Path $work 'runtime/business.local.json';Set-Content $old '{"SaveDirectory":"old-save","MobileCombatDaxumi":false}'
 $oldHash=(Get-FileHash $old).Hash
 foreach($entry in $defs){
  Invoke-MobileTestPreset $work 'Server' $entry.Key
  $call=Get-Content (Join-Path $work 'call.json') -Raw|ConvertFrom-Json
  Check (@($call.PSObject.Properties).Count -eq 2 -and $call.Target -ceq 'Server' -and $call.($entry.Switch).IsPresent -eq $true -and (Read-MobileTestServerSelection $work) -ceq $entry.Key) "actual dispatch Server $($entry.Key) exact switch only"
  $selectionHash=(Get-FileHash $selection).Hash
  Invoke-MobileTestPreset $work 'Client' $entry.Key
  $call=Get-Content (Join-Path $work 'call.json') -Raw|ConvertFrom-Json
  Check (@($call.PSObject.Properties).Count -eq 2 -and $call.Target -ceq 'Client' -and $call.($entry.Switch).IsPresent -eq $true -and (Get-FileHash $selection).Hash -ceq $selectionHash) "actual dispatch Client $($entry.Key) preserves server selection"
 }
 $beforeCall=(Get-FileHash (Join-Path $work 'call.json')).Hash;$selectionHash=(Get-FileHash $selection).Hash
 $caught=$false;try{Invoke-MobileTestPreset $work 'Client' 'RemoteCombat' -ReuseClientBuild}catch{$caught=$_.Exception.Message -like '*首客户端*'}
 Check ($caught -and (Get-FileHash (Join-Path $work 'call.json')).Hash -ceq $beforeCall -and (Get-FileHash $selection).Hash -ceq $selectionHash) 'missing first build stops reuse before launch or selection write'
 $caught=$false;try{Invoke-MobileTestPreset $work 'Client' 'MultiCornerCrossMap' -ReuseClientBuild}catch{$caught=$_.Exception.Message -like '*首客户端*'}
 Check ($caught -and (Get-FileHash (Join-Path $work 'call.json')).Hash -ceq $beforeCall -and (Get-FileHash $selection).Hash -ceq $selectionHash) 'missing first build also stops new path client before launch'
 $caught=$false;try{Invoke-MobileTestPreset $work 'Client' 'FemaleEquipmentTwoPlayer' -ReuseClientBuild}catch{$caught=$_.Exception.Message -like '*首客户端*'}
 Check ($caught -and (Get-FileHash (Join-Path $work 'call.json')).Hash -ceq $beforeCall -and (Get-FileHash $selection).Hash -ceq $selectionHash) 'missing first build stops female second client before launch'
 $null=New-Item -ItemType Directory (Join-Path $work 'client/.godot/mono/temp/bin/Debug') -Force
 Set-Content (Join-Path $work 'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll') 'fixture presence only'
 $null=New-Item -ItemType Directory (Join-Path $work 'client/.godot/imported') -Force
 Set-Content (Join-Path $work 'runtime/mobile-two-player-crossmap-client-build.lock') ''
 $caught=$false;try{Invoke-MobileTestPreset $work 'Client' 'RemoteCombat' -ReuseClientBuild}catch{$caught=$_.Exception.Message -like '*导入目录仍为空*'};Check $caught 'empty first import stops reuse'
 Set-Content (Join-Path $work 'client/.godot/imported/fixture.ctex') 'fixture presence only'
 Invoke-MobileTestPreset $work 'Client' 'RemoteCombat' -ReuseClientBuild
 $call=Get-Content (Join-Path $work 'call.json') -Raw|ConvertFrom-Json
 Check (@($call.PSObject.Properties).Count -eq 3 -and $call.RemoteCombatPreset.IsPresent -and $call.SkipClientBuild.IsPresent -and $call.Target -ceq 'Client' -and (Get-FileHash $selection).Hash -ceq $selectionHash) 'second remote client adds only SkipClientBuild and preserves selection'
 Invoke-MobileTestPreset $work 'Client' 'RemoteJiaye' -ReuseClientBuild
 $call=Get-Content (Join-Path $work 'call.json') -Raw|ConvertFrom-Json
 Check (@($call.PSObject.Properties).Count -eq 3 -and $call.RemoteJiayeCombatPreset.IsPresent -and $call.SkipClientBuild.IsPresent -and $call.Target -ceq 'Client' -and (Get-FileHash $selection).Hash -ceq $selectionHash) 'second remote36 client reuses same preflight and preserves selection'
 Invoke-MobileTestPreset $work 'Client' 'RemoteFuhu' -ReuseClientBuild
 $call=Get-Content (Join-Path $work 'call.json') -Raw|ConvertFrom-Json
 Check (@($call.PSObject.Properties).Count -eq 3 -and $call.RemoteFuhuCombatPreset.IsPresent -and $call.SkipClientBuild.IsPresent -and $call.Target -ceq 'Client' -and (Get-FileHash $selection).Hash -ceq $selectionHash) 'second remote46 client uses unchanged guarded reuse'
 Invoke-MobileTestPreset $work 'Client' 'MultiCornerCrossMap' -ReuseClientBuild
 $call=Get-Content (Join-Path $work 'call.json') -Raw|ConvertFrom-Json
 Check (@($call.PSObject.Properties).Count -eq 3 -and $call.MultiCornerCrossMapPreset.IsPresent -and $call.SkipClientBuild.IsPresent -and $call.Target -ceq 'Client' -and (Get-FileHash $selection).Hash -ceq $selectionHash) 'second multicorner client uses same guarded reuse'
 Invoke-MobileTestPreset $work 'Client' 'FemaleEquipmentTwoPlayer' -ReuseClientBuild
 $call=Get-Content (Join-Path $work 'call.json') -Raw|ConvertFrom-Json
 Check (@($call.PSObject.Properties).Count -eq 3 -and $call.FemaleEquipmentTwoPlayerMap25.IsPresent -and $call.SkipClientBuild.IsPresent -and $call.Target -ceq 'Client' -and (Get-FileHash $selection).Hash -ceq $selectionHash) 'second female client passes only exact branch plus guarded reuse'
 foreach($case in @(@{Target='Server';Key='RemoteCombat'},@{Target='Server';Key='RemoteJiaye'},@{Target='Server';Key='RemoteFuhu'},@{Target='Server';Key='MultiCornerCrossMap'},@{Target='Client';Key='JiayeTiming'},@{Target='Client';Key='LuohanStop'},@{Target='Server';Key='LuohanStop'},@{Target='Server';Key='FemaleEquipment'},@{Target='Client';Key='FemaleEquipment'},@{Target='Server';Key='FemaleEquipmentTwoPlayer'},@{Target='Server';Key='BladeActionDemo'},@{Target='Client';Key='BladeActionDemo'},@{Target='Server';Key='BladeRootCombat'},@{Target='Client';Key='BladeRootCombat'},@{Target='Server';Key='BladeRootField'},@{Target='Client';Key='BladeRootField'},@{Target='Server';Key='BladeRootEndurance'},@{Target='Client';Key='BladeRootEndurance'})){
  $beforeCall=(Get-FileHash (Join-Path $work 'call.json')).Hash;$caught=$false
  try{Invoke-MobileTestPreset $work $case.Target $case.Key -ReuseClientBuild}catch{$caught=$true}
  Check ($caught -and (Get-FileHash (Join-Path $work 'call.json')).Hash -ceq $beforeCall -and (Get-FileHash $selection).Hash -ceq $selectionHash) "reuse rejected for $($case.Target)/$($case.Key) before writes"
 }
 Check ((Get-FileHash $old).Hash -ceq $oldHash -and @(Get-ChildItem (Join-Path $work 'runtime') -Directory).Count -eq 0) 'old JSON unchanged and no save directories created by menu'
 $caught=$false;try{Invoke-MobileTestPreset $work 'Client' 'Unknown'}catch{$caught=$true};Check $caught 'unknown enum never dispatches'
}finally{Remove-Item -LiteralPath $work -Recurse -Force}
if($BaselineRoot){
 $oldTokens=$null;$oldErrors=$null;$oldAst=[Management.Automation.Language.Parser]::ParseFile((Join-Path $BaselineRoot 'scripts/Start-MobileTestMenu.ps1'),[ref]$oldTokens,[ref]$oldErrors)
 $oldDefinition=$oldAst.Find({param($n)$n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq 'Get-MobileTestPresetDefinitions'},$true).Extent.Text
 $definition=$ast.Find({param($n)$n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq 'Get-MobileTestPresetDefinitions'},$true).Extent.Text
 $withoutChanged=(($definition -split "`n")|Where-Object{$_ -notmatch "Key='BladeRoot(Combat|Field|Endurance)'"}) -join "`n"
 $oldWithoutChanged=(($oldDefinition -split "`n")|Where-Object{$_ -notmatch "Key='BladeRoot(Combat|Field|Endurance)'"}) -join "`n"
 Check ($withoutChanged -ceq $oldWithoutChanged) 'first22 menu definitions remain byte-for-byte and in order'
 foreach($entry in $defs[0..21]) {
  $rel='scripts/'+$entry.Helper
  Check ((Get-FileHash (Join-Path $SourceRoot $rel)).Hash -ceq (Get-FileHash (Join-Path $BaselineRoot $rel)).Hash) "unchanged existing helper $($entry.Key)"
 }
 foreach($entry in $defs[22..24]) {
  $rel='scripts/'+$entry.Helper
  $oldHelper=Get-Content (Join-Path $BaselineRoot $rel) -Raw
  $newHelper=Get-Content (Join-Path $SourceRoot $rel) -Raw
  Check (($newHelper.Replace('-v1-catalog18','-v1-catalog17')) -ceq $oldHelper) "catalog18 helper only new save and descriptive name $($entry.Key)"
 }
 foreach($entry in $server[22..24]) {
  Check ($entry.Detail.Contains('斩魔11036') -and $entry.Detail.Contains('原MP2') -and $entry.Detail.Contains('燃木11037') -and $entry.Detail.Contains('原MP5') -and $entry.Detail.Contains('封魔11040') -and $entry.Detail.Contains('原MP3') -and $entry.Detail.Contains('无常11041') -and $entry.Detail.Contains('原MP6') -and $entry.Detail.Contains('追加一次1910伤害') -and $entry.Detail.Contains('父技能仅耗蓝一次6') -and $entry.Detail.Contains('未执行击退/子168/missile58') -and $entry.Detail.Contains('达摩武经11038') -and $entry.Detail.Contains('原MP14') -and $entry.Detail.Contains('达摩首击后追加一次172伤害') -and $entry.Detail.Contains('首击致死跳过') -and $entry.Detail.Contains('未接眩晕/173/174') -and $entry.Detail.Contains('以服务器为准') -and $entry.Detail.Contains('目录18使用独立新档') -and $entry.Detail.Contains('伏虎气功11046') -and $entry.Detail.Contains('锡杖1010') -and $entry.Detail.Contains('消耗内力8') -and $entry.Detail.Contains('195/196与missile4未接') -and $entry.Detail.Contains('大须弥掌11075') -and $entry.Detail.Contains('NEW直选主击') -and $entry.Detail.Contains('186/187未接') -and $entry.Detail.Contains('文殊出云腿11073') -and $entry.Detail.Contains('184/185未接') -and $entry.Detail.Contains('韦陀拳11072') -and $entry.Detail.Contains('消耗Gas2') -and $entry.Detail.Contains('182/183未接') -and $entry.Detail.Contains('迦叶腿11070') -and $entry.Detail.Contains('179/180未接') -and $entry.Detail.Contains('罗汉拳11069') -and $entry.Detail.Contains('飞鱼手1005') -and $entry.Detail.Contains('Gas1') -and $entry.Detail.Contains('初始Gas10') -and $entry.Detail.Contains('177/178未接') -and $entry.Detail.Contains('NEW独立冷却') -and $entry.Detail.Contains('取消不返还冷却') -and $entry.Detail.Contains('大乘如来心法1级') -and $entry.Detail.Contains('初始生命100/105、内力100/110') -and $entry.Detail.Contains('不补满') -and $entry.Detail.Contains('不迁移') -and ($entry.Key -cne 'BladeRootCombat' -or ($entry.Label.Contains('十三项单主根试验') -and -not $entry.Label.Contains('七刀')))) "catalog18 thirteen-root guidance $($entry.Key)"
 }
 foreach($rel in @('Start-MobileTest-Server.bat','Start-MobileTest-Client.bat')){
  Check ((Get-FileHash (Join-Path $SourceRoot $rel)).Hash -ceq (Get-FileHash (Join-Path $BaselineRoot $rel)).Hash) "unchanged existing launcher $rel"
 }
}
Write-Output "SOURCE_SHA256 $((Get-FileHash -Algorithm SHA256 $MenuPath).Hash.ToLowerInvariant()) scripts/Start-MobileTestMenu.ps1"
foreach($entry in $defs){Write-Output "HELPER_SHA256 $((Get-FileHash -Algorithm SHA256 (Join-Path (Join-Path $SourceRoot 'scripts') $entry.Helper)).Hash.ToLowerInvariant()) $($entry.Helper)"}
Write-Output "FINALPASS $checks actual menu/helper checks; dispatch uses no-game launcher double; no SDK started"
