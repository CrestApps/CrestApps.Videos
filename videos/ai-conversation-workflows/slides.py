"""The slides of the Automate AI Conversations with Workflows video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Instructions are not enough", "The assistant does not know who is calling"),
    ("2", "Look the customer up first", "A workflow hands over the facts, without code"),
    ("check", "Act during and after", "A workflow as a tool, and workflows that react"),
]

HOW = [
    ("1", "Design, Workflows", "Events and tasks under AI Conversations"),
    ("2", "Conversation variables", "Named values the instructions can use"),
    ("3", "Workflow tool instances", "Artificial Intelligence, Tool Instances"),
    ("check", "Conversation flows", "Stages, chosen on the AI profile"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "What the assistant cannot know on its own")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "Events, tasks, variables, tools and flows")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
