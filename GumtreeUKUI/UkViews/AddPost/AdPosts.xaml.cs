using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Models.Ukmodel;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using GumtreeUKCore.UKModel;
using GumtreeUKCore.UKViewModel.AdPoster;
using GumtreeUKCore.UKViewModel.Scraper;
using MahApps.Metro.Controls.Dialogs;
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

namespace GumtreeUKUI.UkViews.AddPost
{
    /// <summary>
    /// Interaction logic for AdPosts.xaml
    /// </summary>
   
    public class AdPostsBase : ModuleSettingsUserControl<AdPostViewModel, AdPostModel>
    {
        protected override bool ValidateCampaign()
        {
            // Check queries
            if (Model.ObsCreateAdPostInfo.Count == 0)
            {
                DialogCoordinator.Instance.ShowModalMessageExternal(this, "LangKeyError".FromResourceDictionary(),
                    "LangKeyErrorAddAtLeastOneQuery".FromResourceDictionary());
                return false;
            }

            return base.ValidateCampaign();
        }
    }
    /// <summary>
    /// Interaction logic for DataScraper.xaml
    /// </summary>
    public sealed partial class AdPosts
    {
        private AdPosts()
        {
            InitializeComponent();

            InitializeBaseClass
            (
                header: HeaderControl,
                footer: DataScraperFooter,
                MainGrid: MainGrid,
                activityType: ActivityType.AdPosts,
                moduleName: "AdPosts"
            );

            // Help control links. 

            SetDataContext();
            DialogParticipation.SetRegister(this, this);
        }

        private static AdPosts _currentUserScraper { get; set; }

        public static AdPosts GetSingeltonObjectAdPostsConfig()
        {
            return _currentUserScraper ?? (_currentUserScraper = new AdPosts());
        }
    }

}
