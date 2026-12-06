"""The slides of the Tax Elections and Net Pay video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Same salary, different tax", "Filing status, dependents, extra withholding"),
    ("2", "Where pay goes", "One account, two accounts, or a paper check"),
    ("check", "Both on the pay profile", "Dated elections with history; net pay by rows"),
]

HOW = [
    ("1", "Two cards", "Staff, a profile, Pay, Open on the Payroll card"),
    ("2", "Tax Elections", "The history, and New Tax Election from a day on"),
    ("3", "Net Pay", "Deposit or check: an amount, a percent, what is left"),
    ("check", "The yellow box", "Names the election and the net pay still missing"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Two people, two different pays")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two cards of the pay profile")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
