"""The slides of the report groups and PDF export video."""
from pathlib import Path

from PIL import Image, ImageDraw

from brand import BORDER, CODE_BACKGROUND, MARGIN, MUTED, PANEL, TEXT, W, bullets, font, slide_base

DOWNLOADS = Path(__file__).resolve().parent / "shots" / "downloads"

WHY = [
    ("1", "Reports pile up", "Nobody remembers which one answers which question"),
    ("2", "A group is a folder", "Service holds Regional, which holds its reports"),
    ("check", "Never an empty folder", "A group shows only with a report you may open"),
]

HOW = [
    ("1", "Reports, Report Groups", "Add, nest and order the groups"),
    ("2", "The Settings tab", "A report picks its group and its menu place"),
    ("check", "The admin menu", "Groups first, then their reports"),
]

USE = [
    ("1", "A team menu", "Service, Sales and Finance, each with its reports"),
    ("2", "A monthly pack", "A PDF for a manager who never opens the site"),
    ("3", "A tidy list", "A group badge on each report, found by search"),
]


def _window(image, box, title):
    x0, y0, x1, y1 = box
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle(box, radius=14, fill=CODE_BACKGROUND, outline=BORDER, width=2)
    draw.rounded_rectangle((x0, y0, x1, y0 + 52), radius=14, fill=PANEL)
    draw.rectangle((x0, y0 + 30, x1, y0 + 52), fill=PANEL)
    for index, color in enumerate([(237, 106, 94), (245, 191, 79), (98, 197, 84)]):
        draw.ellipse((x0 + 22 + index * 26, y0 + 19, x0 + 36 + index * 26, y0 + 33), fill=color)
    draw.text((x0 + 112, y0 + 26), title, font=font(21, "SemiBold"), fill=MUTED, anchor="lm")
    return draw


def _find(extension):
    files = sorted(DOWNLOADS.glob(f"*{extension}"))
    if not files:
        raise SystemExit(f"No downloaded {extension} file in {DOWNLOADS}")
    return files[0]


def _pdf_slide(image):
    import fitz

    path = _find(".pdf")
    document = fitz.open(path)
    page = document[0]
    box_height = 1020 - 240
    zoom = box_height / page.rect.height * 2
    pixmap = page.get_pixmap(matrix=fitz.Matrix(zoom, zoom))
    page_image = Image.frombytes("RGB", (pixmap.width, pixmap.height), pixmap.samples)
    page_image = page_image.resize((int(page_image.width / 2), int(page_image.height / 2)))
    x = (W - page_image.width) // 2
    ImageDraw.Draw(image).rounded_rectangle((x - 6, 234, x + page_image.width + 6, 1026), radius=8, fill=BORDER)
    image.paste(page_image, (x, 240))


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Find a report without searching")
        bullets(image, WHY, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three places")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id == "file-1":
        image = slide_base(chapter_title, label, "The PDF")
        _pdf_slide(image)
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
