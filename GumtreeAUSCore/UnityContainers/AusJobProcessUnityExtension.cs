using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Process;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Extension;
using Unity;
using Unity.Lifetime;
using GumtreeAUSCore.AusLibrary.Process.CarsProcess;
using GumtreeAUSCore.AusLibrary.Process.HomeAndGardenProcess;
using GumtreeAUSCore.AusLibrary.Process.JobsProcess;
using GumtreeAUSCore.AusLibrary.Process.RealEstateProcess;
using GumtreeAUSCore.AusLibrary.Process.ServiceForHireProcess;
using GumtreeAUSCore.AusLibrary.Process.CommunityProcess;
using GumtreeAUSCore.AusLibrary.Process.PetsProcess;
using GumtreeAUSCore.AusLibrary.Process.EletronicsAndComputerProcess;
using GumtreeAUSCore.AusLibrary.Process.ClothingAndJewelleryProcess;
using GumtreeAUSCore.AusLibrary.Process.SportsAndFitnessProcess;
using GumtreeAUSCore.AusLibrary.Process.ResumesProcess;
using GumtreeAUSCore.AusLibrary.Process.AntiquesProcess;
using GumtreeAUSCore.AusLibrary.Process.BooksMusicsAndGamesProcess;
using GumtreeAUSCore.AusLibrary.Process.TicketsProcess;
using GumtreeAUSCore.AusLibrary.Process.BabyAndChildrenProcess;
using GumtreeAUSCore.AusLibrary.Process.BoatsAndJetSkisProcess;
using GumtreeAUSCore.AusLibrary.Process.AdPost;

namespace GumtreeAUSCore.UnityContainers
{

    public class AusJobProcessUnityExtension : UnityContainerExtension
    {
        protected override void Initialize()
        {
            var socialNetwork = SocialNetworks.AUS;
            Container.RegisterType<IJobProcess, CarsScraperProcess>($"{socialNetwork}{ActivityType.CarScraper}",
              new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, HomeAndGardenScraperProcess>($"{socialNetwork}{ActivityType.HomeandGardenScraper}",
               new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, JobsScraperProcess>($"{socialNetwork}{ActivityType.JobsScraper}",
               new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, RealEstateScraperProcess>($"{socialNetwork}{ActivityType.RealEstateScraper}",
              new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, ServiceForHireScraperProcess>($"{socialNetwork}{ActivityType.ServiceForHireScraper}",
              new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, CommunityScraperProcess>($"{socialNetwork}{ActivityType.CommunityScraper}",
              new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, PetsScraperProcess>($"{socialNetwork}{ActivityType.PetsScraper}",
              new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, EletronicsAndComputerScraperProcess>($"{socialNetwork}{ActivityType.EletronicsAndComputerScraper}",
              new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, ClothingAndJewelleryScraperProcess>($"{socialNetwork}{ActivityType.ClothingAndJewelleryScraper}",
              new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, SportsAndFitnessScraperProcess>($"{socialNetwork}{ActivityType.SportsAndFitnessScraper}",
             new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, ResumesScraperProcess>($"{socialNetwork}{ActivityType.ResumesScraper}",
             new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, AntiquesScraperProcess>($"{socialNetwork}{ActivityType.AntiquesScraper}",
             new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, BooksMusicsAndGamesScraperProcess>($"{socialNetwork}{ActivityType.BooksMusicsAndGamesScraper}",
             new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, TicketsScraperProcess>($"{socialNetwork}{ActivityType.TicketsScraper}",
             new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, BabyAndChildrenScraperProcess>($"{socialNetwork}{ActivityType.BabyAndChildrenScraper}",
             new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, BoatsAndJetSkisScraperProcess>($"{socialNetwork}{ActivityType.BoatsAndJetSkisScraper}",
             new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcess, AusAdPostProcess>($"{socialNetwork}{ActivityType.AdPosts}",
                new HierarchicalLifetimeManager());

        }
    }
}
