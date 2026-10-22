#!/usr/bin/env python3
"""Independent temporary source-tree adversaries; no SDK, no mutation of frozen source trees."""
import importlib.util,pathlib,tempfile,json,hashlib,shutil
root=pathlib.Path(__file__).resolve().parent
spec=importlib.util.spec_from_file_location('membership',root/'verify-build-membership.py'); module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
checks=0
def check(value,label):
    global checks
    if not value: raise AssertionError(label)
    checks+=1

def reject(action,label):
    try: action()
    except ValueError: check(True,label);return
    raise AssertionError('accepted '+label)

with tempfile.TemporaryDirectory(prefix='membership-fixture-',dir=root/'logs') as temporary:
    sandbox=pathlib.Path(temporary); project=sandbox/'project';project.mkdir();(project/'Program.cs').write_text('class Program {}\n')
    project_xml='''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><EnableDefaultItems>false</EnableDefaultItems><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImportDirectoryBuildProps>false</ImportDirectoryBuildProps><ImportDirectoryBuildTargets>false</ImportDirectoryBuildTargets><ImportDirectoryPackagesProps>false</ImportDirectoryPackagesProps></PropertyGroup><ItemGroup><Compile Include="Program.cs" /></ItemGroup></Project>'''
    (project/'Test.csproj').write_text(project_xml)
    manifest={'files':[{'path':p.name,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in project.iterdir()], 'scanScopes':[{'path':'.','excludePaths':['obj']}],'activeProjects':['Test.csproj'],'properties':{}}
    def validate(): return module.validate(project,manifest,check_ancestors=False)
    check(validate()['authoredCompileSources']==1,'baseline exact source membership')
    for name in ['Injected.cs','Extra.csproj','Directory.Build.props','Directory.Build.targets','MSBuild.rsp','.editorconfig','global.json']:
        p=project/name;p.write_text('test only')
        reject(validate,'reject extra '+name);p.unlink()
    nested=project/'source/bin';nested.mkdir(parents=True);p=nested/'Injected.cs';p.write_text('extra nested source')
    reject(validate,'arbitrary nested bin is not excluded');p.unlink()
    original=(project/'Program.cs').read_bytes();(project/'Program.cs').write_text('changed source')
    reject(validate,'changed expected source');(project/'Program.cs').write_bytes(original)
    (project/'Program.cs').rename(project/'Hidden.txt');reject(validate,'missing expected source');(project/'Hidden.txt').rename(project/'Program.cs')
    manifest['files'].append(dict(manifest['files'][0]));reject(validate,'duplicate source declaration');manifest['files'].pop()
    old_xml=(project/'Test.csproj').read_bytes()
    for search,replacement in [('Include="Program.cs"','Include="*.cs"'),('<EnableDefaultCompileItems>false','<EnableDefaultCompileItems>true'),('<ImportDirectoryBuildTargets>false','<ImportDirectoryBuildTargets>true')]:
        (project/'Test.csproj').write_text(old_xml.decode().replace(search,replacement))
        old_hash=next(x for x in manifest['files'] if x['path']=='Test.csproj')['sha256']
        next(x for x in manifest['files'] if x['path']=='Test.csproj')['sha256']=hashlib.sha256((project/'Test.csproj').read_bytes()).hexdigest()
        reject(validate,'even repinned project rejects unbounded discovery')
        next(x for x in manifest['files'] if x['path']=='Test.csproj')['sha256']=old_hash
    (project/'Test.csproj').write_bytes(old_xml)
    hook=sandbox/'Directory.Build.props';hook.write_text('test ancestor only')
    reject(lambda:module.validate(project,manifest),'ancestor build hook');hook.unlink()
    (project/'obj').mkdir();(project/'obj/Generated.cs').write_text('SDK output fixture only')
    check(validate()['authoredCompileSources']==1,'explicit output directory does not broaden authored compilation')
    check((root/'source/FixedNpcDisplayPlanner.cs').read_text().count('enumeration_budget')==2,'both runtime enumeration bounds exist')
result={'status':'PASS_MEMBERSHIP_ADVERSARIES_STATIC_ONLY','checks':checks,'sdkInvoked':False,'existingFrozenTreesModified':False}
(root/'evidence/membership-test-result.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
