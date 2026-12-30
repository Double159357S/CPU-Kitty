#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
if [[ "$(uname -s)" != Darwin ]]; then
    echo "请在 Mac 上运行此脚本。"
    exit 1
fi
if ! xcrun --find swiftc >/dev/null 2>&1; then
    echo "请先运行 xcode-select --install 安装 Apple 命令行工具。"
    exit 1
fi
mkdir -p build
stage="$(mktemp -d "$PWD/build/kitty.XXXXXX")"
app="$stage/CPU Kitty.app"
mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources"
cp macOS/Info.plist "$app/Contents/"
plutil -lint "$app/Contents/Info.plist"
cp kitty.png cooling.png tools.png sip.png walk.png "$app/Contents/Resources/"
icons="$stage/Kitty.iconset"
mkdir "$icons"
for size in 16 32 128 256 512; do
    sips -z "$size" "$size" installer/icon.png --out "$icons/icon_${size}x${size}.png" >/dev/null
    sips -z "$((size*2))" "$((size*2))" installer/icon.png --out "$icons/icon_${size}x${size}@2x.png" >/dev/null
done
iconutil -c icns "$icons" -o "$app/Contents/Resources/Kitty.icns"
xcrun swiftc -swift-version 5 macOS/{Behavior,Checks}.swift -o "$stage/checks"
"$stage/checks"
sdk="$(xcrun --sdk macosx --show-sdk-path)"
for arch in arm64 x86_64; do
    xcrun swiftc -swift-version 5 -O -sdk "$sdk" -target "$arch-apple-macosx12.0" \
        macOS/{Behavior,CatView,Sensors,Weather,main}.swift \
        -framework AppKit -framework IOKit -framework Network -o "$stage/$arch"
done
exe="$app/Contents/MacOS/CPU Kitty"
xcrun lipo -create "$stage/arm64" "$stage/x86_64" -output "$exe"
xcrun lipo -verify_arch arm64 x86_64 "$exe"
codesign --force --sign - "$app"
codesign --verify --strict "$app"
ditto -c -k --keepParent "$app" "$stage/CPU-Kitty-macOS.zip"
ditto "$app" "build/CPU Kitty.app"
mv "$stage/CPU-Kitty-macOS.zip" build/
echo "已生成 build/CPU Kitty.app 和 build/CPU-Kitty-macOS.zip"
if [[ -z "${CI:-}" ]]; then open -R "$PWD/build/CPU Kitty.app"; fi
