"""The slides of the Approvals: Deciding Requests video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Mistakes are hard to undo", "A wrong pay run or an unchecked expense"),
    ("2", "No record by email", "Who said yes, when, and to which figures?"),
    ("3", "One page to decide", "The request goes to the people a policy names"),
    ("check", "Every decision is kept", "The person, the time and the note"),
]

HOW = [
    ("1", "Approval types", "Features register them, such as a pay run"),
    ("2", "Policies", "Who decides, in which stages, how many"),
    ("3", "Approvals, Requests", "Waiting for me, My requests, All requests"),
    ("check", "No permission to decide", "Being named by the policy is enough"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "A second pair of eyes, on record")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Types, policies and three lists")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
