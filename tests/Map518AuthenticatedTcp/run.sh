#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
stage=$(mktemp -d /workspace/scratch/82170c2f696a/map518-auth-tcp.XXXXXX)
trap 'rm -rf -- "$stage"' EXIT
bash tests/Map518StartupContract/run.sh "$stage/client-identity.json"
bash tests/Map518ConfiguredHostClosure/run.sh "$PWD" "$stage"
