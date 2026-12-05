"""The slides of the Report Builder video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Data lives in many places", "Content, users, orders, calls, activities and chats"),
    ("2", "Built-in reports are fixed", "They answer the questions thought of in advance"),
    ("check", "Build your own reports", "Pick data, group and total it, chart it, share it"),
]

HOW = [
    ("1", "Data sources and data sets", "The data of a feature, as tables of fields"),
    ("2", "Reports and views", "Columns, filters and visuals; views are reused"),
    ("check", "Under Reports", "Report Builder, Report Views and Report Groups"),
]

JOIN = [
    ("1", "Rows side by side", "Each activity next to the user it is assigned to"),
    ("2", "Matched on a column", "The activity's user ID equals the user's ID"),
    ("check", "The join type", "Inner keeps matches only; left keeps every activity"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Answers without writing a query")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Data sets, reports and views")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id == "join-1":
        image = slide_base(chapter_title, label, "Rows side by side, matched on a column")
        bullets(image, JOIN)
        return image
    raise SystemExit(f"No slide for {step_id}")
