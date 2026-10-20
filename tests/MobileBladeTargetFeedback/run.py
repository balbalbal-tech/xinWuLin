#!/usr/bin/env python3
"""Source-bound menu25 feedback probe. Real registry/projection; no Godot or Host.
Owner eligibility and UI/Actor draw nodes are explicit doubles. Extract the
existing identity gate and head-HP adapter unchanged instead of reimplementing them.
"""
import argparse
import pathlib
import subprocess
import tempfile
from xml.sax.saxutils import escape

parser = argparse.ArgumentParser()
parser.add_argument('--dotnet', required=True)
parser.add_argument('--source-root', type=pathlib.Path)
args = parser.parse_args()
root = (args.source_root or pathlib.Path(__file__).resolve().parents[2]).resolve()

def member(path, signature):
    text = (root / path).read_text()
    start = text.index(signature)
    brace, arrow = text.find('{', start), text.find('=>', start)
    if arrow >= 0 and arrow < brace:
        return text[start:text.index(';', arrow) + 1]
    depth = 0
    for i in range(brace, len(text)):
        if text[i] == '{': depth += 1
        elif text[i] == '}':
            depth -= 1
            if depth == 0: return text[start:i + 1]
    raise RuntimeError(signature)

wiring = (root / 'client/Business/BusinessMain.MobileNpcInput.cs').read_text()
assert 'ProcessMobileTumoDemoTarget();\n        SyncMobileBladeTargetInfo();' in wiring, 'menu25 physics selection must refresh the HP bar after committing the current target'
source = pathlib.Path(__file__).with_name('Probe.cs.txt').read_text()
source = source.replace('/* SELECTION_GATE */', member('client/Business/BusinessMain.MobileTumoDemo.cs', 'private bool MobileTumoSelectionCurrent('))
source = source.replace('/* HEAD_HEALTH */', member('client/Business/OrdinaryObjectActorAdapter.cs', 'private void ApplyReceivedOverheadHealth('))
for marker, signature in [
    ('/* RANGE_PREFLIGHT */', 'public bool? BladeTargetLocallyInRange('),
    ('/* RANGE_GATE */', 'private static bool BladeTargetWithinLocalRange('),
    ('/* RANGE_GEOMETRY */', 'private static bool TumoTargetWithinRange('),
]:
    source = source.replace(marker, member('client/Networking/MobileBootstrap/MobileBootstrapClient.TumoDemo.cs', signature))
target_adapter = (root / 'client/Business/BusinessMain.MobileCombatTargetInfo.cs').read_text()
assert 'selected.Owner.BladeTargetLocallyInRange(selected.Entry)' in target_adapter
assert 'path.Motion.Position' in target_adapter and 'selected.Entry.Snapshot().Body.Locatable.Position' in target_adapter
assert not any(operation in target_adapter for operation in ['TryCast', 'SendPacket', 'TryMove', 'GlobalPosition'])
target_ui = (root / 'client/UI/GameUi.MobileCombatTargetInfo.cs').read_text()
assert 'Name = "MobileCombatTargetDistance", MouseFilter = MouseFilterEnum.Ignore' in target_ui
assert 'distance.Text = ""; distance.Visible = false;' in target_ui
paths = [
    'client/Business/BusinessMain.MobileCombatTargetInfo.cs',
    'client/Business/MobileCombatTargetInfo.cs',
    'client/UI/MobileCombatTargetFeedbackText.cs',
    'client/World/OverheadHealthState.cs',
    'client/Networking/OrdinaryObjects/New_DecodedOrdinaryRegistry.cs',
    'client/Networking/OrdinaryObjects/New_OrdinaryRenderProjection.cs',
    'client/Networking/OrdinaryObjects/Recovered_OrdinaryObjectReceiver.cs',
]
with tempfile.TemporaryDirectory(prefix='menu25-target-feedback-') as temp:
    directory = pathlib.Path(temp)
    (directory / 'Program.cs').write_text(source)
    includes = ''.join(f'<Compile Include="{escape(str(root / p))}" />' for p in paths)
    references = ''.join(f'<ProjectReference Include="{escape(str(root / p))}" />' for p in [
        'shared/Jianxia2.Shared.csproj', 'shared/MobileWorldProtocol/MobileWorldProtocol.csproj',
        'shared/MobileAttributeProtocol/MobileAttributeProtocol.csproj'])
    (directory / 'Probe.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors><UseSharedCompilation>false</UseSharedCompilation></PropertyGroup><ItemGroup>' + includes + references + '</ItemGroup></Project>')
    subprocess.run([args.dotnet, 'build', str(directory / 'Probe.csproj'), '--verbosity', 'minimal', '-m:1', '-nodeReuse:false', '-p:RestoreDisableParallel=true', '-p:BuildInParallel=false'], check=True)
    subprocess.run([args.dotnet, str(directory / 'bin/Debug/net8.0/Probe.dll')], check=True)
