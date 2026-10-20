#!/usr/bin/env python3
"""Opt-in, manual-assisted menu25 smoke. Default writes a plan, starts nothing."""
import argparse
import json
import os
from pathlib import Path
import socket
import subprocess
import time


def commands(root, out, maps, port, dotnet, godot):
    host = [str(dotnet), str(root / 'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'),
            '--business-data', str(root / 'server-business/ModernLua/data/npc-learning'),
            '--maps', str(maps), '--data-dir', str(out / 'save'),
            '--adventure-navigation', str(root / 'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz'),
            '--mobile-bootstrap-profile', 'new-mobile-two-player-equipment-crossmap-v1',
            '--mobile-bootstrap-projection', str(root / 'docs/mobile-bootstrap-godot/godot-static-projection.json'),
            '--mobile-navigation', str(root / 'client/assets/maps/10008_quanzhoufuxi/navigation.json.gz'),
            '--mobile-bounded-portal-lifetime', 'true', '--mobile-multicorner-path', 'true',
            '--mobile-blade-root-endurance', 'true', '--port', str(port)]
    client = [str(godot), '--path', str(root / 'client'), 'res://QA/Menu25Smoke.tscn', '--',
              '--business-port', str(port), '--business-world-profile', 'mobile-decompressed-bootstrap-v1',
              '--mobile-repeated-v1', '--mobile-ordinary-creature-v1', '--mobile-equipment-crossmap-v1',
              '--mobile-multicorner-path', 'true', '--mobile-blade-root-endurance', 'true']
    return host, client


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument('--output', type=Path, required=True, help='new directory only; never an existing save')
    parser.add_argument('--maps', type=Path, required=True, help='existing original map data; read-only')
    parser.add_argument('--dotnet', type=Path, required=True)
    parser.add_argument('--godot', type=Path, required=True, help='existing Godot .NET executable')
    parser.add_argument('--skill', type=int, default=1038)
    parser.add_argument('--portal-roundtrip', action='store_true')
    parser.add_argument('--run', action='store_true', help='explicitly start owned host and graphical QA scene')
    args = parser.parse_args()
    if args.skill not in (1038, 11027, 11036, 11037, 11040, 11041, 11038, 11069, 11070, 11072, 11073, 11075, 11046):
        parser.error('choose one current root13 display skill; no matrices')
    root, out, maps = args.root.resolve(), args.output.absolute(), args.maps.resolve()
    # mkdir without exist_ok: no old run/save may be opened or overwritten.
    if out.exists() or out.is_symlink():
        parser.error('output must not exist; choose a fresh QA directory')
    for path in (root, maps, args.dotnet, args.godot):
        if not path.exists():
            parser.error('missing prerequisite: ' + str(path))
    out.mkdir(parents=True)
    with socket.socket() as reservation:
        reservation.bind(('127.0.0.1', 0))
        port = reservation.getsockname()[1]
    host, client = commands(root, out, maps, port, args.dotnet.resolve(), args.godot.resolve())
    plan = dict(schema='menu25-smoke-plan-v1', execute=args.run, host=host, client=client,
                save=str(out / 'save'), skill=args.skill, portalRoundtrip=args.portal_roundtrip,
                manualSetup='Equip with I; walk 25→8; select live target; K select requested skill; close K. Do not press 1.',
                limits='One cast, no retry/forced RNG, 300-second scene deadline; no pixel/audio verification.')
    (out / 'plan.json').write_text(json.dumps(plan, indent=2), encoding='utf-8')
    print(json.dumps(plan, indent=2), flush=True)
    if not args.run:
        print('PLAN ONLY. Compile current sources first; rerun with --run and a different fresh output.')
        return 0
    if not Path(host[1]).is_file():
        raise RuntimeError('Compile current Host sources first; no Host was started')
    env = dict(os.environ, MENU25_SMOKE_OUTPUT=str(out / 'client'), MENU25_SMOKE_OWNER=str(out / 'owner.json'),
               MENU25_SMOKE_SKILL=str(args.skill), MENU25_SMOKE_ROUNDTRIP='1' if args.portal_roundtrip else '0')
    process = None
    result = dict(schema='menu25-smoke-launch-v1', status='FAIL', hostStopped=False, clientExit=None)
    try:
        with (out / 'host.log').open('w', encoding='utf-8') as log:
            process = subprocess.Popen(host, cwd=root, env=env, stdout=log, stderr=subprocess.STDOUT)
            deadline = time.monotonic() + 30
            while True:
                if process.poll() is not None:
                    raise RuntimeError('Owned Host exited; inspect host.log')
                try:
                    # The owned child's own stdout must announce this exact endpoint.
                    announced = f'business-ui listening 127.0.0.1:{port};'
                    if announced not in (out / 'host.log').read_text(encoding='utf-8', errors='replace'):
                        raise OSError('owned host not ready')
                    with socket.create_connection(('127.0.0.1', port), timeout=.2):
                        break
                except OSError:
                    if time.monotonic() >= deadline:
                        raise TimeoutError('Owned Host startup timeout')
                    time.sleep(.1)
            # A conflicting binder makes our Host exit; never knowingly attach elsewhere.
            time.sleep(.2)
            if process.poll() is not None:
                raise RuntimeError('Owned Host no longer alive; client not started')
            (out / 'owner.json').write_text(json.dumps(dict(schema='menu25-smoke-owned-host-v1',
                save=str(out / 'save'), port=port, pid=process.pid)), encoding='utf-8')
            with (out / 'client.log').open('w', encoding='utf-8') as client_log:
                completed = subprocess.run(client, cwd=root, env=env, stdout=client_log,
                                           stderr=subprocess.STDOUT, timeout=330)
            result['clientExit'] = completed.returncode
            evidence = out / 'client/RESULT.json'
            result['status'] = 'PASS' if completed.returncode == 0 and evidence.is_file() and json.loads(evidence.read_text())['status'].startswith('PASS') else 'FAIL'
    except Exception as error:
        result['error'] = type(error).__name__ + ': ' + str(error)
    finally:
        if process is not None:
            if process.poll() is None:
                process.terminate()
                try:
                    process.wait(timeout=10)
                except subprocess.TimeoutExpired:
                    process.kill(); process.wait(timeout=10)
            result['hostStopped'] = process.poll() is not None
        (out / 'LAUNCH_RESULT.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
    return 0 if result['status'] == 'PASS' else 1


if __name__ == '__main__':
    raise SystemExit(main())
