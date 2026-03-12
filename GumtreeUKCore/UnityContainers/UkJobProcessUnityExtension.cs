using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Process;
using GumtreeUKCore.UKLibrary.Process;
using GumtreeUKCore.UKLibrary.Process.AdPost;
using GumtreeUKCore.UKLibrary.Process.PropertyProcess;
using Unity;
using Unity.Extension;
using Unity.Lifetime;

namespace GumtreeUKCore.UnityContainers
{
    
    public class UkJobProcessUnityExtension : UnityContainerExtension
    {
        protected override void Initialize()
        {
            var socialNetwork = SocialNetworks.UK;
            Container.RegisterType<IJobProcess, CarScraperProcess>($"{socialNetwork}{ActivityType.CarScraper}",
              new HierarchicalLifetimeManager());
            Container.RegisterType<IJobProcess, SaleScraperProcess>($"{socialNetwork}{ActivityType.SaleScraper}",
               new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcess, JobsScraperProcess>($"{socialNetwork}{ActivityType.JobsScraper}",
               new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcess, ServicesScraperProcess>($"{socialNetwork}{ActivityType.ServicesScraper}",
               new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcess, CommunityScraperProcess>($"{socialNetwork}{ActivityType.CommunityScraper}",
              new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcess, PetsScraperProcess>($"{socialNetwork}{ActivityType.PetsScraper}",
             new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcess, PropertyScraperProcess>($"{socialNetwork}{ActivityType.PropertyScraper}",
               new HierarchicalLifetimeManager());
            //Container.RegisterType<IJobProcess, PropertyScraperForSaleProcess>($"{socialNetwork}{ActivityType.PropertyScraper}",
            //   new HierarchicalLifetimeManager());

            //Container.RegisterType<IJobProcess, PropertyScraperToRentProcess>($"{socialNetwork}{ActivityType.PropertyScraper}",
            //   new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcess, ScraperProcess>($"{socialNetwork}{ActivityType.DataScraper}",
               new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcess, AdPostProcess>($"{socialNetwork}{ActivityType.AdPosts}",
               new HierarchicalLifetimeManager());

        }
    }
}
