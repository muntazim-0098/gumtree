using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using GumtreeUKCore.UKModel;
using GumtreeUKCore.UKViewModel.Scraper;
using MahApps.Metro.Controls.Dialogs;

namespace GumtreeUKUI.UkViews.Scraper
{
    /// <summary>
    /// Interaction logic for CommunityScraper.xaml
    /// </summary>
    public class CommunityScraperBase : ModuleSettingsUserControl<DataScraperViewModel, DataScraperModel>
    {
        protected override bool ValidateCampaign()
        {
            // Check queries
            if (Model.SavedQueries.Count == 0)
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
    public sealed partial class CommunityScraper
    {
        private CommunityScraper()
        {
            InitializeComponent();

            InitializeBaseClass
            (
                header: HeaderControl,
                footer: DataScraperFooter,
                queryControl: DataScraperSearchControl,
                MainGrid: MainGrid,
                activityType: ActivityType.CommunityScraper,
                moduleName: "Scraper"
            );

            // Help control links. 

            SetDataContext();
            DialogParticipation.SetRegister(this, this);
        }

        private static CommunityScraper _currentUserScraper { get; set; }

        public static CommunityScraper GetSingeltonObjectCommunityScraperConfig()
        {
            return _currentUserScraper ?? (_currentUserScraper = new CommunityScraper());
        }
    }
}
