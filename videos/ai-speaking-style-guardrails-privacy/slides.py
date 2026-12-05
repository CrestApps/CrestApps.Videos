"""The slides of the Speaking Style, Guardrails and Privacy video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Three things to get right", "How it sounds, what it refuses, what is kept"),
    ("2", "Slow to write by hand", "Every author words the instructions differently"),
    ("check", "Options on each profile", "Styles to tick, topics to refuse, privacy choices"),
]

HOW = [
    ("1", "Speaking Style card", "Tested sections added to the AI's instructions"),
    ("2", "Guardrails card", "The utility model checks each message"),
    ("3", "Privacy card", "What to keep of a conversation, and for how long"),
    ("check", "Your own styles and topics", "Two lists under Artificial Intelligence"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "How it talks, what it refuses, what is kept")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three cards and two lists")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
