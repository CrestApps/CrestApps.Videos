# Makes warehouse-housekeeping.mbz (a made-up Moodle backup) in the current folder; the recorder uploads it.
import zipfile

N = "$@NULL@$"
H = '<?xml version="1.0" encoding="UTF-8"?>\n'
files = {}

files["moodle_backup.xml"] = H + f"""<moodle_backup>
  <information>
    <name>warehouse-housekeeping.mbz</name>
    <moodle_release>4.1</moodle_release>
    <original_wwwroot>https://moodle.example.com</original_wwwroot>
    <original_site_identifier_hash>contoso0000000000000000000000001</original_site_identifier_hash>
    <original_course_id>7</original_course_id>
    <original_course_fullname>Warehouse Housekeeping</original_course_fullname>
    <original_course_shortname>HOUSE-101</original_course_shortname>
    <original_course_contextid>25</original_course_contextid>
    <details><detail backup_id="b1"><type>course</type><format>moodle2</format><interactive>1</interactive><mode>10</mode></detail></details>
    <contents>
      <activities>
        <activity><moduleid>11</moduleid><sectionid>101</sectionid><modulename>page</modulename><title>Why Housekeeping Matters</title><directory>activities/page_11</directory></activity>
        <activity><moduleid>12</moduleid><sectionid>102</sectionid><modulename>url</modulename><title>Housekeeping Checklist</title><directory>activities/url_12</directory></activity>
        <activity><moduleid>13</moduleid><sectionid>102</sectionid><modulename>forum</modulename><title>Questions and Answers</title><directory>activities/forum_13</directory></activity>
      </activities>
      <sections>
        <section><sectionid>101</sectionid><title>1</title><directory>sections/section_101</directory></section>
        <section><sectionid>102</sectionid><title>2</title><directory>sections/section_102</directory></section>
      </sections>
      <course><courseid>7</courseid><title>HOUSE-101</title><directory>course</directory></course>
    </contents>
    <settings></settings>
  </information>
</moodle_backup>
"""

files["course/course.xml"] = H + f"""<course id="7" contextid="25">
  <shortname>HOUSE-101</shortname>
  <fullname>Warehouse Housekeeping</fullname>
  <idnumber></idnumber>
  <summary>&lt;p&gt;Keep aisles, docks and work areas clear and safe.&lt;/p&gt;</summary>
  <summaryformat>1</summaryformat>
  <format>topics</format>
  <startdate>0</startdate>
  <enddate>0</enddate>
  <visible>1</visible>
  <enablecompletion>1</enablecompletion>
  <category id="3"><name>Safety</name><description>{N}</description></category>
  <tags></tags>
</course>
"""

files["course/enrolments.xml"] = H + f"""<enrolments>
  <enrols>
    <enrol id="10"><enrol>manual</enrol><status>0</status><name>{N}</name><enrolperiod>0</enrolperiod><password>{N}</password><roleid>5</roleid><customint6>1</customint6><user_enrolments></user_enrolments></enrol>
    <enrol id="11"><enrol>self</enrol><status>0</status><name>{N}</name><enrolperiod>0</enrolperiod><password>not-imported</password><roleid>5</roleid><customint6>1</customint6><user_enrolments></user_enrolments></enrol>
  </enrols>
</enrolments>
"""

files["course/completion.xml"] = H + f"""<course_completion>
  <course_completion_criteria id="1"><course>7</course><criteriatype>4</criteriatype><module>page</module><moduleinstance>11</moduleinstance><gradepass>{N}</gradepass><role>{N}</role><course_completion_crit_completions></course_completion_crit_completions></course_completion_criteria>
  <course_completion_criteria id="2"><course>7</course><criteriatype>4</criteriatype><module>url</module><moduleinstance>12</moduleinstance><gradepass>{N}</gradepass><role>{N}</role><course_completion_crit_completions></course_completion_crit_completions></course_completion_criteria>
  <course_completion_aggr_methd id="1"><course>7</course><criteriatype>{N}</criteriatype><method>1</method><value>{N}</value></course_completion_aggr_methd>
</course_completion>
"""


def section(sid, number, name, sequence):
    files[f"sections/section_{sid}/section.xml"] = H + f"""<section id="{sid}">
  <number>{number}</number>
  <name>{name}</name>
  <summary></summary>
  <summaryformat>1</summaryformat>
  <sequence>{sequence}</sequence>
  <visible>1</visible>
  <availabilityjson>{N}</availabilityjson>
</section>
"""


def activity(cmid, module, sid, number, name, fields, completion):
    folder = f"activities/{module}_{cmid}"
    files[f"{folder}/module.xml"] = H + f"""<module id="{cmid}" version="2023042400">
  <modulename>{module}</modulename>
  <sectionid>{sid}</sectionid>
  <sectionnumber>{number}</sectionnumber>
  <idnumber></idnumber>
  <visible>1</visible>
  <visibleoncoursepage>1</visibleoncoursepage>
  <completion>{completion}</completion>
  <completiongradeitemnumber>{N}</completiongradeitemnumber>
  <completionpassgrade>0</completionpassgrade>
  <completionview>{1 if completion == 2 else 0}</completionview>
  <completionexpected>0</completionexpected>
  <availability>{N}</availability>
</module>
"""
    body = "".join(f"    <{key}>{value}</{key}>\n" for key, value in fields.items())
    files[f"{folder}/{module}.xml"] = H + f"""<activity id="{cmid + 1000}" moduleid="{cmid}" modulename="{module}" contextid="{cmid + 40}">
  <{module} id="{cmid + 1000}">
    <name>{name}</name>
{body}  </{module}>
</activity>
"""
    files[f"{folder}/inforef.xml"] = H + "<inforef></inforef>\n"


section(101, 1, "Before You Start", "11")
section(102, 2, "Daily Routine", "12,13")
activity(11, "page", 101, 1, "Why Housekeeping Matters", {
    "intro": "",
    "content": "&lt;p&gt;Most slips, trips and falls start with something left in the way. A clear floor is the first safety rule.&lt;/p&gt;",
    "contentformat": "1",
}, completion=2)
activity(12, "url", 102, 2, "Housekeeping Checklist", {
    "intro": "&lt;p&gt;Use the checklist at the end of every shift.&lt;/p&gt;",
    "externalurl": "https://example.com/housekeeping-checklist",
    "display": "0",
}, completion=1)
activity(13, "forum", 102, 2, "Questions and Answers", {"intro": "", "type": "general"}, completion=0)

with zipfile.ZipFile("warehouse-housekeeping.mbz", "w", zipfile.ZIP_DEFLATED) as archive:
    for path, text in files.items():
        archive.writestr(path, text)
