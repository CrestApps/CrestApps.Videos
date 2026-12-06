"""The slides of the Learning: The AI Tutor video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Stuck, with nobody to ask", "Instructors cannot answer every learner"),
    ("2", "A general assistant", "Answers from anywhere, quiz answers included"),
    ("check", "A tutor for their courses", "Their lessons, their progress, no answer keys"),
]

HOW = [
    ("1", "An AI profile", "Made from the Learning tutor template"),
    ("2", "A switch on each course", "Off until an author turns it on"),
    ("3", "A data source of lessons", "Trimmed to what the learner may open"),
    ("check", "The chat widget", "Where learners ask"),
]

ASK = [
    ("1", "Jamie asks", "How do I lift a heavy box safely?"),
    ("2", "The tutor searches Jamie's lessons", "Lifting Safely: bend your knees, keep the load close"),
    ("check", "Not in the lessons?", "It says so and suggests the instructor"),
]

LIMIT = [
    ("1", "Marcus Hill", "Enrolled only in Data Privacy Essentials"),
    ("2", "Workplace Safety Basics", "Its lessons are never searched for him"),
    ("check", "The tutor", "Says the lessons do not cover it"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Help at the moment a learner is stuck")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "A profile, a switch on the course, a data source, a widget")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("ask-"):
        image = slide_base(chapter_title, label, "Lessons, progress, the next lesson, a quiz result")
        bullets(image, ASK, active=set(range(int(step_id[-1]) + 1)) if step_id == "ask-2" else {0})
        return image
    if step_id == "limit-1":
        image = slide_base(chapter_title, label, "Only the courses of the person who asks")
        bullets(image, LIMIT, active={0, 1, 2})
        return image
    raise SystemExit(f"No slide for {step_id}")
