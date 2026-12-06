"""The slides of the Income Tax Rules video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Taxes on every pay", "Withholding, and contributions on earnings"),
    ("2", "They change every year", "Rates, wage bases, brackets, state and city taxes"),
    ("check", "One dated rule per tax", "Who pays, on which income, at what rate, from when"),
]

HOW = [
    ("1", "Income Tax and Tax Tables", "The rules, and the tables that hold the brackets"),
    ("2", "Country packs", "United States or Canada: forms and formulas"),
    ("3", "Commerce, Taxation", "Income Tax Rules and Tables; a recipe per year"),
    ("check", "Registrations and elections", "The company's jurisdictions, each person's form"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Taxes that change every year")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Rules, tables and country packs")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
