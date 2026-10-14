"""Output-only path guard; run before any mkdir, log, copy, restore or build."""
from pathlib import Path

def nested(a: Path,b: Path):
    return a==b or b in a.parents

def guard(root,output,script_dir,protected=()):
    r=Path(root).resolve();o=Path(output).resolve();p=Path(script_dir).resolve()
    if p!=r/'docs/gs-player-checker-tail-20261014':raise ValueError('formal script and source must share repository root')
    for source in [r,p,*map(lambda x:Path(x).resolve(),protected)]:
        if nested(o,source) or nested(source,o):raise ValueError('output overlaps protected source/input/toolchain: '+str(source))
    return o
