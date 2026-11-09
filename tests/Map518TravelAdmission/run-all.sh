#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
bash tests/Map518TravelAdmission/run.sh
bash tests/Map518SourceContract/run.sh
bash tests/Map518TravelAdmission/run-client.sh
