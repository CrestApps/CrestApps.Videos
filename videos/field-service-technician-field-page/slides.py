"""The slides of the Technician's Field Page video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Not at a desk", "A van, a basement, a boiler room"),
    ("2", "Paper arrives late", "The office learns of a finished job by phone"),
    ("check", "The day on the phone", "Kept on the phone, sent when online"),
]

HOW = [
    ("1", "My Work, Field", "Visits today and in the next two days"),
    ("2", "One page per visit", "Status, place, checklists, parts, photos"),
    ("check", "The badge at the top", "All changes sent, or how many are waiting"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The job, where the work is done")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A list of visits, and one page per visit")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
