"""Seeds the account Fabrikam Dental with two tickets from its Tickets tab, over HTTP, as admin, and the protected
information of ticket 4. usage: python seed-account.py <site url>  (needs requests and C:/cavideo/r4/site.py)."""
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


def token(page):
    return re.search(r'name="__RequestVerificationToken" type="hidden" value="([^"]+)"', page).group(1)


# Protected information of ticket 4.
listing = s.get(url + "/Admin/tickets").text
four = re.search(r'href="/Admin/ticket/([a-z0-9]+)"[^>]*>\s*(?:<[^>]+>\s*)*T-4\b', listing)
four = four.group(1) if four else re.findall(r'href="/Admin/ticket/([a-z0-9]+)"', listing)[3]
page = s.get(url + "/Admin/ticket/" + four).text
r = s.post(url + "/Admin/ticket/%s/protected/add" % four, data={"__RequestVerificationToken": token(page), "label": "Reports login", "value": "demo-only-value"})
print("protected", r.status_code)

# The account (Accounts must be on) and its two tickets.
create = url + "/Admin/Contents/ContentTypes/Account/Create"
form = s.get(create).text
s.post(create, data={"__RequestVerificationToken": re.findall(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"', form)[0],
                     "TitlePart.Title": "Fabrikam Dental", "submit.Publish": "submit.Publish"})
accounts = s.get(url + "/Admin/Contents/ContentItems/Account").text
account = re.search(r'href="/Admin/Contents/ContentItems/([a-z0-9]+)/Display[^"]*"[^>]*>\s*Fabrikam Dental', accounts).group(1)
new_url = url + "/Admin/tickets/new/Ticket?accountId=" + account
for subject, body, solved in (("Billing portal shows last year's invoices", "The invoices page of the billing portal lists last year's invoices and none of this year's.", False),
                              ("Add a second location to our account", "We are opening a second clinic and would like it on the same account.", True)):
    form = s.get(new_url).text
    desks = options(form, "DeskId")
    priorities = options(form, "PriorityId")
    data = {"__RequestVerificationToken": token(form), "Requester": "", "RequesterName": "Dana Brooks", "RequesterEmail": "dana@example.com",
            "DeskId": desks["Support"], "PriorityId": priorities["Normal"], "TitlePart.Title": subject, "Body": body}
    r = s.post(new_url, data=data)
    ticket_id = r.url.rstrip("/").split("/")[-1]
    print("ticket", subject, r.status_code, r.url)
    if solved:
        page = s.get(url + "/Admin/ticket/" + ticket_id).text
        statuses = options(page, "ticket-status")
        def loaded(n):
            m = re.search(r'name="loaded.%s" value="([^"]*)"' % n, page)
            return m.group(1) if m else ""
        data = {"__RequestVerificationToken": token(page), "StatusId": statuses["Solved"]}
        for n in ("StatusId", "PriorityId", "DeskId", "TeamId", "AssigneeId"):
            data["loaded." + n] = loaded(n)
            if n != "StatusId":
                data[n] = loaded(n)
        r = s.post(url + "/Admin/ticket/%s/update" % ticket_id, data=data)
        print("solved", r.status_code, r.url)
