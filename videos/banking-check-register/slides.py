"""The slides of the Check Register video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A printed check is not done", "Cashed later, lost, paid twice, or never cashed"),
    ("2", "No record, no match", "The bank balance never agrees with your books"),
    ("check", "A status for every check", "Voided, stopped and replaced checks keep their number"),
]

HOW = [
    ("1", "Banking, Checks", "Number, account, payee, amount, date and status"),
    ("2", "The Actions menu", "What it offers depends on the check's status"),
    ("check", "One register for all", "Paychecks and check disbursements are here too"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What happened to every check")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Rows, statuses and an Actions menu")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
