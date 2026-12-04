using Domain.Entities.Base;

namespace Domain.Entities.Sap
{
    // ─────────────────────────────────────────────────────────────────────────────
    // SAP Interface (admin, Dec 2026): the Decisions tab item by item (article · colour · group · vendor), the Audit tab
    // (blocked multi concept options raised again under a new article code) and the Analytics tab (decision counts).
    // Group (Brand Type · Division · MC · MRP · Flag) and vendor come from the Article Master by generic article; buyer,
    // Division Head and Category Head from the SCR mapping (Brand Type + MC + MRP). Report only — no decision is changed.
    // ─────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// One item of a decision (one row per article + colour): the decision log fields, the item, and — filled by the API —
    /// the Article Master group, vendor, concept, category and SCR owners. A decision without logged items (a NOT_CHECKED
    /// answer) is one row with the item fields empty.
    /// </summary>
    public sealed class SapDecisionItemView
    {
        // ── decision log (PRO_SAP_DECISION_GET ITEMS)
        public long LogId { get; set; }
        public string? DecisionId { get; set; }
        public string RequestId { get; set; } = "";
        public string? PoNumber { get; set; }
        public string? BuyerUser { get; set; }
        public string? Mode { get; set; }
        public string? RouteTo { get; set; }
        public string? OverallVerdict { get; set; }
        public int HttpStatus { get; set; }
        public string? ErrorCode { get; set; }
        public string? TechUser { get; set; }
        public string? ClientIp { get; set; }
        public bool IsTest { get; set; }
        public DateTimeOffset DecidedAt { get; set; }
        public int ItemCount { get; set; }
        /// <summary>Current final document of the decision (the MRA number SAP sent with POST /documents).</summary>
        public string? DocumentNo { get; set; }

        // ── item (null when the decision has no logged items)
        public int? PoItem { get; set; }
        public string? GenericArticle { get; set; }
        public string? Gm { get; set; }
        public string? Colour { get; set; }
        public string? ColourSent { get; set; }
        public string? DeliveryMonth { get; set; }
        public double? OrderQty { get; set; }
        /// <summary>SAP verdict of the item: ALLOW, REDUCE, WATCH, HOLD, BLOCK (null = not decided).</summary>
        public string? Verdict { get; set; }
        /// <summary>A = multi concept, B = single concept, NEW = new article.</summary>
        public string? Engine { get; set; }
        /// <summary>The tool's decision ("Allow", "Block", "Exception — B&amp;M Head", "Hold — Don't Raise" …).</summary>
        public string? EngineDecision { get; set; }

        // ── filled by the API
        /// <summary>Generic article, last 10 digits (the Article Master key).</summary>
        public string Ga { get; set; } = "";
        public bool InArticleMaster { get; set; }
        public string BrandType { get; set; } = "";
        public string Division { get; set; } = "";
        public string McCd { get; set; } = "";
        public string McDesc { get; set; } = "";
        public string Mrp { get; set; } = "";
        public string Flag { get; set; } = "";
        public string VendorCd { get; set; } = "";
        public string VendorName { get; set; } = "";
        /// <summary>"Single", "Multi", "New article" or "" (no item).</summary>
        public string Concept { get; set; } = "";
        /// <summary>"Allow", "Reduce", "Watch List", "Hold", "Block", "Exception" or "" (not decided).</summary>
        public string Category { get; set; } = "";
        /// <summary>What to show in the verdict column: the SAP verdict, or "EXCEPTION – B&amp;M HEAD".</summary>
        public string VerdictLabel { get; set; } = "";
        public string BuyerName { get; set; } = "";
        public string DivisionHead { get; set; } = "";
        public string CategoryHead { get; set; } = "";
    }

    /// <summary>SapDecisionItems / the Decisions tab: filters. The search and the drill-down filters work on the enriched rows.</summary>
    public sealed class SapDecisionItemsReq : BaseRequest
    {
        public string? From { get; set; }
        public string? To { get; set; }
        /// <summary>Contains (any case): PO, request ID, decision ID, MRA number, generic article, colour, MC, vendor code or name.</summary>
        public string? Q { get; set; }
        public string? Verdict { get; set; }
        public string? Mode { get; set; }
        /// <summary>"all" (default), "ok" (HTTP 200), "error" (NOT_CHECKED answers).</summary>
        public string? Status { get; set; }
        public bool IncludeTests { get; set; }
        public int Max { get; set; } = 500;

        // ── drill-down from the Analytics tab
        /// <summary>"Single", "Multi", "New article" or empty.</summary>
        public string? Concept { get; set; }
        /// <summary>"Allow", "Reduce", "Watch List", "Hold", "Block", "Exception", "NotAllowed" or empty.</summary>
        public string? Category { get; set; }
        /// <summary>Analytics view ("brand", "buyer", "dh", "ch") and the row key of that view.</summary>
        public string? ViewBy { get; set; }
        public string? ViewKey { get; set; }
        /// <summary>Only the latest decision of each option (generic article + colour) in the range, as Analytics counts.</summary>
        public bool LatestPerOption { get; set; }
    }

    public sealed class SapDecisionItemsResponse
    {
        public List<SapDecisionItemView> Items { get; set; } = new();
        /// <summary>Rows matching the filters (Items holds the newest Max of them).</summary>
        public int Total { get; set; }
        /// <summary>False when no Article Master is loaded (group and vendor columns stay empty).</summary>
        public bool ArticleMasterLoaded { get; set; }
    }

    /// <summary>SapAudit: blocked / exception multi concept options raised again under a new article code.</summary>
    public sealed class SapAuditReq : BaseRequest
    {
        /// <summary>Date range of the FIRST (blocked / exception) decision.</summary>
        public string? From { get; set; }
        public string? To { get; set; }
        /// <summary>Days after the first decision in which a later allow / MRA counts (default 90).</summary>
        public int LookAheadDays { get; set; } = 90;
        /// <summary>"vendor" (Brand + MC + MRP + Flag + Colour + Vendor, default) or "any" (without the vendor).</summary>
        public string? Match { get; set; } = "vendor";
        /// <summary>"both" (default), "block" or "exception".</summary>
        public string? FirstVerdict { get; set; } = "both";
        public string? Buyer { get; set; }
        public string? Vendor { get; set; }
        public string? Brand { get; set; }
        public string? Division { get; set; }
        public string? Mc { get; set; }
    }

    /// <summary>One side of an audit pair.</summary>
    public sealed class SapAuditSide
    {
        public DateTimeOffset? DecidedAt { get; set; }
        public long? LogId { get; set; }
        public string? DecisionId { get; set; }
        public string Ga { get; set; } = "";
        public string Colour { get; set; } = "";
        /// <summary>Tool decision ("Block", "Exception — B&amp;M Head", "Allow", "Auto Allow"…) or "MRA only".</summary>
        public string Verdict { get; set; } = "";
        public string? Engine { get; set; }
        public double? Qty { get; set; }
        public string? PoNumber { get; set; }
        /// <summary>MRA number(s) of the new article in the window (/documents link or the MRA file).</summary>
        public string? MraNo { get; set; }
        /// <summary>MRA created on (yyyy-MM-dd) when the later side is an MRA without a decision.</summary>
        public string? CreatedOn { get; set; }
    }

    public sealed class SapAuditPair
    {
        public SapAuditSide First { get; set; } = new();
        public SapAuditSide Later { get; set; } = new();
        public string BrandType { get; set; } = "";
        public string Division { get; set; } = "";
        public string McCd { get; set; } = "";
        public string McDesc { get; set; } = "";
        public string Mrp { get; set; } = "";
        public string Flag { get; set; } = "";
        public string VendorCd { get; set; } = "";
        public string VendorName { get; set; } = "";
        /// <summary>Vendor of the new article (differs from VendorCd with the "any vendor" match).</summary>
        public string LaterVendorCd { get; set; } = "";
        public string LaterVendorName { get; set; } = "";
        public string Buyer { get; set; } = "";
        public string? BuyerUser { get; set; }
        public int Days { get; set; }
    }

    public sealed class SapAuditResponse
    {
        public List<SapAuditPair> Pairs { get; set; } = new();
        public double QtyAllowed { get; set; }
        public int Buyers { get; set; }
        public double? MedianDays { get; set; }
        /// <summary>First decisions checked (multi concept Block / Exception in the range).</summary>
        public int Checked { get; set; }
        public bool ArticleMasterLoaded { get; set; }
        // filter lists (from the first decisions in the range)
        public List<string> BuyerList { get; set; } = new();
        public List<string> VendorList { get; set; } = new();
        public List<string> BrandList { get; set; } = new();
        public List<string> DivisionList { get; set; } = new();
        public List<string> McList { get; set; } = new();
    }

    /// <summary>SapAnalytics: decision counts.</summary>
    public sealed class SapAnalyticsReq : BaseRequest
    {
        public string? From { get; set; }
        public string? To { get; set; }
        /// <summary>"all" (default), "Single", "Multi", "New article".</summary>
        public string? Concept { get; set; }
        /// <summary>"brand" (Brand Type › Division, default), "buyer", "dh" (Division Head), "ch" (Category Head).</summary>
        public string? ViewBy { get; set; } = "brand";
    }

    public sealed class SapAnalyticsRow
    {
        /// <summary>Key of the row (the drill-down ViewKey).</summary>
        public string Key { get; set; } = "";
        public string Label { get; set; } = "";
        public int Options { get; set; }
        public int Allow { get; set; }
        /// <summary>REDUCE: allowed only up to Max Permissible.</summary>
        public int Reduce { get; set; }
        /// <summary>WATCH: Watch List.</summary>
        public int Watch { get; set; }
        public int Block { get; set; }
        public int Hold { get; set; }
        public int Exception { get; set; }
        /// <summary>(Block + Hold + Exception) ÷ Options × 100, one decimal.</summary>
        public double NotAllowedPct { get; set; }
    }

    public sealed class SapAnalyticsResponse
    {
        public List<SapAnalyticsRow> Rows { get; set; } = new();
        public SapAnalyticsRow Total { get; set; } = new() { Key = "", Label = "Total" };
        public string ViewBy { get; set; } = "brand";
        public bool ArticleMasterLoaded { get; set; }
    }
}
