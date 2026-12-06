"""Adds the permission View all tickets to the role Support Agent over HTTP, as admin. usage: python seed-role.py <site url>"""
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
edit = url + "/Admin/Roles/Edit/Support%20Agent"
page = s.get(edit).text
i = page.index('name="Checkbox.ViewAllTickets"')
j = page.rfind("<form", 0, i)
form = page[j:page.index("</form>", i)]
data = []
for tag in re.findall(r"<input[^>]*>", form):
    name = re.search(r'name="([^"]+)"', tag)
    if not name or name[1].startswith("Effective."):
        continue
    kind = (re.search(r'type="([^"]+)"', tag) or [None, "text"])[1]
    value = html.unescape((re.search(r'value="([^"]*)"', tag) or [None, ""])[1])
    if kind in ("checkbox", "radio") and "checked" not in tag:
        continue
    data.append((name[1], value))
if ("Checkbox.ViewAllTickets", "true") not in data:
    data.append(("Checkbox.ViewAllTickets", "true"))
r = s.post(edit, data=data)
print("role", r.status_code, r.url)
