using GumtreeDominatorCore.Enums;
using GumtreeUKCore.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKFactories
{
   
    public class UkUtilityFactory : IUkUtilityFactory
    {
        public ActivityType ModuleName { get; set; }

        public IUkReportFactory UkReportFactory { get; set; }

        public IUkViewCampaign UkViewCampaign { get; set; }
    }
}
