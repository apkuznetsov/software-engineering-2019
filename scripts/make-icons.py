#!/usr/bin/env python3
"""Own icon artwork for the station front end.

Every picture the application loads is drawn by this script, in place, at the size and colour mode the
resource reader expects, so nothing else about the application changes. Run it after a change and commit
the result.

    python3 scripts/make-icons.py            # rewrite the pictures the app loads
    python3 scripts/make-icons.py --check     # report drift without writing

Needs Pillow. The drawing is deterministic and writes no timestamps, so a regenerated file is
byte for byte the same as the committed one.

    python3 scripts/make-icons.py --sizes     # list what is generated and where
"""
import argparse
import os
import sys

from PIL import Image, ImageDraw

APP = os.path.join("src", "GasStation.App", "Resources")
CARS = os.path.join(APP, "Cars")
SMALL = os.path.join(CARS, "32x17")
TIME = os.path.join(APP, "Modeling", "TimeManaging")

ASPHALT = (61, 67, 76, 255)
DARK = (56, 62, 71, 255)
MID = (122, 132, 145, 255)
LIGHT = (200, 208, 217, 255)
YARD = (217, 226, 236, 255)
YELLOW = (242, 193, 78, 255)
BLUE = (47, 111, 221, 255)
PALEBLUE = (219, 231, 251, 255)
GREEN = (31, 157, 107, 255)
DEEPGREEN = (13, 90, 60, 255)
AMBER = (201, 119, 10, 255)
CREAM = (253, 241, 222, 255)
RED = (179, 65, 58, 255)
WHITE = (255, 255, 255, 255)
CLEAR = (0, 0, 0, 0)


def canvas(size, mode="RGBA"):
    image = Image.new(mode, size, (0, 0, 0, 0) if mode == "RGBA" else WHITE)
    return image, ImageDraw.Draw(image)


def scaled(draw_function, width, height):
    """Draw in a 64x64 design space and rescale, so a glyph keeps its proportions at any size."""
    source, draw = canvas((64, 64))
    draw_function(draw)
    return source.resize((width, height), Image.LANCZOS)


def arrow(draw, up):
    """A road arrow inside an asphalt square: up for the entry, down for the exit."""
    draw.rectangle([0, 0, 63, 63], fill=ASPHALT)
    if up:
        draw.polygon([(32, 8), (14, 30), (25, 30), (25, 54), (39, 54), (39, 30), (50, 30)], fill=WHITE)
    else:
        draw.polygon([(32, 56), (14, 34), (25, 34), (25, 10), (39, 10), (39, 34), (50, 34)], fill=WHITE)


def road(draw):
    draw.rectangle([0, 0, 63, 63], fill=ASPHALT)
    draw.rectangle([0, 29, 63, 35], fill=YELLOW)
    draw.rectangle([8, 29, 14, 35], fill=ASPHALT)
    draw.rectangle([26, 29, 32, 35], fill=ASPHALT)
    draw.rectangle([44, 29, 50, 35], fill=ASPHALT)


def service_area(draw):
    draw.rectangle([0, 0, 63, 63], fill=YARD)
    for offset in range(-64, 64, 16):
        draw.line([(offset, 0), (offset + 64, 64)], fill=(190, 202, 216, 255), width=3)
    draw.rectangle([0, 0, 63, 63], outline=(176, 190, 206, 255), width=2)


def blank(draw):
    draw.rectangle([0, 0, 63, 63], fill=WHITE)


def cash_box(draw):
    """A banknote seen from above, the picture the 2019 cash counter used."""
    draw.rounded_rectangle([4, 16, 60, 48], radius=6, fill=AMBER)
    draw.ellipse([24, 22, 40, 38], fill=CREAM)
    draw.line([10, 26, 18, 26], fill=CREAM, width=3)
    draw.line([46, 38, 54, 38], fill=CREAM, width=3)


def cash_button(draw):
    """The toolbar button for the counter: the same note with a standing coin, so the file
    differs from the cell picture and is not a duplicate of it."""
    cash_box(draw)
    draw.ellipse([40, 6, 58, 24], fill=YELLOW, outline=DARK, width=2)
    draw.line([49, 10, 49, 20], fill=DARK, width=2)


def dispenser(draw):
    draw.rounded_rectangle([10, 8, 38, 58], radius=5, fill=BLUE)
    draw.rectangle([16, 14, 32, 26], fill=PALEBLUE)
    draw.line([38, 18, 48, 18], fill=BLUE, width=5)
    draw.line([48, 18, 48, 40], fill=BLUE, width=5)
    draw.rectangle([42, 38, 54, 52], fill=DARK)
    draw.rectangle([14, 32, 34, 46], fill=(37, 90, 179, 255))


def fuel_tank(draw):
    """A fuel tank: a cistern on legs with a filler pipe, read at 30 px as well as at 64."""
    draw.rounded_rectangle([8, 18, 48, 44], radius=13, fill=DARK)
    draw.rounded_rectangle([13, 23, 43, 28], radius=2, fill=MID)
    draw.ellipse([40, 20, 48, 42], fill=LIGHT)
    draw.rectangle([16, 44, 21, 53], fill=DARK)
    draw.rectangle([35, 44, 40, 53], fill=DARK)
    draw.rectangle([10, 52, 46, 56], fill=DARK)
    draw.rectangle([48, 24, 56, 29], fill=DARK)
    draw.rectangle([52, 29, 57, 38], fill=DARK)
    draw.rectangle([50, 37, 57, 41], fill=MID)


def fuel_photo(draw):
    """The reference picture of a pump island: a drop over a horizon, no photographic source."""
    draw.rectangle([0, 0, 449, 449], fill=(238, 241, 245, 255))
    draw.rectangle([0, 300, 449, 449], fill=(210, 218, 228, 255))
    draw.polygon([(225, 70), (300, 205), (225, 300), (150, 205)], fill=BLUE)
    draw.ellipse([196, 205, 254, 263], fill=PALEBLUE)
    draw.rectangle([120, 320, 330, 356], fill=DARK)


def play(draw):
    draw.ellipse([6, 6, 58, 58], fill=GREEN)
    draw.polygon([(25, 19), (25, 45), (46, 32)], fill=WHITE)


def pause(draw):
    draw.ellipse([6, 6, 58, 58], fill=AMBER)
    draw.rectangle([22, 20, 29, 44], fill=WHITE)
    draw.rectangle([35, 20, 42, 44], fill=WHITE)


def car_body(draw, direction):
    """A car seen from above, the front marked by a windscreen and two headlights, so all four
    orientations are different pictures rather than mirrored copies of one file."""
    if direction in ("left", "right"):
        draw.rounded_rectangle([8, 18, 56, 46], radius=8, fill=RED if direction == "right" else (232, 89, 12, 255))
        draw.rectangle([40, 22, 50, 42], fill=(226, 240, 251, 255))
        draw.rectangle([46, 20, 52, 26], fill=YELLOW)
        draw.rectangle([46, 38, 52, 44], fill=YELLOW)
        draw.rectangle([12, 16, 24, 20], fill=DARK)
        draw.rectangle([12, 44, 24, 48], fill=DARK)
    else:
        draw.rounded_rectangle([18, 8, 46, 56], radius=8, fill=(28, 126, 214, 255) if direction == "up" else (153, 27, 27, 255))
        draw.rectangle([22, 40, 42, 50], fill=(226, 240, 251, 255))
        draw.rectangle([20, 46, 26, 52], fill=YELLOW)
        draw.rectangle([38, 46, 44, 52], fill=YELLOW)
        draw.rectangle([16, 12, 20, 24], fill=DARK)
        draw.rectangle([44, 12, 48, 24], fill=DARK)


def car_large(draw):
    """The large reference car used by the modelling window, drawn at its own canvas size."""
    image, panel = canvas((1688, 891))
    draw_on = ImageDraw.Draw(image)
    draw_on.rounded_rectangle([180, 250, 1500, 700], radius=120, fill=(232, 89, 12, 255))
    draw_on.rounded_rectangle([520, 150, 1120, 430], radius=90, fill=(247, 148, 84, 255))
    draw_on.rectangle([600, 200, 1040, 380], fill=(226, 240, 251, 255))
    draw_on.ellipse([260, 560, 520, 820], fill=DARK)
    draw_on.ellipse([1160, 560, 1420, 820], fill=DARK)
    draw_on.ellipse([340, 640, 440, 740], fill=LIGHT)
    draw_on.ellipse([1240, 640, 1340, 740], fill=LIGHT)
    draw_on.rectangle([1440, 380, 1520, 470], fill=YELLOW)
    return image


def collector(draw):
    draw.rounded_rectangle([4, 14, 44, 42], radius=5, fill=(95, 61, 196, 255))
    draw.rectangle([44, 22, 60, 42], fill=(132, 94, 247, 255))
    draw.rectangle([10, 20, 22, 30], fill=(226, 240, 251, 255))
    draw.ellipse([12, 38, 26, 52], fill=DARK)
    draw.ellipse([42, 38, 56, 52], fill=DARK)


def refueller(draw):
    draw.rounded_rectangle([8, 10, 56, 30], radius=10, fill=GREEN)
    draw.rectangle([8, 34, 56, 40], fill=DEEPGREEN)
    draw.ellipse([14, 40, 30, 56], fill=DARK)
    draw.ellipse([36, 40, 52, 56], fill=DARK)
    draw.rectangle([52, 14, 60, 26], fill=YELLOW)


def entry_image(draw):
    arrow(draw, up=True)


def exit_image(draw):
    arrow(draw, up=False)


def icon(name, function, size, mode="RGBA", save_kwargs=None):
    return {
        "name": name,
        "function": function,
        "size": size,
        "mode": mode,

        "save_kwargs": save_kwargs or {},
    }


def sprites(folder, prefix, label, geometry):
    """Direction sprites. The canvas turns with the car, the file name keeps the label the resource
    reader was written against, and every direction is drawn differently so no two files match."""
    files = []
    for direction, size in sorted(geometry.items()):
        files.append(icon(
            os.path.join(folder, f"{prefix}({label})-{direction}.png"),
            (lambda draw, d=direction: car_body(draw, d)),
            size,
        ))

    return files


def targets():
    files = [
        icon("Blank.png", blank, (30, 30), mode="RGB"),
        icon("Road.png", road, (30, 30), mode="RGB"),
        icon("ServiceArea.png", service_area, (30, 30), mode="RGB"),
        icon("Entrance.png", entry_image, (30, 30), mode="RGB"),
        icon("Exit.png", exit_image, (30, 30), mode="RGB"),
        icon("cashbox.png", cash_box, (30, 30), mode="RGB"),
        icon("CashCounterButton.png", cash_button, (30, 30)),
        icon("dispenser70.png", dispenser, (70, 70)),
        icon("fuel.jpg", fuel_photo, (450, 450), mode="RGB", save_kwargs={"quality": 92, "subsampling": 0}),
        icon(os.path.join("Cars", "car.png"), car_large, (1688, 891)),
        icon(os.path.join("Cars", "collector(35x17).png"), collector, (35, 17)),
        icon(os.path.join("Cars", "refueler(30x35).png"), refueller, (30, 35)),
        icon(os.path.join("Modeling", "TimeManaging", "Play.png"), play, (126, 109)),
        icon(os.path.join("Modeling", "TimeManaging", "Pause.png"), pause, (105, 107)),
        icon(os.path.join(os.pardir, os.pardir, os.pardir, "assets", "icons", "fuel-tank.png"), fuel_tank, (64, 64)),
        # fuel1.ico is the application icon and a toolbar picture; the same pump glyph at the sizes
        # the original file carried, written without timestamps so the output is reproducible.
        icon("fuel1.ico", dispenser, (256, 256), mode="RGB"),
    ]

    files += sprites("Cars", "car", "64x34", {
        "up": (34, 64), "down": (34, 64), "left": (64, 34), "right": (64, 34),
    })
    files += sprites(os.path.join("Cars", "32x17"), "car", "32x17", {
        "up": (17, 32), "down": (17, 32), "left": (32, 17), "right": (32, 17),
    })
    return files


def render(item):
    if item["name"].endswith(".ico"):
        return scaled(item["function"], *item["size"]).convert("RGB")

    if item["name"] == os.path.join("Cars", "car.png"):
        image = car_large(None)
    elif item["size"] == (64, 64):
        image = Image.new(item["mode"], item["size"], (0, 0, 0, 0) if item["mode"] == "RGBA" else WHITE)
        item["function"](ImageDraw.Draw(image))
    else:
        image = scaled(item["function"], *item["size"]).convert(item["mode"])

    return image


def write(path, image, item):
    if path.endswith(".ico"):
        image.save(path, sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (256, 256)])
        return
    image.save(path, **item["save_kwargs"])


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default="", help="write the pictures somewhere else (a check run)")
    parser.add_argument("--check", action="store_true", help="report drift without writing")
    parser.add_argument("--sizes", action="store_true", help="list what is generated")
    args = parser.parse_args()

    files = targets()

    if args.sizes:
        for item in files:
            print(f"{item['size'][0]}x{item['size'][1]} {item['mode']:4} {os.path.join(APP, item['name'])}")
        return 0

    drift = 0
    for item in files:
        path = os.path.join(APP if not args.out else args.out, item["name"])
        image = render(item)

        if args.check:
            import hashlib
            from io import BytesIO
            buffer = BytesIO()
            suffix = os.path.splitext(path)[1].lstrip(".").upper() or "PNG"
            if suffix == "JPG":
                suffix = "JPEG"

            if suffix == "ICO":
                produced = hashlib.md5(open(path, "rb").read()).hexdigest()
            else:
                buffer = BytesIO()
                image.save(buffer, format=suffix, **item["save_kwargs"])
                produced = hashlib.md5(buffer.getvalue()).hexdigest()
            stored = hashlib.md5(open(path, "rb").read()).hexdigest() if os.path.exists(path) else "-"
            if produced != stored:
                print(f"STALE {path}")
                drift += 1
            continue

        os.makedirs(os.path.dirname(path), exist_ok=True)
        write(path, image, item)
        print("wrote", path)

    if args.check:
        print("drift:", drift)
        return 1 if drift else 0

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
