"""The slides of the AI Tools and Tool Instances video."""
from brand import bullets, slide_base

WHAT = [
    ("1", "A tool is an action", "The AI decides when to use it"),
    ("2", "Built-in tools", "Each site feature adds its own; they act on the site"),
    ("3", "Tool instances", "Tools you set up yourself, each with a permission"),
]

WHO = [
    ("1", "On a profile", "For everyone who can chat with it"),
    ("2", "Site tools check the person", "The same permission as the admin page"),
    ("3", "Tool instances do not", "The other system does not know who is chatting"),
    ("4", "In a chat interaction", "A permission for each tool"),
]

KINDS = [
    ("1", "Web service, documentation", "A web service, or a documentation site"),
    ("2", "Website, workflow, data", "A site's search, a workflow, or your own data"),
    ("3", "Search does not restrict", "Use the Knowledge tab to answer only from your data"),
    ("4", "Share with other AI apps", "Tick them in the Exposed Tools card"),
]


def slide(step_id, chapter_title, label):
    table = {
        "what-": ("Tools let an assistant act", WHAT),
        "who-": ("Who can use a tool", WHO),
        "kin-": ("Kinds of tool instances", KINDS),
    }
    for prefix, (subtitle, items) in table.items():
        if step_id.startswith(prefix):
            image = slide_base(chapter_title, label, subtitle)
            bullets(image, items, active={int(step_id[-1]) - 1})
            return image
    raise SystemExit(f"No slide for {step_id}")
