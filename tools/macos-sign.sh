#!/usr/bin/env bash
# Signs macOS code (programs, libraries, an app bundle or a disk image) for
# tools/package.sh and tools/cosm/package.sh:
#   tools/macos-sign.sh <file-or-bundle>...
# With QUIDDITY_SIGN_IDENTITY set (a Developer ID Application certificate's name or
# SHA-1 hash, in a keychain the user can reach), each is signed with it, with the
# hardened runtime and a secure timestamp, as Apple's notary service requires; a disk
# image is signed with the identity alone. Without it, each is signed for no one ("ad
# hoc"), which is all an Apple silicon Mac needs to run code built on it, but which
# macOS holds back when downloaded.
set -euo pipefail
for item in "$@"; do
  if [ -z "${QUIDDITY_SIGN_IDENTITY:-}" ]; then
    codesign --force --sign - "$item"
  else
    case "$item" in
      *.dmg) codesign --force --timestamp --sign "$QUIDDITY_SIGN_IDENTITY" "$item" ;;
      *) codesign --force --options runtime --timestamp --sign "$QUIDDITY_SIGN_IDENTITY" "$item" ;;
    esac
  fi
done
