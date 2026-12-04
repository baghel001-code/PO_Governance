# VMM PO Governance Platform — User Manual

**For:** buyers, category heads, planners and administrators · **System:** PO Governance portal (current version) ·
**Date:** 27 Oct 2026

The PO Governance Platform checks a purchase order **before it is raised**: it looks at stock, open POs, sales and the
plan for that article and colour, and says whether the quantity is safe, should be reduced, needs the category head's
approval, or should not be raised. Planners use it to review all open POs at once, and SAP can ask it the same question
automatically when a PO is released.

> Screens in this manual were taken on a test system with demo data and demo users (Ravi Kumar — buyer, Priya Sharma —
> category head). Your numbers will differ.

---

## Contents

1. [Getting started (everyone)](#1-getting-started-everyone)
2. [Who can do what](#2-who-can-do-what)
3. [Buyer guide](#3-buyer-guide)
4. [Category head guide](#4-category-head-guide)
5. [Planner guide](#5-planner-guide)
6. [Administrator guide](#6-administrator-guide)
7. [Verdict page (link from SAP)](#7-verdict-page-link-from-sap)
8. [Reference: decisions, terms, messages](#8-reference-decisions-terms-messages)

---

## 1. Getting started (everyone)

### 1.1 Sign in

![Sign-in page](img/01-sign-in.png)

1. Open the portal address your administrator gave you (for example `http://<server>:8177`).
2. Enter your **Employee ID** and your **password** (your company password).
3. Type the **security code** shown in the picture (3 characters, not case-sensitive; ↻ shows a new picture). A new
   picture appears after every attempt.
4. Tick **Keep me signed in** if the browser should remember you after it is closed, then click **Sign in**.

Good to know:

- **Only employees registered by the administrator can sign in.** A valid company account alone does not give access: if
  you are not registered, the answer is "Employee ID or password is incorrect" — ask the administrator to add you.
- Your **email does not work** as the sign-in ID ("Sign in with your Employee ID and password.").
- After **5 wrong passwords** your account is locked here for **15 minutes** ("Too many wrong attempts — locked for 15
  minutes."). The administrator can unlock you earlier. The company account has its own lock: "Your account is locked…" — unlock
  it in the company portal or wait about 30 minutes.
- **One device at a time.** Signing in on another computer or browser signs out the first one ("You were signed out
  because your account was signed in on another device."); the new one shows "You were signed in on another device —
  that session has been signed out."
- **Idle time-out.** After **30 minutes** without using the portal you are signed out; a minute before, a box asks
  **Stay signed in** or **Sign out**. Working in another tab of the portal counts as activity. After **12 hours** you are
  signed out even when active.
- **When the administrator changes you.** If your roles are changed, your account is deactivated or your Employee ID is
  linked, you are signed out within a minute and asked to sign in again (the sign-in page says why).
- **Forgot your password?** Use **Forgot password?** on the sign-in page — the portal keeps no password for you, so
  the administrator cannot reset it here.

### 1.2 Change your password

Your password is your **company password**: change it in the company portal. User menu → **🔑 Change password** is not
shown for employees (the page only points to the company portal).

*Only for the built-in administrator account (email sign-in, see 6.1) and for servers in "Local" sign-in mode:* the
page **Set your own password** / **Change your password** asks for the current password (1234 the first time) and a
new one — at least **8 characters**, with **at least one letter and one number**, not the default password and not
your email.

### 1.3 The screen

| Part | What it does |
|---|---|
| **Top bar tabs** | The pages you may use (see section 2). The ✅ Approvals tab shows a red count of requests waiting for you. |
| **View badge** | "Category View" or "Planner View" next to the logo. Planners and admins can switch (user menu → **⇄ Switch to Category view / Planner view**); everyone else always has the Category view. |
| **Status pill** "● Shared · 2026-10-27" | Shows the server date and that you are connected. "Server unreachable" = the server is not answering; wait or tell IT. |
| **User menu** "Name (role) ▾" | 💬 Feedback, ⏻ Sign out — plus admin pages for administrators (🔑 Change password only for the built-in admin account). |
| **"New data on the server." banner** | A planner uploaded new files or changed parameters. Click **Load now** to work with the new data. |
| **VMM Assistant** (round button, bottom right) | Ask questions about the results you see, e.g. "why was X blocked?". It only answers from data in your session and never changes a decision. Only shown if AI is switched on for your server. |

### 1.4 Feedback

User menu → **💬 Feedback**. Choose **Type** (Problem / Suggestion / Question / Data looks wrong) and **Screen**, add the
article (GM) and colour if it is about a result, write what happened, optionally rate the tool 1–5, and click **Send
feedback**. Your earlier feedback and the administrator's reply are listed below the form.

![Feedback](img/17-feedback.png)

### 1.5 Help inside the portal

- **❓ How it works** — the complete logic of every rule, with the current parameter values.
- **🎬 How-to Video** — short videos per topic (if installed on your server).

![How it works](img/16-how-it-works.png)

---

## 2. Who can do what

### 2.1 Roles

| Role | Typical user | Main tasks |
|---|---|---|
| **Buyer** | buying team | Check a PO before raising it (New Request); see own requests and results |
| **Category Head** | category heads (Level 3 in the SCR file) | Everything a buyer does, plus **approve or reject Watch List requests** on their own MCs |
| **Planner** | planning team | Load the data files, set parameters, review all open POs (PO Assessment), analytics, approve any Watch List request, clear the day's requests |
| **Admin** | tool administrator | Everything a planner does, plus users and passwords, audit log, backups, feedback replies, SAP interface |

A person can have several roles (shown as e.g. "Admin · Planner"). **Buyers and category heads only see and raise
requests for the Brand × MC × MRP mapped to them in the SCR products file**; for anything else the portal says "This
Brand / MC / MRP is not mapped to you in the SCR products file. Ask the administrator."

### 2.2 Pages by role

| Page | Buyer | Category Head | Planner | Admin |
|---|:-:|:-:|:-:|:-:|
| ✏️ New Request | ✓ | ✓ | ✓ (Category view) | ✓ (Category view) |
| 📄 Requests | ✓ | ✓ | ✓ | ✓ |
| 📊 Insights | ✓ | ✓ | ✓ | ✓ |
| ✅ Approvals | – | ✓ | ✓ | ✓ |
| 🗂 History | ✓ (requests only) | ✓ (requests only) | ✓ | ✓ |
| ❓ How it works · 🎬 How-to Video · 💬 Feedback | ✓ | ✓ | ✓ | ✓ |
| 📂 Data Setup | – | – | ✓ | ✓ |
| 📋 PO Assessment | – | – | ✓ | ✓ |
| 📈 GRC Back Testing | – | – | ✓ | ✓ |
| 👥 Users · Audit log · Backups · All feedback · 🔌 SAP Interface | – | – | – | ✓ |

After signing in, buyers and category heads land on **New Request**; planners and admins on **Data Setup**.

---

## 3. Buyer guide

### 3.1 The daily flow

```
New Request ──► result ──► Auto Allow / Allow ............ raise the PO in SAP (same day)
                       ├─► Single Concept: confirm qty ... raise the confirmed quantity
                       ├─► Watch List ................... wait for the category head's decision (Requests)
                       └─► Hold / Block / Cannot Validate  do not raise; check the reason
```

**Raise the PO in SAP on the same day you validate it.** Quantities approved today are counted against the same colour
for everyone for the rest of the day; from the next day the Pending PO file (F2) takes over.

### 3.2 Check a PO — New Request

![New Request with a Single Concept result](img/02-new-request-single-concept.png)

1. Tab **✏️ New Request**.
2. **Generic Material Code** — type the GM (e.g. `1101000101`). After 3 characters a strip shows the article's Brand
   Type, Division, MC CD, MC Desc, MRP and Flag — check it is the right article.
3. **Colour** — pick from the list (colours with stock, POs or sales for this GM). Not listed? Choose **+ Enter colour
   manually...** and type the colour code.
4. **Delivery Month** — the month the goods arrive.
5. **Proposed Qty (units)** — the quantity you want to order.
6. Click **Validate Request** (or press Enter in the quantity box).

If you see "⚠ Upload required files first: …", the planner has not loaded today's data yet — try again later or tell
the planning team.

### 3.3 Confirm the final quantity (Single Concept articles)

![Confirm Final Quantity](img/03-confirm-quantity.png)

For a Single Concept article with room left ("Max Permissible" above 0) the portal asks **how much you will actually
raise**:

- **You proposed** — your quantity; **Max Permissible** — the most that keeps stock within the norm.
- **Final quantity to raise** is pre-filled with Max Permissible; change it if you want less.
- Click **✓ Confirm Quantity** — or **✕ Don't Raise** if you decide not to order (counted as 0).

The confirmed quantity is what counts for the day (shown as **Raised Qty** on the card).

### 3.4 Read the result

Each request gets a card (newest on top) with a request number, the engine used, the **decision** (coloured pill on
the right) and the **reason**:

| Engine chip | When | What it looks at |
|---|---|---|
| **Single Concept MRP · Colour STR** | GM is in the Universe Master | Stock + open POs + your PO against the sales plan → days of cover ("Colour STR") |
| **Multi Concept MRP · Peer BSR** | GM is in the Best Seller Report | How fast this option sells compared with similar options — same Brand, MC, MRP and Flag (its percentile band: top 20 %, 20–30 %, below 30 %) |
| **New Product** | GM is in neither | New article — allowed |

![Watch List result card](img/04-result-watch-list.png)

The **decisions**:

| Decision | Meaning | What you do |
|---|---|---|
| **Auto Allow** / **Allow** | Within the norms | Raise the PO (at the confirmed quantity for Single Concept) |
| **Watch List** | Borderline — the category head must approve (Single Concept: colour share below 2 %, or no sale in F3). Not used for Multi Concept | Wait; the card shows "⏳ Awaiting <name>". The decision appears in **Requests** |
| **Hold — Don't Raise** (Single Concept) | Stock + open POs already cover more than the norm; the reason shows the Max Permissible (often 0) | Do not raise, or raise at most the quantity shown |
| **Hold — Don't Raise** (Multi Concept) | The option's MC-MRP is not in the Entry / Mid / Fashion mapping: "Planner has not maintained this MC-MRP in the master." | Ask the planner to maintain it, then request again |
| **Exception — B&M Head** (Multi Concept) | The option is in the **20–30 % band** of its peers (new colour: the average of the other colours) and meets its Entry / Mid / Fashion minimum | Type your reason to raise the exception (MRA Level 8) — it goes to the B&M Head for approval — or choose **Don't raise** (nothing is saved) |
| **Block** | Multi Concept: below the top 30 % of its peers, in the top 30 % but below the minimum of its Entry / Mid / Fashion type, a new colour whose other colours average below the top 30 % or below the minimum, or sell-through below 1 %/day after 4+ weeks | Do not raise |
| **Cannot Validate** | The article could not be identified (not in the masters) or the month is invalid | Check the GM and month; tell the planner if the article is missing |

Single Concept cards show the key figures — **Op Stock, Mix %, Daily Rate, Colour STR, Max Permissible** — and
**▼ Show Step-by-Step Computation** explains every step (stock, colour mix, month-by-month stock roll, STR, Max
Permissible). Multi Concept cards show the peer pool, the sell-through vs. the peer average and the **percentile band**
(top 20 % → Allow, 20–30 % → Exception, below 30 % → Block). The card shows **Step 3 — Rank in peer group** (the
percentile, the number of styles and the peer group Brand + MC + MRP + Flag; for a new colour the average of the other colours) on a bar coloured Block (below the top 30 %) · Exception (20–30 %) · Allow (top 20 %), and **Step 4 — EMF
minimum** (the EMF tag, what it was checked on, the sell-thru per day and the result).

**Multi Concept rule** — for articles not in the Universe Master (Step 1: 19 Nov, Step 2: 20 Nov, Step 3: 23 Nov 2026):

- The option is placed by its position among similar options (same **Brand**, MC, MRP and Flag) on its per-day
  sell-through of the first 3 weeks — the share of those options selling at or below it:
  - **Top 20 %** (above the 80th percentile) **and** the minimum of its Entry / Mid / Fashion type (below) → **Allow**.
  - **20–30 %** (above the 70th, up to the 80th percentile) **and** the minimum of its Entry / Mid / Fashion type →
    **Exception — B&M Head**: you may raise an exception at MRA Level 8 with your reason; the B&M Head approves or rejects
    it (section 4.1). Below the minimum → **Block**; MC-MRP not in the mapping → **Hold** (from 27 Nov 2026 the exception
    reaches Level 8 only when the minimum is met).
  - **Below the top 30 %** → **Block**.
- There is no Watch List for Multi Concept.
- **New colour of an existing option (BOBs)** — revised rule, 30 Nov 2026: take the other colours of the option with 4+
  weeks on floor, work out the **simple average** of their per-day sell-through (first 3 weeks) and place that average
  among the same similar options:
  - average in the **top 20 %** and at least the minimum of its type → **Allow**;
  - average in **20–30 %** and at least the minimum → **Exception — B&M Head** (your reason, Level 8, as above);
  - average **below the top 30 %**, or **below the minimum** → **Block**; MC-MRP not in the mapping → **Hold**.
  No other colours, or none with 4 weeks on floor → Allow.
- Unchanged: less than 4 weeks on floor → Allow; new articles → Allow; below 1 %/day after 4+ weeks → Block (any band).

**The minimum (Step 2)** — a top-20 % option is allowed only if it also sells at least the minimum per day (first 3
weeks) of its type in the **Entry / Mid / Fashion Mapping** (section 5.1):

| Type | Allowed when |
|---|---|
| Entry | top 20 % and at least **2.0 %** per day |
| Mid | top 20 % and at least **1.5 %** per day |
| Fashion | top 20 % and at least **1.5 %** per day |

- Top 20 % but below the minimum → **Block**.
- The option's Brand × MC × Flag × MRP is not in the mapping → **Hold — "Planner has not maintained this MC-MRP in the
  master."** Ask the planner to add it to the mapping and upload it again.
- New colour of an existing option: the minimum is checked on the **average** of the other colours (from 30 Nov 2026).
- The card shows **Step 4 — EMF minimum** with the type, the minimum, what was checked and the result.

### 3.5 View Recommendation

![View Recommendation](img/05-view-recommendation.png)

Click **📊 View Recommendation** on a card to see the alternatives:

- **Single Concept** — every colour of the same Brand / MC / MRP / Flag with stock, pending PO, today's approved
  quantity, sales of the last 45 days, STR, and the **Max Permissible quantity per month**. Tap months at the top to
  show or hide them.
- **Multi Concept** — which attribute (style, fit, material, design) and which colours / GMs sell best (Q1 → Q2), with a
  recommended quantity.

**⬇ Download Excel (all columns)** saves the table.

### 3.6 Requests — today's list

![Requests](img/06-requests.png)

Tab **📄 Requests** shows today's requests you may see (yours and those on your MCs): request ID, article, colour,
month, proposed qty, engine, **decision with approval status**, **approved qty** and who raised it. Tick **Only mine**
to see just yours. The list updates by itself when a category head decides.

Approval status texts: "⏳ Awaiting …", "✓ Approved by … · qty", "✕ Rejected by …", "⊘ Cleared by admin – no longer
waiting".

### 3.7 Insights — category dashboard

![Category Insights](img/07-category-insights.png)

Tab **📊 Insights**: totals of requests and decisions (Auto Allow, Watch List, Blocked / Hold), quantities requested vs.
approved, the decision mix, what drives Watch List / Block decisions, risk by MC, and the flagged requests. Filter by
brand, division, MC, month, engine, decision and date range (empty dates = today).

### 3.8 History — your earlier requests

Tab **🗂 History** → **✏️ Tool 1 requests**: pick a date range (Today, Last 7 days, Last 30 days, This month, Last 90
days, All) and click **Show**. Search, filter by decision, click a request ID for the full details, and **⬇ Excel** to
download. Cleared requests are shown faded with "cleared by …".

---

## 4. Category head guide

You can do everything in the buyer guide (section 3). In addition you **approve or reject Watch List requests** on the
MCs mapped to you.

**B&M Head:** the Multi Concept **exceptions** (20–30 % band, MRA Level 8) wait for the B&M Head — the portal login set
as `PoGovSettings:BmHeadEmail` in the API settings (Category Head role is enough). Only the B&M Head and admins see and
decide them — not the category heads or planners. Until a B&M Head is set, an admin decides them.

### 4.1 Approve or reject

![Approvals](img/08-approvals.png)

1. Tab **✅ Approvals** (the red number = requests waiting for you).
2. **⏳ Waiting for me** lists each request with the article, colour, MC, MRP, delivery month, requested units, engine
   and **Why Watch List** (the reason) — or, for an exception, **Why an exception (20–30 % band)** and the buyer's
   **Reason for the exception**.
3. To approve: keep or lower **Approve quantity** (0 up to the requested quantity) and click **✓ Approve**.
4. To reject: write a **Comment** (required) and click **✕ Reject**.
5. **📜 Decided** shows what you decided earlier (last 120 days).

Rules: you cannot approve your own requests (they never appear in your list); once approved, a request cannot be
decided again. The buyer sees your decision immediately in Requests and History. An approved quantity counts against
that colour for the rest of the day.

### 4.2 What you see

Requests, Insights and History show the requests on **your** MCs (from the SCR products file). If an MC is missing,
ask the administrator to update the SCR mapping.

---

## 5. Planner guide

Planners and admins start in the **Planner view**. Use **⇄ Switch to Category view** (user menu) to raise or check a
request like a buyer.

### 5.1 Data Setup — load the data

![Data Setup](img/09-data-setup.png)

Tab **📂 Data Setup**. All files you load are shared: everyone uses them as soon as they are saved, and History keeps
every version.

**The files**

| File | Required | What it is |
|---|:-:|---|
| F1 — Stock | ✓ | Closing stock by Brand × MC × MRP × Flag × colour (`OP STK`) |
| F2 — Pending PO | ✓ | Released open POs: PO number, GM, colour, delivery month (MM.YYYY), pending qty, PO value |
| F3 — Sales Trend | ✓ | Daily sales of the last 45 days per colour (`Day 1` = oldest) |
| F4 — Forecast | ✓ | Monthly plan by Brand × MC × MRP × Flag (`MM.YYYY` columns) |
| Universe Master | ✓ | GMs of the Single Concept universe |
| BSR — All Seasons | ✓ | Weeks on floor and per-day sell-through % per GM and colour (several files allowed) |
| Entry / Mid / Fashion Mapping | optional | Brand × MC × Flag × MRP → Entry, Mid or Fashion (Multi Concept: the minimum sell-through of a top-20 % option; missing → Hold) |
| Article Master | optional | Article attributes (season, style, fit, material, design, vendor) |
| Attr Relevance Master | optional | Which attribute matters per Brand × MC × MRP × Flag |
| Colour Master | optional | Colour codes and descriptions |
| SCR Products / Cat Head Mapping | optional | Buyers and category heads per Brand × MC × MRP — **creates their logins** |
| GRC — Buying History | optional | Goods received per month or week — only for GRC Back Testing |

**Three ways to upload (left sidebar)**

1. **📦 Upload ZIP bundle** (recommended) — put all files in one zip. Pre-formatted files are recognised by name
   (open **Filename rules used for auto-matching**: `F1_Stock…`, `F2_Pending…`, `F3_Sales…`, `F4_Forecast…`,
   `UniverseMaster`, `ArticleMaster`, `ColourMaster`, `AttributeRelevance`, `BSR…`); raw SAP/BW exports inside the zip
   are recognised by their columns and converted. A report lists what was loaded and what is missing.
2. **🧩 Upload raw export files** — the same automatic conversion without a zip (stock, pending PO, sales trend, article
   master, BSR exports).
3. **One slot per file** — click a slot (e.g. **F1 — Stock**) and choose the file. **BSR** accepts several files
   (hold Ctrl) and adds them to what is already loaded; use its **Clear** link first to start fresh.

Accepted: `.xlsx`, `.xls`, `.xlsb`, `.csv`, up to 400 MB per upload. Each save shows "Saved · UPL-… — Everyone who
opens this page now gets the data you uploaded." A slot shows "✓ rows · Upload ID · who, when".

**Data Status** (right, and in the sidebar of other planner pages): green = on the server, red = required and
missing, amber = optional and missing. "✓ All 6 required files are on the server." means Tool 1, Tool 2 and SAP checks
can run.

**Clear** on a slot removes the current file for everyone (History keeps every version).

**Entry / Mid / Fashion Mapping** (Multi Concept MRP inputs): columns At_Brand, MC Code, Flag, MRP and EMF (Division and
at_Desc are kept when present; blank rows above the header are fine). Each upload **replaces** the whole previous
mapping; the slot shows the rows loaded, the Upload ID, who and when. The tag must be **Entry, Mid or Fashion** —
"1.ENTRY", "2.MID", "3.FASHION" are accepted. A row with any other tag, a blank tag, a missing Brand / MC / Flag / MRP,
or the same Brand × MC × Flag × MRP tagged two ways is **rejected** and listed under the slot (Excel row, key, tag,
reason); correct it in the file and upload again. If every row is rejected nothing is loaded and the previous mapping
stays.

### 5.2 Parameters and seasons

In the Data Setup sidebar:

**⚙ Parameters** — each value saves as soon as you change it ("✓ Parameters saved to server (v…)"):

| Parameter | Default | Used for |
|---|---|---|
| STR Threshold T (days) — Tool 1 | 75 | maximum days of cover for a new PO |
| STR Threshold T (days) — Tool 2 | 100 | maximum days of cover when reviewing raised POs |
| Window D (days) | 75 | length of the cover window after delivery |
| Mix % Min | 2 | colour share below this → Watch List (broken / cut size) |
| Ref Period N (months) | 2 | latest sales months used for the colour mix when the sales file has month columns instead of daily ones |
| WOF Gate (weeks) | 4 | minimum weeks on floor before a style is judged |
| Peer Min (styles) | 5 | minimum comparable styles for a peer ranking |
| STR Buffer % (Single Concept) | 5 | tolerance on T (75 d + 5 % = 79 d) |
| Border Zone % (Multi Concept) | 10 | not used since the Multi Concept rule (percentile bands) |
| Mix Window (days) | 45 | days of F3 used for the colour mix |
| Late PO counts until day (Single Concept MRP) | 5 | whole days 1–28: from the 1st to this day of the month, a pending PO of last month still counts (PO Assessment: as stock at the window start) |

**Season Selection** — click season pills to set the **Current Season(s)** and **Fallback Season(s)** (seasons come
from the Article Master). By default the latest season is current and the previous one is the fallback.

### 5.3 PO Assessment — review all open POs (Tool 2)

![PO Assessment](img/10-po-assessment.png)

1. Tab **📋 PO Assessment** → **▶ Run Assessment** (sidebar). Every line of F2 is assessed; each run is saved with a Run ID.
2. **KPIs**: Total Lines, Retain, Reduce Qty, Cancel, Watch List, Qty at Risk, ₹ Value at Risk, % Need Action. Click a
   decision KPI to open the matching lines.
3. **Brand Summary** — expand Brand Type → Division → MC → MRP → PO lines.
4. **☰ Detail View** — "Action Required — Detailed List", sorted by quantity at risk; filter by Brand, Division, MC,
   MRP, month and action (🚫 Cancel, ⬇ Reduce, 👁 Watch, ✅ Retain). Open a line for **Why this action**, the STR steps and
   **PO-wise Allocation** (largest PO cut first).
5. **Exports** — choose category heads (or **One file per Category Head (ZIP)**) and click **⬇ Excel** or **⬇ CSV**.
6. Charts by division and delivery month; tables of excess concentration, engine split and vendors.

Tool 2 decisions: **Retain** (keep), **Reduce Qty** (cut to Max Permissible), **Cancel** (stock without the PO already
exceeds the norm), **Watch List**, **Cannot Validate**.

### 5.4 GRC Back Testing

![GRC Back Testing](img/11-grc.png)

Needs the GRC buying-history file (Data Setup). Shows how today's Multi Concept rules would have judged past buying:
choose **Assess as of**, **View by** week or month and the comparison period; filter by brand, division, category head
or period; **⬇ Export Row Detail**. **🔍 Article Trace** shows one GM week by week (bucket, quantity, reasoning).
Q1 = best, Q4 + Absolute Block = "wrong buy".

### 5.5 Attribute Analysis

v1.1.6: this tab is no longer in the Planner view (the screen is kept but not reachable from the tabs).

![Attribute Analysis](img/12-attribute-analysis.png)

Drill down Brand → MC → MRP × Flag → attribute / colour: stock, sales (45 days), sales mix %, stock mix %, deviation and
STR (No Sales, Fast < 30, Healthy < 75, Slow < 120, Very Slow). Filter by brand, MC and minimum stock.

### 5.6 AI Insights and Planner Dashboard

v1.1.6: this tab is no longer in the Planner view (the screen is kept but not reachable from the tabs).

Tab **🤖 AI Insights** (after a PO Assessment run): choose a **Focus** and click **✨ Generate Insights** for
cross-cutting findings and the first actions. **📊 Planner Dashboard** shows the decision mix, the drivers of Reduce /
Cancel / Watch, risk by MC and recommendations, with filters. (AI features appear only if enabled on the server.)

### 5.7 History — runs and uploads

![History](img/13-history.png)

Tab **🗂 History**, pick a date range:

- **📋 Tool 2 runs** — every assessment with its counts; **Open** shows it exactly as it was (data and parameters of
  that moment), 🗑 deletes a saved run.
- **✏️ Tool 1 requests** — all requests, **⬇ Excel**.
- **📂 Data uploads** — every upload (ZIP bundle, Raw import, File upload, Made current again, Cleared) with its files.
  **View files →** opens one upload: **⬇ All files (one Excel)**, **⬇ Excel** per file, **Make current** for one file
  or **Make this upload current** for all — to go back to earlier data for everyone.

### 5.8 Approvals and today's requests

- Planners can approve or reject **any** Watch List request (Approvals tab, section 4.1), except their own.
- **Requests → Clear All** (planners and admins) clears **all** of today's requests for every user: it resets the day's
  Max Permissible ledger and cancels Watch List requests still waiting. The requests stay in History, marked as
  cleared. Use it only when the day has to start again (e.g. after wrong data).

### 5.9 MRA file and MRA Queues (SAP Merchandise Requests)

An **MRA** is the request raised in SAP before the PO. Open MRAs take capacity from their colour and delivery month in
the **single concept** Max Permissible, like a released PO (multi concept MRAs are shown, not counted).

| Counted | Not counted |
|---|---|
| Level 1 (with Division Head), Level 2 (with Category Head), Level 4 (with Commercial) | Level 3, 6 Discarded, 7 Self Reject, 8 Forced Approved (exception), 9 Draft, X Reject |
| Level 5 (final) **only** when it became final by a live change today and its PO is not unreleased — until the next morning's files | Delivery date passed (expired), not in the Article Master, multi concept |

1. **Every morning: 📂 Data Setup → left sidebar → slot "MRA – SAP Merchandise Requests"** (under SCR Products / Cat Head
   Mapping) → click and pick the file. One workbook, two sheets (any
   names): the item lines (DOC.NO, ARTICLE CODE, Color, Generic Article, TOTAL PO QTY, DEL. DATE, LEVEL) and the header
   report (Document Number, Purchase order, Status). Upload the **full** file (all levels): it replaces yesterday's list.
   The box under the slot says how many MRAs were read per level, how many count now, and what was skipped.
2. **During the day** SAP sends every change (new MRA, approval, self reject, reject, final) — it counts at once.
3. **📦 MRA Queues** (everyone; buyers and category heads see their own MCs): tiles per queue (open, exception, today,
   closed), the tool's decision for each MRA, filters, **Waiting with me**, group by, **⬇ Excel**. Click **Level /
   waiting with** (or the row) for the side panel: the tool's decision for this PO (Decision ID, date, PO checked,
   request ID, Max Permissible, **Verdict page open ↗**), the working saved with it (stock, colour share, window,
   month by month, incoming by month), where the MRA is now and its level history. **⬇ Download PDF** saves the panel
   as an A4 PDF in the company report design (PDFKit: letterhead, gradient section bars, page numbers). SAP approvers open the same page without sign-in from the link SAP gets with `GET /verdict-url`. SAP does not send the decision:
   the tool links its own saved `/decisions` check **only by the MRA number** SAP stored with `/documents`
   (`document_no`). No such document → **Not found**. **By colour** shows what the MRAs take per colour and month; **Today's
   changes** shows each live change and its effect on Max Permissible.

   **Columns, filters and date range (Dec 2026):** the table and the Excel also show **Created on**, **Colour**, **Brand
   type**, **MC Cd**, **MC Desc**, **MRP**, **Flag**, **Vendor Cd** and **Vendor Desc** (group and vendor from the Article
   Master by generic article). Extra filters: **Concept** (single concept / multi concept / not in Article Master),
   **Brand type**, **MC**, **MRP**, **Flag**, **Colour**. The search box also finds an MRA by **PO number** (the PO cell
   then says *found by PO search*) and by **vendor code or name**. **Date range:** choose **MRA created on** or
   **Delivery date** and a From / To (both days included). The table and **⬇ Excel** follow the range together with the
   other filters; **✕ Clear filters** clears it too; the Excel file name carries the range
   (`MRA_Queues_created_2026-11-20_to_2026-11-30.xlsx`).
4. On the **New PO request** card, the box **"Open MRAs from SAP counted in this colour"** lists the MRAs added to the
   released POs; the single concept Recommendation column is **Open MRA + approved today**.

---

## 6. Administrator guide

Admins can do everything planners can (section 5). Admin pages are in the **👥 Users** tab and the user menu.

### 6.1 Users & Security

![Users](img/14-users.png)

Tab **👥 Users** → **👥 Users**:

People sign in with their **Employee ID** and **company password**, and **only people you register here can sign in**.
The portal never talks to the employee master itself: the server fetches the employee when you register them, and at
sign-in checks the password only for registered, active employees.

- **+ Add user** → **Employee ID** → **🔍 Fetch employee**: the card shows name, email, department, designation,
  location, mobile, reporting manager, grade and **Employee status**. Tick the roles (Buyer, Category Head, Planner, Admin)
  and click **Add user**. Refused with a red line: unknown ID, **Resigned** / **Inactive**, or **Already
  registered**. If the employee master has no email for the employee, type the company email. No password is set or shown.
- **Bulk add…** — one employee per line: `Employee ID, role` (roles combined with `+`, e.g. `102345, planner+buyer`);
  paste from Excel works. Every ID is fetched from the employee master; "Added N · M skipped" lists unknown, resigned and
  already-registered IDs.
- **Edit** — name, roles, **Active (can sign in)**; **↻ Refresh employee details** re-reads the details. A login without an
  Employee ID (status **⚠ Employee ID needed**, e.g. created from the SCR file) gets **Employee ID → Fetch employee →
  Link to this employee**; registering the same employee with **+ Add user** links it too and keeps its roles.
  **Delete user** (prefer unticking Active: the next SCR upload would re-create a deleted login).
- **Unlock** — for an account locked after 5 wrong passwords (company account locks are unlocked in the company portal).
- **Reset password** — only for the built-in admin account (employees' passwords live in the company account).
- The user column shows **ID 102345 · designation · department**. Status: Active, ⚠ Employee ID needed, 🔒 Locked,
  Inactive; filter **Employee ID needed** in the role list. **MCs (SCR)** = mapped MCs; **Source** = SCR file / Added by
  admin / Bulk add / Built-in.
- **Built-in admin** (`PoGovSettings:AdminEmail`): signs in with its email and a local password while
  `AllowAdminLocalLogin` is on — for the first set-up and when the employee service is down. Set `AdminEmpCode` so it can sign in with
  its Employee ID, then switch `AllowAdminLocalLogin` off.

Safeguards: you cannot remove your own admin role or deactivate yourself, and at least one active admin must remain.

**📥 Import from SCR** — after the SCR products file is uploaded in Data Setup: for each email column choose **Treat
as** Buyer, Category Head or Skip (e.g. Division Head), check "N people, M new", then **Save & create logins**. Existing
users are never removed or demoted.

### 6.2 Audit log

User menu → **📜 Audit log** (or Users → 🧾 Audit log): date range and search, then **Show**. Every sign-in (failed ones
in red), lock-out, password change, user change, upload, clear, make-current, Tool 1 request, approval, parameter
change, Tool 2 run, clear-all, SCR sync and backup.

### 6.3 Backups

User menu → **💾 Backups**: the server saves a copy of all shared data **every night after 02:00** and keeps it **30
days** in the folder shown. **💾 Back up now** makes one immediately. Copy the folder to another drive regularly.

### 6.4 All feedback

User menu → **📥 All feedback**: filter New / In progress / Closed, search, see the average usefulness rating. For each
item set the status and write a **Reply / note** (the user sees it), then **Save**.

### 6.5 SAP Interface

![SAP Interface](img/15-sap-interface.png)

User menu → **🔌 SAP Interface** — the automatic PO check SAP calls when a PO is released.

| Tab | What you do there |
|---|---|
| **📡 Overview** | Is the interface ON; rules version; API environment and **verdict links** address; allowed IPs; today's decisions and NOT_CHECKED answers; verdict counts; response times; event feed lag and parked events |
| **⚖️ Decisions** | Every SAP check, **one row per article + colour** (a PO with 3 items shows 3 rows) with that item's qty and verdict, and the **Generic article, Colour, Brand type, MC Cd, MC Desc, MRP, Flag, Vendor Cd, Vendor name** (from the Article Master by article code). Filter by date, verdict (incl. **Exception – B&M Head**), mode, answer; the search box finds a PO, request ID, MRA number, **article** or **vendor** (several values: separate them with commas); **⬇ Excel** = what is on screen. Open a decision to see its items, reasons, the request and response JSON, the **final document (MRN)** and **🔗 Open verdict page ↗** |
| **📄 PO documents** | Checked POs **with** a final SAP document (PO generated), **without**, or all; filters; **⬇ Excel**; a row opens the decision |
| **📨 Events** | PO / goods-receipt / return events SAP sent: type, status (parked = rejected with reason), order, lag |
| **🔑 Technical users** | The SAP system logins (one per SAP system, e.g. `sap_ecq`, `sap_ecp`): **+ Add technical user** (password ≥ 24 characters, or leave empty to generate one — **shown once**), Reset password, Disable / Enable, Unlock |
| **🏷 Reason codes** | Exception reasons SAP shows to approvers (code ≤ 4, text ≤ 60 characters): add, activate, deactivate; read-only list of verdict reason codes |
| **🧪 Test decision** | **Load sample**, edit, **Run test decision** — runs through the real rules, logged as a test (`TEST-` request ID) |
| **🕵 Audit** | Blocked options raised again under a **new article code** (see below) |
| **📊 Analytics** | How many options were allowed, blocked, put on hold or sent for exception (see below) |

**🕵 Audit — blocked options raised again under a new article code (report only).** When a multi concept option gets
**Block** or **Exception – B&M Head**, a new generic article with the same attributes could be created and raised again;
the tool treats it as a new article and allows it. The Audit tab takes every multi concept item with verdict Block or
Exception in the range, builds its key from the Article Master, and looks for a **later** item within the **look-ahead**
(default 90 days) with the **same key but a different generic article** that was **allowed** (including *Allow – new
article*), and for **MRAs** of such a new article created in the same window (MRA file + SAP's live changes).

- **Match on:** **a) Same vendor** = Brand type + MC + MRP + Flag + Colour + Vendor; **b) Any vendor** = without the
  vendor.
- Each pair side by side: the first decision (date, Decision ID, generic article, colour, group, vendor, verdict, buyer)
  ➜ the later one (date, Decision ID, new generic article, colour, verdict, MRA / PO number, qty) and the **days**
  between. A later side without a Decision ID is an MRA the tool never checked.
- Tiles: pairs found, qty allowed on the new codes, buyers involved, median days. Filters: date range of the first
  decision, look-ahead, match, first verdict, buyer, vendor, brand type, division, MC. **⬇ Excel**. Nothing is changed.

**📊 Analytics — decision counts.** Date range, **Concept** (All / Single / Multi / New article) and **View by**
(Brand › Division, Buyer, Division Head, Category Head — the owners from the SCR mapping). Tiles: options decided,
Allow, Reduce, Watch List, Block, Hold, Exception – B&M Head (count and %). One table for the chosen view: Options, Allow,
Reduce, Watch List, Block, Hold, Exception, **Not allowed %** (= Block + Hold + Exception ÷ Options) and a total row.
Each option (generic article + colour) counts **once, on its latest decision** in the period. Reduce (allowed up to Max
Permissible) and Watch List keep their own columns, as everywhere else in the tool. **Click a number** to see those decisions in the Decisions tab;
**⬇ Excel** = what is on screen.

### SAP Feed (🔌 SAP Feed tab)

Live MRA and PO changes from SAP (`/api/sap/v1/mra-events`, `/po-events`): connection status, every message received
(applied, duplicate, older, set aside — with the reason), and a **test sender**. Two switches:

- **Tool requests use capacity** (starts ON). Turn **OFF** when buyers raise MRAs in SAP and the MRA feed is live: the
  New PO request becomes a **check only** ("Raise the request in SAP" — no pop-up, nothing saved), today's tool approvals
  stop counting and the Approvals tab is hidden. Otherwise the same quantity would be counted twice.
- **Live PO changes** (starts OFF). ON: PO releases / unreleases from SAP move capacity and the **PO queue** tab appears
  on MRA Queues.

If the Overview says **"no links: no active API_BASE_URL row POGOV_PORTAL for environment …"**, SAP answers carry no
verdict link: the server's environment setting or the portal address row needs fixing (IT).

---

## 7. Verdict page (link from SAP)

When SAP checks a PO, its answer contains a **link** to the verdict. Clicking it opens the verdict page — **no
sign-in needed**.

![Verdict page](img/18-verdict-page.png)

- **The verdict** (ALLOW, REDUCE, WATCH, HOLD, BLOCK) and **What happens next** — e.g. REDUCE: "the buyer reduces each REDUCE
  item to its max qty (or less) and resubmits the PO".
- **Decision details** — decision and request ID, when decided, where the PO goes, mode (SHADOW = information only for
  now), buyer, division, rules version, date of the stock data, final document.
- **Items** — per PO item: article, colour, delivery, order qty, verdict, **max qty**, the reason and the figures
  behind it (plan, stock, open PO, headroom, cover days or sell-through).
- **🖨 Print** — print, or choose "Save as PDF" in the print dialog.

The link works for 90 days. **Anyone with the link can open the page — do not forward it outside the company.**

---

## 8. Reference: decisions, terms, messages

### 8.1 Decisions

**New Request (Tool 1)**

| Decision | Colour | Meaning |
|---|---|---|
| Auto Allow | green | Single Concept within the cover norm, or a new article |
| Allow | green | Multi Concept: in the top 20 % of its peers and meets its Entry / Mid / Fashion minimum, or too little history to judge |
| Watch List | brown | Category head must approve (Single Concept only): colour share below the minimum, or no sale in F3 |
| Hold — Don't Raise | red | Single Concept: cover already above the norm — no or limited headroom (Max Permissible). Multi Concept: the MC-MRP is not in the Entry / Mid / Fashion mapping |
| Exception — B&M Head | orange | Multi Concept 20–30 % band: raise an exception with a reason for the B&M Head, or don't raise |
| Block | red | Multi Concept below the top 30 %, or a confirmed slow seller — do not raise |
| Cannot Validate | grey | Article or month not recognised |

**PO Assessment (Tool 2):** Retain · Reduce Qty · Cancel · Watch List · Exception — B&M Head (Multi Concept 20–30 % band) · Cannot Validate (also a Multi Concept PO whose MC-MRP is not in the Entry / Mid / Fashion mapping).

**SAP verdicts:** ALLOW · REDUCE (order at most the max qty; Commercial) · WATCH (category head) · HOLD (do not release as is;
Commercial decides; a Multi Concept exception goes to the B&M Head at MRA Level 8) · BLOCK (confirmed slow seller — do not release; Commercial decides).

### 8.2 Terms

| Term | Meaning |
|---|---|
| **GM** | Generic Material — the article code (all sizes of one style) |
| **MC / MRP / Flag** | Merchandise category, maximum retail price, BOGO / NON-BOGO — together with Brand Type they define the bucket the rules work on |
| **Single Concept MRP** | GMs in the Universe Master; judged by stock cover per colour |
| **Multi Concept MRP** | GMs in the Best Seller Report; judged against similar styles |
| **True Repeat / BOBs / New Option** | Same GM + colour sold before / a new colour of a style that sold / never sold |
| **STR (Colour STR)** | Days of sales covered by stock + open POs + this PO after delivery |
| **T, D** | STR threshold (days) and cover window (days) — see Parameters |
| **Max Permissible** | The most units that can still be ordered without exceeding the norm |
| **Colour Mix %** | The colour's share of the bucket's recent sales; below 2 % → Watch List |
| **PDSTR** | Average per-day sell-through % (from BSR) |
| **WOF** | Weeks on floor |
| **Percentile band** | Position of an option's sell-through among its peers — same Brand, MC, MRP, Flag: top 20 % = Allow, 20–30 % = Exception (B&M Head), below 30 % = Block (replaced Q1–Q4 on 23 Nov 2026) |
| **Border zone** | Former Multi Concept tolerance around the peer average — not used since the Multi Concept rule Step 1 |
| **Watch List** | Request that needs the category head's approval |
| **SCR products file** | Mapping of Brand × MC × MRP to buyers and category heads; creates logins |
| **Upload ID / Request ID / Run ID** | `UPL-…`, `REQ-…`, `RUN-…` — reference numbers in History |
| **MRN** | Final SAP document number posted against a checked PO |

### 8.3 Common messages

| Message | What to do |
|---|---|
| "The security code didn't match…" | Type the characters of the new picture (↻ for another one) |
| "You were signed out because your account was signed in on another device." | Only one device at a time — sign in again here to continue (that signs out the other one) |
| "Your access was changed by the administrator. Please sign in again." | Sign in again to get your new roles |
| "You were signed out after a period of inactivity." | 30 minutes without activity — sign in again |
| "Employee ID or password is incorrect" | Check the Employee ID and password; if both are right, you are not registered — ask the administrator. After 5 tries you are locked for 15 minutes |
| "Sign in with your Employee ID and password." | You typed an email: use your Employee ID |
| "Your account is locked…" | Unlock it in the company portal or wait about 30 minutes |
| "Your employee record is not active." | You are shown as resigned / inactive — contact the administrator |
| "Sign-in is temporarily unavailable…" | Try again in a few minutes; if it stays, tell IT |
| "Too many wrong attempts…" | Wait 15 minutes or ask the admin to **Unlock** you |
| "⚠ Upload required files first: …" | The planner must load the missing files in Data Setup |
| "This Brand / MC / MRP is not mapped to you in the SCR products file." | Ask the admin to update the SCR mapping |
| "Watch List — sent to … for approval" | Nothing to do; wait for the decision in Requests |
| "⚠ Another request for this colour was approved first — your approved qty was capped to N" | Someone used the headroom first today; raise at most N |
| "You cannot approve or reject your own request" | Another category head or a planner must decide |
| "New data on the server." | Click **Load now** |
| "Server unreachable" | Wait a minute; if it stays, tell IT |
| "Cannot reach the server" (sign-in page) | The API server is down or the address is wrong — tell IT |
| Verdict page "This verdict link is not valid." / "…expired" | The link is wrong or older than 90 days — ask for the PO to be checked again |

### 8.4 Who to contact

| Topic | Contact |
|---|---|
| Access (registration), roles, MCs | Tool administrator |
| Company password, account lock | HR / IT |
| Missing or wrong data, parameters | Planning team |
| A decision looks wrong | 💬 Feedback (type "Data looks wrong", with GM and colour) |
| SAP check / verdict link | SAP team / tool administrator |
