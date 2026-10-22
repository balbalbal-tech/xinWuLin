#!/usr/bin/env python3
"""Fail closed on extra authored compilation/build files. Never invokes SDK/MSBuild."""
import hashlib,json,pathlib,sys,xml.etree.ElementTree as ET

BUILD_SUFFIXES={'.cs','.csproj','.props','.targets','.rsp','.ruleset','.globalconfig'}
BUILD_NAMES={'global.json','nuget.config','.editorconfig'}
ANCESTOR_HOOKS={'Directory.Build.props','Directory.Build.targets','Directory.Packages.props','Directory.Build.rsp','MSBuild.rsp','global.json','.editorconfig'}
def relevant(path): return path.suffix.lower() in BUILD_SUFFIXES or path.name.lower() in BUILD_NAMES
def fail(message): raise ValueError('build_membership_'+message)
def validate(root,manifest,check_ancestors=True):
    root=pathlib.Path(root).resolve(); expected={}
    for item in manifest['files']:
        path=(root/item['path']).resolve()
        if path in expected: fail('duplicate_expected_file')
        expected[path]=item['sha256']
    found=set()
    scope_roots=[]
    for scope in manifest['scanScopes']:
        directory=(root/scope['path']).resolve(); scope_roots.append(directory)
        exclusions={(directory/p).resolve() for p in scope['excludePaths']}
        for path in directory.rglob('*'):
            # Exclude only declared SDK output and per-attempt private environment trees, not arbitrary bin/obj names.
            if any(path==x or x in path.parents for x in exclusions): continue
            if path.is_file() and relevant(path):
                if path.is_symlink(): fail('symlink_build_file:'+str(path))
                found.add(path.resolve())
    if found!=set(expected): fail('file_set:extra='+str(sorted(map(str,found-set(expected))))+';missing='+str(sorted(map(str,set(expected)-found))))
    for path,expected_hash in expected.items():
        if hashlib.sha256(path.read_bytes()).hexdigest()!=expected_hash: fail('file_hash:'+str(path))
    if check_ancestors:
        for directory in scope_roots:
            for ancestor in directory.parents:
                for name in ANCESTOR_HOOKS:
                    path=ancestor/name
                    if path.exists(): fail('ancestor_hook:'+str(path))
    compile_set=set(); project_set={(root/p).resolve() for p in manifest['activeProjects']}
    for project in project_set:
        tree=ET.parse(project).getroot()
        if tree.tag!='Project' or tree.get('Sdk')!='Microsoft.NET.Sdk': fail('sdk_project')
        for name in ['EnableDefaultItems','EnableDefaultCompileItems','ImportDirectoryBuildProps','ImportDirectoryBuildTargets','ImportDirectoryPackagesProps']:
            values=[x.text for x in tree.iter(name)]
            if values!=['false']: fail('explicit_discovery_gate:'+name)
        if any(x.tag in {'Import','Target','UsingTask'} for x in tree): fail('unlisted_build_logic')
        for item in tree.iter('Compile'):
            include=item.get('Include','')
            if not include or any(c in include for c in '*?') or item.get('Remove') or item.get('Update'): fail('compile_glob_or_mutation')
            for key,value in manifest['properties'].items(): include=include.replace('$('+key+')',value)
            if '$(' in include or '@(' in include: fail('unresolved_compile_property')
            path=(project.parent/include).resolve()
            if path not in expected or path.suffix!='.cs': fail('unlisted_compile_file:'+str(path))
            compile_set.add(path)
        for item in tree.iter('ProjectReference'):
            path=(project.parent/item.attrib['Include']).resolve()
            if path not in project_set: fail('unlisted_project_reference')
    if compile_set!={p for p in expected if p.suffix=='.cs'}: fail('compile_membership_not_exact')
    return {'status':'PASS_EXACT_BUILD_MEMBERSHIP_STATIC_ONLY','authoredCompileSources':len(compile_set),'buildInputs':len(found),'activeProjects':len(project_set)}
if __name__=='__main__':
    root=pathlib.Path(__file__).resolve().parent
    print(json.dumps(validate(root,json.loads((root/'BUILD_MEMBERSHIP.json').read_text()))))
