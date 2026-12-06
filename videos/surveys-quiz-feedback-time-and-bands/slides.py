"""The slides of the Surveys: quiz feedback, time limits and bands video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A score is not a lesson", "Feedback on each answer says what to learn"),
    ("2", "Answers shown too early", "The next respondent already has them"),
    ("3", "Four moments", "While answering, right after, later, after closing"),
    ("check", "Fair, and worth reading", "A time limit, topics and levels"),
]

HOW = [
    ("1", "A Feedback card", "On each question: when right, wrong, or either"),
    ("2", "What Respondents See", "With Time Limit, on the Scoring tab"),
    ("3", "Categories and bands", "Points by topic, a result by percent"),
    ("check", "The review page", "Shows what the settings allow at that moment"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A fair quiz that also teaches")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Survey settings and question cards")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
