#!/usr/bin/env python3
"""Serialized direct-CSC semantic mutations, real-byte fixture faults, final restore.
Only the new production files are temporarily modified, always restored in finally.
Old production, all frozen oracle originals, and all test expectation code stay fixed.
"""
import argparse, fcntl, gzip, hashlib, json, os, pathlib, resource, subprocess

p=argparse.ArgumentParser();p.add_argument('--repository',type=pathlib.Path,required=True);p.add_argument('--sdk',type=pathlib.Path,required=True)
a=p.parse_args();o=a.repository.resolve();w=pathlib.Path(os.environ.get('GS_SDK_LOCK_ROOT',str(o)));sdk=a.sdk.resolve()
doc=o/'docs/gs-relation-vector-binding-20261013';out=o/'runtime/gs-foundation/relation-binding/verification';neg=out/'negatives';neg.mkdir(parents=True,exist_ok=True)
resource.setrlimit(resource.RLIMIT_CORE,(0,0))
lock=(w/'.sdk-owner.lock').open('w');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode != 0,'concurrent dotnet forbidden'
owner=w/'.sdk-owner';owner.write_text('relation binding semantic mutations and fixture faults\n')
caller=o/'server/GS/RelationVectorBinding/Recovered_BoundSlot7RelationCaller.cs'
binding=o/'server/GS/RelationVectorBinding/New_RelationVectorBinding.cs'
original={caller:caller.read_text(),binding:binding.read_text()}
env=os.environ.copy();env.update(DOTNET_ROOT=str(sdk.parent),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_NOLOGO='1',
 BINDING_ORACLE_DIRECTORY=str(out/'packaged-fixtures'),BINDING_ACTUAL_RESULTS=str(neg/'actual-negative.json'))
compile_cmd=['python3',str(doc/'compile-local.py'),'--repository',str(o),'--sdk',str(sdk),'--output',str(out)]
def run(args):return subprocess.run(args,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
prepared=run(['python3',str(doc/'prepare-fixtures.py'),'--output',str(out/'packaged-fixtures')]);assert prepared.returncode==0,prepared.stdout
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def compiled():
 r=run(compile_cmd+['--only-binding']);assert r.returncode==0,r.stdout;return r.stdout
def execute():return run([str(sdk),str(out/'GsRelationVectorBinding.dll')])
def change(text,old,new):
 assert text.count(old)==1,(old,text.count(old));return text.replace(old,new)
def case(name,path,old,new):return (name,path,lambda s:change(s,old,new))
mutants=[
 case('capacity_as_finish',caller,'ulong finish = checker.ReadFinishToken();','ulong finish = checker.ReadCapacityEndToken();'),
 case('copy_canonical_entry',caller,'Memory<byte> entry = checker.EntryAt(iterator);','Memory<byte> entry = checker.EntryAt(iterator).ToArray();'),
 case('process_negative_cache',caller,'if (unchecked((int)cached) >= 0)','if (true)'),
 case('retain_gate_sender',caller,'sender = route.ReadSender130b20(); observer?.Observe("read_sender_send", sender is not null);','observer?.Observe("read_sender_send", sender is not null);'),
 case('retain_gate_owner',caller,'owner = checker.ReadOwnerToken1a0(); observer?.Observe("read_owner_send", owner != 0);','observer?.Observe("read_owner_send", owner != 0);'),
 case('retain_gate_link',caller,'link = route.ReadOwnerLink2fc(owner); observer?.Observe("read_link_send", link);','observer?.Observe("read_link_send", link);'),
 case('snapshot_owner_registry',binding,'this.owners = owners; this.readSender = readSender;','this.owners = owners.ToDictionary(x => x.Key, x => new Recovered_RelationOwner(x.Value.Link2fc)); this.readSender = readSender;'),
 case('wrong_iterator_stride',binding,'return checked(token + New_RelationArena.EntryStride);','return checked(token + 128);'),
]
def deferred(s):
 block='''                    BinaryPrimitives.WriteUInt32LittleEndian(entry.Span.Slice(128, 4), value);
                    observer?.Observe("write_cache", index, value);
'''
 s=change(s,block,'');return change(s,'                    int returnCode = sender!(link, packet);','                    int returnCode = sender!(link, packet);\n'+block.rstrip())
mutants.append(('defer_cache_until_after_send',caller,deferred))
def fixed_finish(s):
 s=change(s,'        int index = 0;','        int index = 0; ulong finishSnapshot = checker.ReadFinishToken();')
 return change(s,'ulong finish = checker.ReadFinishToken();','ulong finish = finishSnapshot;')
mutants.append(('snapshot_finish_once_per_call',caller,fixed_finish))
def copy_state(s):
 anchor='        ulong owner = checker.ReadOwnerToken1a0();'
 return change(s,anchor,'        var detached = new Recovered_RelationState { ClockSigned64 = relation.ClockSigned64 };\n        foreach (var row in relation.Overrides) detached.Overrides.Add(row.Key, new(row.Value.Value08, row.Value.Expiry10));\n        relation = detached;\n'+anchor)
mutants.append(('deepcopy_relation_state',caller,copy_state))
def cached_owner(s):
 s=change(s,'    public ulong CheckerGeneration { get; }','    public ulong CheckerGeneration { get; }\n    private readonly ulong cachedOwner;')
 s=change(s,'        New_ValidateHeader();','        New_ValidateHeader();\n        cachedOwner = Read64(0x1a0);') if s.count('        New_ValidateHeader();')==1 else s.replace('        New_ValidateHeader();','        New_ValidateHeader();\n        cachedOwner = Read64(0x1a0);',1)
 return change(s,'public ulong ReadOwnerToken1a0() => Read64(0x1a0);','public ulong ReadOwnerToken1a0() => cachedOwner;')
mutants.append(('cache_owner_across_epochs',binding,cached_owner))
results=[];faults=[]
try:
 compiled();healthy=execute();assert healthy.returncode==0,healthy.stdout
 (neg/'healthy-control.log').write_text(healthy.stdout)
 for name,path,mutate in mutants:
  path.write_text(mutate(original[path]))
  try:
   log=compiled();r=execute();assert r.returncode!=0,'SURVIVED: '+name
   assert 'source oracle mismatch' in r.stdout or 'actual final sender' in r.stdout or 'finish really rereads' in r.stdout or 'NEW:' in r.stdout,r.stdout
   (neg/(name+'.log')).write_text(log+r.stdout)
   results.append({'name':name,'compile_returncode':0,'test_returncode':r.returncode,'source_sha256':digest(path),
    'module_sha256':digest(out/'GsFoundation.RelationVectorBinding.dll'),'test_sha256':digest(out/'GsRelationVectorBinding.dll'),
    'failure_first_line':next((x for x in r.stdout.splitlines() if 'Exception' in x),r.stdout[:250]),'log':str((neg/(name+'.log')).relative_to(o))})
   print('REJECTED compiled semantic mutant:',name,flush=True)
  finally:path.write_text(original[path])
 compiled();r=execute();assert r.returncode==0,r.stdout
 (neg/'restored-before-fixture-faults.log').write_text(r.stdout)
 # Real byte copies, never symlinks. Corrupt exactly the file the process opens.
 copies=neg/'fixture-copy';copies.mkdir(exist_ok=True)
 source=pathlib.Path(env['BINDING_ORACLE_DIRECTORY']);names=['binding_cases.json','binding_expected.json','composition_expected.json']
 baseline={name:(source/name).read_bytes() for name in names}
 for name,data in baseline.items():(copies/name).write_bytes(data)
 env['BINDING_ORACLE_DIRECTORY']=str(copies)
 r=execute();assert r.returncode==0,r.stdout;(neg/'healthy-real-copy-control.log').write_text(r.stdout)
 for name in names:
  path=copies/name;assert not path.is_symlink()
  for damage in ['missing','empty','truncated']:
   if damage=='missing':path.unlink()
   else:path.write_bytes(b'' if damage=='empty' else baseline[name][:-7])
   try:
    r=execute();assert r.returncode!=0 and name in r.stdout,(name,damage,r.stdout)
    (neg/(name+'.'+damage+'.log')).write_text(r.stdout)
    faults.append({'fixture':str(path),'fault':damage,'real_copy_not_symlink':True,'test_returncode':r.returncode,
     'failure_identifies_target':True,'failure_first_line':next((x for x in r.stdout.splitlines() if 'Exception' in x),r.stdout[:250])})
   finally:path.write_bytes(baseline[name])
   assert path.read_bytes()==baseline[name]
 env['BINDING_ORACLE_DIRECTORY']=str(source);env['BINDING_ACTUAL_RESULTS']=str(out/'actual-binding.json')
 r=run(compile_cmd);assert r.returncode==0,r.stdout;(neg/'final-restored-compile.log').write_text(r.stdout)
 r=execute();assert r.returncode==0,r.stdout;(neg/'final-restored-binding.log').write_text(r.stdout)
 env['SLOT7_SOURCE_DIRECTORY']=str(o/'docs/gs-slot7-caller-core-20261013/source');env['SLOT7_ACTUAL_RESULTS']=str(out/'actual-legacy.json')
 r=run([str(sdk),str(out/'GsRelationVectorBindingLegacyRegression.dll')]);assert r.returncode==0,r.stdout;(neg/'final-restored-legacy.log').write_text(r.stdout)
 for name in ('actual-binding','actual-legacy'):
  raw=out/(name+'.json');raw.with_suffix('.json.gz').write_bytes(gzip.compress(raw.read_bytes(),compresslevel=9,mtime=0))
 d=json.loads((out/'actual-binding.json').read_text());(out/'composition_actual.json').write_text(json.dumps(d['composition'],indent=2)+'\n')
 report={'result':'PASS','semantic_mutants':results,'fixture_faults':faults,'healthy_real_copy_control':True,
  'restored_fixture_hashes':{name:digest(copies/name) for name in names},'canonical_sources_restored':all(path.read_text()==text for path,text in original.items()),
  'final_actual_sha256':digest(out/'actual-binding.json'),'final_legacy_actual_sha256':digest(out/'actual-legacy.json'),'standard_csproj_build_verified':False}
 (out/'negative-results.json').write_text(json.dumps(report,indent=2)+'\n');print('PASS',len(results),'compiled semantic mutants rejected;',len(faults),'real fixture faults; final restored binding+legacy PASS')
finally:
 for path,text in original.items():path.write_text(text)
 owner.write_text('released relation binding negative verification\n')
