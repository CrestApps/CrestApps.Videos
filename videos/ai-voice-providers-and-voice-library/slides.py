"""The slides of the AI voice providers and the Voice Library video."""
from brand import bullets, slide_base

WHY = [
    ("1", "The voice matters", "Many voices, languages and accents to choose from"),
    ("2", "ElevenLabs and Cartesia", "A voice library, cloning and speech recognition"),
    ("check", "Set up in the admin", "A feature, and a deployment with the API key"),
]

HOW = [
    ("1", "One feature per provider", "Each adds its provider to Add Deployment"),
    ("2", "The key is on the deployment", "These providers need no separate connection"),
    ("3", "The Voice Library", "Search voices, and copy an id for a profile"),
]

SHOWN = [
    ("1", "Every voice", "Name, id, language, and a sample to play"),
    ("2", "Copy Id", "Paste it as the voice of a profile or a persona"),
    ("3", "More Voices", "Loads the next page of a long list"),
]

KNOW = [
    ("1", "Who sees the library", "People who manage the AI deployments"),
    ("2", "What it costs", "Billed by the provider, for characters and audio"),
    ("3", "Ask before you clone", "Only with the speaker's permission"),
    ("4", "Ask an assistant", "The AI Models Agent finds and deletes voices"),
]


def slide(step_id, chapter_title, label):
    prefix, _, number = step_id.rpartition("-")
    if prefix == "why":
        image = slide_base(chapter_title, label, "An assistant is judged by its voice")
        bullets(image, WHY, active=set(range(int(number))))
        return image
    if prefix == "how":
        image = slide_base(chapter_title, label, "A feature, a deployment and the Voice Library")
        bullets(image, HOW, active={int(number) - 1})
        return image
    if prefix == "shown":
        image = slide_base(chapter_title, label, "With an account at the provider")
        bullets(image, SHOWN, active={int(number) - 1})
        return image
    if prefix == "know":
        image = slide_base(chapter_title, label, "Access, cost and consent")
        bullets(image, KNOW, active={int(number) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
