"""Regenerate the multi-resolution Windows icon. Requires Pillow: pip install pillow."""

from pathlib import Path

from PIL import Image, ImageDraw


def create_icon(destination: Path) -> None:
    scale = 4
    image = Image.new("RGBA", (256 * scale, 256 * scale))
    draw = ImageDraw.Draw(image)

    def bounds(values):
        return tuple(round(value * scale) for value in values)

    draw.rounded_rectangle(bounds((4, 4, 252, 252)), radius=54 * scale, fill="#19302D")

    # Same 100 x 70 optical mark as OptikMarkControl and optika-logo.svg.
    def mark_bounds(values):
        return bounds(tuple(20 + value * 2.16 if index % 2 == 0 else 52 + value * 2.16
                            for index, value in enumerate(values)))

    def line(values, width):
        points = mark_bounds(values)
        thickness = round(width * 2.16 * scale)
        draw.line(points, fill="#D0A05F", width=thickness)
        radius = thickness / 2
        for x, y in ((points[0], points[1]), (points[2], points[3])):
            draw.ellipse((x - radius, y - radius, x + radius, y + radius), fill="#D0A05F")

    # Pillow outlines are inset; extend their bounds by half the stroke width.
    for left in (6, 53):
        draw.ellipse(mark_bounds((left - 2, 16, left + 43, 55)),
                     outline="white", width=round(4 * 2.16 * scale))
    line((46, 31, 54, 31), 3.5)
    line((81, 6, 81, 15), 2.5)
    line((76.5, 10.5, 85.5, 10.5), 2.5)

    image = image.resize((256, 256), Image.Resampling.LANCZOS)
    image.save(destination, format="ICO", bitmap_format="bmp",
               sizes=[(size, size) for size in (16, 24, 32, 48, 64, 128, 256)])


if __name__ == "__main__":
    create_icon(Path(__file__).resolve().parents[1] / "OptikOtomasyonu/Assets/optika.ico")
