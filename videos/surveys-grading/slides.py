"""The slides of the Surveys: grade responses video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Not every answer has a key", "An essay or an upload needs a reader"),
    ("2", "The score waits", "No final score or pass until someone grades"),
    ("check", "One queue for graders", "Read, give points, comment, save"),
]

HOW = [
    ("1", "Scored, without a key", "The question's author writes guidance for graders"),
    ("2", "Needs grading", "A completed response waits under Surveys, Grading"),
    ("3", "The grade page", "Points and a comment per answer, overall feedback"),
    ("check", "Every change is kept", "A changed total needs a reason, kept in the history"),
]

WHO = [
    ("1", "Notices", "The owner when grading is needed, the person when done"),
    ("2", "Permissions", "Grade survey responses, or of own surveys"),
    ("3", "Changing given scores", "May need more than the right to grade"),
    ("check", "Anonymous surveys", "Codes, days only, and a wait for enough responses"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The answers a person must score")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Queue, grade page, history")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("who-"):
        image = slide_base(chapter_title, label, "Notices, permissions, anonymity")
        bullets(image, WHO, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
