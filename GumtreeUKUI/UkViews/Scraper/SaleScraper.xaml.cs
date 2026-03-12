using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Utility;
using GumtreeDominatorUIUtility.CustomControls;
using GumtreeUKCore.UKModel;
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

namespace GumtreeUKUI.UkViews.Scraper
{
    /// <summary>
    /// Interaction logic for SaleScraper.xaml
    /// </summary>
    public class SaleScraperBase : ModuleSettingsUserControl<DataScraperViewModel, DataScraperModel>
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
    public sealed partial class SaleScraper
    {
        private SaleScraper()
        {
            InitializeComponent();

            InitializeBaseClass
            (
                header: HeaderControl,
                footer: DataScraperFooter,
                queryControl: DataScraperSearchControl,
                MainGrid: MainGrid,
                activityType: ActivityType.SaleScraper,
                moduleName: "Scraper"
            );

            // Help control links. 

            SetDataContext();
            DialogParticipation.SetRegister(this, this);
        }

        private static SaleScraper _currentUserScraper { get; set; }

        public static SaleScraper GetSingeltonObjectSaleScraperConfig()
        {
            return _currentUserScraper ?? (_currentUserScraper = new SaleScraper());
        }
    }

}
