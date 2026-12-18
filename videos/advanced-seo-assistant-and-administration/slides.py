"""The slides of the Advanced SEO: Assistant and Administration video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Slow by hand", "A type and a source for every property"),
    ("2", "One sentence to an assistant", "It maps the fields and says what is missing"),
    ("check", "Set up once", "Moved between sites, changed by the right people"),
]

HOW = [
    ("1", "Four structured data tools", "The Search engine optimization group"),
    ("2", "The SEO part", "What editors entered there is used too"),
    ("3", "A permission", "Manage the advanced SEO settings"),
    ("check", "Deployment steps", "Structured data settings, and the rest"),
]

CHECK = [
    ("1", "The page's SEO report", "Content, SEO: its structured data checks"),
    ("2", "Or a validator", "Such as Google's Rich Results Test"),
    ("check", "Pages built by a developer", "They can describe themselves too"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Many content types, many sites")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Tools, the SEO part, permissions and steps")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("chk-"):
        image = slide_base(chapter_title, label, "The report, validators, and developer pages")
        bullets(image, CHECK, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
