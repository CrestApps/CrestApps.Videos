"""The slides of the Scheduling: resource groups and booking rules video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One of each kind", "A therapist and a room, free at the same time"),
    ("2", "Online booking needs limits", "Not five sessions at once, not a last-minute cancel"),
    ("check", "One appointment type", "Groups for what it needs, rules for customers"),
]

HOW = [
    ("1", "Groups on the Who card", "Each has a Name, its Resources and a Pick rule"),
    ("2", "Every group must be free", "An appointment takes a resource from each group"),
    ("3", "Booking Rules", "Limits for everyone, and three rules for customers"),
]

KNOW = [
    ("1", "Per day and per week", "Shape the open times for everyone, staff included"),
    ("2", "The three customer rules", "Booking page, manage link and the AI assistant"),
    ("3", "One group is enough", "A type with one unnamed group works as one list"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "One of each, and fair online booking")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "The Who card and the Booking Rules card")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Who each rule applies to")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
