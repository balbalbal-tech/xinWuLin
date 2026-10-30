"""Bounded QA replay against built production binaries; never a normal user launcher."""
import argparse, hashlib, json, os, pathlib, shutil, subprocess, sys, time
HERE = pathlib.Path(__file__).resolve().parent
p = argparse.ArgumentParser(description=__doc__)
p.add_argument('--resume-save',type=pathlib.Path,required=True)
p.add_argument('--active-observation',action='store_true')
p.add_argument('--config-repo',type=pathlib.Path,required=True)
p.add_argument('--tracker-resources',type=pathlib.Path,required=True)
p.add_argument('--repo', type=pathlib.Path, default=HERE.parents[2])
p.add_argument('--client-resources', type=pathlib.Path)
p.add_argument('--quest-resources',type=pathlib.Path,required=True)
p.add_argument('--client-dll', type=pathlib.Path)
p.add_argument('--map-resources', type=pathlib.Path, help='optional read-only canonical client root for maps only; each file still independently copied into fresh run')
p.add_argument('--host-dll-directory', type=pathlib.Path)
p.add_argument('--godot', default=os.environ.get('GODOT_BIN'))
p.add_argument('--work', type=pathlib.Path, required=True, help='new directory; previous results are never overwritten')
p.add_argument('--port', type=int, default=19078)
p.add_argument('--preflight-only', action='store_true')
a = p.parse_args()
repo = a.repo.resolve();config_repo=a.config_repo.resolve(); resource_root = (a.client_resources or repo/'client').resolve()
map_root = (a.map_resources or resource_root).resolve()
client_dll = (a.client_dll or repo/'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll').resolve()
host_dir = (a.host_dll_directory or repo/'server-business/Online/bin/Debug/net8.0').resolve()
if not 1024 <= a.port <= 65535: p.error('port must be 1024..65535')
if a.work.exists(): p.error('work directory already exists; choose a new path')
if not a.godot and not a.preflight_only: p.error('--godot or GODOT_BIN required')
manifest = json.loads((HERE/'resources.json').read_text())
verified = []
for row in manifest['resources'] + manifest['inputs']:
    relative = pathlib.PurePosixPath(row['path'])
    if relative.is_absolute() or '..' in relative.parts: raise ValueError('invalid resource path')
    source = (map_root if relative.parts[:3]==('client','assets','maps') else resource_root).joinpath(*relative.parts[1:]) if relative.parts[0]=='client' else config_repo.joinpath(*relative.parts)
    if not source.is_file() and relative.parts[:4]==('client','assets','ui','source'):
        source=a.quest_resources.resolve().joinpath(*relative.parts[1:])
    if not source.is_file() and relative.parts[:4]==('client','assets','ui','source'):
        source=a.tracker_resources.resolve().joinpath(*relative.parts[1:])
    content = source.read_bytes()
    if len(content)!=row['bytes'] or hashlib.sha256(content).hexdigest()!=row['sha256']:
        raise ValueError('QA frozen resource mismatch: '+row['path'])
    verified.append((row, source))
if not client_dll.is_file() or not (host_dir/'Jianxia2.BusinessHost.dll').is_file(): raise FileNotFoundError('build production Client and Host first')
if a.preflight_only:
    print(json.dumps({'preflight':'PASS','resources':len(verified),'runtime':'NOT_RUN'})); sys.exit(0)
work=a.work.resolve()
copy_bytes=sum(row['bytes'] for row,source in verified if row['path'].startswith('client/'))
if shutil.disk_usage(work.parent).free-copy_bytes < 8_500_000_000: raise RuntimeError('QA disk floor: insufficient free space after independent map copy')
work.mkdir();client=work/'client';client.mkdir();helper=work/'HostOnly';helper.mkdir();fresh=work/'save'
for row,source in verified:
    relative=pathlib.PurePosixPath(row['path'])
    if relative.parts[0]!='client': continue
    dest=client.joinpath(*relative.parts[1:]);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
# Godot script registration resolves referenced production .cs paths, but does not compile these files here.
for source in (repo/'client').rglob('*.cs'):
    relative=source.relative_to(repo/'client')
    if any(s in {'.godot','bin','obj'} for s in relative.parts): continue
    dest=client/relative;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
for name in ['MainMap1Probe.cs','MainMap1Probe.csproj','project.godot','Probe.tscn']: shutil.copyfile(HERE/name,client/name)
for name in ['Program.cs','MainHostOnly.csproj','NuGet.Config']: shutil.copyfile(HERE/'HostOnly'/name,helper/name)
# Bounded subprocesses; no credentials or token contents printed. Resource copies are independent, never links.
def build(args, log):
    with log.open('w') as output:
        subprocess.run(args, stdout=output, stderr=subprocess.STDOUT, check=True, timeout=120)
build(['dotnet','build',str(helper/'MainHostOnly.csproj'),'-v:q','-m:1','-nodeReuse:false','-p:UseSharedCompilation=false','-p:HostAssemblyDirectory='+str(host_dir)],work/'host-build.log')
build(['dotnet','build',str(client/'MainMap1Probe.csproj'),'-v:q','-m:1','-nodeReuse:false','-p:UseSharedCompilation=false','-p:ClientAssembly='+str(client_dll),'-p:ClientAssemblyDirectory='+str(client_dll.parent)],work/'probe-build.log')
# Copy dependencies not otherwise selected by MSBuild's reference closure.
output=client/'.godot/mono/temp/bin/Debug'
for source in client_dll.parent.glob('*.dll'):
    dest=output/source.name
    if not dest.exists(): shutil.copyfile(source,dest)
input_hashes={'client':hashlib.sha256(client_dll.read_bytes()).hexdigest(),'host':hashlib.sha256((host_dir/'Jianxia2.BusinessHost.dll').read_bytes()).hexdigest(),'resources':len(verified)}
(work/'replay-inputs.json').write_text(json.dumps(input_hashes,indent=2)+'\n')
# Exact isolated copy of the successful same-version gameplay save, not a new genesis or migration.
source_save=a.resume_save.resolve();fresh.mkdir();copied=[]
for name in ['all31manuallevel-world.profile.json','all31manuallevel.access-token','all31manuallevel-world.lease','aggregate']:
    original=source_save/name
    if original.is_symlink(): raise ValueError('no linked save')
    if original.is_dir(): shutil.copytree(original,fresh/name)
    else: shutil.copyfile(original,fresh/name)
for original in source_save.rglob('*'):
    relative=original.relative_to(source_save)
    if relative.parts[0] not in {'all31manuallevel-world.profile.json','all31manuallevel.access-token','all31manuallevel-world.lease','aggregate'} or not original.is_file():continue
    destination=fresh/relative
    if original.read_bytes()!=destination.read_bytes():raise ValueError('same version copy differs')
    if relative.parts[0]!='all31manuallevel.access-token':copied.append({'path':str(relative),'bytes':original.stat().st_size,'sha256':hashlib.sha256(original.read_bytes()).hexdigest()})
(work/'resume-inputs.json').write_text(json.dumps({'source':str(source_save),'scope':'byte-identical production save clone; token copied but not printed; QA marker files omitted','files':copied},indent=2)+'\n')
if a.active_observation:(client/'active-observation.txt').write_text('actual Active1 original save observation')
host=None;engine=None;ready=None;code=1
try:
    with (work/'host.log').open('w') as hostlog,(work/'engine.log').open('w') as enginelog:
        host=subprocess.Popen(['dotnet',str(helper/'bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(config_repo),str(map_root/'assets/maps'),str(fresh),str(a.port),'180','same-version-resume'],stdout=hostlog,stderr=subprocess.STDOUT)
        deadline=time.monotonic()+20
        while not (fresh/'host-ready.json').is_file():
            if host.poll() is not None: raise RuntimeError('Host stopped before READY')
            if time.monotonic()>deadline: raise TimeoutError('Host READY timeout')
            time.sleep(.1)
        ready=json.loads((fresh/'host-ready.json').read_text())
        args=['--configured-world-profile','new-configured-world-v1','--configured-world-config',str(config_repo/'config/configured-world/maps.NEW168-170.v1.json'),'--configured-world-navigation','NEW-map168-map170-point-agent-isolated-test-v1','--configured-world-population',str(config_repo/'config/new-configured-world/population.packed.v1.json'),'--configured-world-npc-source',str(config_repo/'config/new-configured-world/npc-readonly-source.v1.json.gz'),'--configured-world-token-file',ready['tokenPath'],'--port',str(a.port),'--configured-world-quest-execution','NEW-worlddb-quest1201-execution-v1','--configured-world-quest-policy',str(config_repo/'config/new-configured-world/quest1201-new-policy.v1.json'),'--configured-world-all31-combat','NEW-all31-source-gated-combat-quest1201-1203-v1','--configured-world-all31-registry',str(config_repo/'config/new-configured-world/all31-monster-registry.v1.json'),'--configured-world-manual-level','NEW-all31-manual-level-durable-v1','--configured-world-all31-source-motion','NEW-all31-receipt-source-finished-v1','--configured-world-inventory-read','NEW-configured-root-inventory-readonly-v1']
        engine=subprocess.Popen([a.godot,'--headless','--path',str(client),'--']+args,stdout=enginelog,stderr=subprocess.STDOUT)
        code=engine.wait(timeout=90)
finally:
    if engine is not None and engine.poll() is None:
        engine.terminate()
        try: engine.wait(timeout=5)
        except subprocess.TimeoutExpired: engine.kill();engine.wait()
    if ready is not None: pathlib.Path(ready['stopFile']).touch()
    if host is not None:
        try: hostcode=host.wait(timeout=20)
        except subprocess.TimeoutExpired:
            host.terminate()
            try: host.wait(timeout=5)
            except subprocess.TimeoutExpired: host.kill();host.wait()
            hostcode=124
        if hostcode: code=hostcode
print(json.dumps({'exit':code,'result':str(work/'main-result.json')}))
sys.exit(code)
