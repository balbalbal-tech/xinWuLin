#!/usr/bin/env python3
"""Fourteen bounded behavioral mutations, each compiled serially in disposable source."""
import argparse
import json
import os
from pathlib import Path
import shutil
import subprocess

ROOT = Path(__file__).resolve().parents[2]
SOURCE = 'server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs'
MUTANTS = [
    ('old33 silently extends to40', 'return Construct(globals,FixedPrefix.Calls33,null);', 'return Construct(globals,FixedPrefix.Calls40,null);'),
    ('old34 silently extends to40', 'return Construct(globals,FixedPrefix.Calls34,null);', 'return Construct(globals,FixedPrefix.Calls40,null);'),
    ('old37 silently extends to40', 'return Construct(globals,FixedPrefix.Calls37,null);', 'return Construct(globals,FixedPrefix.Calls40,null);'),
    ('new40 incorrectly stops at37', 'return Construct(globals,FixedPrefix.Calls40,null);', 'return Construct(globals,FixedPrefix.Calls37,null);'),
    ('wrong first added factory', '37=>Recovered_Player875a8Member.Recovered_ConstructAt4f367a(),', '37=>Recovered_Player875a8Member.Recovered_ConstructAtA83328(),'),
    ('same-self replaced by another root', 'Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(this)', 'Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(new New_PlayerConstructionPrefix(globals!,FixedPrefix.Calls33))'),
    ('old37 next-site overwritten', 'completed<PlayerPrefixSourceFacts.Calls.Length?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d930e', 'completed<37?PlayerPrefixSourceFacts.Calls[completed].Site:0x4d930e'),
    ('40 published as37 stage', 'FixedPrefix.Calls40=>New_PlayerPrefixStage.PendingMemberAt4d930e', 'FixedPrefix.Calls40=>New_PlayerPrefixStage.PendingMemberAt4d92d8'),
    ('last added member omitted from cleanup', 'for(int i=completed-1;i>=0;i--)', 'for(int i=Math.Min(completed-1,38);i>=0;i--)'),
    ('failed added member ownership discarded', 'catch(Exception e){(errors??=[]).Add(e);}', 'catch(Exception e){held[i]=null;(errors??=[]).Add(e);}'),
    ('new observations fabricated from zero', 'var b12=c.ObserveRelativeByte(r);', 'var b12=new Recovered_Player875a8Byte(Recovered_Player875a8ByteKind.Scalar,0,null,null,null);'),
    ('disposed owner view guard removed', 'if(stage is New_PlayerPrefixStage.Disposed or New_PlayerPrefixStage.CleanupIncomplete||closing)', 'if(stage is New_PlayerPrefixStage.CleanupIncomplete||closing)'),
    ('unknown unconstructed range fabricated as zero', 'if(r>=call.RepresentedExtent)return default;', 'if(r>=call.RepresentedExtent)return Scalar(0);'),
    ('local disposal destroys shared rules', 'globals=null;closing=false;', 'globals?.Dispose();globals=null;closing=false;'),
]

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--settings', required=True, type=Path)
    p.add_argument('--output', required=True, type=Path)
    a = p.parse_args()
    destination = a.output.resolve()
    destination.relative_to((ROOT / 'runtime').resolve())
    if destination.exists():
        raise ValueError('fresh mutant directory required')
    source = (ROOT / SOURCE).read_text()
    for name, before, after in MUTANTS:
        if source.count(before) != 1 or before == after:
            raise ValueError('unique behavioral selector ' + name)
    golden = ROOT / 'docs/gs-foundation/player-construction-prefix40/evidence/original-result.json'
    if not golden.is_file():
        raise ValueError('reviewed new40 golden required before managed mutation testing')
    destination.mkdir(parents=True)
    root = destination / 'source'
    paths = []
    for top in ('server', 'tests/GsFoundation.PlayerConstructionPrefix40'):
        paths.extend(path for path in (ROOT / top).rglob('*') if path.is_file() and path.suffix in ('.cs', '.csproj'))
    paths.extend(ROOT / relative for relative in (
        'docs/gs-foundation/momentum-specified/evidence/original-result.json',
        'docs/gs-foundation/player-cohort-875a8/evidence/contract.json',
        'docs/gs-foundation/player-construction-prefix40/evidence/contract.json',
    ))
    for path in paths:
        target = root / path.relative_to(ROOT)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(path, target)
    records = []
    def run(label):
        build = subprocess.run([os.environ['DOTNET'], 'build',
                                'tests/GsFoundation.PlayerConstructionPrefix40/GsFoundation.PlayerConstructionPrefix40.Tests.csproj',
                                '-c', 'Release', '-m:1'], cwd=root, text=True, capture_output=True)
        (destination / (label + '-build.txt')).write_text((build.stdout + build.stderr).replace(str(root), '<mutant>'))
        if build.returncode:
            raise ValueError('compilation failed ' + label + '\n' + build.stdout[-1600:] + build.stderr[-1600:])
        test = subprocess.run([os.environ['DOTNET'],
                               'runtime/gs-foundation/player-construction-prefix40/bin/tests/Release/net8.0/GsFoundation.PlayerConstructionPrefix40.Tests.dll',
                               str(a.settings.resolve()), 'docs/gs-foundation/momentum-specified/evidence/original-result.json',
                               'runtime/result.json'], cwd=root, text=True, capture_output=True)
        (destination / (label + '-test.txt')).write_text((test.stdout + test.stderr).replace(str(root), '<mutant>'))
        return test
    baseline = run('baseline')
    if baseline.returncode or (root / 'runtime/result.json').read_bytes() != golden.read_bytes():
        raise ValueError('baseline failed or differs from golden\n' + baseline.stderr[-1600:])
    records.append(dict(name='baseline', buildExit=0, testExit=0, diagnostic=baseline.stdout.strip()))
    try:
        for index, (name, before, after) in enumerate(MUTANTS, 1):
            (root / SOURCE).write_text(source.replace(before, after, 1))
            test = run(f'{index:02}')
            if test.returncode == 0 or 'Unhandled exception.' not in test.stderr:
                raise ValueError('survived/nonbehavioral ' + name)
            # Compilation must pass; loader, missing-file, and tool failures are not behavioral kills.
            if any(marker in test.stderr for marker in ('FileNotFoundException', 'FileLoadException', 'BadImageFormatException')):
                raise ValueError('environmental failure is not a mutant kill: ' + name)
            records.append(dict(name=name, buildExit=0, testExit=test.returncode, diagnostic=test.stderr.splitlines()[0]))
            (destination / 'results.json').write_text(json.dumps(records, indent=2) + '\n')
            print('PASS mutant:', name, flush=True)
    finally:
        (root / SOURCE).write_text(source)
    print('PASS: baseline and14 compiled behavioral mutants rejected; source restored')

if __name__ == '__main__':
    main()
