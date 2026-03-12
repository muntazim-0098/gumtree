using GumtreeAUSCore.AusModel;
using GumtreeAUSCore.AusViewModel.Scraper;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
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

namespace GumtreeAUSUI.AusViews.Scraper
{
    /// <summary>
    /// Interaction logic for SportsAndFitnessScraper.xaml
    /// </summary>
    
    public class SportsAndFitnessScraperBase : ModuleSettingsUserControl<SportsAndFitnessScraperViewModel, DataScraperModel>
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
    public sealed partial class SportsAndFitnessScraper
    {
        private SportsAndFitnessScraper()
        {
            InitializeComponent();

            InitializeBaseClass
            (
                header: HeaderControl,
                footer: DataScraperFooter,
                queryControl: DataScraperSearchControl,
                MainGrid: MainGrid,
                activityType: ActivityType.SportsAndFitnessScraper,
                moduleName: "Scraper"
            );

            // Help control links. 

            SetDataContext();
            DialogParticipation.SetRegister(this, this);
        }

        private static SportsAndFitnessScraper _currentUserScraper { get; set; }

        public static SportsAndFitnessScraper GetSingeltonObjectSportsAndFitnessScraperConfig()
        {
            return _currentUserScraper ?? (_currentUserScraper = new SportsAndFitnessScraper());
        }
    }
}
