# Exchange rates

**Feature:** `CrestApps.OrchardCore.ExchangeRates` (Exchange Rates)

The reporting currency and the provider choice under **Settings > Commerce > Exchange Rates** (**Reporting currency**,
**Fetch rates from**, **Currencies to fetch**), the list under **Commerce > Exchange Rates** (**Add Exchange Rate**,
the card **The Rate** with **Currency**, **Converts to**, **Rate** and **From**, one rate per pair and day, **Edit**
and **Delete**), and where a rate ends up: an invoice in euros is issued and its ledger transaction shows **Exchange
rate**. Invoices, the ledger and the Report Builder have their own videos and are named in one clause. The video shows
the admin only: no code or configuration files.

## Recording it again

Setup recipe **OnlineStore**, site name **Contoso**. Enable **Exchange Rates** (`CrestApps.OrchardCore.ExchangeRates`)
and **Invoicing** (`CrestApps.OrchardCore.Invoicing`, which turns on Transactions). No rate provider ships with the
product, so **Fetch rates from** offers only **Nowhere: rates are entered by hand**; nothing contacts an outside
service.

Seed data (exact values in `shots.md`): the customer **Jamie Chen**, one draft invoice in `EUR` for that customer, and
no exchange rates and no reporting currency before the first clip (both are entered on camera).

Clips, in order: `03-settings`, `04-add`, `05-list`, `06-used` (chapters 01, 02 and 07 are slides). The invoice of
`06-used` must be issued on camera after the rates of `04-add` and `05-list` exist.

## What the recording session did

- Started from a fresh OnlineStore site (Contoso, Blue scheme) with Exchange Rates and Invoicing turned on. Before the capture, off camera: the customer Jamie Chen (`jamie.chen@example.com`) and one draft invoice in EUR (Consulting, 10 hours, quantity 10 at 100.00) were created. The exchange rate settings and the rate list were empty.
- The clips run in order on one copy of the site: `03-settings` saves USD and `EUR, GBP`; `04-add` adds the euro rate for the first of the month (1.08); `05-list` adds the pound rate off camera, then today's euro rate (1.09), the refused duplicate, the Edit form and the Delete of today's rate; `06-used` issues the invoice and opens its ledger transaction.
- The **Fetch rates from** list is opened as an open list (a native select does not show in a recording): it holds the single option "Nowhere: rates are entered by hand".
- The Search box of the rates list does not filter: a search for `GBP` still lists every rate (a rate stores no name). Search was therefore not recorded, and the sentence about it was removed from the narration of `list-4`; that clip now holds on the badges of a row.
- After the delete of today's rate, the rate that holds on the issue day is 1.08, as the narration says; the transaction's Exchange rate row reads "1 EUR = 1.08 USD".
