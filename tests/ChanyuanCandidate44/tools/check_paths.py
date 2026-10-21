#!/usr/bin/env python3
from pathlib import Path
import os,sys
here=Path(__file__).resolve().parents[1]
kind=sys.argv[1]
required=['ROOT','HOST_SNAPSHOT','MAPS','NATIVE_LUA','DOTNET']+(['READONLY43_SAVE','READONLY42_SAVE']if kind=='MixedCold'else['READONLY184_SAVE']if kind=='TypedForeignCold'else['NETWORKING'])
protected=[here]+[Path(os.environ[k]).resolve(strict=True) for k in required]
outputs=[Path(os.environ[k]).resolve() for k in ('ARTIFACTS','EVIDENCE')]+([Path(sys.argv[2]).resolve()]if len(sys.argv)==3 else[])
def overlap(a,b):return a==b or a in b.parents or b in a.parents
if any(overlap(a,b)for a in outputs for b in protected)or any(overlap(a,b)for i,a in enumerate(outputs)for b in outputs[i+1:]):raise SystemExit('output_protected_or_overlapping')
print('DISJOINT_EXPLICIT_OUTPUTS')
