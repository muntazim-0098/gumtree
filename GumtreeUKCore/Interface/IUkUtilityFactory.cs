using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.Interface
{
   public interface IUkUtilityFactory
    {
        ActivityType ModuleName { get; set; }

        IUkReportFactory UkReportFactory { get; set; }

        IUkViewCampaign UkViewCampaign { get; set; }
    }
}
