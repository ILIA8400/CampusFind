#!/bin/bash
# Starts CampusFind (SQLite demo mode) and runs the acceptance smoke suite
# against it. Designed to run entirely within one shell session: the app is
# stopped again before the script exits.
set -u

export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_ROOT=/tmp/my-project/.dotnet
export ASPNETCORE_ENVIRONMENT=Development
export Database__UseSqliteDemoMode=true

PORT="${CF_PORT:-5099}"
BASE="http://127.0.0.1:$PORT"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
WEB="$ROOT/CampusFind.Web"
LOG=/tmp/cf-app.log

cd "$WEB"
rm -f CampusFindDemo.db

echo "Starting app on $BASE ..."
"$DOTNET_ROOT/dotnet" run --no-launch-profile --urls "$BASE" > "$LOG" 2>&1 &
APP_PID=$!

# Wait for readiness (max ~60s).
for i in $(seq 1 60); do
    if curl -s -o /dev/null "$BASE/"; then
        echo "App is ready (pid $APP_PID)."
        break
    fi
    if ! kill -0 "$APP_PID" 2>/dev/null; then
        echo "App process died. Log tail:"
        tail -30 "$LOG"
        exit 1
    fi
    sleep 1
done

if ! curl -s -o /dev/null "$BASE/"; then
    echo "App did not become ready in time. Log tail:"
    tail -30 "$LOG"
    kill "$APP_PID" 2>/dev/null
    exit 1
fi

CF_BASE="$BASE" bash "$ROOT/scripts/smoke-test.sh"
RESULT=$?

kill "$APP_PID" 2>/dev/null
wait "$APP_PID" 2>/dev/null
echo "App stopped."
exit $RESULT
