#!/usr/bin/env python3
"""Fourteen finite integration mutants, serially compiled in disposable whitelisted source.

Use --check-selectors for source-only preflight. Managed validation is reserved for
an explicitly approved managed test window; this module does not start it on import.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import check_shared_delta as delta
import check_whitelist as whitelist

ROOT = Path(__file__).resolve().parents[2]
SOURCE = 'server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs'
PROJECT = 'tests/GsFoundation.PlayerConstructionPrefix43/GsFoundation.PlayerConstructionPrefix43.Tests.csproj'
DLL = 'runtime/gs-foundation/player-construction-prefix43/bin/tests/Release/net8.0/GsFoundation.PlayerConstructionPrefix43.Tests.dll'
MUTANTS = [
    ('old33 silently extends to43', 'return Construct(globals,FixedPrefix.Calls33,null);', 'return Construct(globals,FixedPrefix.Calls43,null);'),
    ('old34 silently extends to43', 'return Construct(globals,FixedPrefix.Calls34,null);', 'return Construct(globals,FixedPrefix.Calls43,null);'),
    ('old37 silently extends to43', 'return Construct(globals,FixedPrefix.Calls37,null);', 'return Construct(globals,FixedPrefix.Calls43,null);'),
    ('old40 silently extends to43', 'return Construct(globals,FixedPrefix.Calls40,null);', 'return Construct(globals,FixedPrefix.Calls43,null);'),
    ('new43 incorrectly stops at40', 'return Construct(globals,FixedPrefix.Calls43,null);', 'return Construct(globals,FixedPrefix.Calls40,null);'),
    ('wrong first added factory', '40=>Recovered_Player90ec8Member.Recovered_ConstructAt92dba8(),', '40=>Recovered_Player90ec8Member.Recovered_ConstructAt4f2b8a(),'),
    ('same-self replaced by another root', 'Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(this)', 'Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(new New_PlayerConstructionPrefix(globals!,FixedPrefix.Calls33))'),
    ('old40 next-site overwritten', 'completed<PlayerPrefixSourceFacts.Calls.Length?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d9344', 'completed<40?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d9344'),
    ('43 published as40 stage', 'FixedPrefix.Calls43=>New_PlayerPrefixStage.PendingMemberAt4d9344', 'FixedPrefix.Calls43=>New_PlayerPrefixStage.PendingMemberAt4d930e'),
    ('last added member omitted from cleanup', 'for(int i=completed-1;i>=0;i--)', 'for(int i=Math.Min(completed-1,41);i>=0;i--)'),
    ('failed added member ownership discarded', 'catch(Exception e){(errors??=[]).Add(e);}', 'catch(Exception e){held[i]=null;(errors??=[]).Add(e);}'),
    ('new observations fabricated from zero', 'var b13=c.ObserveRelativeByte(r);', 'var b13=new Recovered_Player90ec8Byte(Recovered_Player90ec8ByteKind.Scalar,0,null,null);'),
    ('unknown unconstructed range fabricated as zero', 'if(r>=call.RepresentedExtent)return default;', 'if(r>=call.RepresentedExtent)return Scalar(0);'),
    ('local disposal destroys shared rules', 'globals=null;closing=false;', 'globals?.Dispose();globals=null;closing=false;'),
]


def source_selectors():
    source = (ROOT / SOURCE).read_text()
    if len(MUTANTS) != 14 or len({name for name, _, _ in MUTANTS}) != 14:
        raise ValueError('exact fourteen distinct bounded mutations')
    for name, before, after in MUTANTS:
        if source.count(before) != 1 or before == after:
            raise ValueError('unique behavioral selector ' + name)
    return source

def behavioral_failure(stderr):
    if any(marker in stderr for marker in ('FileNotFoundException', 'FileLoadException', 'BadImageFormatException',
                                           'OutOfMemoryException', 'DllNotFoundException', 'TypeLoadException')):
        return False
    return re.search(r'^Unhandled exception\. System\.Exception: FAIL(?::| wrong error:| missing error:)', stderr, re.MULTILINE) is not None


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--settings', type=Path)
    p.add_argument('--output', type=Path)
    p.add_argument('--check-selectors', action='store_true')
    a = p.parse_args()
    source = source_selectors()
    if a.check_selectors:
        print('PASS: fourteen unique bounded source selectors; no build or execution')
        return
    if a.settings is None or a.output is None:
        p.error('--settings and --output are required unless --check-selectors')
    dotnet = os.environ.get('DOTNET')
    if not dotnet:
        p.error('DOTNET must identify the approved managed host')
    m = whitelist.verify(ROOT, ROOT)
    golden = ROOT / 'docs/gs-foundation/player-construction-prefix43/evidence/original-result.json'
    if not golden.is_file():
        raise ValueError('reviewed new43 golden required before managed mutation testing')
    golden_bytes = golden.read_bytes()
    destination = a.output.resolve()
    destination.relative_to((ROOT / 'runtime').resolve())
    destination.mkdir(parents=True, exist_ok=False)
    root = destination / 'source'
    root.mkdir()
    paths = [x['path'] for key in ('newFiles', 'changedFiles', 'dependencies') for x in m[key]] + [whitelist.MANIFEST]
    for relative in paths:
        whitelist.source_only(relative)
        target = delta.safe_path(root, relative)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(delta.safe_path(ROOT, relative), target)
    records = []
    def save():
        (destination / 'results.json').write_text(json.dumps(records, indent=2) + '\n')
    def run(label):
        build = subprocess.run([dotnet, 'build', PROJECT, '-c', 'Release', '-m:1'], cwd=root, text=True, capture_output=True)
        (destination / (label + '-build.txt')).write_text((build.stdout + build.stderr).replace(str(root), '<mutant>'))
        if build.returncode:
            raise ValueError('compilation failed; this is not a behavioral kill: ' + label + '\n' + build.stdout[-1600:] + build.stderr[-1600:])
        result_path = root / 'runtime' / (label + '-result.json')
        test = subprocess.run([dotnet, DLL, str(a.settings.resolve()),
                               'docs/gs-foundation/momentum-specified/evidence/original-result.json', str(result_path)],
                              cwd=root, text=True, capture_output=True)
        (destination / (label + '-test.txt')).write_text((test.stdout + test.stderr).replace(str(root), '<mutant>'))
        return test, result_path
    baseline, result_path = run('baseline')
    if baseline.returncode or result_path.read_bytes() != golden_bytes:
        raise ValueError('baseline failed or differs from golden\n' + baseline.stderr[-1600:])
    records.append(dict(name='baseline', buildExit=0, testExit=0, goldenMatch=True,
                        resultJsonSha256=hashlib.sha256(result_path.read_bytes()).hexdigest(), diagnostic=baseline.stdout.strip()))
    save()
    try:
        for index, (name, before, after) in enumerate(MUTANTS, 1):
            (root / SOURCE).write_text(source.replace(before, after, 1))
            test, result_path = run(f'{index:02}')
            if test.returncode == 0 or not behavioral_failure(test.stderr):
                raise ValueError('survived or nonbehavioral failure: ' + name + '\n' + test.stderr[-2000:])
            records.append(dict(name=name, buildExit=0, testExit=test.returncode,
                                behavioralRejection=True, diagnostic=test.stderr.splitlines()[0]))
            save()
            print('PASS mutant:', name, flush=True)
    finally:
        (root / SOURCE).write_text(source)
    if (root / SOURCE).read_bytes() != (ROOT / SOURCE).read_bytes() or golden.read_bytes() != golden_bytes:
        raise ValueError('source restoration or original golden preservation')
    if len(records) != 15:
        raise ValueError('one passing baseline plus fourteen compiled rejections required')
    print('PASS: passing baseline and14 compiled behavioral mutants rejected; source restored; golden unchanged')

if __name__ == '__main__':
    main()
