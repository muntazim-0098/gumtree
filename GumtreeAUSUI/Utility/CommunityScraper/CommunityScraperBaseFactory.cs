using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.CommunityScraper
{
   
    public class CommunityScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.CommunityScraper)
                .AddReportFactory(new CommunityScraperReport())
                .AddViewCampaignFactory(new CommunityScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
