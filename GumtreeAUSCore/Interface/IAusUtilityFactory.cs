using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.Interface
{
    public interface IAusUtilityFactory
    {
        ActivityType ModuleName { get; set; }

        IAusReportFactory AusReportFactory { get; set; }

        IAusViewCampaign AusViewCampaign { get; set; }
    }
}
