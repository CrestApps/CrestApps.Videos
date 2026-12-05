"""The slides of the Workforce Reports and Automation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Workforce records a lot", "Teams, shifts and changes, punches, time off"),
    ("2", "One question at a time", "No view across teams, no word of a no-show"),
    ("3", "Put the records to work", "A report, a workflow, an answer in a chat"),
    ("check", "Set up, try, copy", "A checklist, a sample and deployment plans"),
]

HOW = [
    ("1", "Report Builder", "A Workforce data source, under Reports"),
    ("2", "Workflows", "A Workforce group of events, under Design"),
    ("3", "AI profiles", "A Workforce category of tools"),
    ("check", "Recipes and deployment", "Under Tools, for the features that are on"),
]

ASK = [
    ("1", "Who is working", "Who's working at the front desk right now?"),
    ("2", "Find cover", "Who can cover Sam's shift on Tuesday?"),
    ("3", "My schedule", "When am I working next week?"),
    ("4", "Request time off", "Book me Friday off as vacation."),
]

ASK_STEPS = {"ask-1": {0, 1}, "ask-2": {2, 3}}


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Put what Workforce records to work")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One addition to each feature you already use")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id in ASK_STEPS:
        image = slide_base(chapter_title, label, "Ask in a chat")
        bullets(image, ASK, active=ASK_STEPS[step_id])
        return image
    raise SystemExit(f"No slide for {step_id}")
