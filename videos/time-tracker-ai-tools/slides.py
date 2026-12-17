"""The slides of the Time Tracker AI Tools video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A page for every answer", "My Time for the clock, a report for the hours"),
    ("2", "Corrections take steps", "Find the entry, open it, change it, say why"),
    ("check", "One sentence in a chat", "Same reasons and history as the pages"),
]

HOW = [
    ("1", "A category of tools", "Ticked on an AI profile, under Tools"),
    ("2", "Your own clock", "My time status and Clock my time"),
    ("3", "Anyone's time", "List, total, save and delete entries"),
    ("check", "Who may chat with it", "May use all its tools; two Workforce agents carry them"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The clock and the totals, one question away")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two tools for your own clock, four for managers")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
