"""The slides of the Payroll: US State and Local Taxes video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Taxes depend on the place", "Same desk, different state and city taxes"),
    ("2", "Certificates and residency", "State exemptions, resident and nonresident rates"),
    ("check", "Rules matched to people", "By home address and work site, up to Form W-2"),
]

HOW = [
    ("1", "Jurisdiction codes", "US, US-MI and US-MI-DETROIT"),
    ("2", "Income tax rules", "Commerce, Taxation, Income Tax Rules"),
    ("3", "Company registrations", "Payroll, Management, Company"),
    ("check", "Home and work site", "The pay profile's address and a work site team"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The tax depends on the place")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Codes, rules, registrations and places")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
