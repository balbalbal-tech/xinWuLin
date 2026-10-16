$ErrorActionPreference='Stop'
$Root=Join-Path $PSScriptRoot '../..'
$t=$null;$e=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile((Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1'),[ref]$t,[ref]$e)
if($e.Count){throw ($e|Out-String)}
$ifs=$ast.FindAll({param($n)$n -is [System.Management.Automation.Language.IfStatementAst]},$true)
$read=$ifs|Where-Object {$_.Extent.Text.StartsWith('if (Test-Path') -and $_.Extent.Text.Contains('Set-Variable -Name $key')}|Select-Object -First 1
$guard=$ifs|Where-Object {$_.Extent.Text.StartsWith("if (`$Target -eq 'Server' -and `$MobileOriginalNpcDialogue)")}|Select-Object -First 1
$forward=$ifs|Where-Object {$_.Extent.Text.StartsWith('if ($MobileOriginalNpcDialogue)') -and $_.Extent.Text.Contains('$HostArguments')}|Select-Object -First 1
$fn=$ast.Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Resolve-RepeatedFile'},$true)
. ([scriptblock]::Create($fn.Extent.Text))
function Require-BusinessPath($Path){if(-not(Test-Path -LiteralPath $Path -PathType Leaf)){throw 'missing file'};return [IO.Path]::GetFullPath($Path)}
$count=0
function Check($v,$name){if(-not $v){throw $name};$script:count++}
function Reject($code){$bad=$false;try{& $code}catch{$bad=$true};Check $bad 'expected rejection'}
$work=Join-Path ([IO.Path]::GetTempPath()) ('original-launch-'+[guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory $work
$ConfigPath=Join-Path $work 'config.json';'{}'|Set-Content $ConfigPath
$realm=Join-Path $work 'actual.ini';'[Server]'|Set-Content $realm
try {
 Check ($read -and $guard -and $forward) 'production AST blocks found'
 foreach($json in @('{}','{"MobileOriginalNpcDialogue":false}','{"MobileOriginalNpcDialogue":true}')) {
  $MobileOriginalNpcDialogue=$false;$saved=$json|ConvertFrom-Json;Invoke-Expression $read.Extent.Text
  Check ($MobileOriginalNpcDialogue -eq $json.Contains(':true')) 'strict default bool'
 }
 foreach($bad in @('"false"','1','null','[]','{}')) {
  $saved=('{"MobileOriginalNpcDialogue":'+$bad+'}')|ConvertFrom-Json
  Reject {Invoke-Expression $read.Extent.Text}
 }
 $Target='Server';$MobileOriginalNpcDialogue=$true;$EquipmentCrossMap=$true;$BoundedPortalLifetime=$true;$MobileNpcDialogueTest=$true;$Config=@{OriginalNpcRealm=$realm}
 Invoke-Expression $guard.Extent.Text;Check $true 'actual realm file accepted'
 foreach($name in @('EquipmentCrossMap','BoundedPortalLifetime','MobileNpcDialogueTest')) {
  Set-Variable $name $false;Reject {Invoke-Expression $guard.Extent.Text};Set-Variable $name $true
 }
 $Config=@{};Reject {Invoke-Expression $guard.Extent.Text}
 $Config=@{OriginalNpcRealm=(Join-Path $work 'missing.ini')};Reject {Invoke-Expression $guard.Extent.Text}
 $Config=@{OriginalNpcRealm=$realm};$HostArguments=@();Invoke-Expression $forward.Extent.Text
 Check (($HostArguments -join '|') -ceq "--mobile-original-npc-dialogue|true|--mobile-original-npc-realm|$realm") 'exact server forwarding'
 $MobileOriginalNpcDialogue=$false;$Config=@{};$HostArguments=@();Invoke-Expression $guard.Extent.Text;Invoke-Expression $forward.Extent.Text
 Check ($HostArguments.Count -eq 0) 'default no forwarding or realm requirement'
 $Target='Client';$MobileOriginalNpcDialogue=$true;Invoke-Expression $guard.Extent.Text;Check $true 'server mode does not enable client'
 $business=[System.Management.Automation.Language.Parser]::ParseFile((Join-Path $Root 'scripts/Start-BusinessLocal.ps1'),[ref]$t,[ref]$e)
 if($e.Count){throw ($e|Out-String)}
 foreach($name in @('Import-LocalConfig','Save-LocalConfig')) {
  $f=$business.Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name},$true)
  . ([scriptblock]::Create($f.Extent.Text))
 }
 @{MobileOriginalNpcDialogue=$true;OriginalNpcRealm=$realm;Maps='maps.pak'}|ConvertTo-Json|Set-Content $ConfigPath
 $Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
 Check ($saved.MobileOriginalNpcDialogue -eq $true -and $saved.OriginalNpcRealm -ceq $realm) 'ordinary roundtrip preserves other mode'
 foreach($json in @('{"OriginalNpcRealm":false}','{"OriginalNpcRealm":""}','{"MobileOriginalNpcDialogue":1}','{"Unknown":true}')) {
  Set-Content $ConfigPath $json;$Config=@{};Reject {Import-LocalConfig}
 }
 $module=$ifs|Where-Object {$_.Extent.Text.StartsWith('if ($MobileOriginalNpcDialogue)') -and $_.Extent.Text.Contains('$moduleCandidate')}|Select-Object -First 1
 $copy=$ifs|Where-Object {$_.Extent.Text.StartsWith('if ($ModuleLibrary)')}|Select-Object -First 1
 $MobileOriginalNpcDialogue=$false;$ModuleLibrary=$null;Invoke-Expression $module.Extent.Text
 Check ($null -eq $ModuleLibrary) 'default needs no optional DLL'
 $MobileOriginalNpcDialogue=$true;$NativeLibrary=Join-Path $work 'business_lua.dll'
 Reject {Invoke-Expression $module.Extent.Text}
 'fixture bytes, never executed'|Set-Content (Join-Path $work 'fixed_module_lua.dll')
 function Mock-Probe { $global:LASTEXITCODE=0;$script:probeArgs=@($args) }
 $Python='Mock-Probe';Invoke-Expression $module.Extent.Text
 Check (($probeArgs -join '|').EndsWith('--kind|module-loader')) 'actual optional probe arguments'
 $HostDirectory=Join-Path $work 'host';$null=New-Item -ItemType Directory $HostDirectory
 Invoke-Expression $copy.Extent.Text;Invoke-Expression $copy.Extent.Text
 Check (Test-Path (Join-Path $HostDirectory 'fixed_module_lua.dll')) 'module copy and equal existing accepted'
 'different'|Set-Content (Join-Path $HostDirectory 'fixed_module_lua.dll');Reject {Invoke-Expression $copy.Extent.Text}
 Check ($guard.Extent.StartOffset -lt ($ast.Extent.Text.LastIndexOf('Start-RepeatedServer'))) 'guard before process launch'
 Write-Output "PASS $count actual production PowerShell checks; no game/native launched"
}finally{Remove-Item $work -Recurse -Force}
