using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.CarScraper
{

    public class CarScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.CarScraper)
                .AddReportFactory(new CarScraperReport())
                .AddViewCampaignFactory(new CarScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
