param([string]$Launcher = (Join-Path $PSScriptRoot '../../scripts/Run-BusinessServer.ps1'))
$ErrorActionPreference = 'Stop'
$tokens = $null; $errors = $null
$ast = [System.Management.Automation.Language.Parser]::ParseFile((Resolve-Path $Launcher), [ref]$tokens, [ref]$errors)
if ($errors.Count) { throw 'Launcher parse errors.' }
$names = @($ast.ParamBlock.Parameters | ForEach-Object { $_.Name.VariablePath.UserPath })
foreach ($name in @('EnableShaolinTravel','EnableQuest283')) {
    if ($names -notcontains $name) { throw "Missing switch: $name" }
    $parameter = $ast.ParamBlock.Parameters | Where-Object { $_.Name.VariablePath.UserPath -eq $name }
    if ($parameter.StaticType -ne [System.Management.Automation.SwitchParameter] -or $null -ne $parameter.DefaultValue) { throw "Expected default-off switch: $name" }
}
$ifs = @($ast.FindAll({ param($n) $n -is [System.Management.Automation.Language.IfStatementAst] }, $true))
$dependency = @($ifs | Where-Object { $_.Clauses[0].Item1.Extent.Text -eq '$EnableQuest283 -and -not $EnableShaolinTravel' })
$shaolin = @($ifs | Where-Object { $_.Clauses[0].Item1.Extent.Text -eq '$EnableShaolinTravel' })
$quest = @($ifs | Where-Object { $_.Clauses[0].Item1.Extent.Text -eq '$EnableQuest283' })
if ($dependency.Count -ne 1 -or $shaolin.Count -ne 1 -or $quest.Count -ne 1) { throw 'Ambiguous switch wiring.' }
# Execute only the three actual AST statement extents, never the launcher/Host/native probe.
$probe = [scriptblock]::Create('param([bool]$EnableShaolinTravel,[bool]$EnableQuest283)' + "`n" + $dependency[0].Extent.Text + "`n" + '$HostArguments = @()' + "`n" + $shaolin[0].Extent.Text + "`n" + $quest[0].Extent.Text + "`n" + 'return $HostArguments')
foreach ($case in @(@($false,$false,''),@($true,$false,'--enable-shaolin-travel'),@($true,$true,'--enable-shaolin-travel,--enable-quest283'))) {
    $actual = @(& $probe $case[0] $case[1]) -join ','
    if ($actual -ne $case[2]) { throw "Unexpected flags: $actual" }
}
$rejected = $false
try { $null = & $probe $false $true } catch {
    if ($_.Exception.Message -ne 'EnableQuest283 requires EnableShaolinTravel.') { throw }
    $rejected = $true
}
if (-not $rejected) { throw 'Quest-only configuration was not rejected.' }
Write-Output 'PASS: four launcher combinations; actual extracted PowerShell statements; no Host started.'
