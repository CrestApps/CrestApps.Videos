"""The slides of the Direct Deposit video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The bank wants a file", "In the Nacha format, with every payee's numbers"),
    ("2", "Written from a batch", "Nobody types an account number into a bank portal"),
    ("check", "And read back", "Returned payments, and corrections to accounts"),
]

HOW = [
    ("1", "Bank File (ACH) card", "On the business's own bank account"),
    ("2", "Test entries", "A prenote checks a payee's account with no amount"),
    ("3", "One more way to send", "Release writes the file: download it or deliver it"),
    ("check", "What a bank file pays", "US dollars, to checking and savings accounts"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("ddwhy-"):
        image = slide_base(chapter_title, label, "A bank file nobody types")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("ddhow-"):
        image = slide_base(chapter_title, label, "Settings, test entries, files and returns")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
