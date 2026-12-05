"""The slides of the Contact Center interval statistics video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Work arrives unevenly", "Monday at ten is nothing like Friday at four"),
    ("2", "Staffing needs detail", "How much arrived, how fast answered, how long"),
    ("check", "Kept in the background", "For every queue and agent, every fifteen minutes"),
]

HOW = [
    ("1", "Queues", "Offered, answered, abandoned, waits, handle time"),
    ("2", "Agents", "Time signed in and in each state, and work handled"),
    ("3", "Who reads them", "Workforce forecasting and the Report Builder"),
]

KNOW = [
    ("1", "Turn it on early", "A forecast needs a few weeks of history"),
    ("2", "The page reports trouble", "A failed run, or a rebuild that stopped moving"),
    ("3", "Two permissions", "View the reports to read, manage to rebuild"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "A daily total hides the peaks")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A row per queue and per agent, every fifteen minutes")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "History, failures and permissions")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
