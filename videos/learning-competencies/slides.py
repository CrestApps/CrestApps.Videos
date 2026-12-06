"""The slides of the Competencies: What Learners Can Do video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Courses completed", "What a person sat through, not what they can do"),
    ("2", "Who can do it?", "Lift safely, drive a forklift, handle a complaint"),
    ("check", "Competencies at a level", "Granted by completing a course or a path"),
]

HOW = [
    ("1", "Content, Skills", "A framework is a skill category"),
    ("2", "The Competencies card", "On a course and on a learning path, levels 1 to 5"),
    ("check", "Who holds what", "My Competencies and the Skill holders report"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "From finished courses to what people can do")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Skills, frameworks, courses and people")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
