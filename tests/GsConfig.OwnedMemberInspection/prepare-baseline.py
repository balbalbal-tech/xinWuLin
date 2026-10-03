import pathlib,shutil,sys,json,hashlib,xml.sax.saxutils as x
base,root,runtime=map(pathlib.Path,sys.argv[1:]);reg=runtime/'baseline-cli';reg.mkdir(exist_ok=True)
marker=reg/'BASELINE_VERIFIED';marker.unlink(missing_ok=True)
pins=json.loads((root/'tests/GsConfig.OwnedMemberInspection/baseline-cli.sha256.json').read_text())['files']
verified=all((base/name).is_file() and hashlib.sha256((base/name).read_bytes()).hexdigest()==expected for name,expected in pins.items())
if not verified:
 (runtime/'acceptance/default-cli-compatibility.json').write_text(json.dumps({'passed':False,'skipped':True,'reason':'Set GS_BASE_REPO to the exact historical baseline; updated current source cannot prove old-output compatibility.'},indent=2)+'\n')
 print('Historical baseline differs; exact old-output comparison explicitly skipped.');sys.exit(0)
marker.write_text('Exact source pins verified.\n')
dst=runtime/'baseline-server/GS/Bootstrap';dst.mkdir(parents=True,exist_ok=True)
for p in (base/'server/GS/Bootstrap').iterdir():
 if p.suffix in ('.cs','.csproj'):shutil.copy2(p,dst/p.name)
reg=runtime/'baseline-cli';reg.mkdir(exist_ok=True)
(reg/'BaselineCli.csproj').write_text(f'''<Project><PropertyGroup><BaseIntermediateOutputPath>{x.escape(str(reg/'obj'))}/</BaseIntermediateOutputPath><MSBuildProjectExtensionsPath>$(BaseIntermediateOutputPath)</MSBuildProjectExtensionsPath><BaseOutputPath>{x.escape(str(reg/'bin'))}/</BaseOutputPath></PropertyGroup><Import Project="Sdk.props" Sdk="Microsoft.NET.Sdk" /><PropertyGroup><TargetFramework>net8.0</TargetFramework><OutputType>Exe</OutputType><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors><EnableDefaultCompileItems>false</EnableDefaultCompileItems></PropertyGroup><ItemGroup><Compile Include="{x.escape(str(base/'tools/GsConfigInspect/Program.cs'))}" /><ProjectReference Include="{x.escape(str(dst/'Recovered.GsBootstrap.csproj'))}" /></ItemGroup><Import Project="Sdk.targets" Sdk="Microsoft.NET.Sdk" /></Project>''')
