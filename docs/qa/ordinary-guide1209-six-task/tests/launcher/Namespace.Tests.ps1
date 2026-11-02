param([Parameter(Mandatory=$true)][string]$SourceScript,[Parameter(Mandatory=$true)][string]$ResultPath)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$expected='49c05847f45367d7a42dd32b38c7d16dbb8a71faf29061b7a12e0bfdc31ff3d6'
if((Get-FileHash -LiteralPath $SourceScript -Algorithm SHA256).Hash.ToLowerInvariant() -cne $expected){throw 'source pin'}
$source=[IO.File]::ReadAllText($SourceScript);$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($SourceScript,[ref]$tokens,[ref]$errors)
if($errors.Count -ne 0){throw 'parser'}
$segments=[Collections.Generic.List[object]]::new();$checks=[Collections.Generic.List[string]]::new()
function Check([bool]$x,[string]$n){if(-not $x){throw $n};$checks.Add($n)}
function Extract([string]$name){
 $nodes=@($ast.FindAll({param($n) $n -is [System.Management.Automation.Language.AssignmentStatementAst] -and $n.Left.Extent.Text -ceq ('$'+$name) -and $n.Operator -eq [System.Management.Automation.Language.TokenKind]::Equals},$true))
 if($nodes.Count -ne 1){throw "ambiguous AST $name"};$node=$nodes[0];$text=$node.Extent.Text
 if($source.Substring($node.Extent.StartOffset,$node.Extent.EndOffset-$node.Extent.StartOffset) -cne $text){throw 'extent'}
 $segments.Add([pscustomobject]@{name=$name;start=$node.Extent.StartOffset;end=$node.Extent.EndOffset;sha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($text))).ToLowerInvariant()});return $text
}
$snippets=@('TokenName','TokenDirectory','token','ClientCredentialArguments','arguments')|ForEach-Object{Extract $_}
$body='param([bool]$Directory,[string]$Parent)' + "`n" + @'
$CharacterDirectory=$Directory;$ManualLevel=$false;$All31Combat=$false;$Guide1203=$false;$Combat1202=$false;$Quest1201=$false
$SaveDirectory=$Parent;$dll='dummy.dll';$Maps='dummy-maps';$Navigation='dummy-navigation';$NpcSource='dummy-source';$ClientRoot='dummy-client';$Population='dummy-population';$Port=12345
'@ + "`n" + ($snippets -join "`n") + "`n" + '@{token=$token;directory=$TokenDirectory;credential=$ClientCredentialArguments;server=$arguments}'
$pure=[scriptblock]::Create($body)
foreach($parent in @('/tmp/not-a-real-save','/tmp/dummy space/save')){
 foreach($enabled in @($false,$true)){
  $o=& $pure $enabled $parent
  $dir=if($enabled){Join-Path $parent 'ordinary-training-damage-careers-v3-guides1206-1209'}else{$parent}
  $name=if($enabled){'ordinary-character-directory.access-token'}else{'new-configured-world.access-token'}
  Check ($o.directory -ceq $dir) 'exact namespace selection'
  Check ($o.token -ceq (Join-Path $dir $name)) 'original token AST path'
  Check ($o.credential.Count -eq 2 -and $o.credential[1] -ceq $o.token) 'client original credential argv exact path'
  $flag=if($enabled){'--configured-world-character-directory-token-file'}else{'--configured-world-token-file'}
  Check ($o.credential[0] -ceq $flag) 'original client credential flag'
  $i=[array]::IndexOf($o.server,'--data-dir');Check ($i -ge 0 -and $o.server[$i+1] -ceq $parent) 'server original data-dir remains parent'
  Check (@($o.server|Where-Object{$_ -ceq '--data-dir'}).Count -eq 1) 'one parent data-dir argument'
 }
}
Check ((Get-FileHash -LiteralPath $SourceScript -Algorithm SHA256).Hash.ToLowerInvariant() -ceq $expected) 'source unchanged'
[pscustomobject]@{passed=$true;classification='PowerShell language AST path/argv unit only, no Windows startup';sourceSha256=$expected;parserErrors=0;checks=$checks;checkCount=$checks.Count;cases=4;segments=$segments;externalProcessesLaunched=0;credentialFilesRead=0;originalFullScriptExecuted=$false}|ConvertTo-Json -Depth 8|Set-Content -LiteralPath $ResultPath -Encoding utf8NoBOM
Write-Output "PASS $($checks.Count) namespace assertions;4cases;no external startup/credential read"
