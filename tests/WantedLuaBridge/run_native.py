#!/usr/bin/env python3
"""Build a standalone ASan/UBSan test from a fresh, pinned official Lua archive."""
import argparse
import hashlib
import json
import os
import pathlib
import subprocess
import tarfile

SHA256 = '1c4b4068d67061f2a2231ad2b5422e77acea1487ea9890f6320af614f4373dce'
parser = argparse.ArgumentParser()
parser.add_argument('--archive', type=pathlib.Path, required=True)
parser.add_argument('--output', type=pathlib.Path, required=True)
args = parser.parse_args()
root = pathlib.Path(__file__).resolve().parents[2]
output = args.output.resolve()
output.mkdir(parents=True, exist_ok=True)
if hashlib.sha256(args.archive.read_bytes()).hexdigest() != SHA256:
    raise SystemExit('official source hash mismatch')
source_root = output / 'source-verified'
source_root.mkdir()  # A previous extracted source tree is never reused.
with tarfile.open(args.archive, 'r:gz') as archive:
    for member in archive.getmembers():
        if member.issym() or member.islnk() or not (source_root / member.name).resolve().is_relative_to(source_root):
            raise SystemExit('unsafe archive member')
    archive.extractall(source_root, filter='data')
source = source_root / 'lua-5.5.1' / 'src'
bridge = root / 'server-business/ModernLua/native/wanted_lua.c'
other_bridge = bridge.with_name('business_lua.c')
harness = root / 'tests/WantedLuaBridge/native_bridge_test.c'
excluded = {'lua.c', 'luac.c', 'linit.c', 'lbaselib.c', 'lcorolib.c', 'ldblib.c', 'liolib.c', 'lmathlib.c', 'loadlib.c', 'loslib.c', 'lutf8lib.c'}
executable = output / 'native-bridge-test'
command = ['cc', '-std=c99', '-O1', '-g', '-fno-omit-frame-pointer', '-fsanitize=address,undefined',
           '-fno-sanitize-recover=all', '-no-pie', '-Wall', '-Wextra', '-Werror', '-I' + str(source),
           str(bridge), str(other_bridge), str(harness)]
command += [str(path) for path in sorted(source.glob('*.c')) if path.name not in excluded]
command += ['-lm', '-o', str(executable)]
with (output / 'build.log').open('w') as log:
    subprocess.run(command, stdout=log, stderr=subprocess.STDOUT, check=True)
environment = os.environ.copy()
# LeakSanitizer is unavailable in some container ptrace policies; ASan + UBSan remain enabled.
environment['ASAN_OPTIONS'] = 'detect_leaks=0:abort_on_error=1'
environment['UBSAN_OPTIONS'] = 'halt_on_error=1:print_stacktrace=1'
result = subprocess.run([str(executable)], env=environment, text=True, capture_output=True, timeout=120)
(output / 'run.stdout.log').write_text(result.stdout)
(output / 'run.stderr.log').write_text(result.stderr)
report = dict(passed=result.returncode == 0, exitCode=result.returncode, runtime='Lua 5.5.1',
              officialSourceSha256=SHA256, bridgeSha256=hashlib.sha256(bridge.read_bytes()).hexdigest(),
              companionBridgeSha256=hashlib.sha256(other_bridge.read_bytes()).hexdigest(),
              harnessSha256=hashlib.sha256(harness.read_bytes()).hexdigest(), command=command,
              sanitizers=['address', 'undefined'], leakSanitizer=False,
              scope='New official Lua bridges only; no original GS VM or binary execution')
if result.returncode == 0:
    report['checks'] = json.loads(result.stdout.strip())
(output / 'report.json').write_text(json.dumps(report, indent=2) + '\n')
print(json.dumps(report, indent=2))
if result.stderr:
    print(result.stderr)
raise SystemExit(0 if result.returncode == 0 else 1)
