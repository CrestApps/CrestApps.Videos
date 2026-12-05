"""The slides of the Call Recordings video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Notes are not enough", "Complaints and coaching need what was really said"),
    ("2", "Recordings are personal data", "Who may listen has to be controlled"),
    ("3", "AI calls need a transcript", "Read it, and jump to the moment you care about"),
    ("check", "One page for every call", "Search, play, transcript, share and erase"),
]

WHO = [
    ("1", "Own call recordings", "Only the calls you were the agent on: the Agent role"),
    ("2", "Anyone's call recordings", "Every call, search by agent, share: Supervisor role"),
]

WHICH = [
    ("1", "The feature and the setting", "Call Recording on; Record every call automatically"),
    ("2", "Queue, dialer and AI calls", "From the agent's connection, or the AI's answer"),
    ("3", "Soft phone keypad calls", "From the answer; extension calls are not recorded"),
    ("4", "Listed once saved", "It can take a minute after the call ends"),
]

CALL = [
    ("1", "Play and View", "Play in the list, one at a time; View opens the call"),
    ("2", "The call page", "Who was on the call, the player, and the transcript"),
    ("3", "Share Link", "Plays the recording without signing in, for 24 hours"),
    ("check", "Send it with care", "Anyone with the link can play it; links are audited"),
]

LINES = [
    ("1", "Transcripts", "For AI voice agent calls, not calls between people"),
    ("2", "One line", "Time, copy, play, silence, speaker and the words"),
    ("3", "Times are close, not exact", "Lines before a handoff show dashes, with no play"),
]

ERASE = [
    ("1", "Delete call recordings", "A permission only Administrator has by default"),
    ("2", "Write the reason, then Erase", "For example, a customer asked for data deletion"),
    ("3", "Gone for good", "A recording under legal hold cannot be erased"),
]

USES = [
    ("1", "Coaching an agent", "Search their calls for the week and play a few"),
    ("2", "Handling a complaint", "Search by the customer's number and share the call"),
    ("3", "Reviewing an AI voice agent", "Read transcripts; jump to where a call went wrong"),
    ("4", "A data deletion request", "Erase the recording, with the reason written on it"),
]

TABLE = {
    "why-": (WHY, "What was said, in the caller's own words"),
    "who-": (WHO, "Two permissions"),
    "which-": (WHICH, "Which calls are recorded"),
    "call-": (CALL, "Play and share a call"),
    "line-": (LINES, "Read the transcript"),
    "erase-": (ERASE, "Erase a recording"),
    "use-": (USES, "What the page is used for"),
}


def slide(step_id, chapter_title, label):
    for prefix, (cards, title) in TABLE.items():
        if step_id.startswith(prefix):
            image = slide_base(chapter_title, label, title)
            number = int(step_id.split("-")[-1])
            bullets(image, cards, active=set(range(number)) if prefix == "why-" else {number - 1})
            return image
    raise SystemExit(f"No slide for {step_id}")
