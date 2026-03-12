using GumtreeDominatorCore.Models;
using GumtreeUKUI.UkViews.Scraper;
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

namespace GumtreeUKUI.TabManager
{
    /// <summary>
    /// Interaction logic for ScraperTab.xaml
    /// </summary>
    public partial class ScraperTab
    {
        public ScraperTab()
        {
            InitializeComponent();
            var tabItems = new List<TabItemTemplates>
            {
                //new TabItemTemplates
                //{
                //    Title = FindResource("LangKeyDataScraper").ToString(),
                //    Content = new Lazy<UserControl>(DataScraper.GetSingeltonObjectDataScraperConfig)
                //},
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyCarsScraper").ToString(),
                    Content = new Lazy<UserControl>(CarsScraper.GetSingeltonObjectCarsScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeySaleScraper").ToString(),
                    Content = new Lazy<UserControl>(SaleScraper.GetSingeltonObjectSaleScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyPropertyScraper").ToString(),
                    Content = new Lazy<UserControl>(PropertyScraper.GetSingeltonObjectPropertyScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyJobsScraper").ToString(),
                    Content = new Lazy<UserControl>(JobsScraper.GetSingeltonObjectJobsScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyServicesScraper").ToString(),
                    Content = new Lazy<UserControl>(ServicesScraper.GetSingeltonObjectServicesScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyCommunityScraper").ToString(),
                    Content = new Lazy<UserControl>(CommunityScraper.GetSingeltonObjectCommunityScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyPetsScraper").ToString(),
                    Content = new Lazy<UserControl>(PetsScraper.GetSingeltonObjectPetsScraperConfig)
                }

            };

            PostScraperTabs.ItemsSource = tabItems;
        }

        private static ScraperTab CurrentScraperTab { get; set; }

        /// <summary>
        ///     GetSingeltonObjectInstaLikerInstaCommenterTab is used to get the object of the current user control,
        ///     if object is already created then its won't create a new object, simply it returns already created object,
        ///     otherwise create a new object and then its return.
        /// </summary>
        /// <returns>Current UI class object</returns>
        public static ScraperTab GetSingeltonObjectScraperTab()
        {
            return CurrentScraperTab ?? (CurrentScraperTab = new ScraperTab());
        }

        public void SetIndex(int index)
        {
            PostScraperTabs.SelectedIndex = index;
        }
    }
}
