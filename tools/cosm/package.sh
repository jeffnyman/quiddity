#!/usr/bin/env bash
# Builds Cosm, Quiddity's IDE, for one platform, as each system installs an application:
#
#   win-*    cosm-<version>-setup.exe, an installer made with Inno Setup 6 (tools/cosm/cosm.iss),
#            which installs Cosm for the user, with no administrator's rights
#   osx-*    cosm-<version>-<runtime-id>.dmg, a disk image holding Cosm.app and a link to
#            Applications; the app and the image are signed with a Developer ID when
#            QUIDDITY_SIGN_IDENTITY names one, and the app otherwise for no one ("ad
#            hoc"): see tools/macos-sign.sh
#   linux-*  cosm_<version>_<arch>.deb, for Debian, Ubuntu and the distributions made from
#            them, which apt installs with what Cosm needs (WebKitGTK, GTK and GStreamer);
#            and cosm-<version>-<runtime-id>.tar.gz, the same program for any other, with a
#            README of what to install
#
# Cosm is compiled ahead of time (NativeAOT) for the platform this runs on, and carries
# Inform's built-in resources (Internal) with every kit already compiled, which it takes
# from a package that tools/package.sh has made, so run that first:
#   tools/cosm/package.sh <runtime-id> <version> <out-dir> <compiled-Internal-dir>
# for example: tools/cosm/package.sh linux-x64 0.7.0 dist dist/quiddity-0.7.0-linux-x64/Internal
#
# Windows needs Inno Setup 6 (choco install innosetup, or winget install JRSoftware.InnoSetup);
# Linux, dpkg-deb and dpkg-shlibdeps (dpkg-dev); macOS, Xcode's command line tools.
set -euo pipefail
rid=$1; version=$2; out=$3; internal=$4
root=$(cd "$(dirname "$0")/../.." && pwd)
mkdir -p "$out"
out=$(cd "$out" && pwd)
internal=$(cd "$internal" && pwd)
if ! find "$internal" -name '*.interb' | grep -q .; then
  echo "package.sh: $internal holds no compiled kits: run tools/package.sh first" >&2; exit 1
fi

work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
app=$work/cosm-$version-$rid
dotnet publish "$root/src/Quiddity.Cosm" -c Release -r "$rid" -p:PublishAot=true \
  -p:Version="$version" -o "$app"
# Only what Cosm reads: not symbols, and Internal with its kits compiled
rm -rf "$app"/*.pdb "$app"/*.dbg "$app"/*.dSYM "$app/Internal"
cp -Rp "$internal" "$app/Internal"
cp "$root/LICENSE" "$root/NOTICE" "$root/CHANGES-FROM-UPSTREAM.md" "$app/"
case "$rid" in linux-*) "$root/tools/inform6-libraries/capitals.sh" "$app/Inform6Libraries" ;; esac
for book in inform-guide dm4-remix; do
  [ -f "$app/Inform6Documentation/$book/index.html" ] || { echo "package.sh: no $book in Inform6Documentation" >&2; exit 1; }
done
"$app/cosm" --version
# The kits must stay compiled, as they are kept with their times: if a build compiled one
# again, it would try to write where Cosm is installed, which can be read-only. So build a
# project with this Internal, with the quiddity-inbuild beside the one it was taken from
scratch=$work/check
mkdir -p "$scratch"
inbuild=$internal/../quiddity-inbuild
"$inbuild" -create "$scratch/Kits.inform" > /dev/null
"$inbuild" -internal "$app/Internal" -build -project "$scratch/Kits.inform" > "$scratch/build.log" 2>&1 || {
  cat "$scratch/build.log"; echo "package.sh: could not build a project with Cosm's resources" >&2; exit 1; }
if grep -q -- -build-kit "$scratch/build.log"; then
  echo "package.sh: Cosm's kits were compiled again" >&2; exit 1
fi
rm -rf "$scratch"

case "$rid" in
  win-*)
    iscc=$(command -v ISCC.exe || command -v iscc || true)
    for candidate in "${LOCALAPPDATA:-}/Programs/Inno Setup 6/ISCC.exe" \
        "/c/Program Files (x86)/Inno Setup 6/ISCC.exe" "/c/Program Files/Inno Setup 6/ISCC.exe"; do
      if [ -z "$iscc" ] && [ -f "$candidate" ]; then iscc=$candidate; fi
    done
    if [ -z "$iscc" ]; then echo "package.sh: Inno Setup 6 is not installed" >&2; exit 1; fi
    # Four numbers for the installer's file version: 0.7.0 is 0.7.0.0, 0.0.0-dev.abc 0.0.0.0
    numbers=${version%%-*}; numbers=${numbers%%+*}
    # (Git Bash would take ISCC's /D switches for paths and change them.)
    MSYS2_ARG_CONV_EXCL="*" "$iscc" -Q "/DAppVersion=$version" "/DFileVersion=$numbers.0" \
      "/DSourceDir=$(cygpath -w "$app")" "/DOutputDir=$(cygpath -w "$out")" \
      "$(cygpath -w "$root/tools/cosm/cosm.iss")"
    ls -l "$out/cosm-$version-setup.exe"
    ;;

  osx-*)
    bundle=$work/Cosm.app
    mkdir -p "$bundle/Contents/MacOS" "$bundle/Contents/Resources"
    # The program and its libraries in Contents/MacOS, which may hold only code for the app
    # to be signed; everything else it reads in Contents/Resources, where it looks for them
    # (Quiddity.Cosm/Installed.cs)
    for item in "$app"/* "$app"/.[!.]*; do
      [ -e "$item" ] || continue
      if [ -f "$item" ] && file -b "$item" | grep -q Mach-O; then cp -p "$item" "$bundle/Contents/MacOS/"
      else cp -Rp "$item" "$bundle/Contents/Resources/"; fi
    done
    ls "$bundle/Contents/MacOS"
    sed "s/@VERSION@/$version/g" "$root/tools/cosm/Info.plist" > "$bundle/Contents/Info.plist"
    printf 'APPL????' > "$bundle/Contents/PkgInfo"
    plutil -lint "$bundle/Contents/Info.plist"
    icons=$work/cosm.iconset
    mkdir -p "$icons"
    for size in 16 32 128 256 512; do
      sips -z $size $size "$root/assets/quiddity-icon.png" --out "$icons/icon_${size}x${size}.png" > /dev/null
      sips -z $((size * 2)) $((size * 2)) "$root/assets/quiddity-icon.png" --out "$icons/icon_${size}x${size}@2x.png" > /dev/null
    done
    iconutil -c icns "$icons" -o "$bundle/Contents/Resources/cosm.icns"
    # What is in the app is signed before the app itself, whose signature covers it
    for code in "$bundle"/Contents/MacOS/*; do
      if [ "$(basename "$code")" != cosm ]; then "$root/tools/macos-sign.sh" "$code"; fi
    done
    "$root/tools/macos-sign.sh" "$bundle"
    codesign --verify --strict --verbose=2 "$bundle"
    "$bundle/Contents/MacOS/cosm" --version
    staging=$work/dmg
    mkdir -p "$staging"
    cp -Rp "$bundle" "$staging/"
    ln -s /Applications "$staging/Applications"
    image=$out/cosm-$version-$rid.dmg
    rm -f "$image"
    hdiutil create -quiet -volname Cosm -srcfolder "$staging" -format UDZO "$image"
    if [ -n "${QUIDDITY_SIGN_IDENTITY:-}" ]; then "$root/tools/macos-sign.sh" "$image"; fi
    ls -l "$image"
    ;;

  linux-*)
    arch=$(dpkg --print-architecture)
    # The package is put together where files keep the permissions they are given
    deb=$work/deb
    install -d "$deb/usr/lib" "$deb/usr/bin"
    cp -Rp "$app" "$deb/usr/lib/cosm"
    printf '#!/bin/sh\nexec /usr/lib/cosm/cosm "$@"\n' > "$deb/usr/bin/cosm"
    chmod 755 "$deb/usr/bin/cosm"
    install -Dm644 "$root/tools/cosm/cosm.desktop" "$deb/usr/share/applications/cosm.desktop"
    install -Dm644 "$root/assets/quiddity-icon.png" "$deb/usr/share/pixmaps/cosm.png"
    install -Dm644 "$root/LICENSE" "$deb/usr/share/doc/cosm/copyright"
    find "$deb/usr" -type d -exec chmod 755 {} +
    find "$deb/usr/lib/cosm" "$deb/usr/share" -type f -exec chmod 644 {} +
    chmod 755 "$deb/usr/lib/cosm/cosm"
    # What the program and its libraries are linked against, dpkg-shlibdeps finds; what
    # they load as they run (WebKitGTK, GTK, X11, GStreamer's plugins), it cannot
    mkdir -p "$work/shlibs/debian"
    printf 'Source: cosm\n' > "$work/shlibs/debian/control"
    shlibs=$(cd "$work/shlibs" && dpkg-shlibdeps -O $(find "$deb/usr/lib/cosm" -type f \( -name cosm -o -name '*.so' \)) 2>/dev/null |
      sed -n 's/^shlibs:Depends=//p')
    mkdir -m 755 "$deb/DEBIAN"
    cat > "$deb/DEBIAN/control" <<EOF
Package: cosm
Version: $version
Architecture: $arch
Maintainer: ${DEBFULLNAME:-Quiddity} <${DEBEMAIL:-maintainer@example.invalid}>
Installed-Size: $(du -sk "$deb/usr" | cut -f1)
Depends: ${shlibs:+$shlibs, }libwebkit2gtk-4.1-0 | libwebkit2gtk-4.0-37, libgtk-3-0t64 | libgtk-3-0, libx11-6, libice6, libsm6, libfontconfig1, gstreamer1.0-plugins-good, gstreamer1.0-plugins-bad, gstreamer1.0-libav
Recommends: gstreamer1.0-pulseaudio
Section: devel
Priority: optional
Homepage: https://github.com/jeffnyman/quiddity
Description: IDE for Inform 7 interactive fiction
 Cosm is Quiddity's IDE for Inform 7: it edits a story's source text, builds
 and releases it, shows its Index and Inform's manuals, plays it, and keeps
 its Skein, Transcript and tests.
EOF
    chmod 644 "$deb/DEBIAN/control"
    dpkg-deb --build --root-owner-group "$deb" "$out/cosm_${version}_${arch}.deb"

    name=cosm-$version-$rid
    cp "$root/tools/cosm/cosm.desktop" "$app/"
    sed -i 's|^Exec=cosm|Exec=/path/to/cosm|' "$app/cosm.desktop"
    cp "$root/assets/quiddity-icon.png" "$app/cosm.png"
    cp "$root/tools/cosm/README-linux.txt" "$app/README.txt"
    tar -C "$work" --owner=0 --group=0 -czf "$out/$name.tar.gz" "$name"
    ls -l "$out/cosm_${version}_${arch}.deb" "$out/$name.tar.gz"
    ;;

  *) echo "package.sh: no package for $rid" >&2; exit 1 ;;
esac
