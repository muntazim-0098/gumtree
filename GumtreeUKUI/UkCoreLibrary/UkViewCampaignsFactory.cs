using CommonServiceLocator;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.FileManagers;
using GumtreeDominatorCore.Interfaces;
using GumtreeUKCore.UKUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GumtreeUKUI.UkCoreLibrary
{
  
    public class UkViewCampaignsFactory : IViewCampaignsFactory
    {
        public void ViewCampaigns(string campaignId, string openCampaignType)
        {
            var campaignFileManager = ServiceLocator.Current.GetInstance<ICampaignsFileManager>();
            var campaignDetails = campaignFileManager.GetCampaignById(campaignId);

            var templatesFileManager = ServiceLocator.Current.GetInstance<ITemplatesFileManager>();
            var templateDetails = templatesFileManager.GetTemplateById(campaignDetails.TemplateId);

            var activityType = (ActivityType)Enum.Parse(typeof(ActivityType), templateDetails.ActivityType);

            try
            {
                var baseFactory = UkInitialize.GetModuleLibrary(activityType);

                var view = baseFactory.UkUtilityFactory().UkViewCampaign;

                view.ManageCampaign(templateDetails,
                    campaignDetails,
                    true,
                    Visibility.Visible,
                    openCampaignType,
                    campaignDetails.TemplateId);
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }
    }
}
