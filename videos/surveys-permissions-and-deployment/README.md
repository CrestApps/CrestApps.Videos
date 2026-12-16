# Surveys: permissions and deployment

**Feature:** `CrestApps.OrchardCore.Surveys`

Why permissions and deployment matter for surveys, the **Surveys** section of a role with every permission, what the **Administrator**, **Editor** and **Authenticated** roles start with, the survey steps of a deployment plan (**Surveys**, **Survey Templates**, **Question Banks**, **Survey Responses**, **Survey Accommodations**, **Survey Invitations**) with **Export all**, **Choose** and **Include link tokens and passwords**, the recipe **Surveys: samples**, the **Surveys** events of the audit trail, the two notifications, and one sentence each on the Surveys API and webhooks. The video shows the admin only: no code or configuration files.

## Recording it again

Site: setup recipe **Blank**, site name **Contoso**, user `admin`, the Blue admin scheme, behind the dead proxy. Nothing in this video contacts an outside service.
Features: **Surveys**, **Survey Invitations**, **Deployment**, **Audit Trail**, **Notifications**. Run the recipe **Surveys: samples** off camera (the recipe list is only shown).

Seed data (the exact values are in `shots.md` of the content package): the role **Survey author** with no permission ticked, the deployment plan **Surveys to production** with no step, and one notification "A response to Onboarding quiz needs grading" for `admin` (from the quiz and response of the `surveys-ai` seed).

Seed details: the role **Survey author** is made on **Access Control > Roles > Add Role** (name and description, **Create**); the plan **Surveys to production** on **Tools > Deployments > Plans > Add Deployment Plan**. The unread notification already exists in the `surveys` site from the earlier videos ("A response to Onboarding quiz needs grading", from the Onboarding quiz response). Keep the Surveys API feature **off**: `06-more` shows it in the feature list as Disabled, because the narration only names it.

Screen notes: the role editor has a **Search permissions** box and the **Surveys (CrestApps.OrchardCore.Surveys)** section lists the permissions alphabetically, **Export survey responses with respondent identity** first (with a **Security Critical** tag). **Add Step** opens a dialog with the step categories on the left (the **Surveys** category holds the six survey steps). The Audit Trail settings are under **Settings > Audit Trail**, tab **Events**, band **Surveys**, which lists 17 survey events (the narration names eight of them). The clips tick **Manage own surveys**, **Publish, restore and close own surveys**, **View responses of own surveys**, **Grade responses of own surveys** and **View question banks** and save; the deployment clip adds the **Surveys** step (**Export all** cleared, two surveys chosen) and the **Survey Responses** step (all surveys).

Docs and possible bugs (from the shot list): the user manual has no page on survey permissions; `modules/surveys/recipes-and-deployment.md` calls the Surveys step option **Include secrets** (the screen says **Include link tokens and passwords**); `modules/surveys/workflows.md` lists the audit events without **Survey invitations exported**, **Survey accommodations exported** and **Survey export refused**.

Clips, in order: `03-permissions`, `04-roles`, `05-deployment`, `06-more`. Nothing is saved on camera except the role's ticks; copy the site's `App_Data` aside after seeding (`snap`) and restore it before another take.
