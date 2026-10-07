#!/usr/bin/env python3
"""Run a fresh production BusinessHost and rendered original-UI client together.

Launch from the existing authorized graphical desktop terminal. This runner does
not create a display server, change sockets, build code, or use imported players.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile
import time


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def stop(process):
    if process is None or process.poll() is not None:
        return
    process.terminate()
    try:
        process.wait(timeout=12)
    except subprocess.TimeoutExpired:
        process.kill()
        process.wait(timeout=5)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--tools', type=Path, required=True, help='Verified EXPERIENCE_TOOLS.json')
    parser.add_argument('--output', type=Path, required=True, help='A new result directory')
    args = parser.parse_args()
    os.umask(0o077)
    root = Path(__file__).resolve().parents[2]
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    report = {'success': False, 'stage': 'startup', 'runtime': 'production BusinessHost with no imported or seeded character',
              'display': 'inherited existing graphical desktop'}
    host = client = None
    try:
        tools = json.loads(args.tools.read_text())
        env = os.environ.copy()
        env.update(tools['environment'])
        if not env.get('DISPLAY') and not env.get('WAYLAND_DISPLAY'):
            raise RuntimeError('an_existing_graphical_desktop_is_required')
        host_dll = root / 'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
        client_dll = root / 'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
        for folder, binary in [('client/Business', client_dll), ('client/UI', client_dll), ('server-business/Online', host_dll)]:
            if not binary.is_file():
                raise RuntimeError('build_required_' + folder.replace('/', '_'))
            if any(p.stat().st_mtime > binary.stat().st_mtime for p in (root / folder).rglob('*.cs') if 'obj' not in p.parts and 'bin' not in p.parts):
                raise RuntimeError('stale_binary_' + folder.replace('/', '_'))
        binaries = [host_dll, client_dll,
                    client_dll.parent / 'Jianxia2.Shared.dll',
                    host_dll.parent / 'Jianxia2.Shared.dll', Path(tools['native'])]
        before = {str(p): digest(p) for p in binaries}
        report['binary_sha256_before'] = before
        with tempfile.TemporaryDirectory(prefix='adventure-live-private-') as temp:
            private = Path(temp)
            for name in ['xdg-data', 'xdg-config', 'xdg-cache', 'save']:
                (private / name).mkdir()
            env.update({'DOTNET_ROOT': str(Path(tools['dotnet']).parent), 'DOTNET_CLI_TELEMETRY_OPTOUT': '1',
                        'LD_LIBRARY_PATH': str(Path(tools['native']).parent),
                        'XDG_DATA_HOME': str(private / 'xdg-data'), 'XDG_CONFIG_HOME': str(private / 'xdg-config'),
                        'XDG_CACHE_HOME': str(private / 'xdg-cache'), 'ADVENTURE_LIVE_QA_OUTPUT': str(output)})
            with (output / 'production-host.log').open('w') as host_log, (output / 'client-engine.log').open('w') as client_log:
                host = subprocess.Popen([tools['dotnet'], str(host_dll), '--business-data',
                    str(root / 'server-business/ModernLua/data/npc-learning'), '--maps', tools['maps'],
                    '--data-dir', str(private / 'save'), '--adventure-navigation',
                    str(root / 'client/assets/maps/10025_quanzhou/navigation.json.gz'), '--port', '0'],
                    cwd=root, env=env, stdout=host_log, stderr=subprocess.STDOUT)
                deadline = time.monotonic() + 60
                port = None
                while time.monotonic() < deadline:
                    if host.poll() is not None:
                        raise RuntimeError('production_host_start_failed')
                    match = re.search(r'business-ui listening 127\.0\.0\.1:(\d+)', (output / 'production-host.log').read_text())
                    if match:
                        port = int(match.group(1))
                        break
                    time.sleep(.1)
                if not port:
                    raise RuntimeError('production_host_health_timeout')
                report['stage'] = 'original_ui_and_server_flow'
                client = subprocess.Popen([tools['godot'], '--audio-driver', 'Dummy', '--path', str(root / 'client'),
                    'res://QA/AdventureLiveAcceptance.tscn', '--', '--business-port', str(port)],
                    cwd=root, env=env, stdout=client_log, stderr=subprocess.STDOUT)
                try:
                    report['client_exit_code'] = client.wait(timeout=360)
                finally:
                    stop(client)
                    stop(host)
                report['host_exit_code'] = host.returncode
                detail_path = output / 'adventure-live-report.json'
                if not detail_path.is_file():
                    raise RuntimeError('client_report_missing')
                detail = json.loads(detail_path.read_text())
                if report['client_exit_code'] != 0 or detail.get('success') is not True:
                    raise RuntimeError('client_validation_failed')
                if not detail.get('captures'):
                    raise RuntimeError('rendered_captures_missing')
                after = {str(p): digest(p) for p in binaries}
                report['binary_sha256_after'] = after
                if before != after:
                    raise RuntimeError('binary_changed_during_run')
                report.update({'success': True, 'stage': 'completed', 'assertions': len(detail['cases']),
                               'captures': len(detail['captures']), 'ephemeral_save_removed_after_run': True})
    except Exception as error:
        report['error_type'] = type(error).__name__
        report['error_code'] = str(error) if isinstance(error, RuntimeError) else 'runner_exception'
    finally:
        stop(client)
        stop(host)
        (output / 'runner-report.json').write_text(json.dumps(report, indent=2) + '\n')
        (output / 'exit-code.txt').write_text('0\n' if report['success'] else '1\n')
    print('ADVENTURE_RENDER_EXIT', 0 if report['success'] else 1, flush=True)
    return 0 if report['success'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
