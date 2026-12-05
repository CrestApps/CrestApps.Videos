"""The slides of the Fleet and van stock video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One place at a time", "A lift at one job, parts on a van"),
    ("2", "Untracked, it goes wrong", "Two crews on one lift, a part that isn't there"),
    ("check", "A calendar and a location", "One booking at a time, stock on the van"),
]

HOW = [
    ("1", "The Fleet card", "On vehicles, equipment and tools you own"),
    ("2", "Two ticks", "Book it for visits, It carries stock"),
    ("check", "Counted parts", "A line with a stock item, taken from a place"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A lift can only be at one job")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A Fleet card on your own assets")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
