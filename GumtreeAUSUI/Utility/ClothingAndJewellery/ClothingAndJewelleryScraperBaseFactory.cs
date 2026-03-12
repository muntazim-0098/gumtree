using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;

namespace GumtreeAUSUI.Utility.ClothingAndJewellery
{
   
    public class ClothingAndJewelleryScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.ClothingAndJewelleryScraper)
                .AddReportFactory(new ClothingAndJewelleryScraperReport())
                .AddViewCampaignFactory(new ClothingAndJewelleryScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
