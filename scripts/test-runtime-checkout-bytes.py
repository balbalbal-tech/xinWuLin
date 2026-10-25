#!/usr/bin/env python3
"""Bounded Git checkout regression, only temporary repos; no build/game tests."""
import importlib.util
import os
from pathlib import Path
import subprocess
import tempfile

spec = importlib.util.spec_from_file_location('verifier', Path(__file__).with_name('verify-runtime-checkout-bytes.py'))
verifier = importlib.util.module_from_spec(spec)
spec.loader.exec_module(verifier)


def main():
    with tempfile.TemporaryDirectory(prefix='jx-checkout-test-') as directory:
        root = Path(directory)
        env = dict(os.environ, GIT_CONFIG_NOSYSTEM='1', GIT_CONFIG_GLOBAL=os.devnull,
                   GIT_ATTR_NOSYSTEM='1', GIT_CONFIG_COUNT='1',
                   GIT_CONFIG_KEY_0='core.attributesFile', GIT_CONFIG_VALUE_0=os.devnull, GIT_AUTHOR_NAME='Checkout test',
                   GIT_AUTHOR_EMAIL='test@example.invalid', GIT_COMMITTER_NAME='Checkout test',
                   GIT_COMMITTER_EMAIL='test@example.invalid')
        def git(*args):
            return subprocess.run(['git', '-C', str(root), '-c', 'core.attributesFile='+os.devnull,
                                   *args], env=env, check=True, capture_output=True).stdout
        # Verifier subprocesses share isolation without changing any persisted config.
        old_env = os.environ.copy()
        os.environ.update(env)
        try:
            git('init', '-q')
            (root/'.git/info/attributes').write_text('')
            data = {'config/future/shard.json': b'{\n "x": 1\n}\n',
                    'config/original-crlf.txt': b'a\r\nb\r\n',
                    'config/packed.bin': b'\0\r\n\xff\n',
                    'shared/Resources/new.json': b'{}\n',
                    'server-business/Online/Feature/Resources/nested/new.json': b'[]\n'}
            for name, raw in data.items():
                p=root/name;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(raw)
            git('-c','core.autocrlf=false','add','.')
            git('commit','-qm','raw fixture')
            for name in data:(root/name).unlink()
            git('-c','core.autocrlf=true','checkout-index','-a','-f')
            assert (root/'config/future/shard.json').read_bytes()!=data['config/future/shard.json']
            assert not verifier.verify(root)['passed']
            # Actual shipping attributes, not duplicated patterns.
            attrs=Path(__file__).resolve().parents[1]/'.gitattributes'
            (root/'.gitattributes').write_bytes(attrs.read_bytes())
            git('-c','core.autocrlf=false','add','.gitattributes')
            git('commit','-qm','preserve resource bytes')
            # Updating attributes alone must not be assumed to repair old worktree bytes.
            assert not verifier.verify(root)['passed']
            for name in data:(root/name).unlink()
            git('-c','core.autocrlf=true','checkout-index','-a','-f')
            assert all((root/name).read_bytes()==raw for name,raw in data.items())
            assert verifier.verify(root)['passed']
            p=root/'config/future/shard.json';p.write_bytes(b'{"meaningfulEdit":true}\n')
            before=p.read_bytes()
            assert not verifier.verify(root)['passed']
            assert p.read_bytes()==before
            p.unlink()
            assert not verifier.verify(root)['passed']
            print('PASS: conversion reproduced; LF/CRLF/binary preserved; stale, edited and missing files detected; edits untouched')
        finally:
            os.environ.clear();os.environ.update(old_env)


if __name__=='__main__':
    main()
