using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.PetsScraper
{
   
    public class PetsScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.PetsScraper)
                .AddReportFactory(new PetsScraperReport())
                .AddViewCampaignFactory(new PetsScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
