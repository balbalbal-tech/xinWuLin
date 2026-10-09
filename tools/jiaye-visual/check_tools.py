#!/usr/bin/env python3
"""Non-launching, read-only preflight for a caller-owned GS36 tool configuration.

Only symbolic check names are emitted. No fixture, credential, environment value,
path, native/tool instance hash, subprocess or network operation is published.
This helper was prepared after historical acceptance; it is not runtime evidence.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil

MAPS_SHA256 = '97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585'
ENV_KEYS = {'DOTNET_ROOT', 'DOTNET_CLI_TELEMETRY_OPTOUT', 'LD_LIBRARY_PATH', 'DISPLAY', 'WAYLAND_DISPLAY'}

def digest(path):
    h = hashlib.sha256()
    with path.open('rb') as f:
        for block in iter(lambda: f.read(1048576), b''):
            h.update(block)
    return h.hexdigest()

def validate(config, rendered=False):
    checks = []
    def require(value, name):
        if not value:
            raise ValueError(name)
        checks.append(name)
    require(isinstance(config, dict), 'config_object')
    required = {'godot', 'dotnet', 'native', 'nativeSha256', 'maps', 'environment'}
    require(required <= config.keys(), 'required_keys')
    require(set(config) <= required | {'mapsSha256', 'provenance'}, 'supported_keys')
    require(isinstance(config['environment'], dict), 'environment_object')
    require(set(config['environment']) <= ENV_KEYS, 'bounded_environment_keys')
    require(all(isinstance(v, str) for v in config['environment'].values()), 'environment_string_values')
    paths = {}
    for key in ('godot', 'dotnet', 'native', 'maps'):
        require(isinstance(config[key], str), key + '_path_string')
        p = Path(config[key])
        require(p.is_absolute(), key + '_absolute_path')
        require(p.is_file(), key + '_file_exists')
        paths[key] = p
    for key in ('godot', 'dotnet'):
        require(os.access(paths[key], os.X_OK), key + '_executable')
    require(paths['native'].name == 'libbusiness_lua.so', 'reconstructed_native_name')
    require(isinstance(config['nativeSha256'], str) and re.fullmatch('[0-9a-f]{64}', config['nativeSha256']) is not None, 'native_expected_hash_format')
    require(digest(paths['native']) == config['nativeSha256'], 'native_expected_hash_matches')
    require(config.get('mapsSha256', MAPS_SHA256) == MAPS_SHA256, 'maps_original_pin')
    require(digest(paths['maps']) == MAPS_SHA256, 'maps_original_bytes')
    require(str(paths['native'].parent) in config['environment'].get('LD_LIBRARY_PATH', '').split(os.pathsep), 'native_library_search_path')
    api = paths['godot'].parent / 'GodotSharp/Api'
    require(api.is_dir() and any(api.rglob('*.dll')), 'godot_managed_api_available')
    if rendered:
        require(bool(config['environment'].get('DISPLAY') or os.environ.get('DISPLAY')), 'existing_x11_display_declared')
        require(shutil.which('ffmpeg') is not None, 'ffmpeg_on_path')
        require(shutil.which('ffprobe') is not None, 'ffprobe_on_path')
    return {'passed': True, 'checks': checks, 'renderedPreflight': rendered, 'programsLaunched': False,
            'networkUsed': False, 'fixtureRead': False, 'displayConnectionTested': False,
            'scope': 'Configuration and local-file preflight only; no build, gameplay, audio, rendering or process execution.'}

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--tools', type=Path, required=True)
    parser.add_argument('--rendered', action='store_true')
    args = parser.parse_args()
    try:
        result = validate(json.loads(args.tools.read_text()), args.rendered)
    except (ValueError, OSError, TypeError, KeyError, AttributeError) as error:
        known = str(error) if isinstance(error, ValueError) and re.fullmatch('[a-z_]+', str(error)) else 'private_config_or_file_invalid'
        print(json.dumps({'passed': False, 'failure': known, 'programsLaunched': False, 'networkUsed': False}))
        raise SystemExit(1)
    print(json.dumps(result))

if __name__ == '__main__':
    main()
