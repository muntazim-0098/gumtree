using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusUtility;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSUI.Utility.ResumesScraper
{
    
    public class ResumesScraperBaseFactory : IAusBaseFactory
    {
        public IAusUtilityFactory AusUtilityFactory()
        {
            var utilityFactory = new AusUtilityFactory();

            var builder = new AusBaseFactoryBuilder(utilityFactory)
                .AddModuleName(ActivityType.ResumesScraper)
                .AddReportFactory(new ResumesScraperReport())
                .AddViewCampaignFactory(new ResumesScraperViewCampaign());

            return builder.AusUtilityFactory;
        }
    }
}
