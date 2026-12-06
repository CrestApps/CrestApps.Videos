"""The slides of the Tax E-Filing video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Every box typed again", "And the answer lost in an email"),
    ("2", "Rejections need action", "Corrected and filed again before the due date"),
    ("check", "Filed from the return", "Every answer kept, accepted means filed"),
]

HOW = [
    ("1", "Electronic filing card", "On the return, with File tax returns"),
    ("2", "A format and a channel", "Download and file by hand comes with the site"),
    ("check", "Packs add more", "A state's format, a channel that sends itself"),
]

AUTO = [
    ("1", "Sent by the channel", "Answers fetched every fifteen minutes"),
    ("2", "Check the Answer", "Ask now; accepted returns are filed for you"),
    ("check", "Test submission", "The test system: nothing is filed"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "No retyping, and the answer kept with the return")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A card on the return, formats and channels")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("auto-"):
        image = slide_base(chapter_title, label, "Tests and answers fetched for you")
        bullets(image, AUTO, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
