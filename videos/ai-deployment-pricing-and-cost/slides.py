"""The slides of the AI deployment pricing and estimated cost video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Providers bill in units", "Tokens, minutes of audio, characters and images"),
    ("2", "Every model has its prices", "One price list for the whole site is wrong"),
    ("check", "Prices on each deployment", "Every request is priced by the model that answered"),
]

HOW = [
    ("1", "The Pricing card", "On each deployment: one price per billed unit"),
    ("2", "AI Usage Analytics", "An estimated cost per row, a total per currency"),
    ("3", "The Costs tab", "Telephony settings: the carrier's price per minute"),
]

KNOW = [
    ("1", "It is an estimate", "Compare it with the invoice, and keep prices current"),
    ("2", "Reports use today's prices", "A call's cost is fixed when the call ends"),
    ("3", "One currency", "Different currencies are never added together"),
    ("4", "Ask an assistant", "The AI Models Agent can set a deployment's prices"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "From units to money")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A Pricing card, a report column and a Costs tab")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "An estimate, not an invoice")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
