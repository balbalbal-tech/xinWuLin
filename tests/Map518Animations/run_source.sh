#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
export PYTHONPATH=/workspace/scratch/82170c2f696a/map-bundle-python-20261108
python3 tests/Map518Animations/convert.py
python3 tests/Map518Animations/test_stream.py
