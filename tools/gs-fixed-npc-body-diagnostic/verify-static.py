#!/usr/bin/env python3
"""Exact authored compilation and immutable input checks only. No SDK or Godot execution."""
from pathlib import Path
import json,hashlib,xml.etree.ElementTree as ET,sys
r=Path(__file__).absolute().parent
m=json.loads((r/'FROZEN_INPUTS.json').read_text());checks=0

def check(ok,label):
 global checks
 if not ok:raise ValueError(label)
 checks+=1
def no_links(path):
 path=Path(path).absolute(); cursor=Path(path.anchor)
 for part in path.parts[1:]:
  cursor=cursor/part
  check(not cursor.is_symlink(),'lexical symlink '+str(cursor))
 return path.resolve()
no_links(r)
for relative in m['outputDirectories']:
 path=no_links(r/relative)
 check(r.resolve() in path.parents,'output containment '+relative)
expected={}
for x in m['inputs']:
 p=no_links(r/x['path']);expected[p]=x
 check(p.is_file() and not p.is_symlink(),'missing/symlink input '+str(p))
 data=p.read_bytes();check(len(data)==x['bytes'] and hashlib.sha256(data).hexdigest()==x['sha256'],'input pin '+str(p))
projects={(r/p).resolve() for p in m['activeProjects']};compile_set=set()
for p in projects:
 t=ET.parse(p).getroot();check(t.tag=='Project' and t.get('Sdk') in ('Microsoft.NET.Sdk','Godot.NET.Sdk/4.6.3'),'SDK '+str(p))
 for name in ['EnableDefaultItems','EnableDefaultCompileItems','ImportDirectoryBuildProps','ImportDirectoryBuildTargets','ImportDirectoryPackagesProps']:
  check([x.text for x in t.iter(name)]==['false'],'implicit source/build discovery '+name)
 check(not any(x.tag in ('Import','Target','UsingTask') for x in t),'custom build code')
 for x in t.iter('Compile'):
  q=x.get('Include','');check(q and not any(z in q for z in '*?$@') and set(x.attrib)=={'Include'},'dynamic Compile')
  path=(p.parent/q).resolve();check(path in expected and path.suffix=='.cs','unpinned compile');compile_set.add(path)
 for x in t.iter('ProjectReference'):check((p.parent/x.attrib['Include']).resolve() in projects,'unlisted project')
check(compile_set=={p for p in expected if expected[p]['role']=='compile-source'},'exact authored compilation set')
excluded=[(r/p).resolve() for p in m['outputDirectories']]
relevant=lambda p:p.suffix.lower() in {'.cs','.csproj','.props','.targets','.rsp','.ruleset','.globalconfig'} or p.name.lower() in {'global.json','nuget.config','.editorconfig'}
actual={p.resolve() for p in r.rglob('*') if p.is_file() and relevant(p) and not any(p.resolve()==x or x in p.resolve().parents for x in excluded)}
check(actual=={p for p in expected if r in p.parents and relevant(p)},'extra/unlisted authored local build file')
for p in compile_set|projects:
 for parent in p.parents:
  for name in ['Directory.Build.props','Directory.Build.targets','Directory.Packages.props','Directory.Build.rsp','MSBuild.rsp','global.json','.editorconfig']:
   check(not (parent/name).exists(),'parent build hook '+str(parent/name))
# The independent launcher pin is not read from the body profile itself.
launch=json.loads((r/'diagnostic-launch.v1.json').read_text());profile=(r/launch['profilePath']).resolve();body=json.loads(profile.read_text())['profiles'][0]
check(hashlib.sha256(profile.read_bytes()).hexdigest()==launch['profileSha256'],'body profile external pin')
check(len(body['sourcePins'])==31 and len(body['descriptors'][0]['bodyFiles'])==3,'31 witnesses /3 body files')
check(body['mappings'][0]['originIdentitySha256']==launch['originIdentity'],'explicit exact-origin selection')
asset_directory=no_links(r/launch['assetDirectory']);optional=asset_directory/'female-characters-manifest.json'
check(not optional.exists() and not optional.is_symlink(),'reject optional unpinned loader manifest')
check(all(not v for v in body['sourceCompleteness'].values()),'historical completeness flags remain false')
for filename in ['Managed/DiagnosticBodyRequest.cs','Managed/DiagnosticInputs.cs','Engine/BodyDiagnosticScene.cs']:
 text=(r/filename).read_text();check('npc_10070' not in text and launch['originIdentity'] not in text and '药店老板' not in text,'no model/name/origin dispatch '+filename)
check('SourceModelLoader' in (r/'Engine/BodyDiagnosticScene.cs').read_text(),'real source loader is used')
check('HasVerifiedLoadedSource' in (r/'Engine/BodyDiagnosticScene.cs').read_text(),'consumed-byte cache proof checked')
check(not any(p.suffix in ('.gltf','.bin','.png') for p in r.rglob('*') if not any(x in p.resolve().parents for x in excluded)),'no copied art payloads')
result={'status':'PASS_STATIC_PREPARATION_ONLY','checks':checks,'frozenInputs':len(expected),'authoredCompileSources':len(compile_set),'projects':len(projects),'managedRun':False,'godotRun':False,'runtimeReady':0}
print(json.dumps(result))
