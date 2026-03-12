using GumtreeAUSCore.AusFactories;
using GumtreeAUSCore.AusLibrary;
using GumtreeAUSCore.AusLibrary.BrowserManager;
using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusRequest;
using GumtreeAUSCore.AusViewModel.AdPost;
using GumtreeAUSCore.DbMigrations;
using GumtreeAUSCore.Interface;
using GumtreeAUSCore.UnityContainers;
using GumtreeAUSUI.Factories;
using GumtreeDominatorCore.BusinessLogic.Scheduler;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorUIUtility.IoC;
using Unity;
using Unity.Extension;
using Unity.Lifetime;

namespace GumtreeAUSUI.IoC
{
    public class AusContainerExtension : UnityContainerExtension
    {
        private const SocialNetworks CurrentNetwork = SocialNetworks.AUS;
        protected override void Initialize()
        {
            Container.AddNewExtension<AusDbMigrationUnityExtension>();
            Container.AddNewExtension<AusJobProcessUnityExtension>();           
            Container.RegisterSingleton<IAccountDatabaseConnection, AusAccountDbConnection>(
                CurrentNetwork.ToString());
            Container.RegisterSingleton<ICampaignDatabaseConnection, AusCampaignDbConnection>(
                CurrentNetwork.ToString());
            Container.RegisterType<ISocialNetworkModule, AusDominatorModule>(CurrentNetwork.ToString());
            Container.RegisterType<INetworkCollectionFactory, AusNetworkCollectionFactory>(
                CurrentNetwork.ToString());          
            Container.RegisterType<IAusHttpHelper, AusHttpHelper>(new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcessFactory, AusJobProcessFactory>(CurrentNetwork.ToString(),
                new HierarchicalLifetimeManager());
            Container.RegisterType<IAusQueryScraperFactory, AusQueryScraperFactory>(
                new HierarchicalLifetimeManager());
            Container.RegisterType<IAusScraperActionTables, AusScraperActionTables>(
                new HierarchicalLifetimeManager());

            Container.RegisterType<IDbAccountService, DbAccountService>();
            Container.RegisterType<IDbAccountServiceScoped, DbAccountServiceScoped>();
            Container.RegisterSingleton<IDbGlobalService, DbGlobalService>();
            //Container.RegisterType<IHttpHelper>(CurrentNetwork.ToString(),
            //    new HierarchicalLifetimeManager(),
            //    new InjectionFactory(container => { return container.Resolve<IUkHttpHelper>(); }));
            Container.RegisterType<IAusFunct, AusFunct>(new HierarchicalLifetimeManager());
            Container.RegisterType<IAusLoginProcess, LoginProcess>(new HierarchicalLifetimeManager());
            Container.RegisterType<IAusAccountUpdateFactory, AusAccountUpdateFactory>(
                new HierarchicalLifetimeManager());
            Container.RegisterType<IBrowserManager, AusBrowserManager>(CurrentNetwork.ToString(),
                new HierarchicalLifetimeManager());
            Container.RegisterType<IAusBrowserManager, AusBrowserManager>(new HierarchicalLifetimeManager());
            //Container.RegisterSingleton<IAusAdPostsViewModel, AusAdPostsViewModel>();
        }
    }
}
