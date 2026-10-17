param([string]$SourceRoot=(Split-Path (Split-Path $PSScriptRoot -Parent) -Parent))
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$value,[string]$label){if(-not $value){throw $label};$script:checks++;Write-Output "PASS $label"}
function Parse([string]$path){$t=$null;$e=$null;$a=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$t,[ref]$e);if($e.Count){throw ($e|Out-String)};return $a}
$mobile=Parse (Join-Path $SourceRoot 'scripts/Start-MobileRepeatedLocal.ps1')
$ordinary=Parse (Join-Path $SourceRoot 'scripts/Start-BusinessLocal.ps1')
foreach($spec in @(@($mobile,'Get-RepeatedGrowthArguments'),@($ordinary,'Import-LocalConfig'),@($ordinary,'Save-LocalConfig'))){$name=$spec[1];$fn=$spec[0].Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name},$true);if(-not $fn){throw "missing $name"};. ([scriptblock]::Create($fn.Extent.Text))}
# File-system precondition stub has the same leaf/container contract; no process launch.
function Require-BusinessPath([string]$Value,[string]$Kind='Leaf'){if(-not(Test-Path -LiteralPath $Value -PathType $Kind)){throw "required path missing: $Value"};return (Resolve-Path -LiteralPath $Value).Path}
$all=$mobile.FindAll({param($n)$n -is [System.Management.Automation.Language.IfStatementAst]},$true)
$read=$all|Where-Object {$_.Extent.Text.StartsWith('if (Test-Path') -and $_.Extent.Text.Contains('Set-Variable -Name $key')}|Select-Object -First 1
Check ($null -ne $read) 'actual mobile bool reader found'
$work=Join-Path ([IO.Path]::GetTempPath()) ('growth-launch-'+[Guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory $work;$Root=$work;$ConfigPath=Join-Path $work 'config.json';Set-Content $ConfigPath '{}'
try{
 $MobileCombatHpMedicine=$false;$MobileCombatChase=$false;$MobileCombatFieldWander=$false;$MobileCombatDensityWander=$false;$MobileMedicineShortcut=$false;$MobileCombatWander=$false;$MobileCombatMedicine=$false;$MobileCombatWenshu=$false;$MobileCombatFuhu=$false;$MobileCombatRemoteLife=$false;$MobileCombatRevive=$false;$MobileCombatRetaliation=$false;$MobileCombatField=$false;$MobileCombatSecond=$false;$MobileCombatDensity=$false;$MobileCombatPractice=$false;$MobileManualLevelUp=$false;$MobileStarter261=$false;$EquipmentCrossMap=$false;$BoundedPortalLifetime=$false;$Target='Server'
 Check (@(Get-RepeatedGrowthArguments).Count -eq 0) 'default false needs no resources and forwards no fields'
 foreach($key in @('MobileManualLevelUp','MobileStarter261')){foreach($bad in @('"false"','1','null','[]','{}')){$saved=('{"'+$key+'":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught "strict mobile type $key $bad"}}
 foreach($enabled in @($false,$true)){$saved=('{"MobileManualLevelUp":'+$enabled.ToString().ToLowerInvariant()+',"MobileStarter261":'+$enabled.ToString().ToLowerInvariant()+'}')|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ($MobileManualLevelUp -eq $enabled -and $MobileStarter261 -eq $enabled) "production JSON reads $enabled"}
 $MobileManualLevelUp=$false;$MobileStarter261=$true;$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$true};Check $caught 'starter requires manual capability'
 $MobileManualLevelUp=$true
 foreach($targetCase in @('Server','Client')){foreach($equipment in @($false,$true)){foreach($bounded in @($false,$true)){
  $Target=$targetCase;$EquipmentCrossMap=$equipment;$BoundedPortalLifetime=$bounded
  if(-not $equipment -or ($Target -eq 'Server' -and -not $bounded)){$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('equipment cross-map')};Check $caught 'invalid launch domain rejected before resource resolution'}
 }}}
 $Target='Client';$EquipmentCrossMap=$true;$BoundedPortalLifetime=$false
 Check ((@(Get-RepeatedGrowthArguments)-join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true') 'client exact two bool CLI pairs without server paths'
 $Target='Server';$BoundedPortalLifetime=$true;$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('required path missing')};Check $caught 'server missing actual resource directory fails'
 foreach($relative in @('server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory -Path (Join-Path $Root $relative) -Force}
 $actual=@(Get-RepeatedGrowthArguments)
 $expected=@('--mobile-manual-level-up','true','--ordinary-growth-data',(Join-Path $Root 'server-business/ModernLua/data/mobile-growth/growth'),'--ordinary-growth-experience-data',(Join-Path $Root 'server-business/ModernLua/data/mobile-growth/experience'),'--mobile-starter-261','true','--starter-story-data',(Join-Path $Root 'server-business/Online/StarterStory/Resources'))
 Check (($actual-join '|') -ceq ($expected-join '|')) 'server exact repository resource paths and flags'
 $MobileStarter261=$false;Check (@(Get-RepeatedGrowthArguments).Count -eq 6) 'manual-only does not add starter flag or source'
 # Execute production ordinary import/save: preserve both modes in the shared file.
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileManualLevelUp=$enabled;MobileStarter261=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;$Config['Godot']='godot.exe';Save-LocalConfig
  $saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileManualLevelUp -is [bool] -and $saved.MobileManualLevelUp -eq $enabled -and $saved.MobileStarter261 -eq $enabled) 'ordinary path save preserves known growth booleans'
 }
 foreach($bad in @('{"MobileManualLevelUp":"false"}','{"MobileStarter261":1}','{"unexpected":true}')){Set-Content $ConfigPath $bad;$Config=@{};$caught=$false;try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary rejects bad type or unknown key'}
 Check ($mobile.Extent.Text.Contains('$HostArguments += $GrowthArguments') -and $mobile.Extent.Text.Contains('$ClientArguments += $GrowthArguments')) 'actual server and client process arguments consume validated options'
 Check ($mobile.Extent.Text.IndexOf('$GrowthArguments = @(Get-RepeatedGrowthArguments)') -lt $mobile.Extent.Text.LastIndexOf("if (`$Target -eq 'Server') { Start-RepeatedServer }")) 'configuration validation before actual startup'
 & {param([switch]$MobileManualLevelUp) $saved='{"MobileManualLevelUp":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileManualLevelUp) 'explicit PS false overrides JSON true'} -MobileManualLevelUp:$false
 & {param([switch]$MobileManualLevelUp) $saved='{"MobileManualLevelUp":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileManualLevelUp) 'explicit PS true overrides JSON false'} -MobileManualLevelUp
 Check ($mobile.Extent.Text.Contains('$PSBoundParameters.ContainsKey($key)')) 'explicit PS setting is not overwritten by JSON'
 Check (-not $ordinary.Extent.Text.Contains('--mobile-manual-level-up')) 'ordinary launcher preserves but never activates capability'
 $MobileManualLevelUp=$true;$MobileStarter261=$true;$MobileCombatPractice=$true;$EquipmentCrossMap=$true;$Target='Client';$BoundedPortalLifetime=$false
 Check ((@(Get-RepeatedGrowthArguments)-join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true') 'combat client exact authenticated capability flags'
 $Target='Server';$BoundedPortalLifetime=$true
 $argsCombat=@(Get-RepeatedGrowthArguments)
 Check ($argsCombat[-2] -ceq '--mobile-combat-practice' -and $argsCombat[-1] -ceq 'true' -and $argsCombat.Count -eq 12) 'combat server keeps all real resource roots'
 foreach($pair in @(@($false,$false),@($false,$true),@($true,$false))){$MobileManualLevelUp=$pair[0];$MobileStarter261=$pair[1];$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatPractice requires')};Check $caught 'combat both prerequisites required'}
 foreach($bad in @('"false"','1','null','[]','{}')){$saved=('{"MobileCombatPractice":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'combat JSON strictly boolean'}
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatPractice=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatPractice -is [bool] -and $saved.MobileCombatPractice -eq $enabled) 'ordinary import/save preserves combat flag without activation'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatPractice -eq $enabled) 'mobile reads combat JSON value'
 }
 & {param([switch]$MobileCombatPractice) $saved='{"MobileCombatPractice":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatPractice) 'explicit combat false overrides JSON true'} -MobileCombatPractice:$false
 $MobileManualLevelUp=$false;$MobileStarter261=$false;$MobileCombatPractice=$false
 Check (@(Get-RepeatedGrowthArguments).Count -eq 0) 'all disabled exact original empty arguments'
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-practice')) 'ordinary mode never enables combat'
 $MobileCombatDensity=$true;$MobileCombatPractice=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatDensity requires')}
 Check $caught 'density requires actual practice capability'
 $MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$Target='Client';$EquipmentCrossMap=$true
 Check ((@(Get-RepeatedGrowthArguments)-join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true|--mobile-combat-density|true') 'density client exact capability arguments'
 $Target='Server';$BoundedPortalLifetime=$true;$a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 14 -and $a[-2] -ceq '--mobile-combat-density' -and $a[-1] -ceq 'true') 'density server retains actual resource arguments'
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatDensity":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true}
  Check $caught 'density JSON strict bool'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatDensity=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatDensity -is [bool] -and $saved.MobileCombatDensity -eq $enabled) 'ordinary save preserves density boolean'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatDensity -eq $enabled) 'mobile reads density value'
 }
 & {param([switch]$MobileCombatDensity) $saved='{"MobileCombatDensity":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatDensity) 'explicit density false overrides saved true'} -MobileCombatDensity:$false
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-density')) 'ordinary mode never enables density'
 $MobileCombatDensity=$false;$Target='Client';$a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 6 -and $a -notcontains '--mobile-combat-density') 'density disabled retains original combat arguments'
 $MobileCombatSecond=$true;$MobileCombatPractice=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatSecond requires')}
 Check $caught 'second requires actual practice capability'
 $MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$Target='Client';$EquipmentCrossMap=$true
 Check ((@(Get-RepeatedGrowthArguments)-join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true|--mobile-combat-second|true') 'second client exact capability arguments'
 $Target='Server';$BoundedPortalLifetime=$true;$a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 14 -and $a[-2] -ceq '--mobile-combat-second' -and $a[-1] -ceq 'true') 'second server retains actual resource arguments'
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatSecond":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true}
  Check $caught 'second JSON strict bool'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatSecond=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatSecond -is [bool] -and $saved.MobileCombatSecond -eq $enabled) 'ordinary save preserves second boolean'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatSecond -eq $enabled) 'mobile reads second value'
 }
 & {param([switch]$MobileCombatSecond) $saved='{"MobileCombatSecond":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatSecond) 'explicit second false overrides saved true'} -MobileCombatSecond:$false
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-second')) 'ordinary mode never enables second'
 $MobileCombatSecond=$false;$Target='Client';$a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 6 -and $a -notcontains '--mobile-combat-second') 'second disabled retains original combat arguments'
 $MobileCombatDensity=$true;$MobileCombatSecond=$true;$Target='Client';$a=@(Get-RepeatedGrowthArguments)
 Check (($a -join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true|--mobile-combat-density|true|--mobile-combat-second|true') 'second and density coexist with exact independent flags'
 @{Maps='maps.pak';MobileCombatDensity=$true;MobileCombatSecond=$true}|ConvertTo-Json|Set-Content $ConfigPath
 $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
 Check ($saved.MobileCombatDensity -eq $true -and $saved.MobileCombatSecond -eq $true) 'ordinary save preserves both independent capabilities'
 $MobileCombatSecond=$false;$MobileCombatField=$true;$MobileCombatDensity=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatField requires')}
 Check $caught 'field requires actual density capability'
 $MobileCombatDensity=$true;$MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$Target='Client';$EquipmentCrossMap=$true
 Check ((@(Get-RepeatedGrowthArguments)-join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true|--mobile-combat-density|true|--mobile-combat-field|true') 'field client exact capability arguments'
 $Target='Server';$BoundedPortalLifetime=$true;$a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 16 -and $a[-2] -ceq '--mobile-combat-field' -and $a[-1] -ceq 'true') 'field server retains actual resource arguments'
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatField":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true}
  Check $caught 'field JSON strict bool'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatField=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatField -is [bool] -and $saved.MobileCombatField -eq $enabled) 'ordinary save preserves field boolean'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatField -eq $enabled) 'mobile reads field value'
 }
 & {param([switch]$MobileCombatField) $saved='{"MobileCombatField":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatField) 'explicit field false overrides saved true'} -MobileCombatField:$false
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-field')) 'ordinary mode never enables field'
 $MobileCombatField=$false;$Target='Client';$a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 8 -and $a -notcontains '--mobile-combat-field') 'field disabled retains original combat arguments'
 $MobileCombatField=$false;$MobileCombatDensity=$false;$MobileCombatSecond=$false;$MobileCombatRetaliation=$true;$MobileCombatPractice=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatRetaliation requires')}
 Check $caught 'retaliation requires practice capability'
 $MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$Target='Client';$EquipmentCrossMap=$true
 Check ((@(Get-RepeatedGrowthArguments)-join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true|--mobile-combat-retaliation|true') 'retaliation independent client exact flags'
 $Target='Server';$BoundedPortalLifetime=$true;$a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 14 -and $a[-2] -ceq '--mobile-combat-retaliation' -and $a[-1] -ceq 'true') 'retaliation server retains source paths'
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatRetaliation":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true}
  Check $caught 'retaliation JSON strict bool'
  Set-Content $ConfigPath ('{"MobileCombatRetaliation":'+$bad+'}');$Config=@{};$caught=$false
  try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary retaliation strict bool'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatRetaliation=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatRetaliation -is [bool] -and $saved.MobileCombatRetaliation -eq $enabled) 'ordinary save retains retaliation boolean'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatRetaliation -eq $enabled) 'mobile reads retaliation boolean'
 }
 & {param([switch]$MobileCombatRetaliation) $saved='{"MobileCombatRetaliation":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatRetaliation) 'explicit retaliation false overrides JSON true'} -MobileCombatRetaliation:$false
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-retaliation')) 'ordinary never enables retaliation'
 $MobileCombatRetaliation=$false;$Target='Client';Check ((@(Get-RepeatedGrowthArguments)-join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true') 'disabled retaliation preserves existing output'
 $MobileCombatRetaliation=$true;$MobileCombatDensity=$true;$MobileCombatField=$true;$MobileCombatSecond=$true
 $a=@(Get-RepeatedGrowthArguments);Check ($a.Count -eq 14 -and $a -contains '--mobile-combat-second' -and $a -contains '--mobile-combat-field' -and $a -contains '--mobile-combat-retaliation') 'all capabilities coexist'

 $MobileCombatRevive=$true;$MobileCombatRetaliation=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatRevive requires')}
 Check $caught 'revive requires retaliation'
 $MobileCombatRetaliation=$true;$MobileCombatDensity=$false;$MobileCombatField=$false;$MobileCombatSecond=$false
 foreach($endpoint in @('Server','Client')){
  $Target=$endpoint;$a=@(Get-RepeatedGrowthArguments)
  Check ($a[-2] -ceq '--mobile-combat-revive' -and $a[-1] -ceq 'true') 'both endpoints forward exact revive flag'
  Check ($a -notcontains '--mobile-combat-second' -and $a -notcontains '--mobile-combat-field') 'revive has no second or field dependency'
 }
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatRevive":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'mobile revive strict bool'
  Set-Content $ConfigPath ('{"MobileCombatRevive":'+$bad+'}');$Config=@{};$caught=$false
  try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary revive strict bool'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatRevive=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatRevive -is [bool] -and $saved.MobileCombatRevive -eq $enabled) 'ordinary save retains revive boolean'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatRevive -eq $enabled) 'mobile reads revive boolean'
 }
 & {param([switch]$MobileCombatRevive) $saved='{"MobileCombatRevive":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatRevive) 'explicit revive false overrides saved true'} -MobileCombatRevive:$false
 & {param([switch]$MobileCombatRevive) $saved='{"MobileCombatRevive":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatRevive) 'explicit revive true overrides saved false'} -MobileCombatRevive
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-revive')) 'ordinary launcher never activates revive'
 $MobileCombatDensity=$true;$MobileCombatField=$true;$MobileCombatSecond=$true;$MobileCombatRevive=$true
 $a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 16 -and $a -contains '--mobile-combat-field' -and $a -contains '--mobile-combat-second' -and $a -contains '--mobile-combat-revive') 'revive retains second and field'
 $MobileCombatRevive=$false;$a=@(Get-RepeatedGrowthArguments);Check ($a.Count -eq 14 -and $a -notcontains '--mobile-combat-revive') 'disabled revive keeps old arguments'
 $MobileCombatRemoteLife=$true;$MobileCombatRevive=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatRemoteLife requires')}
 Check $caught 'remote life requires own revive capability'
 $MobileCombatRevive=$true
 foreach($endpoint in @('Server','Client')){
  $Target=$endpoint;$a=@(Get-RepeatedGrowthArguments)
  Check ($a[-2] -ceq '--mobile-combat-remote-life' -and $a[-1] -ceq 'true') 'both endpoints forward exact remote life flag'
  Check ($a -contains '--mobile-combat-revive' -and $a -contains '--mobile-combat-field' -and $a -contains '--mobile-combat-second') 'remote life preserves all existing capabilities'
 }
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatRemoteLife":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'mobile remote life strict boolean'
  Set-Content $ConfigPath ('{"MobileCombatRemoteLife":'+$bad+'}');$Config=@{};$caught=$false
  try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary remote life strict boolean'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatRemoteLife=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatRemoteLife -is [bool] -and $saved.MobileCombatRemoteLife -eq $enabled) 'ordinary save preserves remote life setting'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatRemoteLife -eq $enabled) 'mobile reads remote life JSON'
 }
 & {param([switch]$MobileCombatRemoteLife) $saved='{"MobileCombatRemoteLife":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatRemoteLife) 'explicit remote life false overrides JSON true'} -MobileCombatRemoteLife:$false
 & {param([switch]$MobileCombatRemoteLife) $saved='{"MobileCombatRemoteLife":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatRemoteLife) 'explicit remote life true overrides JSON false'} -MobileCombatRemoteLife
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-remote-life')) 'ordinary launcher never enables remote life'
 $Target='Client';$MobileCombatRemoteLife=$false;$a=@(Get-RepeatedGrowthArguments)
 Check ($a.Count -eq 16 -and $a -notcontains '--mobile-combat-remote-life') 'remote life disabled preserves own revive arguments'
 $MobileCombatRevive=$false;$MobileCombatRetaliation=$false;$MobileCombatField=$false;$MobileCombatSecond=$false;$MobileCombatDensity=$false;$MobileCombatPractice=$false;$MobileManualLevelUp=$false;$MobileStarter261=$false
 Check (@(Get-RepeatedGrowthArguments).Count -eq 0) 'all new and prior flags disabled preserve original launch'

 $MobileCombatFuhu=$true;$MobileCombatPractice=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatFuhu requires')};Check $caught 'Fuhu requires practice'
 $MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true;$BoundedPortalLifetime=$true
 foreach($endpoint in @('Server','Client')){
  $Target=$endpoint;$a=@(Get-RepeatedGrowthArguments)
  Check ($a[-2] -ceq '--mobile-combat-fuhu' -and $a[-1] -ceq 'true') 'Fuhu forwards both endpoints'
  Check ($a -notcontains '--mobile-combat-second' -and $a -notcontains '--mobile-combat-field' -and $a -notcontains '--mobile-combat-revive') 'Fuhu independently requires only practice'
 }
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatFuhu":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'mobile Fuhu strict boolean'
  Set-Content $ConfigPath ('{"MobileCombatFuhu":'+$bad+'}');$Config=@{};$caught=$false
  try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary Fuhu strict boolean'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatFuhu=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatFuhu -is [bool] -and $saved.MobileCombatFuhu -eq $enabled) 'ordinary preserves Fuhu bool'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatFuhu -eq $enabled) 'mobile reads Fuhu bool'
 }
 & {param([switch]$MobileCombatFuhu) $saved='{"MobileCombatFuhu":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatFuhu) 'explicit Fuhu false wins'} -MobileCombatFuhu:$false
 & {param([switch]$MobileCombatFuhu) $saved='{"MobileCombatFuhu":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatFuhu) 'explicit Fuhu true wins'} -MobileCombatFuhu
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-fuhu')) 'ordinary launcher never activates Fuhu'
 $MobileCombatFuhu=$true;$MobileCombatSecond=$true;$MobileCombatDensity=$true;$MobileCombatField=$true;$MobileCombatRetaliation=$true;$MobileCombatRevive=$true;$MobileCombatRemoteLife=$true
 $a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-second' -and $a -contains '--mobile-combat-field' -and $a -contains '--mobile-combat-revive' -and $a -contains '--mobile-combat-remote-life') 'Fuhu preserves all prior flags'
 $MobileCombatFuhu=$false;$b=@(Get-RepeatedGrowthArguments);Check ($b.Count -eq $a.Count-2 -and $b -notcontains '--mobile-combat-fuhu') 'Fuhu disabled preserves exact previous pairs'
 $MobileCombatFuhu=$false;$MobileCombatRemoteLife=$false;$MobileCombatRevive=$false;$MobileCombatRetaliation=$false;$MobileCombatField=$false;$MobileCombatSecond=$false;$MobileCombatDensity=$false
 $MobileCombatWenshu=$true;$MobileCombatPractice=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatWenshu requires')};Check $caught 'Wenshu requires practice'
 $MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true;$BoundedPortalLifetime=$true
 foreach($endpoint in @('Server','Client')){
  $Target=$endpoint;$a=@(Get-RepeatedGrowthArguments)
  Check ($a[-2] -ceq '--mobile-combat-wenshu' -and $a[-1] -ceq 'true') 'Wenshu forwards both endpoints'
  Check ($a -notcontains '--mobile-combat-second' -and $a -notcontains '--mobile-combat-field' -and $a -notcontains '--mobile-combat-revive') 'Wenshu independently requires only practice'
 }
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatWenshu":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'mobile Wenshu strict boolean'
  Set-Content $ConfigPath ('{"MobileCombatWenshu":'+$bad+'}');$Config=@{};$caught=$false
  try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary Wenshu strict boolean'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatWenshu=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatWenshu -is [bool] -and $saved.MobileCombatWenshu -eq $enabled) 'ordinary preserves Wenshu bool'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatWenshu -eq $enabled) 'mobile reads Wenshu bool'
 }
 & {param([switch]$MobileCombatWenshu) $saved='{"MobileCombatWenshu":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatWenshu) 'explicit Wenshu false wins'} -MobileCombatWenshu:$false
 & {param([switch]$MobileCombatWenshu) $saved='{"MobileCombatWenshu":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatWenshu) 'explicit Wenshu true wins'} -MobileCombatWenshu
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-wenshu')) 'ordinary launcher never activates Wenshu'
 $MobileCombatWenshu=$true;$MobileCombatSecond=$true;$MobileCombatDensity=$true;$MobileCombatField=$true;$MobileCombatRetaliation=$true;$MobileCombatRevive=$true;$MobileCombatRemoteLife=$true
 $a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-second' -and $a -contains '--mobile-combat-field' -and $a -contains '--mobile-combat-revive' -and $a -contains '--mobile-combat-remote-life') 'Wenshu preserves all prior flags'
 $MobileCombatWenshu=$false;$b=@(Get-RepeatedGrowthArguments);Check ($b.Count -eq $a.Count-2 -and $b -notcontains '--mobile-combat-wenshu') 'Wenshu disabled preserves exact previous pairs'
 $MobileCombatWenshu=$true;$MobileCombatFuhu=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-fuhu' -and $a -contains '--mobile-combat-wenshu') 'Wenshu and Fuhu coexist independently'
 $MobileCombatWenshu=$false;$MobileCombatFuhu=$false;$MobileCombatRemoteLife=$false;$MobileCombatRevive=$false;$MobileCombatRetaliation=$false;$MobileCombatField=$false;$MobileCombatSecond=$false;$MobileCombatDensity=$false
 $MobileCombatMedicine=$true;$MobileCombatPractice=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatMedicine requires')};Check $caught 'Medicine requires practice'
 $MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true;$BoundedPortalLifetime=$true
 foreach($endpoint in @('Server','Client')){
  $Target=$endpoint;$a=@(Get-RepeatedGrowthArguments)
  Check ($a[-2] -ceq '--mobile-combat-medicine' -and $a[-1] -ceq 'true') 'Medicine forwards both endpoints'
  Check ($a -notcontains '--mobile-combat-second' -and $a -notcontains '--mobile-combat-field' -and $a -notcontains '--mobile-combat-revive') 'Medicine independently requires only practice'
 }
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatMedicine":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'mobile Medicine strict boolean'
  Set-Content $ConfigPath ('{"MobileCombatMedicine":'+$bad+'}');$Config=@{};$caught=$false
  try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary Medicine strict boolean'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatMedicine=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatMedicine -is [bool] -and $saved.MobileCombatMedicine -eq $enabled) 'ordinary preserves Medicine bool'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatMedicine -eq $enabled) 'mobile reads Medicine bool'
 }
 & {param([switch]$MobileCombatMedicine) $saved='{"MobileCombatMedicine":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatMedicine) 'explicit Medicine false wins'} -MobileCombatMedicine:$false
 & {param([switch]$MobileCombatMedicine) $saved='{"MobileCombatMedicine":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatMedicine) 'explicit Medicine true wins'} -MobileCombatMedicine
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-medicine')) 'ordinary launcher never activates Medicine'
 $MobileCombatMedicine=$true;$MobileCombatSecond=$true;$MobileCombatDensity=$true;$MobileCombatField=$true;$MobileCombatRetaliation=$true;$MobileCombatRevive=$true;$MobileCombatRemoteLife=$true
 $a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-second' -and $a -contains '--mobile-combat-field' -and $a -contains '--mobile-combat-revive' -and $a -contains '--mobile-combat-remote-life') 'Medicine preserves all prior flags'
 $MobileCombatMedicine=$false;$b=@(Get-RepeatedGrowthArguments);Check ($b.Count -eq $a.Count-2 -and $b -notcontains '--mobile-combat-medicine') 'Medicine disabled preserves exact previous pairs'
 $MobileCombatMedicine=$true;$MobileCombatFuhu=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-fuhu' -and $a -contains '--mobile-combat-medicine') 'Medicine and Fuhu coexist independently'
 $MobileCombatWenshu=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-wenshu' -and $a -contains '--mobile-combat-medicine') 'Medicine preserves Wenshu independently'
 $MobileCombatMedicine=$false;$MobileCombatWenshu=$false;$MobileCombatFuhu=$false;$MobileCombatRemoteLife=$false;$MobileCombatRevive=$false;$MobileCombatRetaliation=$false;$MobileCombatField=$false;$MobileCombatSecond=$false;$MobileCombatDensity=$false
 $MobileCombatWander=$true;$MobileCombatPractice=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatWander requires')};Check $caught 'Wander requires practice'
 $MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true;$BoundedPortalLifetime=$true
 foreach($endpoint in @('Server','Client')){
  $Target=$endpoint;$a=@(Get-RepeatedGrowthArguments)
  Check ($a[-2] -ceq '--mobile-combat-wander' -and $a[-1] -ceq 'true') 'Wander forwards both endpoints'
  Check ($a -notcontains '--mobile-combat-second' -and $a -notcontains '--mobile-combat-field' -and $a -notcontains '--mobile-combat-revive') 'Wander independently requires only practice'
 }
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatWander":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'mobile Wander strict boolean'
  Set-Content $ConfigPath ('{"MobileCombatWander":'+$bad+'}');$Config=@{};$caught=$false
  try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary Wander strict boolean'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatWander=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatWander -is [bool] -and $saved.MobileCombatWander -eq $enabled) 'ordinary preserves Wander bool'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatWander -eq $enabled) 'mobile reads Wander bool'
 }
 & {param([switch]$MobileCombatWander) $saved='{"MobileCombatWander":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatWander) 'explicit Wander false wins'} -MobileCombatWander:$false
 & {param([switch]$MobileCombatWander) $saved='{"MobileCombatWander":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatWander) 'explicit Wander true wins'} -MobileCombatWander
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-wander')) 'ordinary launcher never activates Wander'
 $MobileCombatWander=$true;$MobileCombatSecond=$true;$MobileCombatDensity=$true;$MobileCombatField=$true;$MobileCombatRetaliation=$true;$MobileCombatRevive=$true;$MobileCombatRemoteLife=$true
 $a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-second' -and $a -contains '--mobile-combat-field' -and $a -contains '--mobile-combat-revive' -and $a -contains '--mobile-combat-remote-life') 'Wander preserves all prior flags'
 $MobileCombatWander=$false;$b=@(Get-RepeatedGrowthArguments);Check ($b.Count -eq $a.Count-2 -and $b -notcontains '--mobile-combat-wander') 'Wander disabled preserves exact previous pairs'
 $MobileCombatWander=$true;$MobileCombatFuhu=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-fuhu' -and $a -contains '--mobile-combat-wander') 'Wander and Fuhu coexist independently'
 $MobileCombatWenshu=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-wenshu' -and $a -contains '--mobile-combat-wander') 'Wander preserves Wenshu independently'
 $MobileCombatMedicine=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-medicine' -and $a -contains '--mobile-combat-wander') 'Wander preserves Medicine independently'
 $MobileCombatWander=$false;$MobileCombatMedicine=$false;$MobileCombatWenshu=$false;$MobileCombatFuhu=$false;$MobileCombatRemoteLife=$false;$MobileCombatRevive=$false;$MobileCombatRetaliation=$false;$MobileCombatField=$false;$MobileCombatSecond=$false;$MobileCombatDensity=$false
 $MobileMedicineShortcut=$true;$MobileCombatPractice=$true;$MobileCombatMedicine=$false;$caught=$false
 try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileMedicineShortcut requires')};Check $caught 'MedicineShortcut requires medicine'
 $MobileCombatMedicine=$true;$MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true;$BoundedPortalLifetime=$true
 foreach($endpoint in @('Server','Client')){
  $Target=$endpoint;$a=@(Get-RepeatedGrowthArguments)
  Check ($a[-2] -ceq '--mobile-medicine-shortcut' -and $a[-1] -ceq 'true') 'MedicineShortcut forwards both endpoints'
  Check ($a -notcontains '--mobile-combat-second' -and $a -notcontains '--mobile-combat-field' -and $a -notcontains '--mobile-combat-revive') 'MedicineShortcut requires medicine without unrelated combat capabilities'
 }
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileMedicineShortcut":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'mobile MedicineShortcut strict boolean'
  Set-Content $ConfigPath ('{"MobileMedicineShortcut":'+$bad+'}');$Config=@{};$caught=$false
  try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary MedicineShortcut strict boolean'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileMedicineShortcut=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileMedicineShortcut -is [bool] -and $saved.MobileMedicineShortcut -eq $enabled) 'ordinary preserves MedicineShortcut bool'
  Invoke-Expression $read.Extent.Text;Check ($MobileMedicineShortcut -eq $enabled) 'mobile reads MedicineShortcut bool'
 }
 & {param([switch]$MobileMedicineShortcut) $saved='{"MobileMedicineShortcut":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileMedicineShortcut) 'explicit MedicineShortcut false wins'} -MobileMedicineShortcut:$false
 & {param([switch]$MobileMedicineShortcut) $saved='{"MobileMedicineShortcut":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileMedicineShortcut) 'explicit MedicineShortcut true wins'} -MobileMedicineShortcut
 Check (-not $ordinary.Extent.Text.Contains('--mobile-medicine-shortcut')) 'ordinary launcher never activates MedicineShortcut'
 $MobileMedicineShortcut=$true;$MobileCombatSecond=$true;$MobileCombatDensity=$true;$MobileCombatField=$true;$MobileCombatRetaliation=$true;$MobileCombatRevive=$true;$MobileCombatRemoteLife=$true
 $a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-second' -and $a -contains '--mobile-combat-field' -and $a -contains '--mobile-combat-revive' -and $a -contains '--mobile-combat-remote-life') 'MedicineShortcut preserves all prior flags'
 $MobileMedicineShortcut=$false;$b=@(Get-RepeatedGrowthArguments);Check ($b.Count -eq $a.Count-2 -and $b -notcontains '--mobile-medicine-shortcut') 'MedicineShortcut disabled preserves exact previous pairs'
 $MobileMedicineShortcut=$true;$MobileCombatFuhu=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-fuhu' -and $a -contains '--mobile-medicine-shortcut') 'MedicineShortcut and Fuhu coexist independently'
 $MobileCombatWenshu=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-wenshu' -and $a -contains '--mobile-medicine-shortcut') 'MedicineShortcut preserves Wenshu independently'
 $MobileCombatMedicine=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-medicine' -and $a -contains '--mobile-medicine-shortcut') 'MedicineShortcut preserves Medicine independently'
 $MobileCombatWander=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-wander' -and $a -contains '--mobile-medicine-shortcut') 'MedicineShortcut preserves Wander independently'
 $MobileMedicineShortcut=$false;$MobileCombatMedicine=$false;$MobileCombatWenshu=$false;$MobileCombatFuhu=$false;$MobileCombatRemoteLife=$false;$MobileCombatRevive=$false;$MobileCombatRetaliation=$false;$MobileCombatField=$false;$MobileCombatSecond=$false
 $MobileManualLevelUp=$true;$MobileStarter261=$true;$MobileCombatPractice=$true;$EquipmentCrossMap=$true;$BoundedPortalLifetime=$true;$MobileCombatDensityWander=$true
 foreach($pair in @(@($false,$false),@($true,$false),@($false,$true))){$MobileCombatWander=$pair[0];$MobileCombatDensity=$pair[1];$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatDensityWander requires')};Check $caught 'DensityWander requires both existing capabilities'}
 $MobileCombatWander=$true;$MobileCombatDensity=$true
 foreach($endpoint in @('Server','Client')){$Target=$endpoint;$a=@(Get-RepeatedGrowthArguments);Check ($a -contains '--mobile-combat-density-wander' -and $a -contains '--mobile-combat-wander' -and $a -contains '--mobile-combat-density') 'DensityWander forwards all dependencies to both endpoints'}
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatDensityWander":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'mobile DensityWander strict boolean'
  Set-Content $ConfigPath ('{"MobileCombatDensityWander":'+$bad+'}');$Config=@{};$caught=$false;try{Import-LocalConfig}catch{$caught=$true};Check $caught 'ordinary DensityWander strict boolean'
 }
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatDensityWander=$enabled}|ConvertTo-Json|Set-Content $ConfigPath;$Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatDensityWander -is [bool] -and $saved.MobileCombatDensityWander -eq $enabled) 'ordinary preserves DensityWander bool';Invoke-Expression $read.Extent.Text;Check ($MobileCombatDensityWander -eq $enabled) 'mobile reads DensityWander bool'
 }
 & {param([switch]$MobileCombatDensityWander) $saved='{"MobileCombatDensityWander":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatDensityWander) 'explicit DensityWander false wins'} -MobileCombatDensityWander:$false
 & {param([switch]$MobileCombatDensityWander) $saved='{"MobileCombatDensityWander":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatDensityWander) 'explicit DensityWander true wins'} -MobileCombatDensityWander
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-density-wander')) 'ordinary launcher never activates DensityWander'
 $MobileCombatDensityWander=$true;$MobileCombatWander=$true;$MobileCombatDensity=$true;$a=@(Get-RepeatedGrowthArguments);$MobileCombatDensityWander=$false;$b=@(Get-RepeatedGrowthArguments)
 Check ($b.Count -eq $a.Count-2 -and $b -notcontains '--mobile-combat-density-wander') 'DensityWander false removes only its exact pair'
 $MobileCombatFieldWander=$true;$MobileCombatField=$true;$MobileCombatDensityWander=$false;$MobileCombatDensity=$true;$MobileCombatWander=$true;$MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true
 $caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatFieldWander requires')};Check $caught 'FieldWander requires DensityWander'
 $MobileCombatDensityWander=$true;$MobileCombatField=$false;$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatFieldWander requires')};Check $caught 'FieldWander requires Field'
 $MobileCombatField=$true
 foreach($endpoint in @('Server','Client')){$Target=$endpoint;$BoundedPortalLifetime=$true;$a=@(Get-RepeatedGrowthArguments);Check ($a[-2] -ceq '--mobile-combat-field-wander' -and $a[-1] -ceq 'true') 'both actual process consumers receive FieldWander pair'}
 foreach($bad in @('"false"','1','null','[]','{}')){$saved=('{"MobileCombatFieldWander":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$true};Check $caught 'FieldWander JSON strict bool'}
 foreach($enabled in @($false,$true)){
  @{Maps='maps.pak';MobileCombatFieldWander=$enabled}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatFieldWander -is [bool] -and $saved.MobileCombatFieldWander -eq $enabled) 'ordinary save preserves FieldWander boolean'
  Invoke-Expression $read.Extent.Text;Check ($MobileCombatFieldWander -eq $enabled) 'mobile reads FieldWander value'
 }
 & {param([switch]$MobileCombatFieldWander) $saved='{"MobileCombatFieldWander":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatFieldWander) 'explicit FieldWander false overrides saved true'} -MobileCombatFieldWander:$false
 & {param([switch]$MobileCombatFieldWander) $saved='{"MobileCombatFieldWander":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatFieldWander) 'explicit FieldWander true overrides saved false'} -MobileCombatFieldWander
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-field-wander')) 'ordinary launcher preserves without activating FieldWander'
 $MobileCombatFieldWander=$false;$a=@(Get-RepeatedGrowthArguments);Check ($a -notcontains '--mobile-combat-field-wander') 'disabled FieldWander emits no pair'
 $ui=Get-Content (Join-Path $SourceRoot 'client/Business/BusinessMain.MobileBootstrap.cs') -Raw
 $fieldIndex=$ui.IndexOf('_mobileCombatFieldEnabled = MobileCombatFieldLaunchOptions.Parse(')
 $densityIndex=$ui.IndexOf('_mobileCombatDensityWanderEnabled = MobileCombatDensityWanderLaunchOptions.Parse(')
 $fieldWanderIndex=$ui.IndexOf('_mobileCombatFieldWanderEnabled = MobileCombatFieldWanderLaunchOptions.Parse(')
 Check ($fieldIndex -ge 0 -and $densityIndex -ge 0 -and $fieldWanderIndex -gt $fieldIndex -and $fieldWanderIndex -gt $densityIndex) 'actual Godot bootstrap parses both dependencies before FieldWander'
 $MobileCombatHpMedicine=$true;$MobileCombatMedicine=$true;$MobileCombatChase=$true;$MobileCombatRetaliation=$true
 foreach($endpoint in @('Server','Client')){
  $Target=$endpoint;$BoundedPortalLifetime=$true;$MobileCombatFieldWander=$true;$a=@(Get-RepeatedGrowthArguments)
  Check ($a -contains '--mobile-combat-field-wander' -and $a -contains '--mobile-combat-hp-medicine' -and $a -contains '--mobile-combat-chase') 'FieldWander preserves HP and Chase process arguments'
  $MobileCombatFieldWander=$false;$b=@(Get-RepeatedGrowthArguments)
  Check ($b.Count -eq $a.Count-2 -and $b -notcontains '--mobile-combat-field-wander' -and $b -contains '--mobile-combat-hp-medicine' -and $b -contains '--mobile-combat-chase') 'disabling FieldWander removes only its pair and keeps HP plus Chase'
 }
 Write-Output "FINALPASS $checks production PowerShell configuration checks; no SDK/native/game launched"
}finally{Remove-Item -LiteralPath $work -Recurse -Force}
