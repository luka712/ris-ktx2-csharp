#!/usr/bin/env bash
# Downloads the prebuilt native ris_ktx2 library from the ris-ktx2-cpp GitHub releases
# into RisKtx2/runtimes/<rid>/native/.
#
# Usage: scripts/fetch-native.sh [version] [rid...]
#   version  ris-ktx2-cpp release version without the leading "v" (default: <RisKtx2NativeVersion> from RisKtx2/RisKtx2.csproj)
#   rid      one or more of linux-x64 linux-arm64 win-x64 win-arm64 osx-arm64 (default: all of them)
#
# Environment:
#   RIS_KTX2_CPP_REPO  GitHub repository to download from (default: luka712/ris-ktx2-cpp)
#   RIS_KTX2_CPP_TAG   release tag (default: v<version>), e.g. v0.2.0-dev.12 for a pre-release
#   RIS_KTX2_CPP_BASE_URL  download base URL (default: https://github.com/<repo>/releases/download/<tag>), for mirrors
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
CSPROJ="$ROOT/RisKtx2/RisKtx2.csproj"
REPO="${RIS_KTX2_CPP_REPO:-luka712/ris-ktx2-cpp}"

VERSION="${1:-}"
if [[ -z "$VERSION" ]]; then
  VERSION="$(sed -n 's:.*<RisKtx2NativeVersion>\(.*\)</RisKtx2NativeVersion>.*:\1:p' "$CSPROJ" | head -n1)"
fi
[[ $# -gt 0 ]] && shift
RIDS=("$@")
if [[ ${#RIDS[@]} -eq 0 ]]; then
  RIDS=(linux-x64 linux-arm64 win-x64 win-arm64 osx-arm64)
fi
TAG="${RIS_KTX2_CPP_TAG:-v$VERSION}"
BASE_URL="${RIS_KTX2_CPP_BASE_URL:-https://github.com/$REPO/releases/download/$TAG}"

TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

echo "Fetching ris-ktx2-cpp $TAG from $BASE_URL"
curl -fsSL "$BASE_URL/SHA256SUMS.txt" -o "$TMP/SHA256SUMS.txt"

for RID in "${RIDS[@]}"; do
  case "$RID" in
    win-*) ARCHIVE="ris_ktx2-$TAG-$RID.zip" ;;
    *)     ARCHIVE="ris_ktx2-$TAG-$RID.tar.gz" ;;
  esac

  echo "  $RID: $ARCHIVE"
  curl -fsSL "$BASE_URL/$ARCHIVE" -o "$TMP/$ARCHIVE"

  EXPECTED="$(grep -E "[[:space:]]\*?$ARCHIVE\$" "$TMP/SHA256SUMS.txt" | awk '{print $1}' | head -n1)"
  if [[ -z "$EXPECTED" ]]; then
    echo "    no checksum for $ARCHIVE in SHA256SUMS.txt" >&2
    exit 1
  fi
  ACTUAL="$( (sha256sum "$TMP/$ARCHIVE" 2>/dev/null || shasum -a 256 "$TMP/$ARCHIVE") | awk '{print $1}')"
  if [[ "$EXPECTED" != "$ACTUAL" ]]; then
    echo "    checksum mismatch for $ARCHIVE" >&2
    exit 1
  fi

  EXTRACT="$TMP/$RID"
  mkdir -p "$EXTRACT"
  case "$ARCHIVE" in
    *.zip)    unzip -q "$TMP/$ARCHIVE" -d "$EXTRACT" ;;
    *.tar.gz) tar -xzf "$TMP/$ARCHIVE" -C "$EXTRACT" ;;
  esac
  PKG="$EXTRACT/ris_ktx2-$TAG-$RID"
  [[ -d "$PKG" ]] || PKG="$EXTRACT"

  DEST="$ROOT/RisKtx2/runtimes/$RID/native"
  rm -rf "$DEST"
  mkdir -p "$DEST"
  case "$RID" in
    win-*) cp "$PKG/bin/ris_ktx2.dll" "$DEST/" ;;
    osx-*) cp -L "$PKG/lib/libris_ktx2.dylib" "$DEST/" ;;
    *)     cp -L "$PKG/lib/libris_ktx2.so" "$DEST/" ;;
  esac
  if [[ -d "$PKG/share/ris_ktx2" ]]; then
    rm -rf "$ROOT/RisKtx2/runtimes/licenses"
    mkdir -p "$ROOT/RisKtx2/runtimes/licenses"
    cp -R "$PKG/share/ris_ktx2/." "$ROOT/RisKtx2/runtimes/licenses/"
  fi
done

echo "Done: $ROOT/RisKtx2/runtimes"
