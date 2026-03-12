using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.Interface;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GumtreeAUSUI.Utility.EletronicsAndComputerScraper
{
   
    public class EletronicsAndComputerScraperViewCampaign : IAusViewCampaign
    {
        public void ManageCampaign(TemplateModel templateDetails, CampaignDetails campaignDetails,
           bool isEditCampaignName,
           Visibility cancelEditVisibility, string campaignButtonContent, string templateId)
        {
            var objComment = AusViews.Scraper.EletronicsAndComputerScraper.GetSingeltonObjectEletronicsAndComputerConfig();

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
            objComment.ObjViewModel.DataScraperModel =
                JsonConvert.DeserializeObject<DataScraperModel>(templateDetails.ActivitySettings);

            objComment.MainGrid.DataContext = objComment.ObjViewModel;

            TabSwitcher.ChangeTabIndex(1, 7);
        }
    }
}
