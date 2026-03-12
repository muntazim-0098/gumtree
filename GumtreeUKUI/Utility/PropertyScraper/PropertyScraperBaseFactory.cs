using GumtreeDominatorCore.Enums;
using GumtreeUKCore.Interface;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKUtility;
using GumtreeUKUI.Utility.PropertyScraper.ForSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKUI.Utility.PropertyScraper
{
   
  public class PropertyScraperBaseFactory : IUkBaseFactory
    {
        public IUkUtilityFactory UkUtilityFactory()
        {
            var utilityFactory = new UkUtilityFactory();

            var builder = new UkBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.PropertyScraper)
                .AddReportFactory(new PropertyScraperReport())
                .AddViewCampaignFactory(new PropertyScraperViewCampaign());

            return builder.UkUtilityFactory;
        }
    }
}
