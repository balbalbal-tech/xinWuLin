"""Run an existing guarded equipment runner without hiding its recorded failure.

The delegated runner continues to own its original lock, guard and disk checks.
Its unchanged disk.json is required; this adapter never supplies resource limits.
"""
import argparse
import json
import pathlib
import subprocess
import sys


def shell_exit(code):
    if type(code) is not int or code < -127 or code > 255:
        raise ValueError('exit code must be an integer')
    return 128 - code if code < 0 else code


def outcome(process_exit, record):
    if process_exit != 0:
        return shell_exit(process_exit)
    if not isinstance(record, dict):
        raise ValueError('guard result must be an object')
    child = record.get('exit')
    if child is not None and type(child) is not int:
        raise ValueError('recorded exit must be an integer')
    # A disk stop must remain a failure even if a child handles SIGTERM and exits 0.
    if record.get('stopped'):
        return shell_exit(child) if child else 124
    if child is None:
        raise ValueError('missing recorded exit')
    return shell_exit(child)


def run(record_path, command):
    # Refuse stale evidence rather than overwrite or consume an earlier pass.
    if record_path.exists():
        raise ValueError('result already exists; retain it and choose a fresh run')
    child = subprocess.run(command, check=False)
    if child.returncode:
        return shell_exit(child.returncode)
    return outcome(child.returncode, json.loads(record_path.read_text()))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--record', type=pathlib.Path, required=True)
    parser.add_argument('command', nargs=argparse.REMAINDER)
    args = parser.parse_args()
    command = args.command[1:] if args.command[:1] == ['--'] else args.command
    if not command:
        parser.error('existing guarded runner command required')
    try:
        return run(args.record, command)
    except (OSError, ValueError, TypeError, OverflowError) as error:
        print('equipment runner failure: ' + str(error), file=sys.stderr)
        return 125


if __name__ == '__main__':
    sys.exit(main())
