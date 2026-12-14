"""The slides of the Exchange rates video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Three currencies, 3 totals", "Dollars, euros and pounds do not add up"),
    ("2", "The rate of the day", "Convert at the issue day's rate, not today's"),
    ("check", "A dated rate per currency", "Each invoice copies its rate when issued"),
]

HOW = [
    ("1", "The Exchange Rates feature", "Two pages; permission Manage exchange rates"),
    ("2", "Settings, Commerce", "Exchange Rates: the reporting currency and provider"),
    ("3", "Commerce, Exchange Rates", "The list: one row per pair and starting day"),
]

KNOW = [
    ("1", "One way is enough", "EUR to USD also converts USD to EUR"),
    ("2", "Report Builder fields", "Exchange rate, Total in reporting currency"),
    ("3", "Fetching and moving", "A provider fetches daily; a deployment step exports"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Totals in several currencies do not add up")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "One settings page and one list")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "One way is enough, reports, and moving rates")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
