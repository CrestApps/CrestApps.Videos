"""The slides of the AI at a glance video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many screens", "Each has its own video, but where to start?"),
    ("2", "One short chain", "Know the chain, and each screen has its place"),
    ("check", "Most people only chat", "The setup screens are for the builders"),
]

HOW = [
    ("1", "Connection and deployment", "The AI service, and one of its models"),
    ("2", "Profile and chat", "A model plus your instructions, then talk to it"),
    ("3", "Knowledge and tools", "Answer from your content, and take action"),
    ("check", "Site settings", "The default models and other site-wide choices"),
]

NEXT = [
    ("1", "Connect an AI service", "Connections and deployments"),
    ("2", "Build an assistant", "Profiles, personas and templates, then chat"),
    ("3", "Use your own content", "Knowledge and data sources"),
    ("4", "Let it take action", "Tools, agents and the Model Context Protocol"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Many screens, one chain")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Connection, deployment, profile, chat")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("next-"):
        image = slide_base(chapter_title, label, "One video for each step")
        bullets(image, NEXT, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
