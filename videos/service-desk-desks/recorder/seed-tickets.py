"""Seeds the batch's base tickets and the default teams of the Support and IT desks, over HTTP, as admin.

usage: python seed-tickets.py <site url> [--first-exists]
Needs requests and the producer's site.py for the login (C:/cavideo/r4/site.py on the recording PC).
"""
import importlib.util, re, sys, html
import requests

sys.stdout.reconfigure(encoding="utf-8")
spec = importlib.util.spec_from_file_location("sitepy", "C:/cavideo/r4/site.py")
site = importlib.util.module_from_spec(spec)
spec.loader.exec_module(site)

url = sys.argv[1].rstrip("/")
s = requests.Session()
s.trust_env = False
site.login(s, url)


def options(page, element_id):
    i = page.index('id="%s"' % element_id)
    j = page.index("</select>", i)
    return {html.unescape(re.sub(r"\s+", " ", t)).strip().replace("\xa0", ""): v
            for v, t in re.findall(r'<option[^>]*value="([^"]*)"[^>]*>([^<]*)</option>', page[i:j])}


def form_values(page, action_hint=None):
    """Every field of the page's first form that has a Save button, as the browser would post it."""
    data = {}
    for tag in re.findall(r"<input[^>]*>", page):
        name = re.search(r'name="([^"]+)"', tag)
        if not name:
            continue
        kind = (re.search(r'type="([^"]+)"', tag) or [None, "text"])[1]
        value = html.unescape((re.search(r'value="([^"]*)"', tag) or [None, ""])[1])
        if kind in ("checkbox", "radio"):
            if "checked" in tag:
                data.setdefault(name[1], []).append(value)
        elif kind not in ("submit", "button", "file"):
            data.setdefault(name[1], []).append(value)
    for m in re.finditer(r'<select[^>]*name="([^"]+)"[^>]*>(.*?)</select>', page, re.S):
        chosen = []
        for tag in re.findall(r"<option[^>]*>", m.group(2)):
            if "selected" in tag:
                chosen.append(html.unescape((re.search(r'value="([^"]*)"', tag) or [None, ""])[1]))
        data[m.group(1)] = chosen or [""]
    for m in re.finditer(r'<textarea[^>]*name="([^"]+)"[^>]*>(.*?)</textarea>', page, re.S):
        data[m.group(1)] = [html.unescape(m.group(2)).lstrip("\r\n")]
    # The page carries one token for the sign-out form and one for this form: send one.
    if len(data.get("__RequestVerificationToken", [])) > 1:
        data["__RequestVerificationToken"] = data["__RequestVerificationToken"][-1:]
    # A multiple choice with nothing chosen posts nothing.
    if data.get("TicketDesk.TicketTypes") == [""]:
        del data["TicketDesk.TicketTypes"]
    return data


def flat(data):
    return [(k, v) for k, vs in data.items() for v in vs]


# --- the default teams of the two desks --------------------------------------------------------------------------
desks_page = s.get(url + "/Admin/tickets/desks").text
for name, team in (("Support", "Customer Support"), ("IT", "IT Help Desk")):
    row = re.search(r'<li class="list-group-item item"[^>]*data-filter-value="%s".*?href="(/Admin/tickets/desks/edit/[^"]+)"' % name.lower(), desks_page, re.S)
    link = row.group(1)
    page = s.get(url + link).text
    teams = options(page, "team-picker-TicketDesk-DefaultTeamId")
    values = form_values(page)
    values["TicketDesk.DefaultTeamId"] = [teams[team]]
    r = s.post(url + link, data=flat(values))
    print("desk", name, "->", team, r.status_code, r.url)

# --- the tickets -----------------------------------------------------------------------------------------------------
new_page = s.get(url + "/Admin/tickets/new/ITRequest").text
categories = options(new_page, "CategoryId")
desks = options(new_page, "DeskId")
priorities = options(new_page, "PriorityId")
statuses = options(s.get(url + "/Admin/tickets").text, "ticket-status") if False else None


def user_id(name):
    r = s.get(url + "/Admin/api/crestapps/users/search", params={"valueType": "userId", "search": name, "q": name})
    for item in r.json():
        if name.lower() in str(item).lower():
            return item.get("value") or item.get("id")
    raise SystemExit("no user " + name)


TICKETS = [
    ("Ticket", "Cannot sign in to the customer portal", "Alex Rivera", "alex@example.com", None, {}, "Support", "Normal", "Open", "admin",
     "I reset my password twice and the portal still says my sign-in is wrong."),
    ("Ticket", "Invoice shows the wrong billing address", "Dana Brooks", "dana@example.com", None, {}, "Support", "High", "New", None,
     "The address on my last invoice is the one I moved away from in March."),
    ("ITRequest", "Laptop will not start", "Sofia Reyes", "sofia@example.com", "Laptop", {"ITRequest.LaptopModel.Text": "Contoso Book 14"}, "IT", "Normal", "Open", "marcus",
     "It showed the logo this morning and then went black."),
    ("ITRequest", "Need access to the reporting system", "Daniel Okafor", "daniel@example.com", "Access request", {"ITRequest.System.Text": "Reports"}, "IT", "Normal", "Waiting for the requester", "marcus",
     "I joined the finance team last week and need to open the monthly reports."),
    ("ITRequest", "Printer on floor 2 is offline", "Elena Rossi", "elena@example.com", "Printer", {}, "IT", "Normal", "New", None,
     "The printer by the kitchen shows as offline on every computer."),
    ("ITRequest", "Printer on floor 2 does not print", "Sofia Reyes", "sofia@example.com", "Printer", {}, "IT", "Normal", "New", None,
     "My jobs go to the queue and stay there."),
    ("ITRequest", "Wi-Fi is down in the Seattle office", "Elena Rossi", "elena@example.com", "Network",
     {"ITRequest.Outage.Value": "true", "ITRequest.Affected.Text": "Everyone on floor 3"}, "IT", "Urgent", "Open", "marcus",
     "Nobody on floor 3 can connect since 9 this morning."),
    ("ITRequest", "No internet at my desk", "Daniel Okafor", "daniel@example.com", "Network", {}, "IT", "Normal", "New", None,
     "The cable is plugged in but the computer says there is no internet."),
    ("Ticket", "How do I change my delivery address?", "Alex Rivera", "alex@example.com", None, {}, "Support", "Low", "Solved", "jamie",
     "I moved last week and want my next order to go to the new address."),
    ("Ticket", "Refund for order 5521", "Dana Brooks", "dana@example.com", None, {}, "Support", "Normal", "On hold", "priya",
     "The order arrived damaged and I would like my money back."),
]

first_exists = "--first-exists" in sys.argv
for number, (kind, subject, who, email, category, extra, desk, priority, status, assignee, body) in enumerate(TICKETS, 1):
    if number == 1 and first_exists:
        found = re.search(r'href="/Admin/ticket/([a-z0-9]+)"', s.get(url + "/Admin/tickets").text)
        ticket_id = found.group(1)
    else:
        page = s.get(url + "/Admin/tickets/new/" + kind).text
        token = re.search(r'name="__RequestVerificationToken" type="hidden" value="([^"]+)"', page).group(1)
        data = {"__RequestVerificationToken": token, "Requester": "", "RequesterName": who, "RequesterEmail": email,
                "DeskId": desks[desk], "PriorityId": priorities[priority], "TitlePart.Title": subject, "Body": body}
        if category:
            data["CategoryId"] = categories[category]
        data.update(extra)
        r = s.post(url + "/Admin/tickets/new/" + kind, data=data)
        ticket_id = r.url.rstrip("/").split("/")[-1]
        if "/Admin/ticket/" not in r.url:
            raise SystemExit("ticket %d was not created: %s" % (number, r.url))

    page = s.get(url + "/Admin/ticket/" + ticket_id).text
    stat = options(page, "ticket-status")
    if status != "New" or assignee:
        token = re.search(r'name="__RequestVerificationToken" type="hidden" value="([^"]+)"', page).group(1)
        data = {"__RequestVerificationToken": token,
                "loaded.StatusId": re.search(r'name="loaded.StatusId" value="([^"]*)"', page).group(1),
                "loaded.PriorityId": re.search(r'name="loaded.PriorityId" value="([^"]*)"', page).group(1),
                "loaded.DeskId": re.search(r'name="loaded.DeskId" value="([^"]*)"', page).group(1),
                "loaded.TeamId": re.search(r'name="loaded.TeamId" value="([^"]*)"', page).group(1) if 'name="loaded.TeamId" value="' in page else "",
                "loaded.AssigneeId": re.search(r'name="loaded.AssigneeId" value="([^"]*)"', page).group(1) if 'name="loaded.AssigneeId" value="' in page else "",
                "StatusId": stat[status],
                "PriorityId": re.search(r'name="loaded.PriorityId" value="([^"]*)"', page).group(1),
                "DeskId": re.search(r'name="loaded.DeskId" value="([^"]*)"', page).group(1),
                "TeamId": re.search(r'name="loaded.TeamId" value="([^"]*)"', page).group(1) if 'name="loaded.TeamId" value="' in page else "",
                "AssigneeId": user_id(assignee) if assignee else ""}
        r = s.post(url + "/Admin/ticket/%s/update" % ticket_id, data=data)
        print("update", r.status_code)
    print(number, subject, ticket_id)
