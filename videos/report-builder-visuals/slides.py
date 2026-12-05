"""The slides of the Report Builder visuals video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A table", "It answers one question at a time"),
    ("2", "Charts, metrics, pivots", "The biggest, the totals, and two things at once"),
    ("check", "Side by side", "One page people can read at a glance"),
]

HOW = [
    ("1", "On the Design tab", "Under Properties: what the report shows, in order"),
    ("2", "Four buttons", "Table, Chart, Metrics and Pivot table"),
    ("check", "Title, Width, true totals", "Totals add up the underlying rows again"),
]

USE = [
    ("1", "Which is biggest", "A bar chart, horizontal when names are long"),
    ("2", "How a total is made up", "A bar chart split into series, and stacked"),
    ("3", "A one-page summary", "Metrics at Full, charts at Half, a table at Full"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One result, read at a glance")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The Visuals card")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
