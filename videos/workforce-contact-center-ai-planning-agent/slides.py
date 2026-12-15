"""The slides of the Contact Center workforce AI agent video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Questions on many pages", "Forecast, short intervals, adherence, capacity"),
    ("2", "Each one is a detour", "Choose a group and a day, then read a table"),
    ("check", "Ask the assistant", "Same records, same permissions, in a chat"),
]

HOW = [
    ("1", "Workforce Planning Agent", "Added with the Orchard Core AI Agent feature"),
    ("2", "Tools by feature", "Forecasting, Intraday, Adherence, Time Tracker"),
    ("check", "Ticked on an AI profile", "The Agents section of the Capabilities tab"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The answer is one question away")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One agent, tools by feature, ticked on an AI profile")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
