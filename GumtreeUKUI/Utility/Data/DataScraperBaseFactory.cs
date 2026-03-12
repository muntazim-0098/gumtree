using GumtreeDominatorCore.Enums;
using GumtreeUKCore.Interface;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKUI.Utility.Data
{
    class DataScraperBaseFactory : IUkBaseFactory
    {
        public IUkUtilityFactory UkUtilityFactory()
        {
            var utilityFactory = new UkUtilityFactory();

            var builder = new UkBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.DataScraper)
                .AddReportFactory(new DataScraperReport())
                .AddViewCampaignFactory(new DataScraperViewCampaign());

            return builder.UkUtilityFactory;
        }
    }
}
