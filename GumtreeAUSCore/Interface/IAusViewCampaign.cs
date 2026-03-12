using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GumtreeAUSCore.Interface
{
    public interface IAusViewCampaign
    {
          void ManageCampaign(TemplateModel templateDetails,
          CampaignDetails campaignDetails,
          bool isEditCampaignName,
          Visibility cancelEditVisibility,
          string campaignButtonContent,
          string templateId);
    }
}

