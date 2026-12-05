"""The slides of the Bank Accounts video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Account numbers are a risk", "In spreadsheets, or kept separately by each feature"),
    ("2", "Protected and checked", "Last digits only, and wrong routing numbers refused"),
    ("check", "Verified before payment", "And a full number takes a permission and a record"),
]

HOW = [
    ("1", "Under Banking", "Bank Accounts for all, My Bank Accounts for yours"),
    ("2", "Business or payee", "No owner: money leaves. An owner: money arrives"),
    ("check", "One status each", "Unverified, Verification sent, Verified, Failed, Closed"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Numbers kept safe, payments held until checked")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Business accounts, payee accounts and statuses")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
