"""The slides of the Pay Codes and Payroll Export video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Payroll wants hours", "Regular, overtime, holidays and time off"),
    ("2", "By hand, slow and risky", "A mistake ends up on someone's pay"),
    ("3", "Every hour has a pay code", "By the rules of the team's policy"),
    ("check", "Locked, then exported", "A data pipeline writes the payroll file"),
]

HOW = [
    ("1", "Pay Codes", "Payroll, Management, Pay Codes"),
    ("2", "The time clock policy", "Overtime, double time, holidays, weekends"),
    ("3", "Pay rates", "The Pay card; read only on Time Clock"),
    ("check", "Lock, then export", "Timesheets, then Tools, Data Pipelines"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Hours that payroll can use")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Codes, policy, rates, then the export")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
