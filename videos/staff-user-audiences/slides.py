"""The slides of the User Audiences from Staff, Teams and Skills video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Features target groups", "A required course, a survey, a page"),
    ("2", "Lists by hand go stale", "Someone joins, learns a skill, passes probation"),
    ("check", "Describe the group", "Rules read teams, skills and staff records"),
]

HOW = [
    ("1", "Content, User Audiences", "The Users module; Staff, Teams, Skills add rules"),
    ("2", "Name and rules", "Match every rule, or any one of them"),
    ("check", "Always current", "People shows who is in it today"),
]

USE = [
    ("1", "Required learning", "Everyone in the audience takes the course"),
    ("2", "Surveys and course items", "Open to the audience only"),
    ("3", "Layer rules", "Widgets for the people in an audience"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A list that follows your records")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Audiences, rules and the people in them")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Learning, surveys and layers")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
