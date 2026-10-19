# NEW local build-success receipt. No source/asset contents are hashed.
# Call Begin/Complete under the launcher's exclusive lease; Assert under its read lease.
function Get-MobileClientBuildReceiptPath([string]$Root) {
    return Join-Path $Root 'runtime/mobile-client-build-success.json'
}
function Stop-MobileClientReuse([string]$Reason) {
    throw "无法复用客户端构建：$Reason。请关闭两个客户端，选择「1 首客户端构建」，构建和导入成功后再选「2 第二客户端复用」。不会自动重建、改存档或关闭进程。"
}
function Get-MobileClientBuildRoot([string]$Root) {
    return [IO.Path]::GetFullPath($Root).TrimEnd([char[]]@('/','\'))
}
function Assert-MobileClientBuildLease([string]$Root,[IO.FileStream]$Lease,[bool]$Write) {
    $expected=[IO.Path]::GetFullPath((Join-Path $Root 'runtime/mobile-two-player-crossmap-client-build.lock'))
    if($null -eq $Lease -or -not $Lease.CanRead -or ($Write -and -not $Lease.CanWrite) -or
       -not [string]::Equals([IO.Path]::GetFullPath($Lease.Name),$expected,[StringComparison]::OrdinalIgnoreCase)) {
        Stop-MobileClientReuse '缺少本次构建锁'
    }
}
function Get-MobileClientGitHead([string]$Root) {
    if(-not (Test-Path -LiteralPath (Join-Path $Root '.git')) -or -not (Get-Command git -ErrorAction SilentlyContinue)){return $null}
    $prior=Get-Variable -Name LASTEXITCODE -Scope Global -ErrorAction SilentlyContinue
    $priorValue=if($null -ne $prior){$prior.Value}else{$null}
    try {
        $top=@(& git -C $Root rev-parse --show-toplevel 2>$null);$topExit=$LASTEXITCODE
        if($topExit -ne 0 -or $top.Count -ne 1 -or (Get-MobileClientBuildRoot ([string]$top[0])) -ine (Get-MobileClientBuildRoot $Root)){return $null}
        $head=@(& git -C $Root rev-parse --verify HEAD 2>$null);$headExit=$LASTEXITCODE
        if($headExit -eq 0 -and $head.Count -eq 1 -and $head[0] -cmatch '^[0-9a-f]{40,64}$'){return [string]$head[0]}
        return $null
    } catch {return $null} finally {if($null -ne $prior){$global:LASTEXITCODE=$priorValue}else{Remove-Variable -Name LASTEXITCODE -Scope Global -ErrorAction SilentlyContinue}}
}
function Get-MobileClientBuildSources([string]$Root) {
    $rootPath=Get-MobileClientBuildRoot $Root
    $entries=New-Object 'System.Collections.Generic.List[object]'
    $stack=New-Object 'System.Collections.Generic.Stack[string]'
    foreach($name in @('client','shared')) {
        $dir=Join-Path $rootPath $name
        if(-not (Test-Path -LiteralPath $dir -PathType Container)){Stop-MobileClientReuse '代码目录缺失'}
        $stack.Push($dir)
    }
    while($stack.Count -gt 0) {
        $dir=$stack.Pop()
        foreach($child in [IO.Directory]::EnumerateDirectories($dir)) {
            if([IO.Path]::GetFileName($child) -in @('bin','obj','.godot','.git')){continue}
            # Metadata fallback covers normal local files, not junction targets. These
            # are explicitly outside this lightweight receipt's completeness claim.
            if(([IO.File]::GetAttributes($child) -band [IO.FileAttributes]::ReparsePoint) -ne 0){continue}
            $stack.Push($child)
        }
        foreach($file in [IO.Directory]::EnumerateFiles($dir)) {
            $name=[IO.Path]::GetFileName($file);$ext=[IO.Path]::GetExtension($file)
            if($ext -notin @('.cs','.csproj','.props','.targets','.resx') -and $name -notin @('global.json','NuGet.Config','nuget.config','.editorconfig','project.godot')){continue}
            $item=Get-Item -LiteralPath $file
            if(($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0){Stop-MobileClientReuse '代码文件使用了当前未支持的链接'}
            $entries.Add([pscustomobject]@{Path=$file.Substring($rootPath.Length+1).Replace('\','/');Length=[long]$item.Length;UtcTicks=[string]$item.LastWriteTimeUtc.Ticks})
        }
    }
    foreach($name in @('global.json','Directory.Build.props','Directory.Build.targets','Directory.Packages.props','NuGet.Config','nuget.config','.editorconfig')) {
        $file=Join-Path $rootPath $name
        if(Test-Path -LiteralPath $file -PathType Leaf) {
            $item=Get-Item -LiteralPath $file
            $entries.Add([pscustomobject]@{Path=$name;Length=[long]$item.Length;UtcTicks=[string]$item.LastWriteTimeUtc.Ticks})
        }
    }
    # This is a bounded conservative source set, not MSBuild evaluation. Refuse a
    # newly introduced external/expression reference rather than omit its code.
    $projects=New-Object 'System.Collections.Generic.Stack[string]'
    $projects.Push((Join-Path $rootPath 'client/Jianxia2.Client.csproj'));$seen=@{}
    while($projects.Count -gt 0) {
        $project=[IO.Path]::GetFullPath($projects.Pop())
        if($seen.ContainsKey($project)){continue};$seen[$project]=$true
        try {$xml=[xml](Get-Content -LiteralPath $project -Raw)}catch{Stop-MobileClientReuse '项目文件无法读取'}
        foreach($node in $xml.SelectNodes('//Compile[@Include] | //Import[@Project]')) {
            $include=if($node.Name -ceq 'Compile'){[string]$node.GetAttribute('Include')}else{[string]$node.GetAttribute('Project')}
            if($include.Contains('$') -or $include.IndexOfAny([char[]]'*?;') -ge 0){Stop-MobileClientReuse '显式代码或导入引用需要另行核对'}
            $full=[IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetDirectoryName($project)) $include))
            if(-not ($full.StartsWith((Join-Path $rootPath 'client')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or
                     $full.StartsWith((Join-Path $rootPath 'shared')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase))){Stop-MobileClientReuse '显式代码或导入引用超出当前代码目录'}
        }
        foreach($reference in $xml.SelectNodes('//ProjectReference')) {
            $include=[string]$reference.GetAttribute('Include')
            if([string]::IsNullOrWhiteSpace($include) -or $include.Contains('$') -or $include.IndexOfAny([char[]]'*?;') -ge 0){Stop-MobileClientReuse '项目引用超出当前轻量校验范围'}
            $full=[IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetDirectoryName($project)) $include))
            if(-not ($full.StartsWith((Join-Path $rootPath 'client')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or
                      $full.StartsWith((Join-Path $rootPath 'shared')+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase))){Stop-MobileClientReuse '项目引用超出当前代码目录'}
            $projects.Push($full)
        }
    }
    return @($entries | Sort-Object Path -Unique)
}
function Test-MobileClientBuildListEqual($Left,$Right) {
    $a=ConvertTo-Json -InputObject @($Left) -Depth 5 -Compress
    $b=ConvertTo-Json -InputObject @($Right) -Depth 5 -Compress
    return $a -ceq $b
}
function Assert-MobileClientGitCodeUnchanged([string]$Root,[string]$Before,[string]$After) {
    if($Before -and -not $After){Stop-MobileClientReuse '原成功记录的Git代码版本现在无法读取'}
    if(-not $Before -or $Before -ceq $After){return}
    # Only code/build configuration paths: no asset fingerprints or resource identity gate.
    $paths=@(':(glob)client/**/*.cs',':(glob)shared/**/*.cs',':(glob)client/**/*.csproj',':(glob)shared/**/*.csproj',
        ':(glob)client/**/*.props',':(glob)shared/**/*.props',':(glob)client/**/*.targets',':(glob)shared/**/*.targets',
        ':(glob)client/**/*.resx',':(glob)shared/**/*.resx','client/project.godot','global.json','Directory.Build.props',
        'Directory.Build.targets','Directory.Packages.props','NuGet.Config','nuget.config','.editorconfig',
        ':(glob)client/**/.editorconfig',':(glob)shared/**/.editorconfig',
        ':(glob)client/**/global.json',':(glob)shared/**/global.json',':(glob)client/**/NuGet.Config',
        ':(glob)shared/**/NuGet.Config',':(glob)client/**/nuget.config',':(glob)shared/**/nuget.config')
    $paths+=@(':(exclude,glob)**/bin/**',':(exclude,glob)**/obj/**',':(exclude,glob)**/.godot/**')
    $prior=Get-Variable -Name LASTEXITCODE -Scope Global -ErrorAction SilentlyContinue
    $priorValue=if($null -ne $prior){$prior.Value}else{$null}
    try {
        $output=@(& git -C $Root diff --name-only --no-ext-diff $Before $After -- @paths 2>$null);$exit=$LASTEXITCODE
        if($exit -ne 0){Stop-MobileClientReuse '无法核对当前提交的代码差异'}
        if($output.Count -gt 0){Stop-MobileClientReuse '提交中的代码或构建配置已变化'}
    } catch {Stop-MobileClientReuse '提交中的代码已变化或无法核对'} finally {if($null -ne $prior){$global:LASTEXITCODE=$priorValue}else{Remove-Variable -Name LASTEXITCODE -Scope Global -ErrorAction SilentlyContinue}}
}
function Get-MobileClientBuildOutputs([string]$Root) {
    $dir=Join-Path $Root 'client/.godot/mono/temp/bin/Debug'
    $deps=Join-Path $dir 'Jianxia2.Client.deps.json'
    if(-not (Test-Path -LiteralPath $deps -PathType Leaf)){Stop-MobileClientReuse '构建依赖清单缺失'}
    try {$data=Get-Content -LiteralPath $deps -Encoding UTF8 -Raw | ConvertFrom-Json}catch{Stop-MobileClientReuse '构建依赖清单无效'}
    if($null -eq $data.PSObject.Properties['libraries'] -or $null -eq $data.PSObject.Properties['targets']){Stop-MobileClientReuse '构建依赖清单缺少项目表'}
    $names=New-Object 'System.Collections.Generic.List[string]'
    foreach($library in @($data.libraries.PSObject.Properties | Where-Object {$null -ne $_.Value.PSObject.Properties['type'] -and $_.Value.type -ceq 'project'})) {
        foreach($target in $data.targets.PSObject.Properties) {
            $node=$target.Value.PSObject.Properties[$library.Name]
            if($null -eq $node){continue}
            $runtime=$node.Value.PSObject.Properties['runtime']
            if($null -eq $runtime){continue}
            foreach($item in $runtime.Value.PSObject.Properties) {
                if($item.Name.EndsWith('.dll',[StringComparison]::OrdinalIgnoreCase)) {
                    if([IO.Path]::GetFileName($item.Name) -cne $item.Name){Stop-MobileClientReuse '程序集输出布局超出当前范围'}
                    $names.Add($item.Name)
                }
            }
        }
    }
    if(-not $names.Contains('Jianxia2.Client.dll')){Stop-MobileClientReuse '客户端程序集不在依赖清单中'}
    $names.Add('Jianxia2.Client.deps.json');$names.Add('Jianxia2.Client.runtimeconfig.json')
    $result=foreach($name in @($names | Sort-Object -Unique)) {
        $path=Join-Path $dir $name
        if(-not (Test-Path -LiteralPath $path -PathType Leaf)){Stop-MobileClientReuse '成功构建所需程序集或配置缺失'}
        $item=Get-Item -LiteralPath $path
        [pscustomobject]@{Name=$name;Length=[long]$item.Length;Sha256=(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()}
    }
    return @($result)
}
function Get-MobileClientImportOutputs([string]$Root) {
    $dir=Join-Path $Root 'client/.godot/imported'
    if(-not (Test-Path -LiteralPath $dir -PathType Container)){Stop-MobileClientReuse '成功导入目录缺失'}
    # Metadata of generated outputs only. Original textures/models are not read or hashed.
    $items=@(Get-ChildItem -LiteralPath $dir -File | Sort-Object Name | ForEach-Object {
        [pscustomobject]@{Name=$_.Name;Length=[long]$_.Length;UtcTicks=[string]$_.LastWriteTimeUtc.Ticks}
    })
    if($items.Count -eq 0){Stop-MobileClientReuse '成功导入目录为空'}
    return $items
}
function Assert-MobileClientImportOutputs([string]$Root,$Recorded) {
    # Version1 receipts remain readable. Import caches are mutable after a
    # successful import: mtime changes and additional files do not identify a
    # different C# build. Keep every recorded filename/length as a conservative
    # availability check; missing or truncated outputs still reject reuse.
    $current=@(Get-MobileClientImportOutputs $Root)
    $byName=@{};foreach($entry in $current){$byName[[string]$entry.Name]=$entry}
    $recordedItems=@($Recorded);$seen=@{}
    if($recordedItems.Count -eq 0){Stop-MobileClientReuse '成功导入记录为空'}
    foreach($entry in $recordedItems) {
        if($null -eq $entry -or $null -eq $entry.PSObject.Properties['Name'] -or
           $null -eq $entry.PSObject.Properties['Length'] -or $null -eq $entry.PSObject.Properties['UtcTicks'] -or
           @($entry.PSObject.Properties).Count -ne 3 -or $entry.Name -isnot [string] -or
           [string]::IsNullOrWhiteSpace($entry.Name) -or $entry.Name.IndexOfAny([char[]]'/\') -ge 0 -or
           $entry.Name -in @('.','..') -or ($entry.Length -isnot [int] -and $entry.Length -isnot [long]) -or
           $entry.Length -lt 0 -or $entry.UtcTicks -isnot [string] -or $entry.UtcTicks -cnotmatch '^[0-9]+$') {
            Stop-MobileClientReuse '成功导入记录格式无效'
        }
        $name=[string]$entry.Name
        if($seen.ContainsKey($name)){Stop-MobileClientReuse '成功导入记录包含重复文件'}
        $seen[$name]=$true
        if(-not $byName.ContainsKey($name)){Stop-MobileClientReuse ("已记录的导入产物缺失：{0}" -f $name)}
        if([long]$entry.Length -ne [long]$byName[$name].Length) {
            Stop-MobileClientReuse ("导入产物长度已变化：{0}（记录 {1} 字节，当前 {2} 字节）；未按普通缓存时间变化放行" -f $name,$entry.Length,$byName[$name].Length)
        }
    }
}
function Start-MobileClientBuildGeneration([string]$Root,[IO.FileStream]$Lease) {
    Assert-MobileClientBuildLease $Root $Lease $true
    $path=Get-MobileClientBuildReceiptPath $Root
    if(Test-Path -LiteralPath $path){Remove-Item -LiteralPath $path -Force}
    return [pscustomobject]@{Generation=[Guid]::NewGuid().ToString('N');Root=(Get-MobileClientBuildRoot $Root);Sources=@(Get-MobileClientBuildSources $Root);GitHead=(Get-MobileClientGitHead $Root)}
}
function Complete-MobileClientBuildGeneration([string]$Root,[IO.FileStream]$Lease,$Started) {
    Assert-MobileClientBuildLease $Root $Lease $true
    if($null -eq $Started -or $Started.Root -cne (Get-MobileClientBuildRoot $Root)){Stop-MobileClientReuse '构建作用域已变化'}
    $sources=@(Get-MobileClientBuildSources $Root);$head=Get-MobileClientGitHead $Root
    if(-not (Test-MobileClientBuildListEqual $Started.Sources $sources)){Stop-MobileClientReuse '构建期间代码文件已变化'}
    Assert-MobileClientGitCodeUnchanged $Root $Started.GitHead $head
    $receipt=[ordered]@{Version=1;Generation=$Started.Generation;Root=$Started.Root;CompletedUtc=[DateTime]::UtcNow.ToString('o');GitHead=$head;Sources=$sources;Outputs=@(Get-MobileClientBuildOutputs $Root);Imports=@(Get-MobileClientImportOutputs $Root)}
    $path=Get-MobileClientBuildReceiptPath $Root;$temp=$path+'.'+$Started.Generation+'.tmp'
    try {
        $json=ConvertTo-Json -InputObject $receipt -Depth 8 -Compress
        [IO.File]::WriteAllText($temp,$json,(New-Object Text.UTF8Encoding($false)))
        # Begin removed the previous success marker while holding this same exclusive lease.
        [IO.File]::Move($temp,$path)
    } finally {if(Test-Path -LiteralPath $temp){Remove-Item -LiteralPath $temp -Force}}
}
function Assert-MobileClientBuildReceipt([string]$Root,[IO.FileStream]$Lease,[string]$ExpectedGeneration='') {
    Assert-MobileClientBuildLease $Root $Lease $false
    $path=Get-MobileClientBuildReceiptPath $Root
    if(-not (Test-Path -LiteralPath $path -PathType Leaf)){Stop-MobileClientReuse '没有本次成功构建与导入记录'}
    if((Get-Item -LiteralPath $path).Length -gt 16MB){Stop-MobileClientReuse '构建记录超出有限范围'}
    try {$saved=Get-Content -LiteralPath $path -Encoding UTF8 -Raw|ConvertFrom-Json}catch{Stop-MobileClientReuse '构建记录无法读取'}
    $fields=@('Version','Generation','Root','CompletedUtc','GitHead','Sources','Outputs','Imports')
    if(@($saved.PSObject.Properties).Count -ne $fields.Count -or @($fields | Where-Object {$null -eq $saved.PSObject.Properties[$_]}).Count -ne 0){Stop-MobileClientReuse '构建记录格式不匹配'}
    if($saved.Version -isnot [int] -and $saved.Version -isnot [long]){Stop-MobileClientReuse '构建记录版本无效'}
    if($saved.Version -ne 1 -or $saved.Generation -isnot [string] -or $saved.Generation -cnotmatch '^[0-9a-f]{32}$' -or
       $saved.Root -cne (Get-MobileClientBuildRoot $Root) -or ($ExpectedGeneration -and $saved.Generation -cne $ExpectedGeneration)){Stop-MobileClientReuse '成功构建代或目录已变化'}
    if($null -ne $saved.GitHead -and ($saved.GitHead -isnot [string] -or $saved.GitHead -cnotmatch '^[0-9a-f]{40,64}$')){Stop-MobileClientReuse '构建记录的Git版本格式无效'}
    if(-not (Test-MobileClientBuildListEqual $saved.Sources @(Get-MobileClientBuildSources $Root))){Stop-MobileClientReuse '代码文件已新增、删除或修改'}
    Assert-MobileClientGitCodeUnchanged $Root $saved.GitHead (Get-MobileClientGitHead $Root)
    if(-not (Test-MobileClientBuildListEqual $saved.Outputs @(Get-MobileClientBuildOutputs $Root))){Stop-MobileClientReuse '程序集已变化或不属于该成功构建'}
    Assert-MobileClientImportOutputs $Root $saved.Imports
}
