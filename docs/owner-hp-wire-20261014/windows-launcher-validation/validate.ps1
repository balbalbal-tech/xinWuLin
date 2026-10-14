param([Parameter(Mandatory=$true)][string]$ScriptPath)
$ErrorActionPreference='Stop'
$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($ScriptPath,[ref]$tokens,[ref]$errors)
if($errors.Count){$errors | Format-List *;exit 1}
$func=$ast.FindAll({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Quote-NativeArgument'},$true)
if($func.Count -ne 1){throw 'quote function missing'}
# Evaluate only this pure helper; never dot-source the launcher or start processes.
Invoke-Expression $func[0].Extent.Text
$cases=@(
 @('D:\repo folder\test.dll','"D:\repo folder\test.dll"'),
 @('D:\folder\','"D:\folder\\"'),
 @('D:\x;y\a&b.dll','"D:\x;y\a&b.dll"'),
 @('--headless','"--headless"'),
 @('','""')
)
foreach($case in $cases){if((Quote-NativeArgument $case[0]) -cne $case[1]){throw "quote mismatch $($case[0])"}}
foreach($bad in @('a"b',"a`nb","a`0b")){
 $rejected=$false;try{Quote-NativeArgument $bad | Out-Null}catch{$rejected=$true}
 if(-not $rejected){throw 'argument not rejected'}
}
$names=@($ast.ParamBlock.Parameters | ForEach-Object {$_.Name.VariablePath.UserPath})
foreach($name in @('GodotExe','RepoRoot','MapPackage','NativeLibraryDirectory','FreshRun','DotNetExe')){if($name -notin $names){throw "required exposed parameter missing: $name"}}
$text=[IO.File]::ReadAllText($ScriptPath)
if($text -notmatch "if \(Test-Path -LiteralPath \`$script:run\)" ){throw 'fresh-directory guard missing'}
@{status='PASS';powerShell=$PSVersionTable.PSVersion.ToString();astErrors=$errors.Count;quoteCases=$cases.Count;rejectedArguments=3;scope='AST plus pure argument helper only; no Windows execution or child processes'} | ConvertTo-Json
