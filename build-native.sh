#!/bin/sh
# Builds the native SDKs that the .NET package wraps into `native/` (git-ignored).
# `./build-native.sh apple` or `android` builds one of them. Android needs its SDK.
# To try a change before its release, give full paths: IOS_SDK=… ANDROID_SDK=… ./build-native.sh
set -eu
cd "$(dirname "$0")"
out="$PWD/native"

ios_version=0.1.0
android_version=0.1.0

# Downloads a release of a repository and prints its folder.
release() {
  mkdir -p "$out/src"
  curl -fsSL "https://github.com/heyolak/$1/archive/refs/tags/$2.tar.gz" -o "$out/src/$1.tar.gz"
  tar -xzf "$out/src/$1.tar.gz" -C "$out/src"
  echo "$out/src/$1-$2"
}

apple() {
  sdk=${IOS_SDK:-$(release ios-sdk "$ios_version")}
  build="$out/build"
  rm -rf "$out/Heyolak.xcframework" "$build"
  set --
  for platform in "iOS" "iOS Simulator" "tvOS" "tvOS Simulator"; do
    (cd "$sdk" && HEYOLAK_FRAMEWORK=1 xcodebuild build -quiet -scheme Heyolak -configuration Release \
      -destination "generic/platform=$platform" -derivedDataPath "$build" \
      CODE_SIGNING_ALLOWED=NO SKIP_INSTALL=NO)
    case $platform in
      "iOS") products=Release-iphoneos ;;
      "iOS Simulator") products=Release-iphonesimulator ;;
      "tvOS") products=Release-appletvos ;;
      "tvOS Simulator") products=Release-appletvsimulator ;;
    esac
    framework="$build/Build/Products/$products/PackageFrameworks/Heyolak.framework"
    cp "$sdk/Sources/Heyolak/Resources/PrivacyInfo.xcprivacy" "$framework/"
    set -- "$@" -framework "$framework"
  done
  xcodebuild -create-xcframework "$@" -output "$out/Heyolak.xcframework"
  rm -rf "$build"
}

android() {
  sdk=${ANDROID_SDK:-$(release android-sdk "$android_version")}
  mkdir -p "$out"
  (cd "$sdk" && ./gradlew :heyolak:assembleRelease)
  cp "$sdk/heyolak/build/outputs/aar/heyolak-release.aar" "$out/heyolak.aar"
}

case "${1:-all}" in
  apple) apple ;;
  android) android ;;
  all) apple; android ;;
  *) echo "usage: $0 [apple|android]" >&2; exit 1 ;;
esac
