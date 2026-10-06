#!/usr/bin/env python3
"""Build only the pinned official Lua release and our C ABI; no system install."""
import argparse, hashlib, json, pathlib, subprocess, tarfile, urllib.request

SHA256 = '1c4b4068d67061f2a2231ad2b5422e77acea1487ea9890f6320af614f4373dce'
URL = 'https://www.lua.org/ftp/lua-5.5.1.tar.gz'
root = pathlib.Path(__file__).resolve().parents[2]
p = argparse.ArgumentParser()
p.add_argument('--archive', type=pathlib.Path, help='Existing official archive; never an unverified unpacked tree')
p.add_argument('--output', type=pathlib.Path, required=True)
args = p.parse_args()
out = args.output.resolve(); out.mkdir(parents=True, exist_ok=True)
archive = args.archive or out/'lua-5.5.1.tar.gz'
if not archive.exists():
    if args.archive: raise SystemExit('specified archive does not exist')
    with urllib.request.urlopen(URL, timeout=60) as response: archive.write_bytes(response.read())
data = archive.read_bytes()
if hashlib.sha256(data).hexdigest() != SHA256: raise SystemExit('official source hash mismatch')
# Extract into a fresh build directory; never trust edited files from an old build.
build = out/'source-verified'
if build.exists(): raise SystemExit('output source-verified already exists; choose a fresh output directory')
build.mkdir()
with tarfile.open(archive, 'r:gz') as tar:
    for member in tar.getmembers():
        if member.issym() or member.islnk() or not (build/member.name).resolve().is_relative_to(build):
            raise SystemExit('unsafe archive member')
    tar.extractall(build, filter='data')
source = build/'lua-5.5.1'/'src'
bridge = root/'server-business/ModernLua/native/business_lua.c'
command = ['cc','-std=c99','-O2','-fPIC','-fvisibility=hidden','-shared','-Wall','-Wextra','-Werror',
           '-I'+str(source),str(bridge),str(bridge.with_name('wanted_lua.c')),str(bridge.with_name('growth_lua.c'))]
excluded = {'lua.c','luac.c','linit.c','lbaselib.c','lcorolib.c','ldblib.c','liolib.c',
            'lmathlib.c','loadlib.c','loslib.c','lutf8lib.c'}
command += [str(f) for f in sorted(source.glob('*.c')) if f.name not in excluded]
library = out/'libbusiness_lua.so'
command += ['-lm','-o',str(library)]
subprocess.run(command, check=True)
notice = build/'lua-5.5.1'/'doc'/'readme.html'
(out/'LUA-5.5.1-README.html').write_bytes(notice.read_bytes())
report = dict(lua='5.5.1',url=URL,sourceSha256=SHA256,bridgeSha256=hashlib.sha256(bridge.read_bytes()).hexdigest(),
              wantedBridgeSha256=hashlib.sha256(bridge.with_name('wanted_lua.c').read_bytes()).hexdigest(),
              growthBridgeSha256=hashlib.sha256(bridge.with_name('growth_lua.c').read_bytes()).hexdigest(),
              librarySha256=hashlib.sha256(library.read_bytes()).hexdigest(),library=str(library),command=command)
(out/'build.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
