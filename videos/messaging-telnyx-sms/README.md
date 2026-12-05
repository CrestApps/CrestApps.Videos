# Text messages with Telnyx

**Feature:** `CrestApps.OrchardCore.Telnyx.Sms` (Telnyx SMS)

The **Telnyx** tab of **Settings > Communication > SMS**: **Enable the Telnyx SMS provider**, the guide **Where to
find these values in Telnyx**, **API key**, **Messaging profile id**, **Public Key**, **Webhook URL** and **API base
URL**; choosing Telnyx as the **Default SMS provider**; and naming Telnyx as the **Provider** of one number on its
address. The rest of the text-message setup (`messaging-setup`, recorded with the Twilio tab), the Telnyx tab for
calls (`telephony-telnyx-settings`) and buying numbers (`telephony-telnyx-numbers`) have their own videos. The video
shows the admin only: no code or configuration files.

## Recording it again

A fresh Contoso site (**Blank** recipe, `admin`, `Password1!`) behind the dead proxy, with these features on first
(**Tools > Features**): **SMS Messaging Channel** (`CrestApps.OrchardCore.Omnichannel.Messaging.Sms`, which brings the SMS
settings and the Omnichannel Addresses) and **Deployment** (`OrchardCore.Deployment`). Leave **Telnyx SMS** off: `03-tab`
enables it on camera. Then, off camera:

- **Settings > General > Base url**: `https://contoso.example.com`, so the **Webhook URL** on the Telnyx tab is a
  public-looking address.
- **Interaction Center > Management > Omnichannel Addresses > Add Address > Phone number**: name `Contoso texts`, phone
  number `+14155550134` (a number such as `+1 555 0134` is refused as invalid), used for **Text messages (SMS)**.
- **Tools > Deployments > Plans**: an empty plan named `Copy phone settings`.

Copy the site's `App_Data` aside, then record the four clips in order (`03-tab`, `04-webhook`, `05-default`, `06-deploy`) in
one run: `03-tab` turns the feature on, `04-webhook` saves the Telnyx tab, and `05-default` and `06-deploy` use what it
saved. To record one again, put the copy back and record the clips before it too. The API key (`demo-key-not-real`) and
the public key (`ZGVtby1wdWJsaWMta2V5LW5vdC1yZWFs`) are made up; never type a real key.

**What cannot be recorded:** the site has no Telnyx account and contacts no provider, so no text is sent or received and
the buttons of the guide that open the Telnyx portal are not clicked (the clip only points at them). The Webhook URL box
has no copy button, so the narration's "copy it" is said over the box. The settings are saved once, in `04-webhook`; the
**Provider** of the address is chosen in `05-default` and not saved.
