"""The slides of the Field Service workflows and AI tools video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Routine follow-up", "A warning to a supervisor, a thank-you"),
    ("2", "Workflows act", "Events of work orders, agreements and visits"),
    ("check", "Assistants answer", "Status, who can take it, where the technician is"),
]

HOW = [
    ("1", "Two groups of events", "Work Orders and Dispatch, in the editor"),
    ("2", "The record comes along", "Number, status and customer for the tasks"),
    ("check", "A group of AI tools", "Field Service, ticked per profile"),
]

USE = [
    ("1", "Warn a supervisor", "A response time about to be missed"),
    ("2", "Ask for a review", "When the work order is completed"),
    ("3", "Offer a renewal", "When an agreement is about to end"),
    ("4", "Where is my technician", "Customers ask an assistant"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "The follow-up nobody has to remember")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Two groups of events, one group of tools")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Four ways to put them to work")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
