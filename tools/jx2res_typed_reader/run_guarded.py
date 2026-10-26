"""Outer watchdog: timeout, bounded stdout/stderr, exclusive project output dir."""
import argparse
import json
import os
from pathlib import Path
import re
import selectors
import signal
import subprocess
import sys
import time

ROOT = Path(__file__).absolute().parent
sys.path.insert(0, str(ROOT))
from typed_reader import LIMITS


def open_directory(path):
    """Open existing directory without following any ancestor/final symlink."""
    path = Path(path)
    if '..' in path.parts:
        raise ValueError('directory parent traversal rejected')
    path = Path(os.path.abspath(path))
    fd = os.open('/', os.O_RDONLY | os.O_DIRECTORY)
    try:
        for part in path.parts[1:]:
            nxt = os.open(part, os.O_RDONLY | os.O_DIRECTORY | os.O_NOFOLLOW, dir_fd=fd)
            os.close(fd)
            fd = nxt
        return fd
    except BaseException:
        os.close(fd)
        raise


def run_bounded(command, *, pass_fds=(), timeout=60, output_cap=128*1024):
    process = subprocess.Popen(command, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE,
        stderr=subprocess.PIPE, cwd=ROOT, pass_fds=pass_fds, start_new_session=True,
        env={'PATH': '/usr/bin:/bin', 'HOME': str(ROOT), 'PYTHONDONTWRITEBYTECODE': '1'})
    selector = selectors.DefaultSelector()
    output = {'stdout': bytearray(), 'stderr': bytearray()}
    for name, stream in [('stdout', process.stdout), ('stderr', process.stderr)]:
        selector.register(stream, selectors.EVENT_READ, name)
    start, failure = time.monotonic(), None
    try:
        while selector.get_map():
            if time.monotonic() - start > timeout:
                failure = 'wall_timeout'
                break
            for key, _ in selector.select(min(.2, max(.001, timeout - (time.monotonic() - start)))):
                chunk = os.read(key.fileobj.fileno(), 8192)
                if not chunk:
                    selector.unregister(key.fileobj)
                    continue
                available = output_cap - sum(map(len, output.values()))
                output[key.data].extend(chunk[:max(0, available)])
                if len(chunk) > available:
                    failure = 'subprocess_output_budget'
                    break
            if failure:
                break
        if not failure:
            try:
                process.wait(timeout=max(.001, timeout - (time.monotonic() - start)))
            except subprocess.TimeoutExpired:
                failure = 'wall_timeout'
        if failure and process.poll() is None:
            os.killpg(process.pid, signal.SIGKILL)
        process.wait(timeout=2)
    finally:
        selector.close()
        if process.poll() is None:
            os.killpg(process.pid, signal.SIGKILL)
            process.wait()
        process.stdout.close()
        process.stderr.close()
    return {'exitcode': process.returncode, 'failure': failure,
            'elapsed_seconds': round(time.monotonic() - start, 4),
            **{k: bytes(v).decode('utf-8', 'replace') for k, v in output.items()}}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('input')
    parser.add_argument('--run-name', required=True)
    parser.add_argument('--input-sha256')
    parser.add_argument('--expected-text-sha256')
    parser.add_argument('--expected-text-bytes')
    parser.add_argument('--expected-git-blob')
    parser.add_argument('--expected-text-file')
    parser.add_argument('--python', default=str(ROOT / '.venv/bin/python'),
                        help='explicit prepared Python interpreter; never installs dependencies')
    parser.add_argument('--output-root', help='existing output directory; defaults to tools-local ignored runs/')
    args = parser.parse_args()
    if re.fullmatch('[A-Za-z0-9][A-Za-z0-9_.-]{0,79}', args.run_name) is None:
        parser.error('run-name must be a simple basename')
    root_fd = open_directory(args.output_root or ROOT)
    try:
        if args.output_root:
            runs_fd = os.dup(root_fd)
        else:
            try:
                os.mkdir('runs', mode=0o700, dir_fd=root_fd)
            except FileExistsError:
                pass
            runs_fd = os.open('runs', os.O_RDONLY | os.O_DIRECTORY | os.O_NOFOLLOW, dir_fd=root_fd)
        try:
            os.mkdir(args.run_name, mode=0o700, dir_fd=runs_fd)
            out_fd = os.open(args.run_name, os.O_RDONLY | os.O_DIRECTORY | os.O_NOFOLLOW, dir_fd=runs_fd)
        finally:
            os.close(runs_fd)
    finally:
        os.close(root_fd)
    input_path = args.input if os.path.isabs(args.input) else os.path.join(os.getcwd(), args.input)
    command = [os.path.abspath(args.python), '-I', '-B', str(ROOT / 'typed_reader.py'),
               input_path, '--output-dir-fd', str(out_fd)]
    for name in ('input_sha256', 'expected_text_sha256', 'expected_text_bytes', 'expected_git_blob', 'expected_text_file'):
        value = getattr(args, name)
        if value is not None:
            if name == 'expected_text_file':
                value = value if os.path.isabs(value) else os.path.join(os.getcwd(), value)
            command.extend(['--' + name.replace('_', '-'), value])
    try:
        receipt = run_bounded(command, pass_fds=(out_fd,), timeout=LIMITS['wall_seconds'],
                              output_cap=LIMITS['subprocess_output_bytes'])
        fd = os.open('process-receipt.json', os.O_WRONLY | os.O_CREAT | os.O_EXCL | os.O_NOFOLLOW,
                     0o600, dir_fd=out_fd)
        with os.fdopen(fd, 'w') as f:
            json.dump(receipt, f, indent=2)
            f.write('\n')
    finally:
        os.close(out_fd)
    print(json.dumps({'run': str(Path(args.output_root).absolute() / args.run_name) if args.output_root
                       else str(ROOT / 'runs' / args.run_name), **receipt}, ensure_ascii=True))
    return 0 if receipt['exitcode'] == 0 and receipt['failure'] is None else 2


if __name__ == '__main__':
    raise SystemExit(main())
