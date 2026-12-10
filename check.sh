#!/bin/sh
set -eu
test -s presets.txt
grep -q . presets.txt
# u375-ece2
