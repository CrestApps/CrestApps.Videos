"""The slides of the Contact Center Workforce: Reports and Automation video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A minute, or one person", "Not a team's month, or last week's forecast"),
    ("2", "Nobody watches all day", "An agent stays out of adherence unnoticed"),
    ("check", "Reports, alerts, answers", "Data sets, a workflow event and AI tools"),
]

HOW = [
    ("1", "Report Builder", "Adherence days, segments, Forecast intervals"),
    ("2", "Workflows", "The Agent Out Of Adherence event"),
    ("3", "AI profiles", "Who's out of adherence, Forecast summary"),
    ("check", "Deployment plans", "Rule sets, forecasting setup and time stages"),
]

ASK = [
    ("1", "Who is out of adherence?", "Team, activity, state and minutes out"),
    ("2", "What is tomorrow's forecast?", "Contacts, handle time and the busiest hours"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Use what adherence and forecasting record")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "An addition to four features you may use")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("ask-"):
        image = slide_base(chapter_title, label, "Questions it can answer")
        bullets(image, ASK, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
