using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using GumtreeUKCore.UKModel;
using GumtreeUKCore.UKViewModel.Scraper;
using MahApps.Metro.Controls.Dialogs;

namespace GumtreeUKUI.UkViews.Scraper
{
    public class DataScraperBase : ModuleSettingsUserControl<DataScraperViewModel, DataScraperModel>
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
    public sealed partial class DataScraper
    {
        private DataScraper()
        {
            InitializeComponent();

            InitializeBaseClass
            (
                header: HeaderControl,
                footer: DataScraperFooter,
                queryControl: DataScraperSearchControl,
                MainGrid: MainGrid,
                activityType: ActivityType.DataScraper,
                moduleName: "Scraper"
            );

            // Help control links. 
            
            SetDataContext();
            DialogParticipation.SetRegister(this, this);
        }

        private static DataScraper _currentUserScraper { get; set; }

        public static DataScraper GetSingeltonObjectDataScraperConfig()
        {
            return _currentUserScraper ?? (_currentUserScraper = new DataScraper());
        }
    }
}
