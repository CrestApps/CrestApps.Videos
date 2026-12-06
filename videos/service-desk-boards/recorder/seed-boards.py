"""Prepares the tickets of the boards video over HTTP: the ticket T-2 is moved to Open (it is New after the earlier videos).
usage: python seed-boards.py <site url>   (needs requests and C:/cavideo/r4/site.py)."""
import importlib.util, re, sys, html
import requests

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
ticket = re.search(r'href="/Admin/ticket/([a-z0-9]+)"><span class="text-muted">T-2</span>', listing).group(1)
page = admin.get(url + "/Admin/ticket/" + ticket).text
statuses = options(page, "ticket-status")


def loaded(n):
    m = re.search(r'name="loaded.%s" value="([^"]*)"' % n, page)
    return m.group(1) if m else ""


data = {"__RequestVerificationToken": token(page)}
for n in ("StatusId", "PriorityId", "DeskId", "TeamId", "AssigneeId"):
    data["loaded." + n] = loaded(n)
    data[n] = loaded(n)
data["StatusId"] = statuses["Open"]
r = admin.post(url + "/Admin/ticket/%s/update" % ticket, data=data)
print("T-2 to Open", r.status_code)
