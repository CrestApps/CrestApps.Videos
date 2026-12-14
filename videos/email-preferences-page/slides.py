"""The slides of the The e-mail preferences page video."""
from brand import bullets, slide_base

WHY = [
    ("1", "People must be able to stop", "Good practice, and the law in most countries"),
    ("2", "Many pages, many searches", "One unsubscribe page per kind of e-mail is a maze"),
    ("check", "One page for every link", "Leave a list, pick lists, or stop all marketing"),
]

HOW = [
    ("1", "E-mail Preferences", "Turned on by Mailing Lists, Marketing, Email Channel"),
    ("2", "A signed link", "One address, one thing to stop, no account needed"),
    ("3", "Only a button changes things", "A mail scanner that opens the link changes nothing"),
]

KNOW = [
    ("1", "Mail app buttons", "One-click unsubscribe does what the link does"),
    ("2", "The site's base URL", "Settings, General; the links are built on it"),
    ("3", "Joining again, and moving", "A sign-up form; the step Address opt-outs"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Leaving has to be as clear as joining")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A signed link, a page, and no sign-in")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Mail apps, the base URL and deployment")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
