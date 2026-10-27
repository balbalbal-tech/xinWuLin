from pathlib import Path
W=Path.cwd();T=W/'new-world-quest1201-host-20261026';B=W/'new-configured-world-npc-interaction-20261026';folder=B/'overlay/tests/NewConfiguredNpcInteraction'
for name,file in [('npc','Program.cs'),('168','ProgramCompatibility168.cs'),('170','ProgramIntegrated170.cs')]:
 d=T/'build'/('compat-'+name);d.mkdir(exist_ok=True)
 s=(folder/file).read_text()
 if name=='npc':s=s.replace('File.WriteAllText(Path.Combine(task,"results/', 'File.WriteAllText(Path.Combine(root,"new-world-quest1201-host-20261026/results/')
 else:
  s=s.replace('Path.Combine(root,"new-configured-world-npc-interaction-20261026","results/', 'Path.Combine(root,"new-world-quest1201-host-20261026","results/').replace('Path.Combine(root,"new-configured-world-npc-interaction-20261026","build/isolated-tests"','Path.Combine(root,"new-world-quest1201-host-20261026","build/isolated-tests"')
 (d/'Program.cs').write_text(s)
 refs=[('Jianxia2.Shared',T/'build/shared/bin/Release/net8.0/Jianxia2.Shared.dll'),('Jianxia2.BusinessHost',T/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll')]
 extra=f'<Compile Include="{B}/overlay/client/Business/New_ConfiguredNpcReadClientState.cs" Link="New_ConfiguredNpcReadClientState.cs" />' if name=='npc' else ''
 if name!='npc':extra=''.join(f'<Compile Include="{p}" />' for p in [T/'overlay/client/Business/New_ConfiguredWorldLaunchOptions.cs',W/'world-map-count-clarity-20261026/full-client-check/client/World/SourceGroundSampler.cs'])
 (d/'Tests.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup><ItemGroup>'+''.join(f'<Reference Include="{n}"><HintPath>{p}</HintPath></Reference>' for n,p in refs)+extra+'</ItemGroup></Project>')
