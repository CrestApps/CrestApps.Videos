"""The slides of the Subject Flows: Who Works the Follow-Up video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A person, not the dialer", "A call back the customer asked for"),
    ("2", "Or the other way around", "Manual work finished by the dialer, at volume"),
    ("check", "Decided once", "For every activity with that disposition"),
]

HOW = [
    ("1", "Subject Flows", "Interaction Center, Management"),
    ("2", "Try Again and New Activity", "Campaign, Dial with and Assign to"),
    ("check", "Dialer or agent, then who", "Dial with first, Assign to second"),
]

USE = [
    ("1", "Call back by the same agent", "Manual, the agent the dialer called for"),
    ("2", "Call backs across a team", "Manual, a pool of agents, round robin"),
    ("3", "Hand work to the dialer", "A dialer profile in Dial with"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The next step, in the right hands")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three settings on two actions")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to route a follow-up")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
