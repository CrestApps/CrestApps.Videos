"""The slides of the Report Builder columns and sorting video."""
from brand import bullets, slide_base

WHY = [
    ("1", "One field, many answers", "A list, a total, an average or the largest value"),
    ("2", "A date, many periods", "A moment, a day, a month or a weekday"),
    ("check", "Settings on each column", "They turn records into the summary you need"),
]

HOW = [
    ("1", "Click a column", "Its settings are under Properties"),
    ("2", "Dimension or measure", "Group by a value, or combine the values of a group"),
    ("check", "Sort and Top rows", "Order the result and keep its first rows"),
]

USE = [
    ("1", "A workload report", "Agents, the count and the average attempts"),
    ("2", "A trend", "The date kept to its month, sorted by date"),
    ("3", "A top five", "Sort by the count and keep five rows"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One field, several questions")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Columns, dimensions and measures")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Three ways to use them")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
