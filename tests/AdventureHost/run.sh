#!/usr/bin/env bash
set -euo pipefail
if [ "$#" -ne 5 ]; then
  echo 'usage: run.sh dotnet repository-root verified-maps native-library-directory fresh-report-directory' >&2
  exit 2
fi
sdk="$1"
repository="$2"
maps="$3"
native_directory="$4"
report_directory="$5"
export LD_LIBRARY_PATH="$native_directory${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
"$sdk" "$repository/tests/AdventureHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll" "$repository" "$maps" "$report_directory"
