param([string]$SourceRoot=(Split-Path (Split-Path $PSScriptRoot -Parent) -Parent))
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$label){if(-not $ok){throw $label};$script:checks++;Write-Output "PASS $label"}
$path=Join-Path $SourceRoot 'scripts/Start-MobileRepeatedLocal.ps1';$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors)
Check ($errors.Count -eq 0) 'actual launcher parses'
$fn=$ast.Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Get-RepeatedPathArguments'},$true)
Check ($null -ne $fn) 'actual path gate found';.([scriptblock]::Create($fn.Extent.Text))
$MobileMultiCornerPath=$false;$MobileMap=25;$OrdinaryCreature=$false;$CrossMap=$false;$TwoPlayer=$false;$TwoPlayerCrossMap=$false;$EquipmentPreview=$false;$EquipmentCrossMap=$false;$PairedCombatPreset=$false;$FemaleMap25=$false;$BoundedPortalLifetime=$false;$Target='Server'
Check (@(Get-RepeatedPathArguments).Count -eq 0) 'defaultoff adds no capability'
$MobileMultiCornerPath=$true
foreach($Target in @('Server','Client')){Check ((@(Get-RepeatedPathArguments)-join '|') -ceq '--mobile-multicorner-path|true') "old standalone $Target exact flag"}
$OrdinaryCreature=$true;$EquipmentCrossMap=$true;$Target='Server'
$caught=$false;try{$null=Get-RepeatedPathArguments}catch{$caught=$_.Exception.Message.Contains('requires BoundedPortalLifetime')};Check $caught 'equipment server rejects missing bounded transfer'
$BoundedPortalLifetime=$true
Check ((@(Get-RepeatedPathArguments)-join '|') -ceq '--mobile-multicorner-path|true') 'equipment server explicit bounded flag admitted'
$Target='Client';$BoundedPortalLifetime=$false
Check ((@(Get-RepeatedPathArguments)-join '|') -ceq '--mobile-multicorner-path|true') 'equipment client uses auth capability and has no server-only bounded switch'
foreach($name in @('CrossMap','TwoPlayer','TwoPlayerCrossMap','EquipmentPreview','PairedCombatPreset')){
 Set-Variable $name $true;$caught=$false;try{$null=Get-RepeatedPathArguments}catch{$caught=$_.Exception.Message.Contains('isolated single-player repeated map25')};Check $caught "still rejects $name";Set-Variable $name $false
}
$MobileMap=8;$caught=$false;try{$null=Get-RepeatedPathArguments}catch{$caught=$_.Exception.Message.Contains('Start at map25')};Check $caught 'normal launcher remains initialmap25';$MobileMap=25
$EquipmentCrossMap=$false;$caught=$false;try{$null=Get-RepeatedPathArguments}catch{$caught=$true};Check $caught 'ordinary-only is not newly enabled';$OrdinaryCreature=$false
$read=$ast.FindAll({param($n)$n -is [System.Management.Automation.Language.IfStatementAst]},$true)|Where-Object {$_.Extent.Text.StartsWith('if (-not $PairedCombatPreset -and ') -and $_.Extent.Text.Contains('(Test-Path -LiteralPath $ConfigPath)') -and $_.Extent.Text.Contains('$saved.PSObject.Properties[$key]')}|Select-Object -First 1
Check ($null -ne $read) 'actual optional config reader found'
$work=Join-Path ([IO.Path]::GetTempPath()) ('multicorner-crossmap-launcher-'+[Guid]::NewGuid().ToString('N'));$null=New-Item -ItemType Directory $work;$ConfigPath=Join-Path $work 'config.json';Set-Content $ConfigPath '{}'
try {
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileMultiCornerPath":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "strict JSON rejects $bad"
 }
 $saved='{"MobileMultiCornerPath":true}'|ConvertFrom-Json;$MobileMultiCornerPath=$false
 $PSBoundParameters['MobileMultiCornerPath']=$false;Invoke-Expression $read.Extent.Text
 Check (-not $MobileMultiCornerPath) 'explicit old observer false overrides saved true'
 $null=$PSBoundParameters.Remove('MobileMultiCornerPath');Invoke-Expression $read.Extent.Text
 Check $MobileMultiCornerPath 'unbound true remains explicit opt-in JSON'
 $PairedCombatPreset=$true;$MobileMultiCornerPath=$false;Invoke-Expression $read.Extent.Text
 Check (-not $MobileMultiCornerPath) 'existing fixed presets ignore optional flag'
 Check ($ast.Extent.Text.Contains("`$SaveFolder = 'runtime/saves-mobile-multicorner-equipment-crossmap-v1'") -and $ast.Extent.Text.Contains("`$SaveFolder = 'runtime/saves-mobile-multicorner-path-v1'")) 'new equipment save is separate and standalone save preserved'
 Check ($ast.Extent.Text.Contains('$GrowthArguments = @(Get-RepeatedGrowthArguments) + $PathArguments') -and $ast.Extent.Text.Contains('$HostArguments += $GrowthArguments') -and $ast.Extent.Text.Contains('$ClientArguments += $GrowthArguments')) 'actual process arguments use the validated flag'
 Check ($ast.Extent.Text.Contains('-EquipmentCrossMap -MobileMultiCornerPath. Old-cap observer:') -and $ast.Extent.Text.Contains('-MobileMultiCornerPath:`$false -SkipClientBuild')) 'guidance explicitly separates new mover and old observer'
 Write-Output "PASS $checks actual launcher checks; no SDK or game process"
} finally {Remove-Item -LiteralPath $work -Recurse -Force}
