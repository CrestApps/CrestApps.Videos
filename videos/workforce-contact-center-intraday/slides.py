"""The slides of the Contact Center Intraday and Capacity Plans video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The day drifts", "More or less work, and people out sick"),
    ("2", "Found out too late", "The queue is long, then the phoning around starts"),
    ("3", "Side by side", "Forecast, actual work and agents, every 15 minutes"),
    ("check", "Act from the page", "Reforecast the day, offer extra hours or time off"),
]

HOW = [
    ("1", "Workforce, Forecasting", "Intraday needs an active forecast for the day"),
    ("2", "Where the numbers come from", "Interval Statistics and published shifts"),
    ("3", "Offers in My Work", "Workers of the team take them themselves"),
    ("check", "Capacity Plans", "Agents needed and expected, week by week"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "No day goes exactly as forecast")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "One page for the day, one plan for the year")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
