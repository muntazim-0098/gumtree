using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusViewModel.Scraper;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using MahApps.Metro.Controls.Dialogs;

namespace GumtreeAUSUI.AusViews.Scraper
{
    /// <summary>
    /// Interaction logic for CarsScraper.xaml
    /// </summary>
    public class CarsScraperBase : ModuleSettingsUserControl<CarsScraperViewModel, DataScraperModel>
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
    public sealed partial class CarsScraper
    {
        private CarsScraper()
        {
            InitializeComponent();

            InitializeBaseClass
            (
                header: HeaderControl,
                footer: DataScraperFooter,
                queryControl: DataScraperSearchControl,
                MainGrid: MainGrid,
                activityType: ActivityType.CarScraper,
                moduleName: "Scraper"
            );

            // Help control links. 

            SetDataContext();
            DialogParticipation.SetRegister(this, this);
        }

        private static CarsScraper _currentUserScraper { get; set; }

        public static CarsScraper GetSingeltonObjectCarsScraperConfig()
        {
            return _currentUserScraper ?? (_currentUserScraper = new CarsScraper());
        }
    }
}
