"""The slides of the managing forecasts video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The lists grow", "A forecast a week, events, plans redone"),
    ("2", "Records depend on each other", "Coverage on a forecast, a plan on its group"),
    ("check", "Badges and questions", "See what is in use, and what a delete leaves"),
]

HOW = [
    ("1", "Workforce, Forecasting", "Forecasts, Planning Groups, Plans, Events"),
    ("2", "One active forecast", "Per planning group; events shape later ones"),
    ("check", "The example", "Support voice: forecasts, two events, a plan"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Know what depends on a record before you remove it")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Four lists under Workforce, Forecasting")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
