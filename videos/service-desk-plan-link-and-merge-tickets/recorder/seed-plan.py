"""Seeds the plan-link-and-merge video over HTTP, as admin: the priority matrix of the IT desk and a small file on an
internal note of ticket 6.

usage: python seed-plan.py <site url>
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


import io
from PIL import Image

# --- the priority matrix of the IT desk ------------------------------------------------------------------------
desks_page = s.get(url + "/Admin/tickets/desks").text
row = re.search(r'<li class="list-group-item item"[^>]*data-filter-value="it".*?href="(/Admin/tickets/desks/edit/[^"]+)"', desks_page, re.S)
link = row.group(1)
page = s.get(url + link).text
values = form_values(page)
select = page[page.index('name="TicketDesk.Cells[0]"'):]
priorities = {html.unescape(t).strip(): v for v, t in re.findall(r'<option[^>]*value="([^"]*)"[^>]*>([^<]*)</option>', select[:select.index("</select>")])}
# Cell index = 3 * impact + urgency, with Low = 0, Medium = 1, High = 2.
for cell, name in ((8, "Urgent"), (7, "High"), (5, "High"), (4, "Normal"), (0, "Low")):
    values["TicketDesk.Cells[%d]" % cell] = [priorities[name]]
r = s.post(url + link, data=flat(values))
print("matrix", r.status_code, r.url)

# --- an internal note with a file on ticket 6 --------------------------------------------------------------
listing = s.get(url + "/Admin/tickets").text
six = re.search(r'href="/Admin/ticket/([a-z0-9]+)"><span class="text-muted">T-6</span>', listing).group(1)
page = s.get(url + "/Admin/ticket/" + six).text
token = re.search(r'name="__RequestVerificationToken" type="hidden" value="([^"]+)"', page).group(1)
buffer = io.BytesIO()
Image.new("RGB", (640, 360), (250, 236, 232)).save(buffer, "PNG")
r = s.post(url + "/Admin/ticket/%s/reply" % six, data={"__RequestVerificationToken": token, "isInternal": "true", "body": "The error the printer shows.", "setStatusId": ""},
           files={"files": ("printer-error.png", buffer.getvalue(), "image/png")})
print("note", r.status_code, r.url)
