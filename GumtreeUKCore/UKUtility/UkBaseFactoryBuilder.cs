using GumtreeDominatorCore.Enums;
using GumtreeUKCore.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKUtility
{
   
    public class UkBaseFactoryBuilder
    {
        public UkBaseFactoryBuilder(IUkUtilityFactory ukUtilityFactory)
        {
            UkUtilityFactory = ukUtilityFactory;
        }

        public IUkUtilityFactory UkUtilityFactory { get; set; }

        public UkBaseFactoryBuilder AddModuleName(ActivityType moduleName)
        {
            UkUtilityFactory.ModuleName = moduleName;
            return this;
        }

        public UkBaseFactoryBuilder AddReportFactory(IUkReportFactory reportFactory)
        {
            UkUtilityFactory.UkReportFactory = reportFactory;
            return this;
        }

        public UkBaseFactoryBuilder AddViewCampaignFactory(IUkViewCampaign ukViewCampaign)
        {
            UkUtilityFactory.UkViewCampaign = ukViewCampaign;
            return this;
        }
    }
}
