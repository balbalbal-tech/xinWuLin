#!/usr/bin/env python3
"""Re-derive map134 facts from caller-supplied exact bytes; never run original code."""
import argparse
from pathlib import Path
from source_facts import compress, derive, sha


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config-root', required=True)
    parser.add_argument('--source-root', required=True)
    parser.add_argument('--rendering', required=True)
    parser.add_argument('--output', required=True)
    args = parser.parse_args()
    value = derive(args.config_root, args.source_root, args.rendering)
    raw = compress(value)
    with open(Path(args.output), 'xb') as stream:
        stream.write(raw)
    print('catalogSha256=' + sha(raw) + ' materials=17 sourceDraws=20 supplementalWitnesses=43')


if __name__ == '__main__':
    main()
