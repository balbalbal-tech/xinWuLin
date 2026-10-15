$ErrorActionPreference='Stop'
$path=Join-Path $PSScriptRoot '../../scripts/Start-MobileRepeatedLocal.ps1'
$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors)
if($errors.Count -ne 0){throw ($errors|Out-String)}
if(-not ($ast.ParamBlock.Parameters.Name.VariablePath.UserPath -contains 'BoundedPortalLifetime')){throw 'missing parameter'}
$count=0
foreach($argsSet in @(
 @{Target='Client';EquipmentCrossMap=$true},
 @{Target='Server'},
 @{Target='Server';TwoPlayerCrossMap=$true},
 @{Target='Server';EquipmentPreview=$true},
 @{Target='Server';EquipmentCrossMap=$true;CrossMap=$true},
 @{Target='Server';EquipmentCrossMap=$true;TwoPlayer=$true},
 @{Target='Server';EquipmentCrossMap=$true;TwoPlayerCrossMap=$true},
 @{Target='Server';EquipmentCrossMap=$true;EquipmentPreview=$true},
 @{Target='Server';EquipmentCrossMap=$true;SkipClientBuild=$true}
)) {
 try { & $path @argsSet -BoundedPortalLifetime;throw 'unexpected success' }
 catch {if(-not $_.Exception.Message.StartsWith('BoundedPortalLifetime requires Server with EquipmentCrossMap only;')){throw};$count++}
}
# Execute the actual guard AST, without sourcing platform helpers or launching a server.
$guard=$ast.EndBlock.Statements[0].Extent.Text
$Target='Server';$EquipmentCrossMap=$true;$BoundedPortalLifetime=$true
$SkipClientBuild=$false;$EquipmentPreview=$false;$TwoPlayer=$false;$TwoPlayerCrossMap=$false;$CrossMap=$false
Invoke-Expression $guard;$count++
$BoundedPortalLifetime=$false;$Target='Client';$EquipmentCrossMap=$false
Invoke-Expression $guard;$count++
$forward=$ast.FindAll({param($node) $node -is [System.Management.Automation.Language.IfStatementAst] -and $node.Extent.Text.Contains("`$HostArguments += @('--mobile-bounded-portal-lifetime', 'true')")},$true) | Select-Object -Last 1
if($null -eq $forward){throw 'missing conditional exact argument forwarding'}
$HostArguments=@();$BoundedPortalLifetime=$false;Invoke-Expression $forward.Extent.Text
if($HostArguments.Count -ne 0){throw 'default leaked flag'};$count++
$HostArguments=@();$BoundedPortalLifetime=$true;Invoke-Expression $forward.Extent.Text
if($HostArguments.Count -ne 2 -or $HostArguments[0] -cne '--mobile-bounded-portal-lifetime' -or $HostArguments[1] -cne 'true'){throw 'incorrect enabled forwarding'};$count++
Write-Output "PASS $count launcher assertions and PowerShell AST parse"
