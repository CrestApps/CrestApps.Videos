"""The slides of the Other AI Providers video."""
from brand import bullets, slide_base

WHY = [
    ("1", "A model for each job", "Small for quick answers, large for hard ones"),
    ("2", "Data that stays in", "Run the model on a machine you own"),
    ("check", "One feature per provider", "Same two lists, and every profile picks from them"),
]

PRV = [
    ("1", "OpenAI and look-alikes", "DeepSeek, Gemini, Together AI, vLLM, LM Studio"),
    ("2", "Ollama", "Open models on your own machine"),
    ("3", "Azure AI Inference", "Azure AI Foundry and GitHub Models"),
    ("4", "Custom LLM (WebSocket)", "A model on your own server, for chat answers"),
]

TIP = [
    ("1", "Read-only items", "Come from the site configuration"),
    ("2", "Choose your defaults", "Settings or a profile"),
    ("3", "One provider for look-alikes", "OpenAI; keys stay with your technical team"),
]


def slide(step_id, chapter_title, label):
    kinds = {
        "why": ("The model that fits, wherever it runs", WHY, lambda n: set(range(n))),
        "prv": ("What you can connect", PRV, lambda n: set(range(n))),
        "tip": ("Read-only items and defaults", TIP, lambda n: {n - 1}),
    }
    prefix, _, number = step_id.partition("-")

    if prefix in kinds:
        heading, items, active = kinds[prefix]
        image = slide_base(chapter_title, label, heading)
        bullets(image, items, active=active(int(number)))
        return image

    raise SystemExit(f"No slide for {step_id}")
