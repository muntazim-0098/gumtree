using GumtreeAUSCore.AusUtility;
using GumtreeAUSUI.Utility.AdPosts;
using GumtreeAUSUI.Utility.AntiquesScraper;
using GumtreeAUSUI.Utility.BabyAndChildrenScraper;
using GumtreeAUSUI.Utility.BoatsAndJetSkisScraper;
using GumtreeAUSUI.Utility.BooksMusicsAndGamesScraper;
using GumtreeAUSUI.Utility.CarScraper;
using GumtreeAUSUI.Utility.ClothingAndJewellery;
using GumtreeAUSUI.Utility.CommunityScraper;
using GumtreeAUSUI.Utility.EletronicsAndComputerScraper;
using GumtreeAUSUI.Utility.HomeAndGardenScraper;
using GumtreeAUSUI.Utility.JobsScraper;
using GumtreeAUSUI.Utility.PetsScraper;
using GumtreeAUSUI.Utility.RealEstateScraper;
using GumtreeAUSUI.Utility.ResumesScraper;
using GumtreeAUSUI.Utility.ServiceForHireScraper;
using GumtreeAUSUI.Utility.SportsAndFitness;
using GumtreeAUSUI.Utility.TicketsScraper;
using GumtreeDominatorCore.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSUI.AusCoreLibrary
{    
    public class AusInitialiser
    {
        public static void RegisterModules()
        {
            AusInitialize.AusModulesRegister(ActivityType.CarScraper, new CarScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.HomeandGardenScraper, new HomeAndGardenScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.JobsScraper, new JobsScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.RealEstateScraper, new RealEstateScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.ServiceForHireScraper, new ServiceForHireScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.CommunityScraper, new CommunityScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.PetsScraper, new PetsScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.EletronicsAndComputerScraper, new EletronicsAndComputerScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.ClothingAndJewelleryScraper, new ClothingAndJewelleryScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.SportsAndFitnessScraper, new SportsAndFitnessScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.ResumesScraper, new ResumesScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.AntiquesScraper, new AntiquesScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.BooksMusicsAndGamesScraper, new BooksMusicsAndGamesScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.TicketsScraper, new TicketsScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.BabyAndChildrenScraper, new BabyAndChildrenScraperBaseFactory());
            AusInitialize.AusModulesRegister(ActivityType.BoatsAndJetSkisScraper, new BoatsAndJetSkisScraperBaseFactory());

            AusInitialize.AusModulesRegister(ActivityType.AdPosts, new AusAdPostsBaseFactory());

        }
    }
}
