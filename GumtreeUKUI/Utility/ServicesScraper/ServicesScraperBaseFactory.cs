using GumtreeDominatorCore.Enums;
using GumtreeUKCore.Interface;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKUtility;

namespace GumtreeUKUI.Utility.ServicesScraper
{
  
    public class ServicesScraperBaseFactory : IUkBaseFactory
    {
        public IUkUtilityFactory UkUtilityFactory()
        {
            var utilityFactory = new UkUtilityFactory();

            var builder = new UkBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.ServicesScraper)
                .AddReportFactory(new ServicesScraperReport())
                .AddViewCampaignFactory(new ServicesScraperViewCampaign());

            return builder.UkUtilityFactory;
        }
    }
}
