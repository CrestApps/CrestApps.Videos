"""The slides of the Service Desk: Ticket Boards video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A list shows what is next", "Not how much waits, or where it piles up"),
    ("2", "A board shows the flow", "Columns of statuses; drag to change one"),
    ("check", "One board per team", "Its desks, its types, its columns and limits"),
]

HOW = [
    ("1", "Service Desk, Boards", "The site starts with the board Service desk"),
    ("2", "Shared, or kept to yourself", "Everybody, a team, or only its owner"),
    ("check", "Two permissions", "Shared boards, or my own boards"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "See where all the work stands")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Boards, columns and who sees them")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
