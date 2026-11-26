#!/bin/bash
# Retakes all README screenshots with the current (renamed) UI.
set -u

export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_ROOT=/tmp/my-project/.dotnet
export ASPNETCORE_ENVIRONMENT=Development
export Database__UseSqliteDemoMode=true

BASE=http://127.0.0.1:5099
SHOTS="$(cd "$(dirname "$0")/.." && pwd)/docs/screenshots"
mkdir -p "$SHOTS"
cd /home/z/my-project/CampusFind/CampusFind.Web
rm -f CampusFindDemo.db CampusFindDemo.db-shm CampusFindDemo.db-wal

"$DOTNET_ROOT/dotnet" run --no-launch-profile --urls "$BASE" > /tmp/cf-app.log 2>&1 &
APP_PID=$!
for i in $(seq 1 60); do curl -s -o /dev/null "$BASE/" && break; sleep 1; done

agent-browser cookies clear > /dev/null 2>&1
agent-browser set viewport 1440 900 > /dev/null

shot() { # shot <name> <url> [wait-ms]
  agent-browser open "$BASE$2" > /dev/null
  agent-browser wait --load networkidle > /dev/null
  agent-browser wait "${3:-700}" > /dev/null
  agent-browser screenshot "$SHOTS/$1.png" > /dev/null
  echo "shot $1"
}

login() { # login <email> <password>
  agent-browser cookies clear > /dev/null 2>&1
  agent-browser open "$BASE/Account/Login" > /dev/null
  agent-browser wait --load networkidle > /dev/null
  agent-browser find label "رایانامه" fill "$1" > /dev/null 2>&1
  agent-browser find label "رمز عبور" fill "$2" > /dev/null 2>&1
  agent-browser find role button click --name "ورود" > /dev/null 2>&1
  agent-browser wait --load networkidle > /dev/null
  agent-browser wait 500 > /dev/null
}

# Anonymous pages
shot home "/"
shot browse "/Items/Browse"
shot login "/Account/Login"
shot register "/Account/Register"
shot item-details "/Items/Details/2"

# Student pages (david owns several items and claims)
login "david@campusfind.local" "Student@12345"
shot dashboard "/Dashboard"
shot report-item "/Items/Create"
shot my-reports "/Items/MyReports"
shot my-claims "/Claims/MyClaims"
shot notifications "/Notifications"
shot claim-form "/Claims/Create?itemId=9" 900

# Admin pages
login "admin@campusfind.local" "Admin@12345"
shot admin-dashboard "/Admin/Dashboard" 1200
shot admin-items "/Admin/Items"
shot admin-categories "/Admin/Categories"
shot admin-users "/Admin/Users"
shot admin-claims "/Admin/Claims"
shot admin-claim-details "/Admin/Claims/Details/3"

kill "$APP_PID" 2>/dev/null; wait "$APP_PID" 2>/dev/null
echo "DONE: $SHOTS"
ls "$SHOTS" | wc -l