"""The slides of the Advanced SEO: Assistant and Administration video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Slow by hand", "A type and a source for every property"),
    ("2", "One sentence to an assistant", "It maps the fields and says what is missing"),
    ("check", "Set up once", "Moved between sites, changed by the right people"),
]

HOW = [
    ("1", "Four AI tools", "The Search Engine Optimization group"),
    ("2", "The SEO part", "What editors entered there is used too"),
    ("3", "A permission", "Manage the advanced SEO settings"),
    ("check", "A deployment step", "Structured data settings"),
]

CHECK = [
    ("1", "Use a validator", "Rich Results Test, or Schema Markup Validator"),
    ("2", "Fix what it reports", "On the property cards, or the Schema.org tab"),
    ("check", "Pages built by a developer", "They can describe themselves too"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Many content types, many sites")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Tools, the SEO part, a permission and a step")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("chk-"):
        image = slide_base(chapter_title, label, "Validators, and pages built by a developer")
        bullets(image, CHECK, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
