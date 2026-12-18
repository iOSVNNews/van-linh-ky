#!/usr/bin/env bash
# GameCI v5 reuses an existing Editor, otherwise it calls the removed Hub 3 CLI.
set -euo pipefail

version="$(awk '/^m_EditorVersion: / {print $2}' unity_project/ProjectSettings/ProjectVersion.txt | tr -d '\r')"
[[ "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+[abfp][0-9]+$ ]] || {
  echo "::error::Invalid Unity Editor version: $version"
  exit 1
}

editors=/Applications/Unity/Hub/Editor
editor="$editors/$version"
binary="$editor/Unity.app/Contents/MacOS/Unity"
ios="$editor/PlaybackEngines/iOSSupport"
if [[ -x "$binary" && -d "$ios" ]]; then
  echo "Unity $version with iOS support is already installed."
  exit 0
fi

# SHA-256 values from Unity's CLI 1.4.0 release manifest.
case "$(uname -m)" in
  x86_64) arch=x86_64; platform=x64; sha=1f8f63e870dc40b602481a6bf90473efa4c739ddfaea0e6c6d63a39c34cbc20f ;;
  arm64)  arch=arm64; platform=arm64; sha=020ff1048dd150027e01fec970520474d03289fd10b6c916124f0caaa5b70e80 ;;
  *) echo "::error::Unsupported macOS architecture"; exit 1 ;;
esac
cli="$RUNNER_TEMP/unity"
curl -fsSL --retry 3 "https://public-cdn.cloud.unity3d.com/hub/prod/cli/1.4.0/unity-darwin-$platform" -o "$cli"
printf '%s  %s\n' "$sha" "$cli" | shasum -a 256 -c -
chmod +x "$cli"

mkdir -p "$editors"
"$cli" install-path --set "$editors" --non-interactive
if [[ -x "$binary" ]]; then
  "$cli" install-modules --editor-version "$version" --module ios --non-interactive
else
  "$cli" install "$version" --architecture "$arch" --module ios --non-interactive
fi
[[ -x "$binary" && -d "$ios" ]] || {
  echo "::error::Expected Unity $version and iOS Build Support under $editor"
  exit 1
}
echo "Verified Unity $version ($arch) and iOS Build Support."
