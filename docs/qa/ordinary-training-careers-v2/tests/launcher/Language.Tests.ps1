param([Parameter(Mandatory=$true)][string]$SourceScript,[Parameter(Mandatory=$true)][string]$ResultPath)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$expected='04d420840bf60b2f6c8e9fbc6bfffcbb5786ad96908b9bf8fa7cbe563cc57a2c'
$sourceHash=(Get-FileHash -LiteralPath $SourceScript -Algorithm SHA256).Hash.ToLowerInvariant()
if($sourceHash -ne $expected){throw 'source pin mismatch'}
$source=[IO.File]::ReadAllText($SourceScript)
$tokens=$null;$parseErrors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($SourceScript,[ref]$tokens,[ref]$parseErrors)
$checks=[Collections.Generic.List[string]]::new();$cases=[Collections.Generic.List[object]]::new();$segments=[Collections.Generic.List[object]]::new()
function Check([bool]$Ok,[string]$Name){if(-not $Ok){throw "ASSERT: $Name"};$checks.Add($Name)}
function Pick-One($Nodes,[string]$Name){$xs=@($Nodes);if($xs.Count -ne 1){throw "AST unique $Name count=$($xs.Count)"};return $xs[0]}
function Exact-Text($Node,[string]$Name){
 $text=$Node.Extent.Text
 if($source.Substring($Node.Extent.StartOffset,$Node.Extent.EndOffset-$Node.Extent.StartOffset) -cne $text){throw 'AST exact extent mismatch'}
 $hash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($text))).ToLowerInvariant()
 $segments.Add([pscustomobject]@{name=$Name;startOffset=$Node.Extent.StartOffset;endOffset=$Node.Extent.EndOffset;sha256Utf8=$hash})
 return $text
}
Check (@($parseErrors).Count -eq 0) 'actual production whole-file Parser zero errors'
$paramText=Exact-Text $ast.ParamBlock 'original ParamBlock'
$ifs=@($ast.EndBlock.Statements | Where-Object {$_ -is [System.Management.Automation.Language.IfStatementAst]})
$promotion=Pick-One @($ifs | Where-Object {$_.Extent.Text.Contains("`$PSBoundParameters.ContainsKey('NpcStatus')")}) 'NpcStatus default promotion'
$inventory=Pick-One @($ifs | Where-Object {$_.Extent.Text.Contains("`$PSBoundParameters.ContainsKey('InventoryRead')")}) 'InventoryRead default promotion'
$promotionText=Exact-Text $promotion 'original NpcStatus default If'
$inventoryText=Exact-Text $inventory 'original InventoryRead default If'
$guardNodes=@($ifs | Where-Object {$_.Extent.Text -match "throw '-(InventoryRead requires|NpcStatus requires|ManualLevel requires|CharacterDirectory requires)"})
Check ($guardNodes.Count -eq 4) 'four original nearby validation guards found'
$guardText=($guardNodes | ForEach-Object {Exact-Text $_ 'original pure validation guard'}) -join "`n"
foreach($node in @($promotion,$inventory)+$guardNodes){
 $commands=@($node.FindAll({param($n)$n -is [System.Management.Automation.Language.CommandAst]},$true))
 Check ($commands.Count -eq 0) 'selected default/guard AST has no command invocation'
}
$questNodes=@($ifs | Where-Object {$_.Extent.Text -match '^if \(\$(ManualLevel|CharacterDirectory|InventoryRead|NpcStatus)\) \{ \$QuestArguments \+='})
Check ($questNodes.Count -eq 4) 'four original pure QuestArguments appends found'
$questText=($questNodes | ForEach-Object {Exact-Text $_ 'original QuestArguments conditional append'}) -join "`n"
$serverBranch=Pick-One @($ifs | Where-Object {$_.Clauses[0].Item1.Extent.Text -ceq "`$Target -eq 'Server'"}) 'Server branch'
$serverBody=$serverBranch.Clauses[0].Item2.Statements
$serverInit=Pick-One @($serverBody | Where-Object {$_ -is [System.Management.Automation.Language.AssignmentStatementAst] -and $_.Left.Extent.Text -ceq '$arguments' -and $_.Operator -eq 'Equals'}) 'Server argv initializer'
$serverAppend=Pick-One @($serverBody | Where-Object {$_.Extent.Text -ceq '$arguments += $QuestArguments'}) 'Server QuestArguments append'
$serverText=(Exact-Text $serverInit 'original Server array initializer')+"`n"+(Exact-Text $serverAppend 'original Server QuestArguments append')
$clientCommand=Pick-One @($ast.FindAll({param($n)$n -is [System.Management.Automation.Language.CommandAst] -and $n.InvocationOperator -eq 'Ampersand' -and $n.CommandElements[0].Extent.Text -ceq '$Godot' -and $n.Extent.Text.Contains('@QuestArguments')},$true)) 'Client Godot argument AST'
Check (@($clientCommand.CommandElements | Where-Object {$_ -is [System.Management.Automation.Language.VariableExpressionAst] -and $_.Splatted -and $_.VariablePath.UserPath -ceq 'QuestArguments'}).Count -eq 1) 'actual Client command AST contains exactly one QuestArguments splat'
$clientArgText=($clientCommand.CommandElements | Select-Object -Skip 1 | ForEach-Object {Exact-Text $_ 'original Client argument AST'}) -join ' '
# Only original pure param/default/array AST is executed. No original entry script,
# dotnet/Godot call, build, Start-Process, filesystem credential lookup or auth read.
# Collect-PureArguments is an in-process argument/splat unit function, NOT an external
# process mock and NOT evidence that Windows native argument quoting or startup works.
$setup=@'
$dll='UNIT-HOST-DLL-NOT-EXECUTED';$Maps='UNIT-MAPS-NOT-OPENED';$Navigation='UNIT-NAV';$NpcSource='UNIT-NPC-NOT-OPENED';$ClientRoot='UNIT-CLIENT';$Population='UNIT-POPULATION-NOT-OPENED';$SaveDirectory='UNIT-SAVE-NOT-OPENED'
$ClientCredentialArguments=@('UNIT-CREDENTIAL-ARG-NOT-OPENED');$ClientPresentationArguments=@('UNIT-PRESENTATION-ARG')
$QuestArguments=@()
function Collect-PureArguments { return ,@($args) }
'@
$tail=@'
[pscustomobject]@{target=$Target;port=$Port;npcStatus=[bool]$NpcStatus;npcBound=$PSBoundParameters.ContainsKey('NpcStatus');npcType=$NpcStatus.GetType().FullName;inventoryRead=[bool]$InventoryRead;questArguments=@($QuestArguments);serverArguments=@($arguments);clientArguments=@($clientArguments)}
'@
$pureCode=$paramText+"`n"+$inventoryText+"`n"+$promotionText+"`n"+$setup+"`n"+$questText+"`n"+$serverText+"`n`$clientArguments=Collect-PureArguments "+$clientArgText+"`n"+$tail
$guardedCode=$paramText+"`n"+$inventoryText+"`n"+$promotionText+"`n"+$guardText+"`n[pscustomobject]@{npcStatus=[bool]`$NpcStatus}"
$pure=[scriptblock]::Create($pureCode);$guarded=[scriptblock]::Create($guardedCode)
# Ensure the generated controlled script contains only the one local capture command.
$unitCommands=@($pure.Ast.FindAll({param($n)$n -is [System.Management.Automation.Language.CommandAst]},$true))
Check ($unitCommands.Count -eq 1 -and $unitCommands[0].GetCommandName() -ceq 'Collect-PureArguments') 'generated unit body invokes only local pure argument collector'
function New-Ordinary([string]$Target){return @{Target=$Target;All31Combat=$true;All31SourceMotion=$true;ManualLevel=$true;CharacterDirectory=$true}}
function Pair-Count($Items){$count=0;for($i=0;$i -lt $Items.Count;$i++){if($Items[$i] -ceq '--configured-world-npc-status'){if($i+1 -ge $Items.Count -or $Items[$i+1] -cne 'NEW-source-npc-status-schema5-v1'){throw 'bad status profile pair'};$count++}};return $count}
function Run-Case([string]$Name,[hashtable]$Params,[bool]$Expected,[bool]$Bound){
 $o=& $pure @Params
 $careerDirectoryExpected=($Params.ContainsKey('CharacterDirectory') -and [bool]$Params.CharacterDirectory)
 foreach($actualArgs in @(@{label='Quest';values=$o.questArguments},@{label='Server';values=$o.serverArguments},@{label='Client';values=$o.clientArguments})){
  $hits=@();for($ci=0;$ci -lt $actualArgs.values.Count;$ci++){if($actualArgs.values[$ci] -ceq '--configured-world-character-directory'){$hits+=,$ci}}
  $careerCount=if($careerDirectoryExpected){1}else{0}
  Check ($hits.Count -eq $careerCount) "$Name $($actualArgs.label) exact directory flag count"
  if($careerDirectoryExpected){Check ($hits[0]+1 -lt $actualArgs.values.Count -and $actualArgs.values[$hits[0]+1] -ceq 'NEW-ordinary-training-careers-lobby-v2') "$Name $($actualArgs.label) actual new LobbyMode argv"}
 }
 Check ($o.npcStatus -eq $Expected) "$Name actual switch value"
 Check ($o.npcBound -eq $Bound) "$Name actual PSBoundParameters presence"
 Check ($o.npcType -ceq 'System.Management.Automation.SwitchParameter') "$Name actual SwitchParameter type"
 $want=if($Expected){1}else{0}
 Check ((Pair-Count $o.questArguments) -eq $want) "$Name actual QuestArguments pair count"
 Check ((Pair-Count $o.serverArguments) -eq $want) "$Name original Server array append"
 Check ((Pair-Count $o.clientArguments) -eq $want) "$Name original Client argument/splat unit binding"
 $cases.Add([pscustomobject]@{name=$Name;target=$o.target;npcStatus=$o.npcStatus;explicitlyBound=$o.npcBound;questPairCount=$want;serverPairCount=$want;clientPairCount=$want})
}
$excluded=@('NativeOnly','Quest1201','Combat1202','Guide1203','SourceMotion','GenericTalk1204','GenericTalkFamily','KillTask','FieldAi','FieldAiV2','FieldAiV3','FieldAiV4','PlayerHealth','FieldProactive')
Check ($excluded.Count -eq 14) 'fourteen exact excluded profiles'
foreach($target in @('Server','Client')){
 Run-Case "$target ordinary omitted" (New-Ordinary $target) $true $false
 $p=New-Ordinary $target;$p.NpcStatus=$false;Run-Case "$target explicit false" $p $false $true
 $p=New-Ordinary $target;$p.NpcStatus=$true;Run-Case "$target explicit true" $p $true $true
 Run-Case "$target no ordinary prerequisites" @{Target=$target} $false $false
 foreach($required in @('All31Combat','All31SourceMotion','ManualLevel','CharacterDirectory')){
  $p=New-Ordinary $target;$p[$required]=$false;Run-Case "$target prerequisite false $required" $p $false $false
  $p=New-Ordinary $target;$p.Remove($required);Run-Case "$target prerequisite absent $required" $p $false $false
 }
 foreach($flag in $excluded){
  $p=New-Ordinary $target;$p[$flag]=$true;Run-Case "$target excluded default $flag" $p $false $false
  $p.NpcStatus=$false;Run-Case "$target excluded explicit false $flag" $p $false $true
  $p.NpcStatus=$true;Run-Case "$target excluded explicit true preserved selector $flag" $p $true $true
 }
 $p=New-Ordinary $target;$o=& $guarded @p;Check $o.npcStatus "$target original guard ordinary allowed"
 $p.NpcStatus=$false;$o=& $guarded @p;Check (-not $o.npcStatus) "$target original guards explicit false allowed"
}
function Must-Reject([string]$Name,[scriptblock]$Code,[hashtable]$Params){$failed=$false;try{$null=& $Code @Params}catch{$failed=$true};Check $failed $Name}
Must-Reject 'real ValidateSet rejects bad Target' $pure @{Target='Other'}
Must-Reject 'real ValidateRange rejects low Port' $pure @{Target='Server';Port=1023}
Must-Reject 'real ValidateRange rejects high Port' $pure @{Target='Server';Port=65536}
Must-Reject 'real parameter binder rejects unknown parameter' $pure @{Target='Server';NotAParameter=$true}
Must-Reject 'original NpcStatus guard rejects missing ManualLevel' $guarded @{Target='Server';NpcStatus=$true}
Must-Reject 'original ManualLevel guard rejects missing All31' $guarded @{Target='Server';ManualLevel=$true}
Must-Reject 'original CharacterDirectory guard rejects incompatible FieldAi' $guarded @{Target='Server';All31Combat=$true;All31SourceMotion=$true;ManualLevel=$true;CharacterDirectory=$true;FieldAi=$true}
Check ((Get-FileHash -LiteralPath $SourceScript -Algorithm SHA256).Hash.ToLowerInvariant() -ceq $sourceHash) 'original published product script unchanged after tests'
$result=[pscustomobject]@{passed=$true;classification='actual PowerShell7 Unix parser and in-process original AST language/argument unit tests only; NOT Windows startup or native-process validation';powerShellVersion=$PSVersionTable.PSVersion.ToString();platform=$PSVersionTable.Platform;sourceSha256=$sourceHash;wholeFileParserErrors=@($parseErrors).Count;tokenCount=$tokens.Count;caseCount=$cases.Count;checkCount=$checks.Count;excludedProfiles=$excluded;checks=$checks;cases=$cases;sourceSegments=$segments;externalProcessesLaunched=0;realCredentialFilesRead=0;originalEntryScriptExecuted=$false;productChanged=$false;limits=@('PowerShell7 Linux, not Windows PowerShell5.1 or Windows-native argument quoting.','Original full entry script/BAT/Godot/dotnet launch is not executed or mocked as successful.','Profile exclusion cases exercise the original default-selection expression; explicit true preservation is not acceptance by all later launcher validations.','Client argv is original command AST arguments bound to a local pure collector; no process startup claim.','Only four nearby original pure guards are executed; other file-dependent profile validators are not executed.')}
$result | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $ResultPath -Encoding utf8NoBOM
Write-Output "PASS $($checks.Count) assertions / $($cases.Count) cases; Parser0; externalprocess0; credentialread0"
