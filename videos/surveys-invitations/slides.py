"""The slides of the Surveys: invitations video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Who is still missing?", "A public link cannot tell you"),
    ("2", "Links get forwarded", "Anyone can answer, even for someone else"),
    ("3", "A link per person", "Opened, started, completed"),
    ("check", "Reminders that fit", "Only the missing, never the opted out"),
]

HOW = [
    ("1", "Survey Invitations", "Adds Add Invitations to Collect Responses"),
    ("2", "An invitation list", "Wording, reminders and the people invited"),
    ("3", "Two ways to reach people", "A notification for users, an e-mail for others"),
    ("check", "A status per person", "From Not sent to Completed"),
]

OPT = [
    ("1", "Opted out", "Checked before every e-mail"),
    ("2", "Unsubscribe link", "In every invitation e-mail, for all surveys"),
    ("3", "Anonymous surveys", "The response does not keep the invitation"),
    ("4", "Coming back", "Same browser, or any device when identified"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Know who answered")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A list, its people and their links")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("opt-"):
        image = slide_base(chapter_title, label, "Respect for the people you ask")
        bullets(image, OPT, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
