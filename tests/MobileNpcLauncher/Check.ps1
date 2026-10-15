$ErrorActionPreference='Stop'
$path=Join-Path $PSScriptRoot '../../scripts/Start-MobileRepeatedLocal.ps1'
$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors)
if($errors.Count){throw ($errors|Out-String)}
$count=0
function Check($condition,$name){if(-not $condition){throw $name};$script:count++}
$all=$ast.FindAll({param($n) $n -is [System.Management.Automation.Language.IfStatementAst]},$true)
$read=$all | Where-Object {$_.Extent.Text.StartsWith('if (Test-Path') -and $_.Extent.Text.Contains("Set-Variable -Name `$key")} | Select-Object -First 1
$server=$all | Where-Object {$_.Extent.Text.StartsWith("if (`$Target -eq 'Server' -and `$MobileNpcDialogueTest)")} | Select-Object -First 1
$client=$all | Where-Object {$_.Extent.Text.StartsWith("if (`$Target -eq 'Client' -and `$MobileNpcDialogue)")} | Select-Object -First 1
$hostForward=$all | Where-Object {$_.Extent.Text.StartsWith('if ($MobileNpcDialogueTest)')} | Select-Object -First 1
$clientForward=$all | Where-Object {$_.Extent.Text.StartsWith('if ($MobileNpcDialogue)')} | Select-Object -First 1
Check ($read -and $server -and $client -and $hostForward -and $clientForward) 'actual source blocks exist'
# Execute actual configuration and forwarding ASTs, without native probes/builds/process launch.
$ConfigPath=[IO.Path]::GetTempFileName()
try {
 foreach($json in @('{}','{"MobileNpcDialogueTest":false,"MobileNpcDialogue":false}','{"MobileNpcDialogueTest":true,"MobileNpcDialogue":true}')) {
  $saved=$json|ConvertFrom-Json;$MobileNpcDialogueTest=$false;$MobileNpcDialogue=$false
  Invoke-Expression $read.Extent.Text
  $expected=$json.Contains(':true');Check ($MobileNpcDialogueTest -eq $expected -and $MobileNpcDialogue -eq $expected) 'strict config values'
 }
 foreach($key in @('MobileNpcDialogueTest','MobileNpcDialogue')) {foreach($bad in @('"false"','1','null','[]','{}')) {
  $saved=('{"'+$key+'":'+$bad+'}')|ConvertFrom-Json;$caught=$false
  try{Invoke-Expression $read.Extent.Text}catch{if(-not $_.Exception.Message.Contains('must be a JSON boolean')){throw};$caught=$true}
  Check $caught 'invalid JSON type rejected'
 }}
 foreach($enabled in @($false,$true)) {
  $MobileNpcDialogueTest=$enabled;$MobileNpcDialogue=$enabled;$HostArguments=@();$ClientArguments=@()
  Invoke-Expression $hostForward.Extent.Text;Invoke-Expression $clientForward.Extent.Text
  if($enabled){Check (($HostArguments -join '|') -ceq '--mobile-npc-dialogue-test|true') 'host exact args';Check (($ClientArguments -join '|') -ceq '--mobile-npc-dialogue-v1') 'client exact arg'}
  else{Check ($HostArguments.Count -eq 0 -and $ClientArguments.Count -eq 0) 'default forwards nothing'}
 }
 $MobileNpcDialogueTest=$true;$MobileNpcDialogue=$true
 foreach($targetCase in @('Server','Client')) {foreach($equipment in @($false,$true)){foreach($bounded in @($false,$true)){
  $Target=$targetCase;$EquipmentCrossMap=$equipment;$BoundedPortalLifetime=$bounded;$bad=$false
  try{Invoke-Expression $server.Extent.Text;Invoke-Expression $client.Extent.Text}catch{if(-not $_.Exception.Message.Contains('requires Start-MobileEquipmentCrossMap')){throw};$bad=$true}
  $expectedBad=-not $equipment -or ($Target -eq 'Server' -and -not $bounded)
  Check ($bad -eq $expectedBad) 'profile guard'
 }}}
 $Target='Server';$MobileNpcDialogueTest=$false;$MobileNpcDialogue=$true;$EquipmentCrossMap=$false;$BoundedPortalLifetime=$false
 Invoke-Expression $server.Extent.Text;Invoke-Expression $client.Extent.Text;Check $true 'client setting cannot enable server'
 $Target='Client';$MobileNpcDialogueTest=$true;$MobileNpcDialogue=$false
 Invoke-Expression $server.Extent.Text;Invoke-Expression $client.Extent.Text;Check $true 'server setting cannot enable client'
}finally{Remove-Item -LiteralPath $ConfigPath}
Write-Output "PASS $count focused launcher checks; Windows process launch not exercised"
