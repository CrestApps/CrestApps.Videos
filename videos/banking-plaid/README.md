# Plaid

**Feature:** `CrestApps.OrchardCore.Plaid`

Why linking a bank beats typing account numbers, how Plaid Bank Account Linking and Plaid Transfer share one setup,
and how to add the secret, fill in Settings, Plaid, read the webhook URL, test the connection, find the three link
buttons, set the Plaid Transfer options, and batch and release payments by Plaid Transfer (ACH). The site has no
connection to Plaid: the video shows the settings and what each page answers, and explains the Plaid window on
slides. No code or configuration files. The title, description, tags and chapters YouTube shows are in `video.json`.

## Recording it again

Fake data only; the client id and the secret are made-up values and Plaid is never reached. Last of four videos on
one site, after `banking-direct-deposit`.

1. Start from the site the earlier videos left, with **Jamie Chen's Checking** set back to Verified.
2. Enable **Plaid Bank Account Linking** (`CrestApps.OrchardCore.Plaid`); enable **Plaid Transfer**
   (`CrestApps.OrchardCore.Plaid.Transfer`) before `06-transfer`. Keep Direct Deposit on.
3. Seed two pending ACH payments: **Priya Patel** 900.00 and **Jamie Chen** 640.00.
4. Record the clips in order: `03-settings`, `04-link`, `06-transfer`, `07-send`. Chapter `05` is slides.

## Notes from the take

- No narration was changed: every step matches the screen, including "Plaid could not be reached from this server."
  after **Test the Connection** and "The bank can't be linked: Plaid did not answer. Try again in a moment." after
  **Link With Plaid**.
- **Plaid.Secret** is a *Text Secret* made on camera in **Tools, Security, Secrets** (the value is typed into a masked
  box); **Priya Patel's Checking** and **Jamie Chen's Checking** are set to Verified off camera first, because the
  Direct Deposit take leaves them Unverified.
- `plink-2` is the one clip that changes user: it opens as `jamie.chen` (`state-jamie.chen.json`, made by `prepare`, not
  committed) and takes over the administrator's cookies for the second half.
- The **Method** list of the Disbursements page is only opened; a native list is not drawn by the browser.
- After batching, the two rows still read **Bank file (ACH)** on their **Sent by** badge although the batch is sent by
  **Plaid Transfer (ACH)** (the batch row has the right badge).
- The Direct Deposit take's duplicate **Priya Patel's Checking** record (see that video's README) is still in the
  **Bank Accounts** list; this video does not show that list.
- The take leaves Plaid "set up" with made-up values and one **Open** batch of 1,540.00 USD sent by Plaid Transfer
  (ACH); empty **Client id** and cancel the batch before another video is recorded on this site.

