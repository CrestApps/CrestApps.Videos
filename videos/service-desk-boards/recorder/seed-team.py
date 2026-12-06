"""Makes the admin a member of the team IT Help Desk: a staff member with the admin's e-mail, in that team. A board shared with a team is
shown only to the team's members, so without this the admin would not see the board they share with IT Help Desk.
usage: python seed-team.py <site url>   (needs requests and C:/cavideo/r4/site.py)."""
import importlib.util, html, re, sys
import requests

sys.stdout.reconfigure(encoding="utf-8")
spec = importlib.util.spec_from_file_location("sitepy", "C:/cavideo/r4/site.py")
site = importlib.util.module_from_spec(spec)
spec.loader.exec_module(site)
url = sys.argv[1].rstrip("/")

admin = requests.Session()
admin.trust_env = False
site.login(admin, url)
teams = admin.get(url + "/Admin/teams").text
team = re.search(r'IT Help Desk.*?href="/Admin/teams/edit/([a-z0-9]+)"', teams, re.S).group(1)

target = sys.argv[2] if len(sys.argv) > 2 else "/Admin/staff/edit"
page = admin.get(url + target).text
start = page.index('name="StaffMember.DisplayName"')
form = page[page.rindex("<form", 0, start):]
form = form[:form.index("</form>")]

data = {}
for m in re.finditer(r"<input[^>]*>", form):
    tag = m.group(0)
    name = re.search(r'name="([^"]*)"', tag)
    if not name:
        continue
    kind = re.search(r'type="([^"]*)"', tag)
    if kind and kind.group(1) in ("checkbox", "radio") and "checked" not in tag:
        continue
    value = re.search(r'value="([^"]*)"', tag)
    data.setdefault(name.group(1), html.unescape(value.group(1)) if value else "")
for m in re.finditer(r"<select[^>]*name=\"([^\"]*)\"[^>]*>(.*?)</select>", form, re.S):
    chosen = re.search(r'<option[^>]*selected[^>]*value="([^"]*)"', m.group(2)) or re.search(r'<option[^>]*value="([^"]*)"[^>]*selected', m.group(2))
    first = re.search(r'<option[^>]*value="([^"]*)"', m.group(2))
    data[m.group(1)] = (chosen or first).group(1) if (chosen or first) else ""
data["__RequestVerificationToken"] = re.search(r'name="__RequestVerificationToken" type="hidden" value="([^"]+)"', page).group(1)
data["StaffMember.DisplayName"] = "Admin"
data["StaffMember.Email"] = "admin@example.com"
data["StaffTeams.Memberships[0].TeamId"] = team
users = admin.get(url + "/Admin/Users/Index").text
data["StaffMember.UserId"] = re.search(r'href="/Admin/Users/Edit/([a-z0-9]+)[^"]*"[^>]*>\s*admin\s*</a>', users).group(1)
r = admin.post(url + target, data=data, allow_redirects=False)
print("staff", r.status_code, r.headers.get("Location"))
