"""The slides of the Messaging: Inbox Filters video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Everything in one list", "A supervisor sees every conversation of the team"),
    ("2", "One department, one campaign", "Leads want their own slice of the inbox"),
    ("check", "One choice per question", "Filters stay while you open and answer"),
]

HOW = [
    ("1", "The filter button", "All, yours, favorites or unassigned"),
    ("2", "More Filters", "Assigned to, Queue and Campaign"),
    ("check", "Chips above the list", "One click on a chip removes that filter"),
]

WHO = [
    ("1", "Assigned to", "Only for people who may view all conversations"),
    ("2", "Queue", "The enabled queues you may see"),
    ("3", "Campaign", "Campaigns that run on a messaging channel"),
    ("4", "Favorites", "The pickers are hidden on the Favorites view"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Find the conversations you are looking for")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The filter menu, three pickers and the chips")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("who-"):
        image = slide_base(chapter_title, label, "The pickers follow your permissions")
        bullets(image, WHO, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
