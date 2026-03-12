using GumtreeDominatorCore.Enums;
using GumtreeUKCore.Interface;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKUI.Utility.CommunityScraper
{
    public class CommunityScraperBaseFactory : IUkBaseFactory
    {
        public IUkUtilityFactory UkUtilityFactory()
        {
            var utilityFactory = new UkUtilityFactory();

            var builder = new UkBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.CommunityScraper)
                .AddReportFactory(new CommunityScraperReport())
                .AddViewCampaignFactory(new CommunityScraperViewCampaign());

            return builder.UkUtilityFactory;
        }
    }
}
