"""The slides of the Report Builder data sets and joins video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Separate data sets", "Activities, users and contacts"),
    ("2", "One question, two data sets", "The activities of each agent, with the agent's email"),
    ("check", "A join", "Rows matched on a column the data sets share"),
]

HOW = [
    ("1", "Add data set", "Every data set you may use, by data source"),
    ("2", "Joined for you, or suggested", "Linked data sets join themselves; check the others"),
    ("check", "Three places", "The Joins row, Properties and the Data model tab"),
]

USE = [
    ("1", "Activities with an email", "Activities and Users, joined for you"),
    ("2", "Every agent", "Users first, then Activities with a left join"),
    ("3", "Two roles of a user", "Users added twice, each joined on its own column"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Data that lives in two places")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Where data sets and joins are")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
