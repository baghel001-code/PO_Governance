using Application.Services.V1.Sap;
using DecisionEngine.Model;
using DecisionEngine.Mra;
using Domain.Entities.Sap;

namespace POGovernance.Tests.Sap
{
    /// <summary>
    /// SAP Interface tabs of Dec 2026: the Decisions tab item by item (Article Master group + vendor, search), the Audit tab
    /// (multi concept Block / Exception raised again under a new article code) and the Analytics tab (latest decision per option).
    /// </summary>
    public class SapInsightsTests
    {
        private static readonly TimeSpan Ist = TimeSpan.FromMinutes(330);

        private static SheetRow R(params (string K, object? V)[] cells) => new(cells.Select(c => new KeyValuePair<string, object?>(c.K, c.V)));

        private static SheetRow Am(string ga, string vendor, string vendorName = "PASUPATI SPINNING", string brand = "NON-PL", string div = "LADIES WESTERN",
                                   string mc = "122020006", string mrp = "199") =>
            R(("Generic Material", ga), ("Brand Type", brand), ("Division", div), ("MC CD", mc), ("MC DESC", "L_WES_LW_TRACK PANT"), ("MRP", mrp),
              ("Flag (BOGO/NON-BOGO)", "Normal"), ("Vendor", vendor), ("VENDOR NAME", vendorName));

        private static EngineData Data() => new(new Dictionary<string, IReadOnlyList<SheetRow>?>
        {
            [DatasetKeys.ArtMaster] = new List<SheetRow>
            {
                Am("1121102505", "22836"), Am("1121104981", "22836"), Am("1121105555", "30001", "OTHER MILLS"), Am("1130152341", "21177", "GYPSY EXPORTS", div: "KIDS BOYS", mc: "131010007"),
                Am("1130156210", "21177", "GYPSY EXPORTS", div: "KIDS BOYS", mc: "131010007")
            },
            [DatasetKeys.CatHeadMap] = new List<SheetRow>
            {
                R(("Brand Type", "NON-PL"), ("MC CD", "122020006"), ("MRP", "199"), ("Level_1_Buyer_Email_ID", "sukrti@x.com"),
                  ("Level_2_Buyer_Email_ID", "deeksha@x.com"), ("Category_Email_ID", "alfia@x.com"))
            }
        }, new EngineParams(), 1, 1);

        private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
        {
            ["sukrti@x.com"] = "Sukrti Arya", ["deeksha@x.com"] = "Deeksha Bansal", ["alfia@x.com"] = "Alfia Nadeem"
        };

        private static long _id;

        private static SapDecisionItemView Item(string day, string ga, string colour, string verdict, string engine = "A", string? decision = null, double qty = 1000,
                                                string? doc = null, string time = "10:00")
        {
            var id = ++_id;
            return new SapDecisionItemView
            {
                LogId = id, DecisionId = "D-" + day.Replace("-", "") + "-" + id.ToString("000000"), RequestId = "40000" + id, PoNumber = "45000" + id,
                HttpStatus = 200, Mode = "LIVE", OverallVerdict = verdict, TechUser = "sap_ecp", ItemCount = 1, DocumentNo = doc,
                DecidedAt = DateTimeOffset.Parse(day + "T" + time + ":00+05:30"), PoItem = 10, GenericArticle = "00000000" + ga, Gm = ga, Colour = colour,
                ColourSent = colour.ToLowerInvariant(), DeliveryMonth = "12.2026", OrderQty = qty, Verdict = verdict, Engine = engine,
                EngineDecision = decision ?? (verdict == "ALLOW" ? "Allow" : verdict == "BLOCK" ? "Block" : "Hold — Don't Raise")
            };
        }

        private static List<SapDecisionItemView> Enriched(params SapDecisionItemView[] rows) => SapInsights.Enrich(rows.ToList(), Data(), Names);

        // ── Decisions tab ─────────────────────────────────────────────────

        [Fact]
        public void Each_item_gets_the_Article_Master_group_vendor_concept_category_and_SCR_owners()
        {
            var r = Enriched(Item("2026-12-03", "1121102505", "NVY", "HOLD", decision: DecisionEngine.Model.Decisions.Exception)).Single();
            Assert.Equal(("1121102505", "NVY", "NON-PL", "LADIES WESTERN", "122020006", "L_WES_LW_TRACK PANT", "199", "Normal"),
                         (r.Ga, r.Colour, r.BrandType, r.Division, r.McCd, r.McDesc, r.Mrp, r.Flag));
            Assert.Equal(("22836", "PASUPATI SPINNING"), (r.VendorCd, r.VendorName));
            Assert.Equal(("Multi", "Exception", "EXCEPTION – B&M HEAD"), (r.Concept, r.Category, r.VerdictLabel));
            Assert.Equal(("Sukrti Arya", "Deeksha Bansal", "Alfia Nadeem"), (r.BuyerName, r.DivisionHead, r.CategoryHead));

            var notInAm = Enriched(Item("2026-12-03", "9999999999", "RED", "ALLOW", engine: "NEW")).Single();
            Assert.False(notInAm.InArticleMaster);
            Assert.Equal(("", "New article", "Allow"), (notInAm.BrandType, notInAm.Concept, notInAm.Category));

            // a NOT_CHECKED answer has no items: one row with the error as its verdict
            var err = SapInsights.Enrich(new List<SapDecisionItemView> { new() { LogId = 9, HttpStatus = 400, ErrorCode = "VALIDATION_FAILED" } }, Data(), Names).Single();
            Assert.Equal(("VALIDATION_FAILED", ""), (err.VerdictLabel, err.Category));
        }

        [Theory]
        [InlineData("ALLOW", "Allow", "Allow")]
        [InlineData("BLOCK", "Block", "Block")]
        [InlineData("HOLD", "Hold — Don't Raise", "Hold")]
        [InlineData("REDUCE", "Hold — Don't Raise", "Reduce")]
        [InlineData("WATCH", "Watch List", "Watch List")]
        [InlineData("HOLD", "Exception — B&M Head", "Exception")]
        [InlineData(null, "", "")]
        public void The_category_follows_the_verdict_and_the_exception(string? verdict, string decision, string category) =>
            Assert.Equal(category, SapInsights.Category(verdict, decision));

        [Fact]
        public void The_search_finds_a_decision_by_article_vendor_PO_or_several_values()
        {
            var rows = Enriched(Item("2026-12-03", "1121102505", "RST", "BLOCK"), Item("2026-12-03", "1130152341", "LGN", "ALLOW"),
                                Item("2026-12-03", "1121105555", "BLK", "ALLOW", doc: "0000350104"));
            List<string> Q(string q, string? verdict = null) =>
                SapInsights.Filter(rows, new SapDecisionItemsReq { Q = q, Verdict = verdict }).Select(r => r.Ga).ToList();
            Assert.Equal(new[] { "1130152341" }, Q("gypsy"));                   // vendor name
            Assert.Equal(new[] { "1121102505" }, Q("22836"));                   // vendor code
            Assert.Equal(new[] { "1121105555" }, Q("350104"));                  // MRA number (/documents)
            Assert.Equal(new[] { "1121102505", "1130152341" }, Q("1121102505, 1130152341"));
            Assert.Equal(new[] { "1121102505" }, Q("", "BLOCK"));
            Assert.Empty(Q("", "EXCEPTION"));
        }

        // ── Audit ─────────────────────────────────────────────────────────

        private static SapAuditResponse Audit(List<SapDecisionItemView> items, string match = "vendor", string first = "both", params SapAuditMra[] mras) =>
            SapInsights.Audit(items, mras, new SapAuditReq { Match = match, FirstVerdict = first, LookAheadDays = 90 },
                              new DateTime(2026, 9, 1), new DateTime(2026, 12, 3), Ist);

        [Fact]
        public void A_blocked_option_allowed_again_under_a_new_article_code_is_a_pair()
        {
            var items = Enriched(
                Item("2026-11-12", "1121102505", "RST", "BLOCK"),                                        // first: multi concept Block
                Item("2026-11-21", "1121104981", "RST", "ALLOW", engine: "NEW", decision: "Auto Allow", qty: 8000, doc: "349910"),  // same group + vendor, new code
                Item("2026-11-22", "1121104981", "BLK", "ALLOW"),                                        // other colour: not the same option
                Item("2026-11-23", "1121102505", "RST", "ALLOW"));                                       // same article: not a new code
            var res = Audit(items);
            var p = Assert.Single(res.Pairs);
            Assert.Equal(("1121102505", "RST", "Block"), (p.First.Ga, p.First.Colour, p.First.Verdict));
            Assert.Equal(("1121104981", "RST", "349910", 8000.0), (p.Later.Ga, p.Later.Colour, p.Later.MraNo, p.Later.Qty ?? 0));
            Assert.Equal(("NEW", 9, "Sukrti Arya"), (p.Later.Engine, p.Days, p.Buyer));
            Assert.Equal((8000.0, 1, 9.0), (res.QtyAllowed, res.Buyers, res.MedianDays ?? 0));
        }

        [Fact]
        public void The_any_vendor_match_also_finds_another_vendor()
        {
            var items = Enriched(Item("2026-11-12", "1121102505", "RST", "BLOCK"), Item("2026-11-20", "1121105555", "RST", "ALLOW"));
            Assert.Empty(Audit(items, "vendor").Pairs);
            var p = Assert.Single(Audit(items, "any").Pairs);
            Assert.Equal(("1121105555", "30001", "22836"), (p.Later.Ga, p.LaterVendorCd, p.VendorCd));
        }

        [Fact]
        public void Only_multi_concept_blocks_and_exceptions_within_the_look_ahead_count()
        {
            var items = Enriched(
                Item("2026-11-01", "1130152341", "LGN", "HOLD", decision: DecisionEngine.Model.Decisions.Exception),
                Item("2026-11-14", "1130156210", "LGN", "ALLOW"),                    // 13 days later
                Item("2026-11-02", "1121102505", "RST", "BLOCK", engine: "B"),       // single concept block: not audited
                Item("2026-11-10", "1121104981", "RST", "ALLOW"));
            var res = Audit(items);
            var p = Assert.Single(res.Pairs);
            Assert.Equal(("Exception — B&M Head", 13), (p.First.Verdict, p.Days));
            Assert.Empty(Audit(items, first: "block").Pairs);

            // an allow after the look-ahead (90 days) is not a pair
            var late = Enriched(Item("2026-09-01", "1121102505", "RST", "BLOCK"), Item("2026-12-02", "1121104981", "RST", "ALLOW"));
            Assert.Empty(Audit(late).Pairs);
        }

        [Fact]
        public void An_MRA_of_the_new_article_without_a_tool_decision_is_also_a_pair()
        {
            var info = MraCapacity.ArticleMap(Data())["1121104981"];
            var items = Enriched(Item("2026-11-12", "1121102505", "RST", "BLOCK"));
            var p = Assert.Single(Audit(items, mras: new SapAuditMra("349921", "1121104981", "RST", 6000, "2026-11-25", "5901133012", info)).Pairs);
            Assert.Equal(("MRA only (no tool decision)", "349921", "5901133012", 13), (p.Later.Verdict, p.Later.MraNo, p.Later.PoNumber, p.Days));
            Assert.Null(p.Later.LogId);
            // an MRA created before the block is not counted
            Assert.Empty(Audit(items, mras: new SapAuditMra("349000", "1121104981", "RST", 6000, "2026-11-01", null, info)).Pairs);
        }

        // ── Analytics ─────────────────────────────────────────────────────

        [Fact]
        public void Each_option_counts_once_on_its_latest_decision()
        {
            var items = Enriched(
                Item("2026-11-10", "1121102505", "RST", "BLOCK"),
                Item("2026-11-20", "1121102505", "RST", "ALLOW", time: "09:00"),        // latest of RST → Allow
                Item("2026-11-20", "1121102505", "NVY", "HOLD", decision: DecisionEngine.Model.Decisions.Exception),
                Item("2026-11-20", "1121104981", "BLK", "REDUCE", engine: "B"),
                Item("2026-11-20", "1121104981", "WHT", "HOLD", engine: "B"),
                Item("2026-11-21", "1130152341", "LGN", "BLOCK"),
                Item("2026-11-21", "9999999999", "RED", "ALLOW", engine: "NEW"));
            var res = SapInsights.Analytics(items, new SapAnalyticsReq());
            // Reduce and Watch List keep their own columns; Not allowed % = Block + Hold + Exception ÷ Options = 3 / 6
            Assert.Equal((6, 2, 1, 0, 1, 1, 1), (res.Total.Options, res.Total.Allow, res.Total.Reduce, res.Total.Watch, res.Total.Block, res.Total.Hold, res.Total.Exception));
            Assert.Equal(50.0, res.Total.NotAllowedPct);
            var lw = res.Rows.Single(r => r.Label == "NON-PL › LADIES WESTERN");
            Assert.Equal((4, 1, 1, 0, 1, 1), (lw.Options, lw.Allow, lw.Reduce, lw.Block, lw.Hold, lw.Exception));
            Assert.Contains(res.Rows, r => r.Label == SapInsights.NotInAm && r.Options == 1);

            var multi = SapInsights.Analytics(items, new SapAnalyticsReq { Concept = "Multi" });
            Assert.Equal(3, multi.Total.Options);
            var buyers = SapInsights.Analytics(items, new SapAnalyticsReq { ViewBy = "buyer" });
            Assert.Equal(4, buyers.Rows.Single(r => r.Label == "Sukrti Arya").Options);

            // a number of the table opens exactly those decisions in the Decisions tab
            var drill = SapInsights.Filter(items, new SapDecisionItemsReq { LatestPerOption = true, ViewBy = "brand", ViewKey = "NON-PL › LADIES WESTERN", Category = "NotAllowed" });
            Assert.Equal(new[] { "1121102505|NVY", "1121104981|WHT" }, drill.Select(SapInsights.OptionKey).OrderBy(k => k));   // not the Reduce
            Assert.Equal(new[] { "1121104981|BLK" }, SapInsights.Filter(items, new SapDecisionItemsReq { LatestPerOption = true, Category = "Reduce" }).Select(SapInsights.OptionKey));
        }
    }
}
