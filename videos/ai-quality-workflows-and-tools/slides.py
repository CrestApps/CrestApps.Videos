"""The slides of the AI Quality in Workflows, Assistant Tools and Reports video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Tests nobody runs", "A workflow runs them every night instead"),
    ("2", "More than an email", "A notification, a text or a ticket on an alert"),
    ("check", "How did it do this week?", "Ask an assistant, or build a report"),
]

HOW = [
    ("1", "Two workflow tasks", "Simulate AI Conversation, Check AI Conversation Metric"),
    ("2", "Two workflow events", "AI Alert Triggered and AI Alert Resolved"),
    ("3", "Tools for an assistant", "The AI Quality and AI Conversations groups"),
    ("check", "A data set for reports", "AI chat, Conversation evaluations"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Tests that run themselves, alerts that act")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Tasks, events, tools and a data set")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
