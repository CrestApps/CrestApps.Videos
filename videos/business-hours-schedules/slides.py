"""The slides of the Business Hours Schedules video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Time needs opening hours", "Friday evening's request is not late on Saturday"),
    ("2", "Separate hours drift", "Every feature with its own idea of open"),
    ("check", "One shared schedule", "Days, time zone, holidays; change it once"),
]

HOW = [
    ("1", "Content, Business Hours", "General, Weekly Hours, Holidays and Special Days"),
    ("2", "Used across the site", "Service levels, ticket desks, queues, dialer"),
    ("3", "Check Business Hours", "A workflow task: Open, Closed or Unknown"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One answer to: are we open?")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Schedules, and what uses them")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
