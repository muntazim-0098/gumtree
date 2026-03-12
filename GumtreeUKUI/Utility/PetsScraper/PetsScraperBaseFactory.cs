using GumtreeDominatorCore.Enums;
using GumtreeUKCore.Interface;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKUtility;

namespace GumtreeUKUI.Utility.PetsScraper
{
  
    public class PetsScraperBaseFactory : IUkBaseFactory
    {
        public IUkUtilityFactory UkUtilityFactory()
        {
            var utilityFactory = new UkUtilityFactory();

            var builder = new UkBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.PetsScraper)
                .AddReportFactory(new PetsScraperReport())
                .AddViewCampaignFactory(new PetsScraperViewCampaign());

            return builder.UkUtilityFactory;
        }
    }
}
