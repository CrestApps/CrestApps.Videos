"""The slides of the Approvals: Policies and Stages video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Who may approve?", "Not an answer to keep in people's heads"),
    ("2", "More than one yes", "The team's approver, then finance"),
    ("check", "One policy per rule", "Every request of its type follows it"),
]

HOW = [
    ("1", "One approval type", "Chosen when the policy is added"),
    ("2", "Conditions", "An amount range, a currency, a scope"),
    ("3", "Stages", "Approver rules, and approvals needed"),
    ("check", "Built-in rules", "Nobody approves their own request"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The rule is written down once")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Type, conditions, stages, rules")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
