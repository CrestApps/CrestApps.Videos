"""The slides of the Supervise Live AI Calls video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many calls, nobody beside it", "Know while the customer is still on the line"),
    ("2", "Every AI call, listed live", "Read along, listen, and step in"),
    ("check", "Light or complete", "A note to the AI, or taking the call yourself"),
]

HOW = [
    ("1", "On the live dashboard", "Interaction Center, Live Dashboard"),
    ("2", "One row per call", "Follow, Listen, Take over, End call"),
    ("check", "Two permissions", "For supervisors, and for an AI assistant"),
]

FOLLOW = [
    ("1", "Follow", "The transcript, line by line, under the list"),
    ("2", "Listen", "A listen-only line on your own soft phone"),
]

MESSAGE = [
    ("1", "Message the AI", "Type a note under the transcript"),
    ("2", "The AI acts on it", "In its own words, at the next quiet moment"),
]

TAKEOVER = [
    ("1", "Take over", "The AI stops, and your soft phone rings"),
    ("2", "End call", "Hangs up, and the call is concluded as usual"),
    ("check", "Several servers", "Enable Redis so actions reach the call"),
]


def slide(step_id, chapter_title, label):
    index = int(step_id[-1]) - 1
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Know while the customer is on the line")
        bullets(image, WHY, active=set(range(index + 1)))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One panel, one row per call")
        bullets(image, HOW, active={index})
        return image
    if step_id.startswith("fol-"):
        image = slide_base(chapter_title, label, "Read the call, or hear it")
        bullets(image, FOLLOW, active={index})
        return image
    if step_id.startswith("msg-"):
        image = slide_base(chapter_title, label, "A note only the AI gets")
        bullets(image, MESSAGE, active={index})
        return image
    if step_id.startswith("tko-"):
        image = slide_base(chapter_title, label, "When a person has to step in")
        bullets(image, TAKEOVER, active={index})
        return image
    raise SystemExit(f"No slide for {step_id}")
