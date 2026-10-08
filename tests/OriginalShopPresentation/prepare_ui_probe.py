#!/usr/bin/env python3
"""Create a tiny isolated render project. Does not build or start Godot."""
import argparse
import hashlib
import json
import shutil
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
parser = argparse.ArgumentParser()
parser.add_argument('--baseline', type=Path, required=True)
parser.add_argument('--output', type=Path, required=True)
args = parser.parse_args()
if args.output.exists():
    raise SystemExit('A fresh output directory is required')
args.output.mkdir(parents=True)
copied = []

def copy(source, relative):
    target = args.output / relative
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(source, target)
    copied.append({'source': str(source.resolve()), 'target': str(relative), 'sha256': hashlib.sha256(target.read_bytes()).hexdigest()})

for name in ['SourcePrefabView.cs', 'SourcePrefabView.Layout.cs', 'SourceFonts.cs', 'SourceIcons.cs', 'Ui.cs']:
    copy(args.baseline / 'client/UI' / name, Path('UI') / name)
for folder in ['UI', 'Business', 'QA']:
    for source in (ROOT / 'client' / folder).iterdir():
        copy(source, Path(folder) / source.name)
dependencies = set()
for source in (ROOT / 'client/assets/ui/source').glob('*.json'):
    copy(source, Path('assets/ui/source') / source.name)
    for node in json.loads(source.read_text())['nodes']:
        for component in node['components']:
            dependencies.update(r.removeprefix('res://') for r in [component.get('font'), component.get('texture'), (component.get('sprite') or {}).get('texture')] if r)
dependencies.update(['assets/ui/source/simhei_aa4560dd8f.ttf', 'assets/fonts/simhei.ttf', 'assets/ui/source_icons.png', 'assets/ui/source/runtime-item-icons.json'])
icons = json.loads((args.baseline / 'client/assets/ui/source/runtime-item-icons.json').read_text())['icons']
dependencies.update(v['texture'].removeprefix('res://') for v in icons.values())
for relative in sorted(dependencies):
    copy(args.baseline / 'client' / relative, Path(relative))
(args.output / 'OriginalShopProbe.csproj').write_text('''<Project Sdk="Godot.NET.Sdk/4.6.3"><PropertyGroup><TargetFramework>net8.0</TargetFramework><Nullable>enable</Nullable><ImplicitUsings>enable</ImplicitUsings><EnableDynamicLoading>true</EnableDynamicLoading></PropertyGroup></Project>\n''')
(args.output / 'project.godot').write_text('''config_version=5
[application]
config/name="OriginalShopProbe"
run/main_scene="res://QA/OriginalShopPresentationProbe.tscn"
config/features=PackedStringArray("4.6", "C#", "GL Compatibility")
[display]
window/size/viewport_width=1920
window/size/viewport_height=1080
window/size/window_width_override=1920
window/size/window_height_override=1080
[dotnet]
project/assembly_name="OriginalShopProbe"
[rendering]
renderer/rendering_method="gl_compatibility"
environment/defaults/default_clear_color=Color(0.035, 0.045, 0.055, 1)
''')
(args.output / 'input-manifest.json').write_text(json.dumps(copied, indent=2) + '\n')
print(json.dumps({'prepared': str(args.output), 'copiedFiles': len(copied), 'built': False, 'rendered': False}))
