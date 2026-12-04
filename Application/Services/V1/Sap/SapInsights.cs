using System.Globalization;
using DecisionEngine.Model;
using DecisionEngine.Mra;
using Domain.Entities.Sap;

namespace Application.Services.V1.Sap
{
    /// <summary>One MRA as the Audit tab needs it (from the MRA file + SAP's live changes).</summary>
    public sealed record SapAuditMra(string No, string Ga, string Colour, long Qty, string? CreatedOn, string? PoNo, MraArticleInfo? Info);

    /// <summary>
    /// SAP Interface (admin, Dec 2026) — pure functions over the decision items (PRO_SAP_DECISION_GET ITEMS):
    /// <list type="bullet">
    /// <item><see cref="Enrich"/>: Article Master group (Brand Type, Division, MC, MRP, Flag) and vendor by generic article,
    ///       SCR owners (buyer, Division Head, Category Head), concept (A = Multi, B = Single, NEW = New article) and category;</item>
    /// <item><see cref="Filter"/>: the Decisions tab search (PO, request, decision, MRA, article, colour, MC, vendor) and drill-down;</item>
    /// <item><see cref="Audit"/>: multi concept Block / Exception options raised again under another generic article with the same
    ///       group + colour (+ vendor) and allowed, or raised as an MRA, within the look-ahead;</item>
    /// <item><see cref="Analytics"/>: each option (generic article + colour) once, on its latest decision in the range.</item>
    /// </list>
    /// Category of an item: Allow = ALLOW; Reduce = REDUCE (above Max Permissible); Watch List = WATCH; Hold = HOLD;
    /// Block = BLOCK; Exception = the tool's "Exception — B&amp;M Head" (SAP HOLD PEER_EXCEPTION). Reduce and Watch List stay
    /// their own categories, as in the rest of the tool.
    /// Report only: nothing here changes a decision.
    /// </summary>
    public static class SapInsights
    {
        public const string Allow = "Allow", Reduce = "Reduce", Watch = "Watch List", Block = "Block", Hold = "Hold", Exception = "Exception";
        public const string Single = "Single", Multi = "Multi", NewArticle = "New article";
        public const string NotInAm = "(not in Article Master)";

        // ── enrichment ─────────────────────────────────────────────────────

        public static string Category(string? verdict, string? engineDecision)
        {
            if (engineDecision == Decisions.Exception) return Exception;
            return (verdict ?? "").ToUpperInvariant() switch
            {
                "ALLOW" => Allow,
                "REDUCE" => Reduce,
                "WATCH" => Watch,
                "BLOCK" => Block,
                "HOLD" => Hold,
                _ => ""
            };
        }

        public static string Concept(string? engine) => engine switch { "A" => Multi, "B" => Single, "NEW" => NewArticle, _ => "" };

        /// <summary>Fills the Article Master / SCR / concept / category fields of every row (in place) and returns the rows.</summary>
        public static List<SapDecisionItemView> Enrich(List<SapDecisionItemView> rows, EngineData data, IReadOnlyDictionary<string, string>? names)
        {
            var am = MraCapacity.ArticleMap(data);
            string Name(string email) => email.Length == 0 || email.Contains("vacant", StringComparison.OrdinalIgnoreCase) ? ""
                : names != null && names.TryGetValue(email, out var n) && !string.IsNullOrEmpty(n) ? n : email.Split('@')[0];
            foreach (var r in rows)
            {
                if (r.PoItem == null && r.GenericArticle == null && r.Gm == null)
                {
                    r.VerdictLabel = r.OverallVerdict ?? (r.HttpStatus == 200 ? "—" : r.ErrorCode ?? "HTTP " + r.HttpStatus);
                    continue;
                }
                r.Ga = MraNorm.Ga(string.IsNullOrWhiteSpace(r.Gm) ? r.GenericArticle : r.Gm);
                if (r.Ga.Length == 0) r.Ga = MraNorm.Ga(r.GenericArticle);
                r.Colour = string.IsNullOrWhiteSpace(r.Colour) ? MraNorm.Colour(r.ColourSent) : MraNorm.Colour(r.Colour);
                r.Concept = Concept(r.Engine);
                r.Category = Category(r.Verdict, r.EngineDecision);
                r.VerdictLabel = r.Category == Exception ? "EXCEPTION – B&M HEAD" : r.Verdict ?? (r.HttpStatus == 200 ? "not decided" : r.ErrorCode ?? "HTTP " + r.HttpStatus);
                if (am.TryGetValue(r.Ga, out var i))
                {
                    r.InArticleMaster = true;
                    r.BrandType = i.Brand; r.Division = i.Div; r.McCd = i.McCd; r.McDesc = i.McDesc; r.Mrp = i.Mrp; r.Flag = i.Flag;
                    r.VendorCd = i.VendorCd; r.VendorName = i.VendorName;
                    var (l1, l2, ch) = MraCapacity.ScrOwners(data, i);
                    r.BuyerName = Name(l1); r.DivisionHead = Name(l2); r.CategoryHead = Name(ch);
                }
            }
            return rows;
        }

        /// <summary>The option key: generic article (10 digits) + colour.</summary>
        public static string OptionKey(SapDecisionItemView r) => r.Ga + "|" + r.Colour;

        /// <summary>Items that count as a decided option: answered (200), not a test, with a category.</summary>
        public static bool IsDecided(SapDecisionItemView r) => r.HttpStatus == 200 && !r.IsTest && r.Category.Length > 0 && r.Ga.Length > 0;

        /// <summary>The latest decision of each option (newest DecidedAt, then the highest log id).</summary>
        public static List<SapDecisionItemView> LatestPerOption(IEnumerable<SapDecisionItemView> rows) =>
            rows.Where(IsDecided).GroupBy(OptionKey)
                .Select(g => g.OrderByDescending(r => r.DecidedAt).ThenByDescending(r => r.LogId).ThenByDescending(r => r.PoItem ?? 0).First())
                .ToList();

        // ── Decisions tab: search and drill-down ──────────────────────────

        /// <summary>Row key of an Analytics view ("brand" = Brand Type › Division, "buyer", "dh", "ch").</summary>
        public static string ViewKey(SapDecisionItemView r, string? viewBy) => (viewBy ?? "brand") switch
        {
            "buyer" => r.InArticleMaster ? (r.BuyerName.Length > 0 ? r.BuyerName : "(no buyer in SCR)") : NotInAm,
            "dh" => r.InArticleMaster ? (r.DivisionHead.Length > 0 ? r.DivisionHead : "(no Division Head in SCR)") : NotInAm,
            "ch" => r.InArticleMaster ? (r.CategoryHead.Length > 0 ? r.CategoryHead : "(no Category Head in SCR)") : NotInAm,
            _ => r.InArticleMaster ? Or(r.BrandType, "(no brand)") + " › " + Or(r.Division, "(no division)") : NotInAm
        };

        private static string Or(string v, string d) => string.IsNullOrWhiteSpace(v) ? d : v.Trim();

        public static List<SapDecisionItemView> Filter(IEnumerable<SapDecisionItemView> rows, SapDecisionItemsReq req)
        {
            var terms = (req.Q ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                     .Where(t => t.Length > 0).Select(t => t.ToLowerInvariant()).ToList();
            var verdict = (req.Verdict ?? "").Trim().ToUpperInvariant();
            var concept = (req.Concept ?? "").Trim();
            var cat = (req.Category ?? "").Trim();
            IEnumerable<SapDecisionItemView> q = req.LatestPerOption ? LatestPerOption(rows) : rows;
            return q.Where(r =>
            {
                if (verdict.Length > 0)
                {
                    if (verdict == "EXCEPTION" ? r.Category != Exception : (r.Verdict ?? r.OverallVerdict ?? "").ToUpperInvariant() != verdict || r.Category == Exception)
                        return false;
                }
                if (concept.Length > 0 && !string.Equals(r.Concept, concept, StringComparison.OrdinalIgnoreCase)) return false;
                if (cat.Length > 0)
                {
                    if (cat == "NotAllowed" ? r.Category is not (Block or Hold or Exception) : r.Category != cat) return false;
                }
                if (!string.IsNullOrEmpty(req.ViewKey) && ViewKey(r, req.ViewBy) != req.ViewKey) return false;
                if (terms.Count > 0)
                {
                    var hay = string.Join(" ", r.PoNumber, r.RequestId, r.DecisionId, r.DocumentNo, r.Ga, r.GenericArticle, r.Gm, r.Colour, r.ColourSent,
                                          r.McCd, r.McDesc, r.BrandType, r.VendorCd, r.VendorName).ToLowerInvariant();
                    if (!terms.Any(hay.Contains)) return false;
                }
                return true;
            }).ToList();
        }

        // ── Audit ─────────────────────────────────────────────────────────

        /// <summary>The configuration key: Brand Type + MC + MRP + Flag + Colour (+ Vendor with <paramref name="withVendor"/>).</summary>
        public static string ConfigKey(string brand, string mc, string mrp, string flag, string colour, string vendor, bool withVendor) =>
            string.Join("|", MraCapacity.Nk(brand), MraCapacity.Nk(mc), MraCapacity.Nk(mrp), MraCapacity.Nk(flag), MraNorm.Colour(colour)) +
            (withVendor ? "|" + MraCapacity.Nk(vendor) : "");

        private static string Key(SapDecisionItemView r, bool v) => ConfigKey(r.BrandType, r.McCd, r.Mrp, r.Flag, r.Colour, r.VendorCd, v);

        private static DateTime Day(DateTimeOffset t, TimeSpan tz) => t.ToOffset(tz).Date;

        private static bool Has(string value, string? filter) =>
            string.IsNullOrWhiteSpace(filter) || value.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase);

        /// <param name="items">Enriched decision items from the start of the range to its end + the look-ahead.</param>
        /// <param name="mras">The MRAs (file + live) to look for the new article in.</param>
        /// <param name="tz">Offset of the business day (IST).</param>
        public static SapAuditResponse Audit(IReadOnlyList<SapDecisionItemView> items, IReadOnlyList<SapAuditMra> mras, SapAuditReq req,
                                             DateTime from, DateTime to, TimeSpan tz)
        {
            var withVendor = !string.Equals(req.Match, "any", StringComparison.OrdinalIgnoreCase);
            var look = Math.Clamp(req.LookAheadDays <= 0 ? 90 : req.LookAheadDays, 1, 365);
            var fv = (req.FirstVerdict ?? "both").ToLowerInvariant();
            var decided = items.Where(r => IsDecided(r) && r.InArticleMaster).ToList();
            var firsts = decided.Where(r => r.Engine == "A" && (r.Category == Block && fv != "exception" || r.Category == Exception && fv != "block"))
                                .Where(r => Day(r.DecidedAt, tz) >= from && Day(r.DecidedAt, tz) <= to).ToList();
            var res = new SapAuditResponse
            {
                BuyerList = firsts.Select(r => r.BuyerName).Where(s => s.Length > 0).Distinct().OrderBy(s => s).ToList(),
                VendorList = firsts.Select(r => r.VendorCd.Length > 0 ? r.VendorCd + " · " + r.VendorName : "").Where(s => s.Length > 0).Distinct().OrderBy(s => s).ToList(),
                BrandList = firsts.Select(r => r.BrandType).Where(s => s.Length > 0).Distinct().OrderBy(s => s).ToList(),
                DivisionList = firsts.Select(r => r.Division).Where(s => s.Length > 0).Distinct().OrderBy(s => s).ToList(),
                McList = firsts.Select(r => r.McDesc.Length > 0 ? r.McDesc : r.McCd).Where(s => s.Length > 0).Distinct().OrderBy(s => s).ToList()
            };
            firsts = firsts.Where(r => (Has(r.BuyerName, req.Buyer) || Has(r.BuyerUser ?? "", req.Buyer))
                                       && (Has(r.VendorCd, req.Vendor) || Has(r.VendorName, req.Vendor) || Has(r.VendorCd + " · " + r.VendorName, req.Vendor))
                                       && (string.IsNullOrWhiteSpace(req.Brand) || string.Equals(r.BrandType, req.Brand.Trim(), StringComparison.OrdinalIgnoreCase))
                                       && (string.IsNullOrWhiteSpace(req.Division) || string.Equals(r.Division, req.Division.Trim(), StringComparison.OrdinalIgnoreCase))
                                       && (Has(r.McCd, req.Mc) || Has(r.McDesc, req.Mc)))
                           .OrderBy(r => r.DecidedAt).ThenBy(r => r.LogId).ToList();
            res.Checked = firsts.Count;

            var allowed = decided.Where(r => r.Category == Allow).GroupBy(r => Key(r, withVendor)).ToDictionary(g => g.Key, g => g.OrderBy(r => r.DecidedAt).ToList());
            var mraByKey = mras.Where(m => m.Info != null)
                               .GroupBy(m => ConfigKey(m.Info!.Brand, m.Info.McCd, m.Info.Mrp, m.Info.Flag, m.Colour, m.Info.VendorCd, withVendor))
                               .ToDictionary(g => g.Key, g => g.ToList());
            var byPair = new Dictionary<string, SapAuditPair>(StringComparer.Ordinal);

            foreach (var f in firsts)
            {
                var key = Key(f, withVendor);
                var fDay = Day(f.DecidedAt, tz);
                var until = fDay.AddDays(look);
                var newOpts = new Dictionary<string, SapAuditPair>(StringComparer.Ordinal);
                if (allowed.TryGetValue(key, out var later))
                    foreach (var l in later.Where(l => l.Ga != f.Ga && l.DecidedAt > f.DecidedAt && Day(l.DecidedAt, tz) <= until))
                    {
                        var ok = l.Ga + "|" + l.Colour;
                        if (newOpts.ContainsKey(ok)) continue;   // the first allow of the new option after the block
                        newOpts[ok] = Pair(f, tz, new SapAuditSide
                        {
                            DecidedAt = l.DecidedAt, LogId = l.LogId, DecisionId = l.DecisionId, Ga = l.Ga, Colour = l.Colour,
                            Verdict = l.EngineDecision ?? l.Verdict ?? Allow, Engine = l.Engine, Qty = l.OrderQty, PoNumber = l.PoNumber, MraNo = l.DocumentNo
                        }, (Day(l.DecidedAt, tz) - fDay).Days, l.VendorCd, l.VendorName);
                    }
                if (mraByKey.TryGetValue(key, out var ms))
                    foreach (var m in ms)
                    {
                        if (m.Ga == f.Ga || !DateTime.TryParseExact(m.CreatedOn ?? "", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var on)
                            || on < fDay || on > until) continue;
                        var ok = m.Ga + "|" + MraNorm.Colour(m.Colour);
                        if (newOpts.TryGetValue(ok, out var p))
                        {
                            // the allowed new option was also raised as an MRA: show its number(s) and PO
                            var nos = (p.Later.MraNo ?? "").Split(", ", StringSplitOptions.RemoveEmptyEntries).ToList();
                            if (!nos.Any(n => n.TrimStart('0') == m.No.TrimStart('0'))) nos.Add(m.No);
                            p.Later.MraNo = string.Join(", ", nos);
                            p.Later.PoNumber ??= m.PoNo;
                            continue;
                        }
                        newOpts[ok] = Pair(f, tz, new SapAuditSide
                        {
                            Ga = m.Ga, Colour = MraNorm.Colour(m.Colour), Verdict = "MRA only (no tool decision)", Qty = m.Qty, MraNo = m.No,
                            PoNumber = m.PoNo, CreatedOn = m.CreatedOn
                        }, (on - fDay).Days, m.Info!.VendorCd, m.Info.VendorName);
                    }
                // one pair per (blocked option, new option): the most recent block before the new option is kept
                foreach (var (ok, p) in newOpts) byPair[f.Ga + "|" + f.Colour + "→" + ok] = p;
            }

            res.Pairs = byPair.Values.OrderByDescending(p => p.Later.DecidedAt ?? DateTimeOffset.MinValue).ThenByDescending(p => p.Later.CreatedOn).ToList();
            res.QtyAllowed = res.Pairs.Sum(p => p.Later.Qty ?? 0);
            res.Buyers = res.Pairs.Select(p => p.Buyer).Where(b => b.Length > 0).Distinct().Count();
            var days = res.Pairs.Select(p => p.Days).OrderBy(d => d).ToList();
            res.MedianDays = days.Count == 0 ? null : days.Count % 2 == 1 ? days[days.Count / 2] : (days[days.Count / 2 - 1] + days[days.Count / 2]) / 2.0;
            return res;
        }

        private static SapAuditPair Pair(SapDecisionItemView f, TimeSpan tz, SapAuditSide later, int days, string laterVendorCd, string laterVendorName) => new()
        {
            First = new SapAuditSide
            {
                DecidedAt = f.DecidedAt, LogId = f.LogId, DecisionId = f.DecisionId, Ga = f.Ga, Colour = f.Colour, Verdict = f.EngineDecision ?? f.Category,
                Engine = f.Engine, Qty = f.OrderQty, PoNumber = f.PoNumber, MraNo = f.DocumentNo
            },
            Later = later,
            BrandType = f.BrandType, Division = f.Division, McCd = f.McCd, McDesc = f.McDesc, Mrp = f.Mrp, Flag = f.Flag,
            VendorCd = f.VendorCd, VendorName = f.VendorName, LaterVendorCd = laterVendorCd, LaterVendorName = laterVendorName,
            Buyer = f.BuyerName, BuyerUser = f.BuyerUser, Days = days
        };

        // ── Analytics ─────────────────────────────────────────────────────

        public static SapAnalyticsResponse Analytics(IEnumerable<SapDecisionItemView> items, SapAnalyticsReq req)
        {
            var view = req.ViewBy is "buyer" or "dh" or "ch" ? req.ViewBy : "brand";
            var concept = (req.Concept ?? "").Trim();
            var latest = LatestPerOption(items)
                .Where(r => concept.Length == 0 || concept.Equals("all", StringComparison.OrdinalIgnoreCase) || string.Equals(r.Concept, concept, StringComparison.OrdinalIgnoreCase))
                .ToList();
            var res = new SapAnalyticsResponse { ViewBy = view };
            res.Rows = latest.GroupBy(r => ViewKey(r, view)).Select(g => Count(g.Key, g)).OrderByDescending(r => r.Options).ThenBy(r => r.Label).ToList();
            res.Total = Count("", latest);
            res.Total.Label = "Total";
            return res;
        }

        private static SapAnalyticsRow Count(string key, IEnumerable<SapDecisionItemView> rows)
        {
            var r = new SapAnalyticsRow { Key = key, Label = key };
            foreach (var x in rows)
            {
                r.Options++;
                switch (x.Category)
                {
                    case Allow: r.Allow++; break;
                    case Reduce: r.Reduce++; break;
                    case Watch: r.Watch++; break;
                    case Block: r.Block++; break;
                    case Hold: r.Hold++; break;
                    case Exception: r.Exception++; break;
                }
            }
            r.NotAllowedPct = r.Options == 0 ? 0 : Math.Round((r.Block + r.Hold + r.Exception) * 1000.0 / r.Options) / 10;
            return r;
        }
    }
}
