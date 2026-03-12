using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.JobsScraper
{
   
    public class JobsScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.JobsScraper)
                .AddReportFactory(new JobsScraperReport())
                .AddViewCampaignFactory(new JobsScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
