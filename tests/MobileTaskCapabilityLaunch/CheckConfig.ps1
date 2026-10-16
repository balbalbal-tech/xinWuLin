param([string]$Root = (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent))
$ErrorActionPreference='Stop'
$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile((Join-Path $Root 'scripts/Start-BusinessLocal.ps1'),[ref]$tokens,[ref]$errors)
if($errors.Count){throw ($errors|Out-String)}
foreach($name in @('Import-LocalConfig','Save-LocalConfig')) {
    $fn=$ast.Find({param($n) $n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name},$true)
    if($null -eq $fn){throw "missing $name"}
    . ([scriptblock]::Create($fn.Extent.Text))
}
$checks=0
function Check([bool]$value,[string]$label){if(-not $value){throw $label};$script:checks++;Write-Output "PASS $label"}
$work=Join-Path ([IO.Path]::GetTempPath()) ('launcher-config-'+[Guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory -Path $work
$ConfigPath=Join-Path $work 'business-launcher.local.json'
try {
 $Config=@{};Import-LocalConfig;Check ($Config.Count -eq 0) 'missing config keeps all opt-ins absent'
 foreach($value in @($false,$true)){
  @{Maps='maps_s.pak';Godot='godot.exe';SaveDirectory='runtime/save';MobileTaskValueNotificationsServer=$value;MobileTaskValueNotifications=$value}|ConvertTo-Json|Set-Content $ConfigPath
  $Config=@{};Import-LocalConfig
  Check ($Config['MobileTaskValueNotificationsServer'] -is [bool] -and $Config['MobileTaskValueNotificationsServer'] -eq $value) "server bool $value retained"
  Check ($Config['MobileTaskValueNotifications'] -is [bool] -and $Config['MobileTaskValueNotifications'] -eq $value) "client bool $value retained"
  $Config['Maps']='new-maps.pak';Save-LocalConfig
  $saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileTaskValueNotificationsServer -eq $value -and $saved.MobileTaskValueNotifications -eq $value -and $saved.Maps -eq 'new-maps.pak') "path write preserves both booleans $value"
 }
 foreach($bad in @('{"MobileTaskValueNotifications":"false"}','{"MobileTaskValueNotificationsServer":1}','{"MobileTaskValueNotifications":null}','{"Unknown":true}','{"Maps":false}','[]')){
  Set-Content $ConfigPath $bad;$Config=@{};$rejected=$false
  try{Import-LocalConfig}catch{$rejected=$true}
  Check $rejected "reject invalid setting $bad"
 }
 Set-Content $ConfigPath '{"Maps":"maps_s.pak"}';$Config=@{};Import-LocalConfig
 Check (-not $Config.ContainsKey('MobileTaskValueNotifications') -and -not $Config.ContainsKey('MobileTaskValueNotificationsServer')) 'legacy config does not gain opt-ins'
 $text=$ast.Extent.Text
 Check ($text.Contains('Import-LocalConfig') -and -not $text.Contains('--mobile-task-value-notifications') -and -not $text.Contains('WithModuleLoader')) 'ordinary launch has no mobile RPC/native feature forwarding'
 Write-Output "PASS $checks checks; production config functions only; no Host or SDK launched"
}finally{Remove-Item -LiteralPath $work -Recurse -Force}
