using System.Globalization;
using Application.Interfaces.V1;
using Application.Interfaces.V1.Sap;
using DecisionEngine.Model;
using DecisionEngine.Mra;
using Domain.Entities.Sap;
using Domain.Exceptions;

namespace Application.Services.V1.Sap
{
    /// <summary>
    /// SAP Interface tabs of Dec 2026 (admin only, the controller checks): the decision items of a date range
    /// (PRO_SAP_DECISION_GET ITEMS) enriched with the Article Master group / vendor and the SCR owners (<see cref="SapInsights"/>).
    /// </summary>
    public sealed class SapInsightsService : ISapInsightsService
    {
        /// <summary>Most decision item rows read for one request (≈ 4 months of decisions).</summary>
        public const int MaxItemRows = 200_000;

        private readonly ISapRepository _repo;
        private readonly IDatasetCache _cache;
        private readonly IAppClock _clock;
        private readonly IAccountsService _acc;
        private readonly IMraCapacitySource? _mra;

        public SapInsightsService(ISapRepository repo, IDatasetCache cache, IAppClock clock, IAccountsService acc, IMraCapacitySource? mra = null)
        {
            _repo = repo; _cache = cache; _clock = clock; _acc = acc; _mra = mra;
        }

        private int Tz => (int)_clock.Now.Offset.TotalMinutes;

        private void RequireStore()
        {
            if (!_repo.Available) throw new ServiceUnavailableException(_repo.UnavailableReason ?? "SAP interface requires SQL Server storage");
        }

        private static DateTime? Parse(string? ymd) =>
            DateTime.TryParseExact((ymd ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

        private static string Ymd(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        /// <summary>The range (both included); From defaults to <paramref name="defaultDays"/> days back, To to today; From &gt; To is an error.</summary>
        private (DateTime From, DateTime To) Range(string? from, string? to, int defaultDays)
        {
            var today = Parse(_clock.Today) ?? DateTime.Today;
            var t = Parse(to) ?? today;
            var f = Parse(from) ?? t.AddDays(-defaultDays);
            if (f > t) throw new AppValidationException("From is after To");
            return (f, t);
        }

        private async Task<(List<SapDecisionItemView> Rows, EngineData Data)> ItemsAsync(DateTime from, DateTime to, string? mode, string? status, bool tests,
                                                                                         CancellationToken ct)
        {
            RequireStore();
            var rows = await _repo.ListDecisionItemsAsync(Ymd(from), Ymd(to), mode, status, tests, MaxItemRows, Tz, ct);
            var data = await _cache.GetCurrentAsync(ct);
            var names = (await _acc.GetUsersAsync(ct)).Where(u => !string.IsNullOrEmpty(u.Email))
                                                     .GroupBy(u => u.Email, StringComparer.OrdinalIgnoreCase)
                                                     .ToDictionary(g => g.Key, g => g.First().Name ?? "", StringComparer.OrdinalIgnoreCase);
            return (SapInsights.Enrich(rows, data, names), data);
        }

        private static bool AmLoaded(EngineData data) => data.ArtMaster is { Count: > 0 };

        public async Task<SapDecisionItemsResponse> DecisionItemsAsync(SapDecisionItemsReq req, CancellationToken ct = default)
        {
            var (f, t) = Range(req.From, req.To, 6);
            var (rows, data) = await ItemsAsync(f, t, req.Mode, req.Status, req.IncludeTests, ct);
            var hit = SapInsights.Filter(rows, req);
            var max = Math.Clamp(req.Max <= 0 ? 500 : req.Max, 1, 20_000);
            return new SapDecisionItemsResponse { Items = hit.Take(max).ToList(), Total = hit.Count, ArticleMasterLoaded = AmLoaded(data) };
        }

        public async Task<SapAuditResponse> AuditAsync(SapAuditReq req, CancellationToken ct = default)
        {
            var (f, t) = Range(req.From, req.To, 90);
            var look = Math.Clamp(req.LookAheadDays <= 0 ? 90 : req.LookAheadDays, 1, 365);
            var (rows, data) = await ItemsAsync(f, t.AddDays(look), null, "ok", false, ct);
            var mras = new List<SapAuditMra>();
            if (_mra != null && await _mra.GetFullAsync(data, ct) is { } full)
                foreach (var (no, m, c) in full.Capacity.Rows)
                    mras.Add(new SapAuditMra(no, MraNorm.Ga(m.Ga), m.Colour, m.Qty, m.CreatedOn, m.PoNo ?? m.Pos.FirstOrDefault()?.Po, c.Info));
            var res = SapInsights.Audit(rows, mras, req, f, t, _clock.Now.Offset);
            res.ArticleMasterLoaded = AmLoaded(data);
            return res;
        }

        public async Task<SapAnalyticsResponse> AnalyticsAsync(SapAnalyticsReq req, CancellationToken ct = default)
        {
            var (f, t) = Range(req.From, req.To, 30);
            var (rows, data) = await ItemsAsync(f, t, null, "ok", false, ct);
            var res = SapInsights.Analytics(rows, req);
            res.ArticleMasterLoaded = AmLoaded(data);
            return res;
        }
    }
}
