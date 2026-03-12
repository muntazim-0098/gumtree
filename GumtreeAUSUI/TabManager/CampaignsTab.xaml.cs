using GumtreeDominatorCore;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GumtreeAUSUI.TabManager
{
    /// <summary>
    /// Interaction logic for CampaignsTab.xaml
    /// </summary>
    public partial class CampaignsTab
    {
        private static CampaignsTab _objCampaignsTab;

        public CampaignsTab()
        {
            InitializeComponent();
            try
            {
                var tabItems = new List<TabItemTemplates>
                {
                    new TabItemTemplates
                    {
                        Title = Application.Current.FindResource("LangKeyAllCampaigns") == null
                            ? "All Campaigns"
                            : Application.Current.FindResource("LangKeyAllCampaigns")?.ToString(),
                        Content = new Lazy<UserControl>(() =>
                            new GumtreeDominatorUIUtility.CustomControls.Campaigns(SocialNetworks.AUS))
                    }
                };
                CampaignTabs.ItemsSource = tabItems;

                //IViewCampaignsFactory campaignsFactory = SocinatorInitialize
                //    .GetSocialLibrary(SocialNetworks.Tumblr)
                //    .GetNetworkCoreFactory()
                //    .ViewCampaigns;
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }

        public static CampaignsTab GetSingletonObjectCampaignsTab()
        {
            return _objCampaignsTab ?? (_objCampaignsTab = new CampaignsTab());
        }
    }
}
