"""The slides of the Tool Instance Parameters video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A tool needs details", "A date, a location, the customer's phone number"),
    ("2", "Anything is too much", "A wrong value, or one a customer talked it into"),
    ("check", "Parameters set the limits", "The AI fills some; the rest stay on the server"),
]

HOW = [
    ("1", "A row per parameter", "Artificial Intelligence, Tool Instances"),
    ("2", "Filled by", "AI model provides, Fixed value or From context"),
    ("check", "Send as", "A Workflow argument, or a part of the request"),
]

TIPS = [
    ("1", "Let the AI fill in little", "Only what the customer says, such as a date"),
    ("2", "Identity comes from context", "Never from the assistant"),
    ("check", "Set limits, describe well", "Required, Allowed values, clear descriptions"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The assistant sends only what you allow")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A row per parameter, three ways to fill it")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("tip-"):
        image = slide_base(chapter_title, label, "Let the AI fill in little")
        bullets(image, TIPS, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
