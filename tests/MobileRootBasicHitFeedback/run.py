#!/usr/bin/env python3
"""Production outer route + exact confirmed-damage method + real receipt sequence.
Godot nodes/audio and admitted-network context are explicit doubles, not a host,
Godot playback, or live-network acceptance. Never writes the --view-source file.
"""
import argparse
import pathlib
import subprocess
import tempfile
from xml.sax.saxutils import escape

parser = argparse.ArgumentParser()
parser.add_argument('--dotnet', required=True)
parser.add_argument('--view-source', type=pathlib.Path)
parser.add_argument('--expect-gap', action='store_true')
args = parser.parse_args()
root = pathlib.Path(__file__).resolve().parents[2]

def member(path, signature):
    text = (root / path).read_text()
    start = text.index(signature)
    brace = text.index('{', start)
    depth = 0
    for i in range(brace, len(text)):
        if text[i] == '{': depth += 1
        elif text[i] == '}':
            depth -= 1
            if depth == 0: return text[start:i + 1]
    raise RuntimeError(signature)

source = pathlib.Path(__file__).with_name('Probe.cs.txt').read_text()
source = source.replace('/* CONFIRMED_DAMAGE */', member('client/SkillVisual/Tumo/TumoDemoReceiptPresentation.cs', 'internal bool ObserveConfirmedDamage('))
source = source.replace('/* CLEAR_DAMAGE */', member('client/SkillVisual/Tumo/TumoDemoReceiptPresentation.cs', 'private void ClearDamageSound('))
view = args.view_source or root / 'client/Business/AdventureView.MobileBladeRootCombat.cs'
with tempfile.TemporaryDirectory(prefix='menu25-basic-hit-') as temp:
    directory = pathlib.Path(temp)
    (directory / 'Program.cs').write_text(source)
    includes = ''.join(f'<Compile Include="{escape(str(p))}" />' for p in [view, root / 'client/SkillVisual/Tumo/TumoDemoReceiptSequence.cs'])
    reference = f'<ProjectReference Include="{escape(str(root / "shared/Jianxia2.Shared.csproj"))}" />'
    (directory / 'Probe.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors><UseSharedCompilation>false</UseSharedCompilation></PropertyGroup><ItemGroup>' + includes + reference + '</ItemGroup></Project>')
    subprocess.run([args.dotnet, 'build', str(directory / 'Probe.csproj'), '--verbosity', 'minimal', '-m:1', '-nodeReuse:false', '-p:RestoreDisableParallel=true', '-p:BuildInParallel=false'], check=True)
    subprocess.run([args.dotnet, str(directory / 'bin/Debug/net8.0/Probe.dll'), str(root), 'gap' if args.expect_gap else 'fixed'], check=True)
