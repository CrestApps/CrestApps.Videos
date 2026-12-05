"""The slides of the Finding your way video."""
from brand import bullets, slide_base

WHY = [
    ("1", "Many jobs, one admin", "CRM, contact center, messaging, reports, settings"),
    ("2", "Grouped by the job", "Only what your roles and your site allow"),
    ("check", "Menus differ", "Missing an item? Ask your administrator"),
]

HOW = [
    ("1", "Interaction Center", "Workspace, activities, contacts, dashboard"),
    ("2", "Management", "Queues, campaigns, dispositions and more"),
    ("3", "Messaging and Reports", "The shared inbox, and every report"),
    ("check", "Settings, Tools, user menu", "Site-wide setup, and your own profile"),
]

USE = [
    ("1", "An agent", "My workspace, Activities, the Messaging inbox"),
    ("2", "A supervisor", "Live dashboard, Shared voicemail, Reports"),
    ("3", "A manager", "Campaigns, queues and loads in Management"),
    ("4", "An administrator", "Features under Tools, providers in Settings"),
]


def slide(step_id, chapter_title, label):
    if step_id.startswith("why-"):
        image = slide_base(chapter_title, label, "One menu for many jobs")
        bullets(image, WHY, active=set(range(int(step_id[-1]))))
        return image
    if step_id.startswith("how-"):
        image = slide_base(chapter_title, label, "The sections of the menu")
        bullets(image, HOW, active={int(step_id[-1]) - 1})
        return image
    if step_id.startswith("use-"):
        image = slide_base(chapter_title, label, "Four people, four parts of the menu")
        bullets(image, USE, active={int(step_id[-1]) - 1})
        return image
    raise SystemExit(f"No slide for {step_id}")
