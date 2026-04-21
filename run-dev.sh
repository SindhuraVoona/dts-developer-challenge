#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")" && pwd)"

# Start API
pushd "$ROOT_DIR/DtsDeveloperChallenge.API" >/dev/null
ASPNETCORE_URLS="http://localhost:5077" dotnet run >/tmp/dts-api.log 2>&1 &
API_PID=$!
popd >/dev/null

# Start UI
pushd "$ROOT_DIR/DtsDeveloperChallenge.UI" >/dev/null
python3 -m http.server 5500 >/tmp/dts-ui.log 2>&1 &
UI_PID=$!
popd >/dev/null

trap 'kill $API_PID $UI_PID' EXIT

printf "API running on http://localhost:5077\n"
printf "UI running on  http://localhost:5500\n"

wait
