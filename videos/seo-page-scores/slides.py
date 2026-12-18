"""The slides of the SEO page scores video."""
from brand import bullets, slide_base

WHY = [
    ("1", "More than a list of links", "Direct answers, voice, AI summaries, AI chats"),
    ("2", "Different goals", "Ranking is not the same as being the answer"),
    ("check", "Scores that show the fix", "Checks from published guidelines, per goal"),
]

LENSES = [
    ("1", "SEO", "Ranking in search results"),
    ("2", "AEO: answer engines", "Being the direct answer or the voice answer"),
    ("3", "GEO: generative engines", "Being cited in AI answers"),
    ("4", "AIO and LLMO", "AI summaries; understood correctly by AI models"),
]

SCORING = [
    ("1", "Checks", "Each counts toward one or more scores"),
    ("2", "Severity", "Info, Minor, Major, Critical: the weight"),
    ("3", "Critical failure", "Holds its scores at 40 at most"),
    ("check", "Grades", "A 90+, B 75+, C 60+, D 40+, F below"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "Links, answers and AI summaries")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id in ("how-1", "how-2"):
        image = slide_base(chapter_title, label, "Five scores from 0 to 100")
        bullets(image, LENSES, active={0, 1} if step_id == "how-1" else {2, 3})
        return image
    if step_id in ("how-3", "how-4"):
        image = slide_base(chapter_title, label, "Made of checks, given a grade")
        bullets(image, SCORING, active={0, 1, 2} if step_id == "how-3" else {3})
        return image
    raise SystemExit(f"No slide for {step_id}")
