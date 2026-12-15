"""The slides of the AI agents that set up the AI video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many pages", "Profiles, deployments, connections, reports"),
    ("2", "Small jobs add up", "A profile, a price, a figure for a meeting"),
    ("check", "Ask the admin assistant", "Same records, each page shows the result"),
]

HOW = [
    ("1", "Five AI agents", "Profiles, Models, Integrations, Operations, Knowledge"),
    ("2", "Tools follow features", "MCP tools with the MCP client, and so on"),
    ("check", "Permissions still apply", "Per agent, and the person's own rights"),
]

KNOW = [
    ("1", "AI Knowledge Agent", "Data sources, file sources, web crawlers"),
    ("2", "Needs a search service", "Elasticsearch or Azure AI Search"),
    ("check", "What asks first", "Deleting, reaching outside, changing access"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "Many pages, one question")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "Five agents, their tools, and who may use them")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "kno":
        image = slide_base(chapter_title, label, "The AI Knowledge Agent, and what asks first")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
