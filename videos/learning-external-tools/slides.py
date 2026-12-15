"""The slides of the External Tools: Register an LTI Tool video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Activities you do not build", "A simulator, a virtual lab, a publisher's exercises"),
    ("2", "Without a connection", "A second password, and scores typed by hand"),
    ("check", "Your site is the platform", "Signed-in launches, and scores sent back"),
]

HOW = [
    ("1", "The External Tools feature", "With the OpenID server and a signing key in Secrets"),
    ("2", "Learning, External Tools", "For people who may manage external tools"),
    ("check", "An exchange of details", "The tool's addresses for the platform details"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Activities you do not have to build")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The feature, the tools and two sets of details")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
