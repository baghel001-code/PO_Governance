using Application.Interfaces.V1.Sap;
using Application.Services.V1.Sap;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DIResolver
{
    public static class SapRegistration
    {
        /// <summary>
        /// Registers the SAP R/3 interface use cases (/api/sap/v1 and the /admin/sap screen): decisions, events, Basic-auth of the
        /// technical users, ping / reason codes, the portal monitoring service, and the SAP decision engine. Needs an
        /// <see cref="ISapRepository"/> and the SapInterface options (Infrastructure <c>AddSapInterface</c>).
        /// </summary>
        public static IServiceCollection AddSapServices(this IServiceCollection services)
        {
            services.AddDecisionEngine();
            services.AddSingleton<ISapEventService, SapEventService>();
            services.AddSingleton<ISapDecisionService, SapDecisionService>();
            services.AddSingleton<ISapAuthService, SapAuthService>();
            services.AddSingleton<ISapUtilityService, SapUtilityService>();
            services.AddSingleton<ISapAdminService, SapAdminService>();
            services.AddSingleton<ISapInsightsService, SapInsightsService>();   // Decisions item by item, Audit, Analytics (Dec 2026)
            services.AddSingleton<ISapDocumentService, SapDocumentService>();
            services.AddSingleton<ISapVerdictViewService, SapVerdictViewService>();
            services.AddSingleton<IMraCapacitySource, MraCapacitySource>(); // replayed MRA position for the engines (cached per stamp)
            services.AddSingleton<ISapMraFeedService, SapMraFeedService>(); // POST /api/sap/v1/mra-events, /po-events
            services.AddSingleton<IMraService, MraService>();             // Data Setup → MRA file, MRA Queues, SAP Feed
            return services;
        }
    }
}
