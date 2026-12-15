"""The slides of the Omnichannel Accounts and Opportunities video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One company, many people", "And often more than one deal in progress"),
    ("2", "Account", "The company or household, with all it holds"),
    ("check", "Opportunity", "A deal: stage, amount, close date, contact"),
]

REPORTS = [
    ("1", "Reports, CRM & Campaigns", "View Omnichannel reports; filtered by date"),
    ("2", "Lead funnel and conversion", "By status, by source and by list"),
    ("3", "Opportunity pipeline", "Open deals by stage, weighted, and the win rate"),
]

USES = [
    ("1", "The whole company", "Every person and every deal on one page"),
    ("2", "The whole conversation", "Activities across all its contacts"),
    ("3", "Deals in progress", "By stage and amount, and what closes this month"),
    ("4", "Pipeline and sources", "How well each lead source converts"),
]

SLIDES = {
    "why": (WHY, "One company, many people and deals", True),
    "reports": (REPORTS, "Three reports under Reports", False),
    "use": (USES, "Four typical uses", False),
}


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix not in SLIDES:
        raise SystemExit(f"No slide for {step_id}")
    cards, subtitle, build = SLIDES[prefix]
    image = slide_base(chapter_title, label, subtitle)
    index = int(number)
    bullets(image, cards, active=set(range(index)) if build else {index - 1})
    return image
