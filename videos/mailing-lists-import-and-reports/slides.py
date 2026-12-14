"""The slides of the Import and report on mailing list members video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Sign-ups from elsewhere", "A trade fair, or the system you are leaving"),
    ("2", "By hand is slow and risky", "A careless import undoes someone's no"),
    ("check", "One file, with evidence", "Never an address that unsubscribed or bounced"),
]

HOW = [
    ("1", "Content, Import", "Content Transfer offers Mailing list members"),
    ("2", "A Report Builder data set", "One row per member, for counts and exports"),
    ("3", "Two deployment steps", "The lists, and their members if you choose so"),
]

KNOW = [
    ("1", "Only with consent", "Keep the paper forms or the old system's records"),
    ("2", "Closed lists take imports", "Fill a list before you offer it to people"),
    ("3", "Outside providers follow", "Members and tags are sent in the background"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Many people at once, without undoing anyone's no")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "An import, a data set and two deployment steps")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Consent, closed lists and outside providers")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
