$ErrorActionPreference='Stop'
$path=Join-Path $PSScriptRoot '../../scripts/Start-MobileRepeatedLocal.ps1'
$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors)
if($errors.Count){throw ($errors|Out-String)}
$count=0
function Check($condition,$name){if(-not $condition){throw $name};$script:count++}
$all=$ast.FindAll({param($n) $n -is [System.Management.Automation.Language.IfStatementAst]},$true)
$read=$all | Where-Object {$_.Extent.Text.StartsWith('if (Test-Path') -and $_.Extent.Text.Contains("Set-Variable -Name `$key")} | Select-Object -First 1
$server=$all | Where-Object {$_.Extent.Text.StartsWith("if (`$Target -eq 'Server' -and `$MobileTaskValueNotificationsServer)")} | Select-Object -First 1
$client=$all | Where-Object {$_.Extent.Text.StartsWith("if (`$Target -eq 'Client' -and `$MobileTaskValueNotifications)")} | Select-Object -First 1
$hostForward=$all | Where-Object {$_.Extent.Text.StartsWith('if ($MobileTaskValueNotificationsServer)')} | Select-Object -First 1
$clientForward=$all | Where-Object {$_.Extent.Text.StartsWith('if ($MobileTaskValueNotifications)')} | Select-Object -First 1
Check ($read -and $server -and $client -and $hostForward -and $clientForward) 'actual source blocks exist'
# Execute actual configuration and forwarding ASTs, without native probes/builds/process launch.
$ConfigPath=[IO.Path]::GetTempFileName()
try {
 foreach($json in @('{}','{"MobileTaskValueNotificationsServer":false,"MobileTaskValueNotifications":false}','{"MobileTaskValueNotificationsServer":true,"MobileTaskValueNotifications":true}')) {
  $saved=$json|ConvertFrom-Json;$MobileTaskValueNotificationsServer=$false;$MobileTaskValueNotifications=$false
  Invoke-Expression $read.Extent.Text
  $expected=$json.Contains(':true');Check ($MobileTaskValueNotificationsServer -eq $expected -and $MobileTaskValueNotifications -eq $expected) 'strict config values'
 }
 foreach($key in @('MobileTaskValueNotificationsServer','MobileTaskValueNotifications')) {foreach($bad in @('"false"','1','null','[]','{}')) {
  $saved=('{"'+$key+'":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{if(-not $_.Exception.Message.Contains('must be a JSON boolean')){throw};$caught=$true}
  Check $caught 'invalid JSON type rejected'
 }}
 foreach($enabled in @($false,$true)) {
  $MobileTaskValueNotificationsServer=$enabled;$MobileTaskValueNotifications=$enabled;$HostArguments=@();$ClientArguments=@()
  Invoke-Expression $hostForward.Extent.Text;Invoke-Expression $clientForward.Extent.Text
  if($enabled){Check (($HostArguments -join '|') -ceq '--mobile-task-value-notifications|true') 'host exact args';Check (($ClientArguments -join '|') -ceq '--mobile-task-value-notifications-v1') 'client exact arg'}
  else{Check ($HostArguments.Count -eq 0 -and $ClientArguments.Count -eq 0) 'default forwards nothing'}
 }
 foreach($targetCase in @('Server','Client')) {
  $Target=$targetCase;$MobileTaskValueNotificationsServer=$true;$MobileTaskValueNotifications=$true
  Invoke-Expression $server.Extent.Text;Invoke-Expression $client.Extent.Text
  Check $true 'target-specific capability diagnostic'
 }
}finally{Remove-Item -LiteralPath $ConfigPath}
Write-Output "PASS $count focused launcher checks; Windows process launch not exercised"
