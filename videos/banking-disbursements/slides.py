"""The slides of the Disbursements video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many kinds of payments", "Pay deposits, vendor payments, refunds"),
    ("2", "Recorded once", "Asking twice gives the same record, never two payments"),
    ("check", "Released by a person", "Sent in batches, and followed until paid"),
]

HOW = [
    ("1", "Two pages under Banking", "Disbursements, and Disbursement Batches"),
    ("2", "Ways to send", "Outside the system, check, bank file, Plaid Transfer"),
    ("3", "Statuses", "Pending, Batched, Submitted, Settled, or closed"),
    ("check", "Features record their own", "Payroll's pay deposits appear here by themselves"),
]

FAIL = [
    ("1", "Refused", "The reasons are listed, and the batch stays Open"),
    ("2", "Left being sent", "Being sent: check with the provider"),
    ("check", "Reopen After Checking", "Only once you know nothing of it was sent"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("dwhy-"):
        image = slide_base(chapter_title, label, "One record of every payment sent")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("dhow-"):
        image = slide_base(chapter_title, label, "Payments, batches, and ways to send")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("fail-"):
        image = slide_base(chapter_title, label, "Refused, or left being sent")
        bullets(image, FAIL, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
