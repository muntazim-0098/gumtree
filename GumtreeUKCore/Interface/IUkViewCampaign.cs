using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GumtreeUKCore.Interface
{
   public  interface IUkViewCampaign
    {
        void ManageCampaign(TemplateModel templateDetails,
          CampaignDetails campaignDetails,
          bool isEditCampaignName,
          Visibility cancelEditVisibility,
          string campaignButtonContent,
          string templateId);
    }
}
