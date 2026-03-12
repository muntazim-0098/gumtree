using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSUI.Utility.AntiquesScraper
{
    
    public class AntiquesScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.AntiquesScraper)
                .AddReportFactory(new AntiquesScraperReport())
                .AddViewCampaignFactory(new AntiquesScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
