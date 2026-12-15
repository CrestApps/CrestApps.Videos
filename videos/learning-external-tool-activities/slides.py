"""The slides of the External Tools: Activities in a Course video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Practice that is elsewhere", "A simulator or a lab that another company runs"),
    ("2", "A plain link loses it", "What learners did never reaches their grade"),
    ("check", "An External tool item", "In the outline, launched, completed and graded"),
]

HOW = [
    ("1", "The External tool item", "Names a registered tool and one address in it"),
    ("2", "Content from external tools", "Course staff pick activities in the tool itself"),
    ("check", "Roster and grades", "Only for tools allowed, within the privacy level"),
]

RETURN = [
    ("1", "Choose in the tool", "Pick the activities and confirm"),
    ("check", "Items at the end", "Titled by the tool; publish the course to show them"),
]

SERVICES = [
    ("1", "A signed launch", "Course, item, role and an id made for the tool"),
    ("2", "The roster", "Learners and staff of the tool's courses only"),
    ("3", "Grades", "A fully graded score becomes the item's score"),
    ("check", "Personal data", "Scores and ids are in a person's export"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One course, one grade, many sources")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The item, the picker and the services")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("dl-"):
        image = slide_base(chapter_title, label, "Deep Linking from the course editor")
        bullets(image, RETURN, active={int(step_id[-1]) - 3})
        return image
    if step_id.startswith("svc-"):
        image = slide_base(chapter_title, label, "What happens between the site and the tool")
        bullets(image, SERVICES, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
