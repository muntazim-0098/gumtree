using GumtreeDominatorCore.Enums;
using GumtreeUKCore.UKUtility;
using GumtreeUKUI.Utility.AdPosts;
using GumtreeUKUI.Utility.CarScraper;
using GumtreeUKUI.Utility.CommunityScraper;
using GumtreeUKUI.Utility.Data;
using GumtreeUKUI.Utility.JobsScraper;
using GumtreeUKUI.Utility.PetsScraper;
using GumtreeUKUI.Utility.PropertyScraper;
using GumtreeUKUI.Utility.PropertyScraper.ForSale;
using GumtreeUKUI.Utility.PropertyScraper.ToRent;
using GumtreeUKUI.Utility.SaleScraper;
using GumtreeUKUI.Utility.ServicesScraper;

namespace GumtreeUKUI.UkCoreLibrary
{

    public class UkInitialiser
    {
        public static void RegisterModules()
        {
            UkInitialize.UkModulesRegister(ActivityType.CarScraper, new CarScraperBaseFactory());     
            
            UkInitialize.UkModulesRegister(ActivityType.PropertyScraper, new PropertyScraperBaseFactory());
            UkInitialize.UkModulesRegister(ActivityType.PropertyScraper, new PropertyScraperForSaleBaseFactory());
            UkInitialize.UkModulesRegister(ActivityType.PropertyScraper, new PropertyScraperToRentBaseFactory());

            UkInitialize.UkModulesRegister(ActivityType.DataScraper, new DataScraperBaseFactory());
            UkInitialize.UkModulesRegister(ActivityType.SaleScraper, new SaleScraperBaseFactory());
            UkInitialize.UkModulesRegister(ActivityType.JobsScraper, new JobsScraperBaseFactory());
            UkInitialize.UkModulesRegister(ActivityType.ServicesScraper, new ServicesScraperBaseFactory());
            UkInitialize.UkModulesRegister(ActivityType.CommunityScraper, new CommunityScraperBaseFactory());
            UkInitialize.UkModulesRegister(ActivityType.PetsScraper, new PetsScraperBaseFactory());

            UkInitialize.UkModulesRegister(ActivityType.AdPosts, new AdPostsBaseFactory());

        }
    }
}
