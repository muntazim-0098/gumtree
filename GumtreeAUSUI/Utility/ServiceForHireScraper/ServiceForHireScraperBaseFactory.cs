using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.ServiceForHireScraper
{
   
    public class ServiceForHireScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.ServiceForHireScraper)
                .AddReportFactory(new ServiceForHireScraperReport())
                .AddViewCampaignFactory(new ServiceForHireScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
