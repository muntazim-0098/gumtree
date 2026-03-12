using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;


namespace GumtreeAUSUI.Utility.RealEstateScraper
{
  
    public class RealEstateScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.RealEstateScraper)
                .AddReportFactory(new RealEstateScraperReport())
                .AddViewCampaignFactory(new RealEstateScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
