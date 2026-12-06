"""Seeds the data of the answer-a-ticket video over HTTP: an earlier internal note by jamie with a small file on ticket 1,
and the closed ticket "Update my e-mail address". usage: python seed-answer.py <site url>
(needs requests, Pillow and C:/cavideo/r4/site.py; jamie's password is the batch's usual one)."""
import importlib.util, io, re, sys, html
import requests
from PIL import Image

sys.stdout.reconfigure(encoding="utf-8")
spec = importlib.util.spec_from_file_location("sitepy", "C:/cavideo/r4/site.py")
site = importlib.util.module_from_spec(spec)
spec.loader.exec_module(site)
url = sys.argv[1].rstrip("/")


def options(page, element_id):
    i = page.index('id="%s"' % element_id)
    j = page.index("</select>", i)
    return {html.unescape(re.sub(r"\s+", " ", t)).strip().replace("\xa0", ""): v
            for v, t in re.findall(r'<option[^>]*value="([^"]*)"[^>]*>([^<]*)</option>', page[i:j])}


def token(page):
    return re.search(r'name="__RequestVerificationToken" type="hidden" value="([^"]+)"', page).group(1)


admin = requests.Session()
admin.trust_env = False
site.login(admin, url)

listing = admin.get(url + "/Admin/tickets").text
one = re.search(r'href="/Admin/ticket/([a-z0-9]+)"><span class="text-muted">T-1</span>', listing).group(1)

# A small picture, for the file of the note.
buffer = io.BytesIO()
Image.new("RGB", (640, 360), (232, 240, 250)).save(buffer, "PNG")

jamie = requests.Session()
jamie.trust_env = False
site.USER = "jamie"
site.login(jamie, url)
page = jamie.get(url + "/Admin/ticket/" + one).text
r = jamie.post(url + "/Admin/ticket/%s/reply" % one,
               data={"__RequestVerificationToken": token(page), "isInternal": "true", "body": "Asked the customer to clear the browser cache.", "setStatusId": ""},
               files={"files": ("screenshot.png", buffer.getvalue(), "image/png")})
print("note", r.status_code, r.url)

# The closed ticket.
form = admin.get(url + "/Admin/tickets/new/Ticket").text
desks = options(form, "DeskId")
priorities = options(form, "PriorityId")
r = admin.post(url + "/Admin/tickets/new/Ticket", data={
    "__RequestVerificationToken": token(form), "Requester": "", "RequesterName": "Alex Rivera", "RequesterEmail": "alex@example.com",
    "DeskId": desks["Support"], "PriorityId": priorities["Normal"], "TitlePart.Title": "Update my e-mail address",
    "Body": "Please change the e-mail address on my account to alex.rivera@example.com."})
ticket = r.url.rstrip("/").split("/")[-1]
for status in ("Solved", "Closed"):
    page = admin.get(url + "/Admin/ticket/" + ticket).text
    statuses = options(page, "ticket-status")

    def loaded(n):
        m = re.search(r'name="loaded.%s" value="([^"]*)"' % n, page)
        return m.group(1) if m else ""

    data = {"__RequestVerificationToken": token(page)}
    for n in ("StatusId", "PriorityId", "DeskId", "TeamId", "AssigneeId"):
        data["loaded." + n] = loaded(n)
        data[n] = loaded(n)
    data["StatusId"] = statuses[status]
    r = admin.post(url + "/Admin/ticket/%s/update" % ticket, data=data)
    print(status, r.status_code)
