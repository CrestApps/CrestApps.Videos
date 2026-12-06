"""The slides of the Payroll: Canada video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Deductions on every pay", "Tax, CPP and EI, with the employer's share"),
    ("2", "Formulas that change", "Every January, some in July, Quebec its own"),
    ("check", "Rules that follow them", "From claims to remittances and T4 slips"),
]

HOW = [
    ("1", "Canada Income Tax", "The rules, a recipe for each year"),
    ("2", "Canada Payroll Filings", "T4 and RL-1, the Canada card, T4 XML"),
    ("3", "CA and CA-QC registrations", "Taxes by the province of employment"),
    ("check", "TD1 and TP-1015.3 claims", "Tax elections on the pay profile"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Formulas that change every year")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two features, registrations and claims")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
