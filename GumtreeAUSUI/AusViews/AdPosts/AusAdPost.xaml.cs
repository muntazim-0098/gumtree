using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusViewModel.AdPost;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using MahApps.Metro.Controls.Dialogs;

namespace GumtreeAUSUI.AusViews.AdPosts
{
    /// <summary>
    /// Interaction logic for AusAdPost.xaml
    /// </summary>
    public class AusAdPostBase : ModuleSettingsUserControl<AusAdPostsViewModel, AusAdPostsModel>
    {
        protected override bool ValidateCampaign()
        {
            // Check queries
            if (Model.ObsAusCreateAdPostInfo.Count == 0)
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
    public sealed partial class AusAdPost
    {
        private AusAdPost()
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

        private static AusAdPost _currentUserScraper { get; set; }

        public static AusAdPost GetSingeltonObjectAdPostConfig()
        {
            return _currentUserScraper ?? (_currentUserScraper = new AusAdPost());
        }
    }
}
