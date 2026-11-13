"""Extract the actual production Request closure into a tiny synthetic harness.

No SDK is launched. The facade substitutes UI lifetime/state/event boundaries,
not the Request body. Does not construct Godot/native resources or send traffic.
"""
import argparse
from pathlib import Path

ap = argparse.ArgumentParser()
ap.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[2])
ap.add_argument('--output', required=True, type=Path)
args = ap.parse_args()
source = (args.root / 'client/UI/GameUi.MobileEquipmentInspection.cs').read_text()
start = source.index('        bool dispatching = false;\n        void Request()')
end = source.index('        refresh.Pressed += Request;', start)
body = source[start:end]
assert body.count('void Request()') == 1 and body.count('MobileBagInspectionRequested?.Invoke(state)') == 1
assert 'finally { dispatching = false; }' in body
template = Path(__file__).with_name('Harness.cs.in').read_text()
assert template.count('__REQUEST__') == 1
args.output.mkdir(parents=True, exist_ok=True)
with (args.output / 'Checks.cs').open('x') as f:
    f.write(template.replace('__REQUEST__', body.rstrip()))
print('Prepared actual Request body plus synthetic UI/event facade; not compiled or executed')
