#!/bin/sh
# Intentional single-line dispatch: the female run needs a separate lead GO.
set -eu
cd "$(dirname "$0")/../.."
exec sh tests/StarterTownClient/launch-male.sh
