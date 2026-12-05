"""Builds seed.recipe.json: the content types and items the Advanced SEO videos record on (Event, Article, Recipe)."""
import json

def part(name, position, settings=None):
    s = {"ContentTypePartSettings": {"Position": str(position)}}
    s.update(settings or {})
    return {"PartName": name, "Name": name, "Settings": s}

def common(position_start=0, schema=None, extra=None):
    parts = [
        part("TitlePart", position_start, {"TitlePartSettings": {"RenderTitle": True}}),
        part("AutoroutePart", position_start + 1, {"AutoroutePartSettings": {"AllowCustomPath": True, "Pattern": "{{ Model.ContentItem | display_text | slugify }}", "ShowHomepageOption": False}}),
        part("HtmlBodyPart", position_start + 2, {"HtmlBodyPartSettings": {"SanitizeHtml": True}}),
    ]
    parts += extra or []
    if schema:
        parts.append(part("SchemaOrgPart", position_start + 6, {"SchemaOrgPartSettings": schema}))
    return parts

def ctype(name, parts, listable=True, draftable=True):
    return {"Name": name, "DisplayName": name, "Settings": {"ContentTypeSettings": {"Creatable": True, "Listable": listable, "Draftable": draftable, "Versionable": draftable, "Securable": False}}, "ContentTypePartDefinitionRecords": parts}

types = [
    ctype("Event", common(0, extra=[part("Event", 3)])),
    ctype("Article", common(0)),
    ctype("Recipe", common(0, schema={"SchemaType": "Recipe", "Properties": [{"Name": "totalTime", "Source": "Content", "Value": "Field:Recipe.CookingTime"}]}), draftable=False),
]
parts = [{"Name": "Event", "Settings": {}, "ContentPartFieldDefinitionRecords": [
    {"FieldName": "DateTimeField", "Name": "StartDate", "Settings": {"ContentPartFieldSettings": {"DisplayName": "Start date", "Position": "0"}, "DateTimeFieldSettings": {"Hint": "", "Required": False}}}]}]

def item(i, ctype_, title, path, html, extra=None):
    ci = {"ContentItemId": f"4seo{i:02d}vid00000000000000000a"[:26], "ContentItemVersionId": f"4seov{i:02d}vid0000000000000000a"[:26],
          "ContentType": ctype_, "DisplayText": title, "Latest": True, "Published": True, "Owner": "admin", "Author": "admin",
          "TitlePart": {"Title": title}, "AutoroutePart": {"Path": path, "SetHomepage": False},
          "HtmlBodyPart": {"Html": html}}
    ci.update(extra or {})
    return ci

content = [
    item(1, "Event", "Spring Open House", "spring-open-house", "<p>Meet the Contoso team, try the spring range and bring your questions.</p>", {"Event": {"StartDate": {"Value": "2027-04-17T14:00:00Z"}}}),
    item(2, "Recipe", "Lemon cake", "lemon-cake", "<p>A light lemon cake with a sugar glaze. Bake it the day before a visit.</p><p>Serve with tea.</p>", {"SchemaOrgPart": {"Disabled": False, "Values": {}}}),
    item(3, "Article", "Returns policy", "returns-policy", "<p>You can return any item within 30 days of delivery.</p><p>Keep the receipt with the item.</p>"),
    item(4, "Article", "Opening hours", "opening-hours", "<p>The Contoso store is open every day from 9 to 5.</p><p>Closed on public holidays.</p>"),
]
recipe = {"name": "AdvancedSeoVideoSeed", "displayName": "Advanced SEO video seed", "description": "Fake content for the Advanced SEO videos.", "author": "CrestApps", "website": "https://orchardcore.crestapps.com", "version": "1.0.0", "issetuprecipe": False, "categories": [], "tags": [],
    "steps": [{"name": "ContentDefinition", "ContentTypes": types, "ContentParts": parts}, {"name": "content", "data": content}]}
json.dump(recipe, open("seed.recipe.json", "w"), indent=2)
