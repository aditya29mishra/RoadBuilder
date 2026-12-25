#!/bin/sh
# Rebuilds Assets/Art/Smooth/Vehicles4 from code (macOS, swiftc). Usage: tools/art/vehicles4/build.sh [outDir] [sheet.png]
set -e
here=$(cd "$(dirname "$0")" && pwd); root=$(cd "$here/../../.." && pwd)
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT
swiftc -O -o "$tmp/build" "$here"/lib.swift "$here"/wheels.swift "$here"/rider.swift "$here"/cars.swift "$here"/trucks.swift "$here"/riders.swift "$here"/others.swift "$here"/main.swift
"$tmp/build" "${1:-$root/Assets/Art/Smooth/Vehicles4}" "${2:-$tmp/sheet.png}"
