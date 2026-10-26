from pathlib import Path
import hashlib,json,re
root=Path(__file__).resolve().parent.parent
base=root.parent/'map-carrier-consumption-20261025/project-evaluation/client/Business'
old=root.parent/'npc-configured-click-reach-20261026/overlay/client/Business/BusinessMain.CombatTestClickAttack.cs'
new=root/'overlay/client/Business/BusinessMain.CombatTestClickAttack.cs'
ready_path=base/'BusinessMain.CombatTestSkillSync.cs'
ready=re.search(r'private bool IndependentSkillSyncReady => ([^;]+);',ready_path.read_text()).group(1)
args='bool _combatTestSkillSaved, string _combatTestSkillAcceptedSession, AdventureMovementState movement, bool CombatTestLegacySkillSync, bool _skillSyncNegotiated, bool _skillSyncFailed, CombatTestSkillSyncBuffer _combatTestSkillSync, string _skillSyncOwner, string CurrentSkillSyncOwner, CombatTestSkillPageBuffer _combatTestSkillPages, Dictionary<int, CombatTestSkillView> _combatTestLearnedById'
methods=[];sources=[]
for label,p in [('Before',old),('After',new)]:
 text=p.read_text();m=re.search(r'(?:var|IReadOnlyList<CombatTestSkillView>\?) complete = [^;]+;',text)
 assert m is not None
 methods.append(f'    internal static IReadOnlyList<CombatTestSkillView>? {label}({args})\n    {{\n        bool IndependentSkillSyncReady = {ready};\n        {m.group(0)}\n        return complete;\n    }}')
 sources.append({'source':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'expression':m.group(0)})
(root/'checks/SourceSelector.g.cs').write_text('// Generated exact source-slice; not a controller, network, or UI test.\n#nullable enable\nusing Jianxia2.Shared;\nnamespace Jianxia2.Client.Business;\ninternal static class SourceSelector\n{\n'+'\n'.join(methods)+'\n}\n')
sources.append({'source':str(ready_path),'sha256':hashlib.sha256(ready_path.read_bytes()).hexdigest(),'readinessExpression':ready})
(root/'selector-inputs.json').write_text(json.dumps(sources,indent=2)+'\n')
links=[base/f for f in ['CombatTestSkillSyncBuffer.cs','CombatTestSkillBook.cs','CombatTestSkillPageBuffer.cs','CombatTestDefaultAttack.cs','CombatTestStaticSkillCatalog.Generated.cs']]
csproj='''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors><CheckForOverflowUnderflow>true</CheckForOverflowUnderflow><EnableDefaultCompileItems>false</EnableDefaultCompileItems></PropertyGroup><ItemGroup><Compile Include="Program.cs"/><Compile Include="SourceSelector.g.cs"/>'''
csproj+=''.join('<Compile Include="'+str(p)+'"/>' for p in links)
csproj+='<Reference Include="Jianxia2.Shared"><HintPath>'+str(root.parent/'semantic-integration-20261025/src/shared/bin/Release/net8.0/Jianxia2.Shared.dll')+'</HintPath></Reference></ItemGroup></Project>'
(root/'checks/Checks.csproj').write_text(csproj)
