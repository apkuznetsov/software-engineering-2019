#!/usr/bin/env python3
"""Own icon artwork for the station front end.

The 2019 project took its pictograms from an icon site, and that licence is not ours to
redistribute. The files this script writes replace those pictures one by one, and only for
the ones the application actually loads: run it after a change and commit the result.

    python3 scripts/make-icons.py

Needs Pillow. The drawing is deterministic, so a regenerated file is byte for byte the same.
"""
import argparse
import os

from PIL import Image, ImageDraw

BASE = 64

DARK = (56, 62, 71, 255)
MID = (122, 132, 145, 255)
LIGHT = (200, 208, 217, 255)


def fuel_tank(size=BASE):
    """A fuel tank: a cistern on legs with a filler pipe, read at 30 px as well as at 64."""
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    s = size / float(BASE)

    # the cistern
    draw.rounded_rectangle([8 * s, 18 * s, 48 * s, 44 * s], radius=13 * s, fill=DARK)
    # the band that catches the light
    draw.rounded_rectangle([13 * s, 23 * s, 43 * s, 28 * s], radius=2 * s, fill=MID)
    # the end cap
    draw.ellipse([40 * s, 20 * s, 48 * s, 42 * s], fill=LIGHT)
    # legs and the ground beam
    draw.rectangle([16 * s, 44 * s, 21 * s, 53 * s], fill=DARK)
    draw.rectangle([35 * s, 44 * s, 40 * s, 53 * s], fill=DARK)
    draw.rectangle([10 * s, 52 * s, 46 * s, 56 * s], fill=DARK)
    # the filler pipe and its cap
    draw.rectangle([48 * s, 24 * s, 56 * s, 29 * s], fill=DARK)
    draw.rectangle([52 * s, 29 * s, 57 * s, 38 * s], fill=DARK)
    draw.rectangle([50 * s, 37 * s, 57 * s, 41 * s], fill=MID)

    return image


ICONS = {
    "fuel-tank.png": fuel_tank,
}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default=os.path.join("assets", "icons"))
    args = parser.parse_args()

    os.makedirs(args.out, exist_ok=True)
    for name, draw in sorted(ICONS.items()):
        path = os.path.join(args.out, name)
        draw().save(path)
        print("wrote", path)

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
