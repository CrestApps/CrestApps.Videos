"""The slides of the Contact Center AI Agents: Setup, Supervisor and Workspace video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Three kinds of questions", "Setup, right now, my own status"),
    ("2", "Three sets of screens", "Management, dashboard, workspace"),
    ("check", "Ask the assistant", "Each role gets the agent for its job"),
]

HOW = [
    ("1", "Setup, Supervisor, Workspace", "Three agents from Contact Center"),
    ("2", "Tools follow features", "Staffing: Workforce Planning Agent"),
    ("check", "Ticked on an AI profile", "A profile per role"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Three kinds of questions, one place to ask")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Three agents, each with the tools of its features")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
