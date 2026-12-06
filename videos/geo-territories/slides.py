"""The slides of the Territories and Maps video."""
from brand import bullets, slide_base

WHY = [
    ("1", "An area, split up", "One team north, another in the centre"),
    ("2", "Without territories", "Every job goes to everyone, however far"),
    ("check", "Drawn or listed", "A shape, postal codes, and who serves it"),
]

HOW = [
    ("1", "Territories", "Under Field Service, one inside another"),
    ("2", "Where a place belongs", "The smallest shape, else its postal code"),
    ("check", "Maps and Geocoding", "Coordinates, travel times and the map"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Work goes to the people who cover the place")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Territories, places and the map settings")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
