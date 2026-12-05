"""The slides of the Teams video."""
from brand import bullets, slide_base

WHY = [
    ("1", "People work in groups", "A region, a site, a department, a crew"),
    ("2", "Groups in every feature", "They stop matching, and changes are made twice"),
    ("3", "One team tree", "Built once, used by every feature"),
    ("check", "Managers follow the tree", "A team's managers manage the teams under it"),
]

HOW = [
    ("1", "Kinds of team", "Organization, Region, Site, Department, Team, Crew"),
    ("2", "Part of", "One field builds the whole tree"),
    ("3", "Members and roles", "On each staff member's Teams card"),
    ("check", "Other features", "Their own cards and actions on every team"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One team tree for the whole site")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Kinds, the tree, members and other features")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
