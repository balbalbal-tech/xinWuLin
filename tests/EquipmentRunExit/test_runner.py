"""Synthetic exit/record probes only: no resource limit is triggered or weakened."""
import json
import pathlib
import subprocess
import sys
import tempfile
import unittest

RUNNER = pathlib.Path(__file__).with_name('runner.py')


class ExitTests(unittest.TestCase):
    def probe(self, code, record=None, existing=False, raw=None):
        with tempfile.TemporaryDirectory(prefix='equipment-exit-') as directory:
            path = pathlib.Path(directory) / 'disk.json'
            if existing:
                path.write_text('{"exit":0}')
            body = 'import json,pathlib,sys,os,signal; p=pathlib.Path(sys.argv[1]); '
            if raw is not None:
                body += 'p.write_text(' + repr(raw) + '); '
            elif record is not None:
                body += 'p.write_text(' + repr(json.dumps(record)) + '); '
            body += 'os.kill(os.getpid(),signal.SIGTERM)' if code == 'signal' else 'sys.exit(' + str(code) + ')'
            result = subprocess.run([sys.executable, str(RUNNER), '--record', str(path), '--',
                                     sys.executable, '-c', body, str(path)], capture_output=True, text=True)
            return result.returncode

    def test_launch_error(self):
        with tempfile.TemporaryDirectory(prefix='equipment-exit-') as directory:
            result = subprocess.run([sys.executable, str(RUNNER), '--record', str(pathlib.Path(directory) / 'disk.json'), '--',
                                     str(pathlib.Path(directory) / 'missing-command')], capture_output=True, text=True)
            self.assertEqual(result.returncode, 125)
            self.assertNotIn('PASS', result.stdout)

    def test_wrapped_zero_exit(self): self.assertEqual(self.probe(0, {'exit': 256}), 125)
    def test_invalid_signal(self): self.assertEqual(self.probe(0, {'exit': -128}), 125)
    def test_success(self): self.assertEqual(self.probe(0, {'exit': 0}), 0)
    def test_child_exit_seven(self): self.assertEqual(self.probe(7), 7)
    def test_child_signal(self): self.assertEqual(self.probe('signal'), 143)
    def test_hidden_guard_failure(self): self.assertEqual(self.probe(0, {'exit': 7}), 7)
    def test_hidden_signal(self): self.assertEqual(self.probe(0, {'exit': -15}), 143)
    def test_hidden_abort(self): self.assertEqual(self.probe(0, {'exit': 134}), 134)
    def test_disk_stop_child_zero(self): self.assertEqual(self.probe(0, {'exit': 0, 'stopped': 'disk_threshold'}), 124)
    def test_disk_stop_signal(self): self.assertEqual(self.probe(0, {'exit': -15, 'stopped': 'disk_threshold'}), 143)
    def test_preflight_no_child(self): self.assertEqual(self.probe(0, {'stopped': 'preflight'}), 124)
    def test_missing_record(self): self.assertEqual(self.probe(0), 125)
    def test_invalid_json(self): self.assertEqual(self.probe(0, raw='{'), 125)
    def test_missing_exit(self): self.assertEqual(self.probe(0, {}), 125)
    def test_boolean_exit(self): self.assertEqual(self.probe(0, {'exit': False}), 125)
    def test_stale_success(self): self.assertEqual(self.probe(7, existing=True), 125)
    def test_process_failure_not_masked_by_success(self): self.assertEqual(self.probe(7, {'exit': 0}), 7)
    def test_wrong_record_shape(self): self.assertEqual(self.probe(0, []), 125)


if __name__ == '__main__': unittest.main(verbosity=2)
