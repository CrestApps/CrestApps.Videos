"""The slides of the Contact Center Forecasting video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Scheduled by feel", "Too few agents on Monday, too many on Friday"),
    ("2", "The work has a pattern", "Same weekday, same time, week after week"),
    ("3", "Forecast and staffed", "Agents needed every 15 minutes, to your goal"),
    ("check", "The team's coverage", "The planner shows where the schedule is short"),
]

HOW = [
    ("1", "Planning groups", "Queues, a service goal and the team that staffs them"),
    ("2", "Forecast events", "Holidays, closures and promotions"),
    ("3", "Forecasts", "A draft first, then active as the team's coverage"),
    ("check", "Workforce, Forecasting", "Needs Manage forecasts and interval statistics"),
]

MORE = [
    ("1", "Forecast intervals", "A Report Builder data set, one row per 15 minutes"),
    ("2", "Forecast summary", "An AI tool: ask for the forecast of a day"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Schedule to the work you expect")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Planning groups, events and forecasts")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("more-"):
        image = slide_base(chapter_title, label, "Two more ways to read a forecast")
        bullets(image, MORE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
