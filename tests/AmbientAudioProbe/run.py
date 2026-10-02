#!/usr/bin/env python3
"""Run the portable native ambient probe without a GUI or real audio device.
Uses DOTNET/GODOT_BIN, falling back to installed commands on PATH. No downloads.
All generated projects, clips, logs and user data live in ignored .runs/.
"""
from __future__ import annotations
import copy, datetime, hashlib, json, os, re, shutil, subprocess, sys, tempfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
TARGET = HERE.parents[1]
MAP_IDS = (10009, 10027, 10039, 10041, 10086)

def executable(variable, alternatives):
    value = os.environ.get(variable)
    candidates = [value] if value else alternatives
    for candidate in candidates:
        found = shutil.which(candidate)
        if found: return str(Path(found).resolve())
    raise RuntimeError(f'Set {variable} to an installed executable, or add {alternatives} to PATH')

def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()

def command(args, cwd, env, log, timeout):
    with log.open('w', encoding='utf-8') as stream:
        result = subprocess.run(args, cwd=cwd, env=env, stdout=stream, stderr=subprocess.STDOUT, timeout=timeout)
    if result.returncode:
        print(log.read_text(encoding='utf-8')[-8000:], file=sys.stderr)
        raise RuntimeError(f'Command exited {result.returncode}; see {log}')

def main():
    dotnet = executable('DOTNET', ['dotnet'])
    godot = executable('GODOT_BIN', ['godot', 'godot4'])
    out_root = HERE / '.runs'; out_root.mkdir(exist_ok=True)
    run = Path(tempfile.mkdtemp(prefix=datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%d-%H%M%S-'), dir=out_root))
    print(f'Ambient probe output: {run}', flush=True)
    project = run / 'project'; project.mkdir()
    for name in ('AmbientAudioProbe.csproj', 'Harness.cs', 'Harness.tscn', 'project.godot'):
        shutil.copyfile(HERE / name, project / name)
    audio = TARGET / 'client/assets/audio'; staged_audio = project / 'assets/audio'; staged_maps = staged_audio / 'maps'
    staged_maps.mkdir(parents=True)
    production = TARGET / 'client/World/MapAmbientAudio.cs'
    inputs = {str(production.relative_to(TARGET)): sha(production)}
    unique_clips = set()
    originals = {}
    for map_id in MAP_IDS:
        source = audio / 'maps' / f'{map_id}.json'
        payload = json.loads(source.read_text(encoding='utf-8')); originals[map_id] = payload
        if payload['mapId'] != map_id: raise RuntimeError('Map identity mismatch')
        inputs[str(source.relative_to(TARGET))] = sha(source)
        shutil.copyfile(source, staged_maps / source.name)
        for item in payload['sources']:
            clip = item.get('clip')
            if not clip: continue
            resource = clip['path']
            if not resource.startswith('res://assets/audio/') or '/' in resource.removeprefix('res://assets/audio/'):
                raise RuntimeError(f'Unexpected clip path: {resource}')
            name = resource.removeprefix('res://assets/audio/'); source_clip = audio / name
            digest = sha(source_clip)
            if digest != clip['deliveredSha256'] or digest != clip['sourceSha256']:
                raise RuntimeError(f'Original/delivered clip hash mismatch: {name}')
            inputs[str(source_clip.relative_to(TARGET))] = digest
            if name not in unique_clips:
                shutil.copyfile(source_clip, staged_audio / name); unique_clips.add(name)
    # Synthetic gates and partial-load failure affect the disposable project only.
    fixture = copy.deepcopy(originals[10009]); fixture['mapId'] = 99999; fixture['sources'] = fixture['sources'][:4]
    fixture['sources'][0]['mute'] = True
    fixture['sources'][1]['activeInHierarchy'] = False
    fixture['sources'][2]['enabled'] = False
    fixture['sources'][3]['playOnAwake'] = False
    (staged_maps / '99999.json').write_text(json.dumps(fixture), encoding='utf-8')
    fixture['mapId'] = 99998; fixture['sources'][0]['mute'] = False; fixture['sources'][1]['activeInHierarchy'] = True
    del fixture['sources'][1]['pitch']
    (staged_maps / '99998.json').write_text(json.dumps(fixture), encoding='utf-8')
    (run / 'inputs-before.json').write_text(json.dumps(inputs, indent=2), encoding='utf-8')
    env = os.environ.copy()
    env['DOTNET_ROOT'] = str(Path(dotnet).parent)
    env['PATH'] = str(Path(dotnet).parent) + os.pathsep + env.get('PATH', '')
    env['DOTNET_CLI_HOME'] = str(run / 'dotnet-home')
    env['DOTNET_CLI_TELEMETRY_OPTOUT'] = '1'
    env['DOTNET_NOLOGO'] = '1'
    env['DOTNET_GENERATE_ASPNET_CERTIFICATE'] = 'false'
    env['NUGET_HTTP_CACHE_PATH'] = str(run / 'nuget-http')
    for key, name in [('XDG_DATA_HOME', 'data'), ('XDG_CONFIG_HOME', 'config'), ('XDG_CACHE_HOME', 'cache')]:
        env[key] = str(run / name)
    # Offline restore: only already-installed packages are eligible. No feeds/downloads.
    package_cache = Path(env.get('NUGET_PACKAGES', str(Path.home() / '.nuget/packages'))).expanduser().resolve()
    if not (package_cache / 'godot.net.sdk/4.6.3').exists():
        raise RuntimeError('Godot.NET.Sdk 4.6.3 must already be installed; set NUGET_PACKAGES to its package cache')
    env['NUGET_PACKAGES'] = str(package_cache)
    config = project / 'NuGet.Config'
    config.write_text('<configuration><packageSources><clear /></packageSources></configuration>\n', encoding='utf-8')
    command([dotnet, 'build', str(project / 'AmbientAudioProbe.csproj'), '--nologo', '-v:q',
             f'-p:ProductionAudioSource={production}', '-p:NuGetAudit=false'], project, env, run / 'build.log', 120)
    command([godot, '--headless', '--audio-driver', 'Dummy', '--path', str(project)], project, env, run / 'runtime.log', 90)
    log = (run / 'runtime.log').read_text(encoding='utf-8')
    if 'AMBIENT_PROBE_OK native_sources=75' not in log or re.search(r'(?m)^(?:ERROR|SCRIPT ERROR|WARNING):', log):
        raise RuntimeError(f'Native probe did not exit cleanly; see {run / "runtime.log"}')
    results = list((run / 'data').rglob('result.json'))
    if len(results) != 1: raise RuntimeError('Expected one native result.json')
    result = json.loads(results[0].read_text(encoding='utf-8'))
    after = {path: sha(TARGET / path) for path in inputs}
    if after != inputs: raise RuntimeError('Production input drifted during the probe')
    result.update(unchangedInputCount=len(inputs), stagedClipCount=len(unique_clips), productionInputsUnchanged=True)
    (run / 'result.json').write_text(json.dumps(result, indent=2) + '\n', encoding='utf-8')
    print(json.dumps(result, ensure_ascii=False), flush=True)

if __name__ == '__main__':
    try: main()
    except Exception as error: print(f'AMBIENT_PROBE_FAILED: {error}', file=sys.stderr); sys.exit(1)
