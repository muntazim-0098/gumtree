using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusFactories
{
    
    public class AusUtilityFactory : IAusUtilityFactory
    {
        public ActivityType ModuleName { get; set; }

        public IAusReportFactory AusReportFactory { get; set; }

        public IAusViewCampaign AusViewCampaign { get; set; }
    }
}
