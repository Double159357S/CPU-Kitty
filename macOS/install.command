#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
CI=1 bash macOS/build.command
osascript - "$PWD/build/CPU Kitty.app" <<'APPLESCRIPT'
on run argv
    set sourceApp to POSIX file (item 1 of argv) as alias
    set destination to choose folder with prompt "选择 CPU Kitty 的安装位置" default location (path to applications folder)
    tell application "Finder"
        if exists file "CPU Kitty.app" of destination then error "该目录已安装 CPU Kitty，请先移走旧版。"
        set installedApp to duplicate sourceApp to destination
        make new alias file at desktop to installedApp
        reveal installedApp
    end tell
end run
APPLESCRIPT
