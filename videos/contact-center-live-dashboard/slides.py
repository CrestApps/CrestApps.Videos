"""The slides of the Live dashboard video."""
from brand import bullets, slide_base

WHY = [
    ("1", "See problems as they happen", "A backed-up queue, a long call, a breach on its way"),
    ("2", "The floor in real time", "Who is waiting, who is free, who is on a call"),
]

OWN = [
    ("1", "Your own queues", "The queues and campaigns on your entitlement record"),
    ("2", "No record, empty dashboard", "Even for an administrator: give each supervisor one"),
]

ACTIVITY = [
    ("1", "Open activity", "The activity the agent is working on, to complete"),
    ("2", "Complete it for them", "Pick a disposition and save; the agent gets the next"),
]

LISTEN = [
    ("1", "Your own soft phone", "Keep it open and signed in: you hear the call on it"),
    ("2", "Listen, Whisper, Barge", "Hear only; coach the agent; join the call"),
    ("3", "Stop", "Only your part ends; a paused recording blocks it"),
]

TAKEOVER = [
    ("1", "Take over", "The call is yours and the agent is released"),
    ("2", "End, transfer, record", "End call, Transfer, Start or Stop recording"),
    ("3", "State and messages", "Set Available, Not ready or Break; sign out; Message"),
]

WHO = [
    ("1", "Monitor", "Watch, listen, whisper, barge and message"),
    ("2", "Take over", "Take over, end, transfer, record, set agents' state"),
    ("3", "Complete activity", "Shows Open activity on an agent's card"),
]

USES = [
    ("1", "A wallboard", "Waiting counts and breaches on the floor"),
    ("2", "A backing-up queue", "Ask agents to return from a break"),
    ("3", "Coaching", "Whisper to an agent on a hard call"),
    ("4", "A manager's call", "Take over when a customer asks for one"),
]

TABLE = {
    "why-": (WHY, "See problems while they happen"),
    "own-": (OWN, "Entitlements decide what you see"),
    "act-": (ACTIVITY, "Complete the activity an agent is stuck on"),
    "lis-": (LISTEN, "Step into a live call"),
    "tko-": (TAKEOVER, "Take over and intervene"),
    "who-": (WHO, "Three permissions"),
    "use-": (USES, "Where the dashboard helps"),
}


def slide(step_id, chapter_title, label):
    for prefix, (cards, title) in TABLE.items():
        if step_id.startswith(prefix):
            image = slide_base(chapter_title, label, title)
            bullets(image, cards, active={int(step_id[-1]) - 1})
            return image
    raise SystemExit(f"No slide for {step_id}")
