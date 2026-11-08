#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
stage=$(mktemp -d /workspace/scratch/82170c2f696a/map518-travel-client.XXXXXX)
rmdir "$stage"
trap 'rm -rf -- "$stage"' EXIT
python3 tests/Map518CompatibleMount/prepare.py --stage "$stage" --source /workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source
cp tests/Map518TravelAdmission/Probe.cs "$stage/Probe.cs"
bash tests/Map518ClientMountAdmission/run.sh "$stage"
