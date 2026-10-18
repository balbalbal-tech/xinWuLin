param([Parameter(Mandatory=$true)][string]$Root)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
. (Join-Path $Root 'scripts/MobileClientBuildReceipt.ps1')
$checks=0
function Check([bool]$Ok,[string]$Name){if(-not $Ok){throw $Name};$script:checks++;Write-Output "PASS $Name"}
function Reject([scriptblock]$Action,[string]$Name){$caught=$false;try{& $Action}catch{$caught=$_.Exception.Message -like '*无法复用客户端构建*'};Check $caught $Name}
function WriteText([string]$Path,[string]$Value){$null=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($Path));[IO.File]::WriteAllText($Path,$Value,(New-Object Text.UTF8Encoding($false)))}
$work=Join-Path ([IO.Path]::GetTempPath()) ('mobile-build-receipt-'+[Guid]::NewGuid().ToString('N'))
$tree=Join-Path $work 'checkout';$lease=$null
function MakeFixture {
 WriteText (Join-Path $tree 'client/Jianxia2.Client.csproj') '<Project><ItemGroup><ProjectReference Include="../shared/Jianxia2.Shared.csproj"/><ProjectReference Include="../shared/MobileWorldProtocol/MobileWorldProtocol.csproj"/><ProjectReference Include="../shared/MobileAttributeProtocol/MobileAttributeProtocol.csproj"/></ItemGroup></Project>'
 foreach($p in @('shared/Jianxia2.Shared.csproj','shared/MobileWorldProtocol/MobileWorldProtocol.csproj','shared/MobileAttributeProtocol/MobileAttributeProtocol.csproj')){WriteText (Join-Path $tree $p) '<Project/>'}
 WriteText (Join-Path $tree 'shared/Unused/Unused.csproj') '<Project><ItemGroup><ProjectReference Include="$(UnusedProperty)"/></ItemGroup></Project>'
 WriteText (Join-Path $tree 'client/Example.cs') 'class Example {}'
 WriteText (Join-Path $tree 'client/project.godot') '[application]'
 WriteText (Join-Path $tree 'client/assets/a.png') 'synthetic original resource, no image claim'
 WriteText (Join-Path $tree 'client/.godot/imported/a.ctex') 'synthetic generated import'
 $out=Join-Path $tree 'client/.godot/mono/temp/bin/Debug'
 $libraries=[ordered]@{};$runtime=[ordered]@{}
 foreach($name in @('Jianxia2.Client','Jianxia2.Shared','MobileWorldProtocol','MobileAttributeProtocol')){
  $libraries[$name+'/1.0']=[ordered]@{type='project'};$runtime[$name+'/1.0']=[ordered]@{runtime=@{($name+'.dll')=@{}}}
  WriteText (Join-Path $out ($name+'.dll')) ('synthetic '+$name)
 }
 # Package assembly is deliberately outside the project's own DLL receipt set.
 $libraries['GodotSharp/4.6.3']=[ordered]@{type='package'};$runtime['GodotSharp/4.6.3']=[ordered]@{runtime=@{'GodotSharp.dll'=@{}}}
 WriteText (Join-Path $out 'Jianxia2.Client.deps.json') (ConvertTo-Json -InputObject @{libraries=$libraries;targets=@{'.NETCoreApp,Version=v8.0'=$runtime}} -Depth 9)
 WriteText (Join-Path $out 'Jianxia2.Client.runtimeconfig.json') '{"runtimeOptions":{}}'
 $null=[IO.Directory]::CreateDirectory((Join-Path $tree 'runtime'))
}
function OpenWrite {return [IO.File]::Open((Join-Path $tree 'runtime/mobile-two-player-crossmap-client-build.lock'),[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)}
function OpenRead {return [IO.File]::Open((Join-Path $tree 'runtime/mobile-two-player-crossmap-client-build.lock'),[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::Read)}
function Succeed {
 $l=OpenWrite
 try{$started=Start-MobileClientBuildGeneration $tree $l;Complete-MobileClientBuildGeneration $tree $l $started;return $started.Generation}finally{$l.Dispose()}
}
function Verify([string]$Generation=''){$l=OpenRead;try{Assert-MobileClientBuildReceipt $tree $l $Generation}finally{$l.Dispose()}}
try {
 MakeFixture
 $lease=OpenWrite
 Reject {Assert-MobileClientBuildReceipt $tree $lease} 'old outputs with no success receipt cannot be reused'
 $started=Start-MobileClientBuildGeneration $tree $lease
 $dll=Join-Path $tree 'client/.godot/mono/temp/bin/Debug/MobileAttributeProtocol.dll';$old=[IO.File]::ReadAllText($dll);Remove-Item -LiteralPath $dll
 Reject {Complete-MobileClientBuildGeneration $tree $lease $started} 'missing fourth actual dependency prevents success marker'
 Check (-not (Test-Path (Get-MobileClientBuildReceiptPath $tree))) 'failed completion leaves no marker'
 WriteText $dll $old;Complete-MobileClientBuildGeneration $tree $lease $started;$lease.Dispose();$lease=$null
 Verify $started.Generation;Check $true 'no-Git successful build/import generation can be reused'
 $saved=Get-Content (Get-MobileClientBuildReceiptPath $tree) -Raw|ConvertFrom-Json
 Check (@($saved.Outputs|Where-Object {$_.Name.EndsWith('.dll')}).Count -eq 4) 'deps-driven receipt covers all four project DLLs'
 Check ($null -eq $saved.GitHead) 'non-Git checkout retains honest absent commit'
 $validReceipt=Get-Content (Get-MobileClientBuildReceiptPath $tree) -Raw;$badReceipt=$validReceipt|ConvertFrom-Json;$badReceipt.GitHead='--output=invalid-option'
 WriteText (Get-MobileClientBuildReceiptPath $tree) (ConvertTo-Json $badReceipt -Depth 8)
 Reject {Verify} 'malformed Git marker cannot become command options';WriteText (Get-MobileClientBuildReceiptPath $tree) $validReceipt
 Reject {Verify ('0'*32)} 'different generation is refused'
 $lease=OpenRead;$second=OpenRead
 try {Check ($lease.CanRead -and $second.CanRead) 'two verified clients can hold shared leases';$blocked=$false;try{$bad=OpenWrite;$bad.Dispose()}catch{$blocked=$true};Check $blocked 'exclusive rebuild is blocked by an active client lease'}finally{$second.Dispose();$lease.Dispose();$lease=$null}
 WriteText $dll ($old+'changed');Reject {Verify} 'changed own DLL invalidates successful generation';WriteText $dll $old
 $source=Join-Path $tree 'client/Example.cs';$sourceItem=Get-Item $source;$sourceTime=$sourceItem.LastWriteTimeUtc;$sourceText=[IO.File]::ReadAllText($source)
 WriteText $source ($sourceText+' changed');Reject {Verify} 'modified source metadata requires option1 rebuild';WriteText $source $sourceText;[IO.File]::SetLastWriteTimeUtc($source,$sourceTime)
 $added=Join-Path $tree 'shared/NewFile.cs';WriteText $added 'class NewFile {}';Reject {Verify} 'new source file is detected';Remove-Item $added
 Remove-Item $source;Reject {Verify} 'deleted source file is detected';WriteText $source $sourceText;[IO.File]::SetLastWriteTimeUtc($source,$sourceTime)
 $import=Join-Path $tree 'client/.godot/imported/a.ctex';$importTime=(Get-Item $import).LastWriteTimeUtc;$importText=[IO.File]::ReadAllText($import)
 WriteText $import ($importText+' changed');Reject {Verify} 'changed generated import metadata invalidates generation';WriteText $import $importText;[IO.File]::SetLastWriteTimeUtc($import,$importTime)
 WriteText (Join-Path $tree 'client/assets/a.png') 'changed original resource by filename'
 Verify;Check $true 'original asset content is not an identity-rejection gate'
 $lease=OpenWrite;$next=Start-MobileClientBuildGeneration $tree $lease
 Check (-not (Test-Path (Get-MobileClientBuildReceiptPath $tree))) 'begin under exclusive lock invalidates old success immediately'
 WriteText $source ($sourceText+' during build')
 Reject {Complete-MobileClientBuildGeneration $tree $lease $next} 'source changed during build cannot publish success'
 $lease.Dispose();$lease=$null;Reject {Verify} 'failed first build cannot resurrect stale outputs'
 $generation=Succeed;Verify $generation;Check $true 'new successful generation restores reusable state'
 Check (@(Get-ChildItem (Join-Path $tree 'runtime') -Filter '*.tmp').Count -eq 0) 'atomic publication leaves no temporary receipt'
 $saved=Get-Content (Get-MobileClientBuildReceiptPath $tree) -Raw|ConvertFrom-Json
 Check ($saved.Generation -cne $started.Generation) 'new build has distinct generation'
 if(Get-Command git -ErrorAction SilentlyContinue){
  function InvokeFixtureGit([string[]]$Arguments){$null=& git -C $tree @Arguments 2>&1;if($LASTEXITCODE -ne 0){throw 'temporary Git fixture command failed'}}
  InvokeFixtureGit @('init','--quiet');InvokeFixtureGit @('config','user.name','Local Receipt Fixture');InvokeFixtureGit @('config','user.email','fixture@example.invalid')
  InvokeFixtureGit @('add','client/Example.cs','client/project.godot','client/Jianxia2.Client.csproj','shared','client/assets/a.png');InvokeFixtureGit @('-c','commit.gpgsign=false','commit','--quiet','-m','fixture source')
  $generation=Succeed;$saved=Get-Content (Get-MobileClientBuildReceiptPath $tree) -Raw|ConvertFrom-Json
  Check ($saved.GitHead -cmatch '^[0-9a-f]{40,64}$') 'available Git HEAD is recorded'
  Move-Item (Join-Path $tree '.git') (Join-Path $tree 'hidden-git')
  try {Reject {Verify} 'recorded Git version becoming unreadable cannot silently downgrade proof'} finally {Move-Item (Join-Path $tree 'hidden-git') (Join-Path $tree '.git')}
  WriteText (Join-Path $tree 'client/assets/a.png') 'resource-only second commit';InvokeFixtureGit @('add','client/assets/a.png');InvokeFixtureGit @('-c','commit.gpgsign=false','commit','--quiet','-m','resource only')
  Verify;Check $true 'resource-only Git change does not reject by resource identity'
  $t=(Get-Item $source).LastWriteTimeUtc;$sameLength=[IO.File]::ReadAllText($source).Replace('Example','Another')
  WriteText $source $sameLength;[IO.File]::SetLastWriteTimeUtc($source,$t);InvokeFixtureGit @('add','client/Example.cs');InvokeFixtureGit @('-c','commit.gpgsign=false','commit','--quiet','-m','code with restored metadata')
  Reject {Verify} 'Git code diff detects same-size source change with restored mtime'
 } else {Write-Output 'SKIP optional temporary Git checks: git is unavailable'}
 # Invoke the exact new Start-RepeatedClient body with explicit in-process
 # compiler/import doubles. This checks marker call ordering without any SDK.
 $launcher=Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1'
 if(Test-Path -LiteralPath $launcher){
  $helper=(Resolve-Path (Join-Path $Root 'scripts/MobileClientBuildReceipt.ps1')).Path
  $tokens=$null;$errors=$null;$ast=[Management.Automation.Language.Parser]::ParseFile($launcher,[ref]$tokens,[ref]$errors)
  Check ($errors.Count -eq 0) 'actual launcher parses after narrow build hooks'
  $fn=$ast.Find({param($node)$node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -ceq 'Start-RepeatedClient'},$true)
  Check ($null -ne $fn -and (Get-Content $launcher -Raw).Contains('$LockedClientBuild = $TwoPlayer -or $TwoPlayerCrossMap')) 'all admitted reuse profiles include the fixed-map TwoPlayer lock'
  $null=[IO.Directory]::CreateDirectory((Join-Path $tree 'scripts'));Copy-Item $helper (Join-Path $tree 'scripts/MobileClientBuildReceipt.ps1')
  & {
   param($FunctionText,$FixtureRoot)
   $Root=$FixtureRoot;$Godot='InvokeReceiptFakeGodot';$Port=9001;$GrowthArguments=@();$LockedClientBuild=$true;$SkipClientBuild=$false
   foreach($flag in @('RemoteCombatPreset','RemoteJiayeCombatPreset','RemoteFuhuCombatPreset','MultiCornerCrossMapPreset','FemaleMap25','FemaleEquipmentMap25','FemaleEquipmentTwoPlayerMap25','OrdinaryCreature','CrossMap','TwoPlayer','TwoPlayerCrossMap','EquipmentPreview','EquipmentCrossMap','MobileNpcDialogue','MobileTaskValueNotifications')){Set-Variable $flag $false}
   . ([scriptblock]::Create($FunctionText))
   function Require-BusinessPath([string]$Path){return $Path}
   function dotnet {
    $script:buildCalls++;$script:beginCleared=-not(Test-Path (Get-MobileClientBuildReceiptPath $Root))
    $global:LASTEXITCODE=if($script:fakeMode -ceq 'build-fail'){1}else{0}
   }
   function InvokeReceiptFakeGodot {
    if($args -contains '--version'){$global:LASTEXITCODE=0;return '4.6.3.stable.mono'}
    if($args -contains '--import'){
     $script:importCalls++;$script:importBeforeReceipt=-not(Test-Path (Get-MobileClientBuildReceiptPath $Root))
     $global:LASTEXITCODE=if($script:fakeMode -ceq 'import-fail'){1}else{0};return
    }
    $script:launchCalls++;$script:publishedAtLaunch=Test-Path (Get-MobileClientBuildReceiptPath $Root)
    $script:sharedHeld=$false;try{$wrong=OpenWrite;$wrong.Dispose()}catch{$script:sharedHeld=$true};$global:LASTEXITCODE=0
   }
   $script:buildCalls=0;$script:importCalls=0;$script:launchCalls=0;$script:fakeMode='success'
   Start-RepeatedClient
   Check ($script:buildCalls -eq 1 -and $script:importCalls -eq 1 -and $script:launchCalls -eq 1 -and $script:beginCleared -and $script:importBeforeReceipt -and $script:publishedAtLaunch -and $script:sharedHeld) 'actual first-client body invalidates then builds/imports/publishes under locks'
   $generation=(Get-Content (Get-MobileClientBuildReceiptPath $Root) -Raw|ConvertFrom-Json).Generation
   $SkipClientBuild=$true;Start-RepeatedClient
   Check ($script:buildCalls -eq 1 -and $script:importCalls -eq 1 -and $script:launchCalls -eq 2 -and (Get-Content (Get-MobileClientBuildReceiptPath $Root) -Raw|ConvertFrom-Json).Generation -ceq $generation) 'actual second-client body reuses one generation without build or import'
   $changed=Join-Path $Root 'client/NewAfterBuild.cs';WriteText $changed 'class Added {}'
   Reject {Start-RepeatedClient} 'actual second-client body rejects source added after first build'
   Check ($script:launchCalls -eq 2) 'source mismatch never reaches game double or auto rebuild'
   Remove-Item $changed;$SkipClientBuild=$false
   foreach($mode in @('build-fail','import-fail')){
    $script:fakeMode=$mode;$caught=$false;try{Start-RepeatedClient}catch{$caught=$_.Exception.Message -like '*failed*'}
    Check ($caught -and -not(Test-Path (Get-MobileClientBuildReceiptPath $Root)) -and $script:launchCalls -eq 2) "actual $mode leaves no success or game launch"
   }
   $probe=OpenWrite;$probe.Dispose();Check $true 'actual failure finally releases build lock'
  } $fn.Extent.Text $tree
 } else {Write-Output 'SKIP launcher integration: exact post-live launcher is not supplied'}
 Write-Output "FINALPASS $checks receipt/lock checks using synthetic outputs and command doubles; no SDK, Godot or live build"
} finally {if($null -ne $lease){$lease.Dispose()};if(Test-Path $work){Remove-Item $work -Recurse -Force}}
