using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.Interface;
using GumtreeUKCore.UKModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GumtreeUKUI.Utility.AdPosts
{
   
    public class AdPostViewCampaign : IUkViewCampaign
    {
        public void ManageCampaign(TemplateModel templateDetails, CampaignDetails campaignDetails,
           bool isEditCampaignName,
           Visibility cancelEditVisibility, string campaignButtonContent, string templateId)
        {
            var objComment = UkViews.AddPost.AdPosts.GetSingeltonObjectAdPostsConfig();

            if (campaignButtonContent == ConstantVariable.CreateCampaign())
                objComment.CampaignName =
                    $"{SocialNetworks.UK} {campaignDetails.SubModule} [{DateTime.Now.ToString(CultureInfo.InvariantCulture)}]";

            objComment.IsEditCampaignName = isEditCampaignName;
            objComment.CampaignButtonContent = campaignButtonContent;
            objComment.CancelEditVisibility = cancelEditVisibility;
            objComment.TemplateId = templateId;
            objComment.CampaignName = campaignDetails.CampaignName;
            objComment.SelectedAccountCount = campaignDetails.SelectedAccountList.Count +
                                              $" {"LangKeyAccountSelected".FromResourceDictionary()}";
            objComment.DataScraperFooter.list_SelectedAccounts = campaignDetails.SelectedAccountList;

            objComment.ObjViewModel.AdPostModel =
                JsonConvert.DeserializeObject<AdPostModel>(templateDetails.ActivitySettings);

            objComment.ObjViewModel.AdPostModel =
                templateDetails.ActivitySettings.GetActivityModel<AdPostModel>(
                    objComment.ObjViewModel.Model, true);

            objComment.MainGrid.DataContext = objComment.ObjViewModel;

            TabSwitcher.ChangeTabIndex(3, 0);
        }
    }
}
