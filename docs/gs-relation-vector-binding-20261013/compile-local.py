#!/usr/bin/env python3
"""Caller must own SDK flock. Direct Roslyn only; no restore or network access."""
import argparse, hashlib, json, pathlib, subprocess

p = argparse.ArgumentParser()
p.add_argument('--repository', type=pathlib.Path, required=True)
p.add_argument('--sdk', type=pathlib.Path, required=True)
p.add_argument('--output', type=pathlib.Path, required=True)
p.add_argument('--only-binding', action='store_true')
p.add_argument('--check-inputs-only', action='store_true')
a = p.parse_args(); o = a.repository.resolve(); out = a.output.resolve()
dependencies = json.loads((o/'docs/gs-relation-vector-binding-20261013/DEPENDENCIES.json').read_text())
for row in dependencies['files']:
 relative = pathlib.Path(row['path'])
 assert not relative.is_absolute() and '..' not in relative.parts, 'Prerequisite path must stay within formal repository'
 source = o/relative; value = source.read_bytes()
 assert len(value)==row['bytes'] and hashlib.sha256(value).hexdigest()==row['sha256'], 'Formal prerequisite changed: '+str(source)
if a.check_inputs_only:
 print(json.dumps({'result':'PASS','formal_prerequisites_verified':len(dependencies['files']),'sdk_invoked':False,'output_created':False}))
 raise SystemExit(0)
out.mkdir(parents=True, exist_ok=True)
sdk = a.sdk.resolve(); csc = sdk.parent / 'sdk/8.0.425/Roslyn/bincore/csc.dll'
refs = sorted((sdk.parent / 'packs/Microsoft.NETCore.App.Ref/8.0.31/ref/net8.0').glob('*.dll'))
assert csc.is_file() and len(refs) > 100, 'preinstalled Roslyn/reference pack required'
implicit = out / 'ImplicitUsings.g.cs'
implicit.write_text(''.join('global using '+n+';\n' for n in ['System','System.Collections.Generic','System.IO','System.Linq','System.Net.Http','System.Threading','System.Threading.Tasks']))
old = o
module_sources = [*sorted((o/'server/GS/RelationVectorBinding').glob('*.cs')),
 old/'server/GS/Slot7RelationCaller/Recovered_Slot7RelationCaller.cs',
 o/'server/GS/CacheReset/Recovered_CheckerDataReset.cs']
binding_sources = [*sorted((o/'tests/GsRelationVectorBinding').glob('*.cs')),
 o/'server/GS/CheckerDrain/Recovered_CheckerDrain.cs',
 o/'server/GS/AttributePackets/Recovered_S2C34Encoder.cs',
 o/'server/GS/AttributePackets/Recovered_RawAttributePair.cs']
jobs = [('GsFoundation.RelationVectorBinding','library',module_sources,[]),
 ('GsRelationVectorBinding','exe',binding_sources,[out/'GsFoundation.RelationVectorBinding.dll'])]
if not a.only_binding:
 jobs.append(('GsRelationVectorBindingLegacyRegression','exe',[old/'tests/GsSlot7RelationCaller/Program.cs'],[out/'GsFoundation.RelationVectorBinding.dll']))
identity = []
def digest(path):
 b=path.read_bytes();return {'path':str(path),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()}
for name,kind,sources,extra in jobs:
 assert all(x.is_file() for x in sources)
 dll = out / (name+'.dll')
 args = ['/nostdlib+','/target:'+kind,'/langversion:12','/nullable:enable','/warnaserror+','/checked+','/optimize+','/deterministic+','/utf8output','/out:'+str(dll)]
 args += ['/reference:'+str(x) for x in refs+extra]
 args += [str(x) for x in [implicit]+sources]
 rsp = out/(name+'.rsp'); rsp.write_text('\n'.join('"'+x+'"' for x in args)+'\n')
 completed = subprocess.run([str(sdk),str(csc),'@'+str(rsp)],text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (out/(name+'.compile.log')).write_text(completed.stdout)
 print(completed.stdout,end=''); assert completed.returncode == 0, f'{name} local CSC compilation failed'
 if kind == 'exe':
  (out/(name+'.runtimeconfig.json')).write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.31'}}},indent=2)+'\n')
 identity.append({'assembly':digest(dll),'sources':[digest(x) for x in sources],'response_file':digest(rsp)})
(out/'compiled-identity.json').write_text(json.dumps({'method':'local Roslyn csc + explicit net8 refs; no restore/MSBuild; csproj build not claimed','csc':digest(csc),'references':[digest(x) for x in refs],'jobs':identity},indent=2)+'\n')
