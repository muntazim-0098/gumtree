using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusUtility
{
   
    public class AusBaseFactoryBuilder
    {
        public AusBaseFactoryBuilder(IAusUtilityFactory ausUtilityFactory)
        {
            AusUtilityFactory = ausUtilityFactory;
        }

        public IAusUtilityFactory AusUtilityFactory { get; set; }

        public AusBaseFactoryBuilder AddModuleName(ActivityType moduleName)
        {
            AusUtilityFactory.ModuleName = moduleName;
            return this;
        }

        public AusBaseFactoryBuilder AddReportFactory(IAusReportFactory reportFactory)
        {
            AusUtilityFactory.AusReportFactory = reportFactory;
            return this;
        }

        public AusBaseFactoryBuilder AddViewCampaignFactory(IAusViewCampaign ausViewCampaign)
        {
            AusUtilityFactory.AusViewCampaign = ausViewCampaign;
            return this;
        }
    }
}
