"""The slides of the Mailing lists in workflows and campaigns video."""
from brand import bullets, slide_base

WHY = [
    ("1", "More ways onto a list", "A contact form, a registration, an event form"),
    ("2", "Something happens next", "A note to sales, a CRM record, a newsletter"),
    ("check", "Tasks, events, campaigns", "Lists connected to the rest of the site"),
]

HOW = [
    ("1", "A Mailing Lists category", "In the workflow editor, for tasks and events"),
    ("2", "Two tasks, three events", "Subscribe, unsubscribe; subscribed, verified, left"),
    ("3", "Commerce, Campaigns", "A campaign can go to a list's members"),
]

KNOW = [
    ("1", "Ask before you sign up", "The consent text beside a box the person ticks"),
    ("2", "Bounces become Cleaned", "When the Email Messaging Channel suppresses them"),
    ("3", "Broadcasts reach lists too", "For a site without a store"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "More ways in, and something that happens next")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A workflow category and a choice on the campaign")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Consent, bounces and broadcasts")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
