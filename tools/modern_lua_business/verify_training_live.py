#!/usr/bin/env python3
"""Real loopback host -> production Godot controller training acceptance.

Credentials are random, temporary, memory-only and confined to this new fixture.
This is scripted engine integration, not manual button/layout acceptance.
No original GS program is executed. A real rendering display is required.
"""
import argparse
import json
import os
from pathlib import Path
import secrets
import socket
import struct
import subprocess
import time


def need(ok, message):
    if not ok:
        raise RuntimeError(message)


def read_json(path, limit=32768):
    with path.open('rb') as stream:
        data = stream.read(limit + 1)
    need(len(data) <= limit, 'oversize_control_file')
    return json.loads(data)


def stop(process):
    if process is None or process.poll() is not None:
        return
    process.terminate()
    try:
        process.wait(timeout=20)
    except subprocess.TimeoutExpired:
        process.kill()
        process.wait(timeout=5)
        raise RuntimeError('owned_test_process_did_not_stop_gracefully')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--dotnet', required=True)
    parser.add_argument('--godot', required=True)
    parser.add_argument('--maps', required=True, type=Path)
    parser.add_argument('--native', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    parser.add_argument('--movie', action='store_true')
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    output = args.output.resolve()
    need(not output.exists(), 'fresh_output_required')
    need(bool(os.environ.get('DISPLAY') or os.environ.get('WAYLAND_DISPLAY')), 'real_rendering_display_required')
    output.mkdir(parents=True)
    control = output / 'control'; control.mkdir()
    evidence = output / 'engine'; evidence.mkdir()
    save = output / 'isolated-save'
    host = root / 'server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll'
    need(host.is_file(), 'build_business_host_first')
    username = 'train_' + secrets.token_hex(5)
    password = secrets.token_hex(24)
    env = dict(os.environ)
    env['LD_LIBRARY_PATH'] = str(args.native.resolve())
    env['DOTNET_CLI_TELEMETRY_OPTOUT'] = '1'
    server = None
    game = None
    host_number = 0
    handles = []

    def start(port):
        nonlocal host_number
        host_number += 1
        log = (output / f'host-{host_number}.log').open('w')
        handles.append(log)
        command = [args.dotnet, str(host), '--business-data', str(root / 'server-business/ModernLua/data/npc-learning'),
                   '--maps', str(args.maps.resolve()), '--data-dir', str(save), '--port', str(port)]
        process = subprocess.Popen(command, cwd=root, env=env, stdout=log, stderr=subprocess.STDOUT)
        try:
            deadline = time.monotonic() + 30
            while time.monotonic() < deadline:
                need(process.poll() is None, 'test_host_exited_during_start')
                text = (output / f'host-{host_number}.log').read_text()
                if 'listening 127.0.0.1:' in text:
                    actual = int(text.split('listening 127.0.0.1:')[1].split(';')[0])
                    return process, actual
                time.sleep(.05)
            raise RuntimeError('test_host_start_timeout')
        except BaseException:
            # The outer owner cannot join a child that has not been returned yet.
            # Startup parsing/read/timeout failures must release this local child.
            stop(process)
            raise

    try:
        server, port = start(0)
        with socket.create_connection(('127.0.0.1', port), timeout=10) as wire:
            payload = json.dumps(dict(version=1, requestId='isolated_register', username=username, password=password)).encode()
            wire.sendall(struct.pack('<HH', len(payload) + 4, 1000) + payload)

            def exact(n):
                result = b''
                while len(result) < n:
                    piece = wire.recv(n - len(result))
                    need(bool(piece), 'registration_connection_closed')
                    result += piece
                return result

            size, opcode = struct.unpack('<HH', exact(4))
            need(4 <= size <= 65535 and opcode == 1002, 'registration_response_frame')
            response = json.loads(exact(size - 4))
            need(response.get('success') is True, 'isolated_registration_failed')
            # The ticket is neither logged nor persisted by this runner.
            response = None
        stop(server); need(server.returncode == 0, 'registration_host_shutdown'); server = None
        imported = dict(Version=1, ProvenanceKind='new-test-fixture',
            ProvenanceDescription='Explicit isolated scripted training acceptance; not original account or initial stats',
            Characters=[dict(Account=username, Name='训练脚本角色', Level=20, Map=100, X=1607, Y=2970,
                AuthorizedBusinessNpcs=['gs-script:100:1607:2970:li-feng-shou'], Skills=[],
                Economy=dict(Cash=10400000, ForgetTask1941=0, Skill3Recipes=[]),
                Travel=dict(FightState=1, PartyId=None, InteractionDomain='owned-npc-only'))])
        import_file = output / 'isolated-import.json'
        import_file.write_text(json.dumps(imported, ensure_ascii=False))
        result = subprocess.run([args.dotnet, str(host), '--data-dir', str(save), '--import-characters', str(import_file)],
            cwd=root, env=env, capture_output=True, text=True, timeout=30)
        need(result.returncode == 0, 'trusted_fixture_import_failed')
        before = read_json(save / 'business-world.json', 8 * 1024 * 1024)['Gameplay']
        server, port = start(port)
        client_env = dict(env, TRAINING_LIVE_USERNAME=username, TRAINING_LIVE_PASSWORD=password,
            TRAINING_LIVE_OUTPUT=str(evidence), TRAINING_LIVE_CONTROL=str(control))
        game_log = (output / 'godot.log').open('w'); handles.append(game_log)
        command = [args.godot, '--path', str(root / 'client'), 'res://QA/TrainingLiveAcceptance.tscn',
                   '--audio-driver', 'Dummy', '--accessibility', 'always', '--disable-vsync', '--max-fps', '60']
        if args.movie:
            command += ['--write-movie', str(output / 'training-raw.avi'), '--fixed-fps', '12']
        command += ['--', '--business-port', str(port)]
        game = subprocess.Popen(command, cwd=root / 'client', env=client_env, stdout=game_log, stderr=subprocess.STDOUT)
        # The child now owns the only copy needed for re-authentication.
        del client_env['TRAINING_LIVE_PASSWORD']
        password = None
        restarted = False
        deadline = time.monotonic() + 600
        while game.poll() is None:
            need(time.monotonic() < deadline, 'live_engine_acceptance_timeout')
            checkpoint = control / 'checkpoint.json'
            if checkpoint.exists() and not restarted:
                observed = read_json(checkpoint)
                current = read_json(save / 'business-world.json', 8 * 1024 * 1024)['Training']['1']
                for key, field in [('roundId', 'RoundId'), ('revision', 'Revision'), ('playerHp', 'PlayerHp'), ('mirrorHp', 'MirrorHp')]:
                    need(observed[key] == current[field], 'live_checkpoint_disk_mismatch_' + key)
                need(current['Status'] == 'active' and current['Turn'] == 1, 'live_checkpoint_not_active_first_turn')
                stop(server); need(server.returncode == 0, 'active_host_shutdown_failed'); server = None
                server, port = start(port)
                temp = control / 'restarted.tmp'
                temp.write_text(json.dumps({'restarted': True}))
                temp.replace(control / 'restarted.json')
                restarted = True
            time.sleep(.05)
        need(game.returncode == 0, 'live_engine_acceptance_failed')
        need(restarted, 'live_engine_never_requested_restart')
        stop(server); need(server.returncode == 0, 'final_host_shutdown_failed'); server = None
        state = read_json(save / 'business-world.json', 8 * 1024 * 1024)
        need(state['Gameplay'] == before, 'training_changed_original_business_state')
        final = state['Training']['1']
        need(final['Status'] in ('player_won', 'mirror_won') and min(final['PlayerHp'], final['MirrorHp']) == 0, 'training_did_not_end_at_zero')
        # Contains safe game facts only. Account hashes/tickets/imports are never copied into this report.
        report = dict(status='PASS', transport='actual loopback TCP', engine='production Godot BusinessMain and original models',
            authentication='real isolated registration/login and trusted offline NEW fixture import',
            activeProcessRestart=True, finalTurn=final['Turn'], finalStatus=final['Status'], playerHp=final['PlayerHp'], mirrorHp=final['MirrorHp'],
            businessStateUnchanged=True, originalGsExecuted=False, manualUiAcceptance=False,
            evidence='engine directory; final engine report plus original viewport PNGs',
            privateFilesExcluded=['isolated-save', 'isolated-import.json'])
        (output / 'acceptance.json').write_text(json.dumps(report, indent=2) + '\n')
        print(json.dumps(report, indent=2))
    finally:
        try:
            stop(game)
        finally:
            try:
                stop(server)
            finally:
                for handle in handles:
                    handle.close()


if __name__ == '__main__':
    main()
