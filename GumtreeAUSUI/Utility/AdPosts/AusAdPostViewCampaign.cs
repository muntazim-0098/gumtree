using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.Interface;
using GumtreeAUSUI.AusViews.AdPosts;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using Newtonsoft.Json;
using System;
using System.Globalization;
using System.Windows;

namespace GumtreeAUSUI.Utility.AdPosts
{    
    public class AusAdPostViewCampaign : IAusViewCampaign
    {
        public void ManageCampaign(TemplateModel templateDetails, CampaignDetails campaignDetails,
           bool isEditCampaignName,
           Visibility cancelEditVisibility, string campaignButtonContent, string templateId)
        {
            var objComment = AusAdPost.GetSingeltonObjectAdPostConfig();

            if (campaignButtonContent == ConstantVariable.CreateCampaign())
                objComment.CampaignName =
                    $"{SocialNetworks.AUS} {campaignDetails.SubModule} [{DateTime.Now.ToString(CultureInfo.InvariantCulture)}]";

            objComment.IsEditCampaignName = isEditCampaignName;
            objComment.CampaignButtonContent = campaignButtonContent;
            objComment.CancelEditVisibility = cancelEditVisibility;
            objComment.TemplateId = templateId;
            objComment.CampaignName = campaignDetails.CampaignName;
            objComment.SelectedAccountCount = campaignDetails.SelectedAccountList.Count +
                                              $" {"LangKeyAccountSelected".FromResourceDictionary()}";
            objComment.DataScraperFooter.list_SelectedAccounts = campaignDetails.SelectedAccountList;

            objComment.ObjViewModel.AusAdPostsModel =
                JsonConvert.DeserializeObject<AusAdPostsModel>(templateDetails.ActivitySettings);

            objComment.ObjViewModel.AusAdPostsModel =
                templateDetails.ActivitySettings.GetActivityModel<AusAdPostsModel>(
                    objComment.ObjViewModel.Model, true);

            objComment.MainGrid.DataContext = objComment.ObjViewModel;

            TabSwitcher.ChangeTabIndex(3, 0);
        }
    }
}
