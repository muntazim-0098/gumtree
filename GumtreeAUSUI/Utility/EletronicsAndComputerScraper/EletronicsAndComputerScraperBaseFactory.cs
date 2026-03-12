using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.EletronicsAndComputerScraper
{
    
    public class EletronicsAndComputerScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.EletronicsAndComputerScraper)
                .AddReportFactory(new EletronicsAndComputerScraperReport())
                .AddViewCampaignFactory(new EletronicsAndComputerScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
