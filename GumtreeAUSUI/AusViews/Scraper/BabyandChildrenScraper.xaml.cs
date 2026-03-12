using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusViewModel.Scraper;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using MahApps.Metro.Controls.Dialogs;

namespace GumtreeAUSUI.AusViews.Scraper
{
    /// <summary>
    /// Interaction logic for BabyandChildrenScraper.xaml
    /// </summary>

    public class BabyandChildrenScraperBase : ModuleSettingsUserControl<BabyAndChildrenScraperViewModel, DataScraperModel>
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
    public sealed partial class BabyandChildrenScraper
    {
        private BabyandChildrenScraper()
        {
            InitializeComponent();

            InitializeBaseClass
            (
                header: HeaderControl,
                footer: DataScraperFooter,
                queryControl: DataScraperSearchControl,
                MainGrid: MainGrid,
                activityType: ActivityType.BabyAndChildrenScraper,
                moduleName: "Scraper"
            );

            // Help control links. 

            SetDataContext();
            DialogParticipation.SetRegister(this, this);
        }

        private static BabyandChildrenScraper _currentUserScraper { get; set; }

        public static BabyandChildrenScraper GetSingeltonObjectBabyandChildrenScraperConfig()
        {
            return _currentUserScraper ?? (_currentUserScraper = new BabyandChildrenScraper());
        }
    }
}
