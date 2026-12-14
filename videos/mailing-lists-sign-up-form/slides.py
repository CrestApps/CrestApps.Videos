"""The slides of the The newsletter sign-up form video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Where visitors are", "The footer, an article, a landing page"),
    ("2", "Open forms attract trouble", "Robots, and people probing who is subscribed"),
    ("check", "A careful widget", "Robots out, one answer for all, consent recorded"),
]

HOW = [
    ("1", "Mailing List Sign-up", "A widget for a layer or a page's flow"),
    ("2", "The Sign-up form card", "Lists, wording, and the sign-up place"),
    ("3", "Then the list decides", "A confirmation e-mail, or subscribed at once"),
]

ROB = [
    ("1", "A hidden trap field", "Robots fill it in, and nobody is added"),
    ("2", "A challenge", "ReCaptcha, once it is on and has its keys"),
    ("3", "Two limits", "10 sends in 10 minutes; 3 e-mails in 15 minutes"),
    ("4", "Published and offered", "An unpublished widget or an off list adds nobody"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "A form that is safe to leave open")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A widget, its lists, and the confirmation page")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "rob":
        image = slide_base(chapter_title, label, "A trap, a challenge and two limits")
        bullets(image, ROB, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
