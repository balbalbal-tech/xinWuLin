from pathlib import Path
import json,os,xml.etree.ElementTree as ET
T=Path('/workspace/scratch/82170c2f696a/inventory-readonly-composition-validation-20261110').resolve()
assert Path(__file__).resolve().parent==Path.cwd().resolve()==T
for key in ('GodotProjectDir','OutDir','OutputPath','BaseOutputPath','IntermediateOutputPath','BaseIntermediateOutputPath','DirectoryBuildPropsPath','DirectoryBuildTargetsPath','MSBuildProjectExtensionsPath','MSBuildExtensionsPath','CustomBeforeMicrosoftCommonProps','CustomAfterMicrosoftCommonProps','CustomBeforeMicrosoftCommonTargets','CustomAfterMicrosoftCommonTargets'):
 assert not any(k.casefold()==key.casefold() for k in os.environ), 'output/build override present: '+key
for parent in (T,*T.parents):
 for name in ('Directory.Build.props','Directory.Build.targets'):assert not (parent/name).exists(), 'unexpected ancestor build override'
project=T/'InventoryReadonlyComposition.csproj' 
root=ET.parse(project).getroot()
sources=[str(Path(e.attrib['Include']).resolve()) for e in root.findall('.//Compile')]
assert sources==json.loads((T/'compiled-sources.json').read_text())
for name in ('Probe.cs','SourceIdentity.cs'):assert str(T/name) in sources
assert root.find('.//AssemblyName').text=='InventoryReadonlyComposition'
for forbidden in ('OutputPath','BaseOutputPath','OutDir','BaseIntermediateOutputPath','IntermediateOutputPath','Import','ProjectReference'):
 assert not root.findall('.//'+forbidden), forbidden
pe=Path(json.loads((T/'runtime-identity-path.json').read_text())['pe']).resolve()
assert pe==T/'.godot/mono/temp/bin/Debug/InventoryReadonlyComposition.dll'
godot=(T/'project.godot').read_text()
assert godot.count('project/assembly_name=')==1 and 'project/assembly_name="InventoryReadonlyComposition"' in godot
assert godot.count('run/main_scene=')==1 and 'run/main_scene="res://Probe.tscn"' in godot
scene=(T/'Probe.tscn').read_text()
assert 'path="res://Probe.cs"' in scene and 'type="Script"' in scene
identity=(T/'SourceIdentity.cs').read_text()
assert 'string root="'+str(T)+'";' in identity
assert 'root+"/runtime-identity-path.json"' in identity and 'root+"/compiled-sources.json"' in identity
run=(T/'run.sh').read_text()
assert 'dotnet build '+str(project)+' ' in run
assert '--path '+str(T)+'\n' in run
for key,sub in [('TMPDIR','tmp'),('XDG_DATA_HOME','user-data'),('XDG_CONFIG_HOME','user-config'),('XDG_CACHE_HOME','user-cache')]:assert key+'='+str(T/sub) in run
assert 'inventory-filter-callback-retirement-validation-' not in run
print('TARGET_BINDING_VERIFIED '+json.dumps({'cwd':str(Path.cwd().resolve()),'runner':str(T/'owner_run.py'),'project':str(project),'source_list':str(T/'compiled-sources.json'),'pe':str(pe),'pdb':str(pe.with_suffix('.pdb'))}),flush=True)
