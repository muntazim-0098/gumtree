using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.TicketsScraper
{
   
    public class TicketsScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.TicketsScraper)
                .AddReportFactory(new TicketsScraperReport())
                .AddViewCampaignFactory(new TicketsScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
