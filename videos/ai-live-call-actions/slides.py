"""The slides of the Act on a Live AI Call video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Some moments need a decision", "A caller mentions a lawyer, an offer needs approval"),
    ("2", "A workflow can decide", "It sees every turn and checks your own systems"),
    ("check", "Then it acts on the call", "While the caller is still on the line"),
]

HOW = [
    ("1", "AI Call Action", "A note, a handover, another profile, or the end"),
    ("2", "Transfer AI Call", "Ring a number, and brief whoever answers"),
    ("3", "The Call field", "Filled in with the workflow's own call"),
    ("check", "A phone provider", "Live AI calls need one, so editors are shown"),
]

FALLBACK = [
    ("1", "Back to the AI", "Busy, no answer, voicemail, or the person says no"),
    ("2", "The AI knows why", "It offers a message or a callback"),
    ("check", "Needs a second call", "Telnyx can; other providers transfer cold"),
]

KEYPAD = [
    ("1", "Typed, not spoken", "Card, expiry, bank account or identity number"),
    ("2", "Secure entry", "Keys skip the AI until pound, or star to cancel"),
    ("3", "Only a masked value", "Never in the transcript, the activity or a log"),
    ("check", "Kept as variables", "A tool workflow takes the payment"),
]

START = [
    ("1", "Save what the AI learned", "Field Extracted, then update the contact"),
    ("2", "Update another system", "Post-Processed, then an HTTP Request"),
    ("3", "Follow up after a call", "Disposition applied, then a text or a callback"),
    ("4", "Alert when things go wrong", "A Timer, a report, and a notification"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Decisions from outside the conversation")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two tasks, one call")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("fall-"):
        image = slide_base(chapter_title, label, "The caller goes back to the AI")
        bullets(image, FALLBACK, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("key-"):
        image = slide_base(chapter_title, label, "The AI never hears them")
        bullets(image, KEYPAD, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("sp-"):
        image = slide_base(chapter_title, label, "Four starting points")
        bullets(image, START, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
