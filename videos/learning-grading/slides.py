"""The slides of the Learning Grading: Grade Quiz Answers and Change Scores video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Some answers need a person", "An essay or a file cannot be scored by the site"),
    ("2", "Work gets lost", "Many courses, many quizzes, learners waiting"),
    ("check", "One Grading list", "Everything that waits, for the courses you grade"),
]

HOW = [
    ("1", "Learning, Grading", "Every course, or the courses you teach"),
    ("2", "Two grading pages", "Quiz attempts in Surveys; coursework its own"),
    ("check", "Override grades", "Needed to change a grade; history is kept"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Nothing waits unseen")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Who grades, where, and who may change a grade")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
