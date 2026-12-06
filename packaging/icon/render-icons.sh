#!/usr/bin/env bash
# Renders the BytePC icon to every file the game and its packages use. bytepc.svg is the icon; bytepc-small.svg
# is a simpler version for 16 to 48 px, where the full picture turns to mush. Needs rsvg-convert and Pillow.
# Run it after editing an SVG and commit the results.
set -euo pipefail
cd "$(dirname "$0")"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
for size in 16 24 32 48 64 128 256 512 1024; do
  src=bytepc.svg
  [[ $size -le 48 ]] && src=bytepc-small.svg
  rsvg-convert -w $size -h $size "$src" -o "$work/$size.png"
done
for size in 16 32 48 64 128 256 512; do cp "$work/$size.png" "../linux/icons/bytepc-$size.png"; done
cp "$work/256.png" ../../Assets/Icons/bytepc.png
python3 - "$work" <<'PY'
import sys
from PIL import Image
w = sys.argv[1]
big = Image.open(f"{w}/256.png")
big.save("../../Assets/Icons/bytepc.ico", sizes=[(s, s) for s in (16, 24, 32, 48, 64, 256)],
         append_images=[Image.open(f"{w}/{s}.png") for s in (16, 24, 32, 48, 64)])
Image.open(f"{w}/1024.png").save("../../Assets/Icons/bytepc.icns",
         append_images=[Image.open(f"{w}/{s}.png") for s in (16, 32, 64, 128, 256, 512)])
PY
echo "Rendered the Linux icons, bytepc.png, bytepc.ico and bytepc.icns"
