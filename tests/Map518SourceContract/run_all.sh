#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
bash tests/Map518SourceContract/run.sh
bash tests/Map518ProductionGates/run.sh
