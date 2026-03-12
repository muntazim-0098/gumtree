using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using GumtreeAUSUI.AusViews.Scraper;
namespace GumtreeAUSUI.TabManager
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

                new TabItemTemplates
                {
                    Title = FindResource("LangKeyCarsScraper").ToString(),
                    Content = new Lazy<UserControl>(CarsScraper.GetSingeltonObjectCarsScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyHomeandGardenScraper").ToString(),
                    Content = new Lazy<UserControl>(HomeandGardernScraper.GetSingeltonObjectHomeAndGardenScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyJobsScraper").ToString(),
                    Content = new Lazy<UserControl>(JobsScraper.GetSingeltonObjectJobsScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyRealEstateScraper").ToString(),
                    Content = new Lazy<UserControl>(RealEstateScraper.GetSingeltonObjectRealEstateScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyServiceForHireScraper").ToString(),
                    Content = new Lazy<UserControl>(ServiceForHireScraper.GetSingeltonObjectServiceForHireScraperConfig)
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
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyEletronicsandComputerScraper").ToString(),
                    Content = new Lazy<UserControl>(EletronicsAndComputerScraper.GetSingeltonObjectEletronicsAndComputerConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyClothingAndJewelleryScraper").ToString(),
                    Content = new Lazy<UserControl>(ClothingAndJewelleryScraper.GetSingeltonObjectClothingAndJewelleryScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeySportsAndFitnessScraper").ToString(),
                    Content = new Lazy<UserControl>(SportsAndFitnessScraper.GetSingeltonObjectSportsAndFitnessScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyResumesScraper").ToString(),
                    Content = new Lazy<UserControl>(ResumesScraper.GetSingeltonObjectResumesScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyAntiquesScraper").ToString(),
                    Content = new Lazy<UserControl>(AntiquesScraper.GetSingeltonObjectAntiquesScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyBooksMusicsAndGamesScraper").ToString(),
                    Content = new Lazy<UserControl>(BooksMusicsAndGamesScraper.GetSingeltonObjectBooksMusicsAndGamesScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyTicketsScraper").ToString(),
                    Content = new Lazy<UserControl>(TicketsScraper.GetSingeltonObjectTicketsScraperConfig)
                },
                new TabItemTemplates
                {
                    Title = FindResource("LangKeyBabyandChildrenScraper").ToString(),
                    Content = new Lazy<UserControl>(BabyandChildrenScraper.GetSingeltonObjectBabyandChildrenScraperConfig)
                },
                 new TabItemTemplates
                {
                    Title = FindResource("LangKeyBoatsAndJetSkisScraper").ToString(),
                    Content = new Lazy<UserControl>(BoatsAndJetSkisScraper.GetSingeltonObjectBoatsAndJetSkisScraperConfig)
                },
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
