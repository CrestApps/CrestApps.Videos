"""The slides of the Staff, Teams and Skills: Reports, Workflows and Deployment video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Questions about people", "Who joined, who left, whose certificate expires"),
    ("2", "Events that need action", "A welcome, a closed account, a reminder"),
    ("check", "Additions to four features", "Reports, workflows, AI tools and deployment"),
]

HOW = [
    ("1", "Reports", "Staff and Skills data sources, and Skill holders"),
    ("2", "Workflows", "A Staff group and a Skills group"),
    ("check", "AI tools and deployment", "Staff tools for a profile, and three plan steps"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Put what you know about your people to work")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Additions to four features")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
