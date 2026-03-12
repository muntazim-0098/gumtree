using GumtreeDominatorCore.BusinessLogic.Scheduler;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorUIUtility.IoC;
using GumtreeUKCore.DbMigrations;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKLibrary;
using GumtreeUKCore.UKLibrary.BrowserManager;
using GumtreeUKCore.UKLibrary.DAL;
using GumtreeUKCore.UkRequest;
using GumtreeUKCore.UnityContainers;
using GumtreeUKUI.Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;
using Unity.Extension;
using Unity.Injection;
using Unity.Lifetime;

namespace GumtreeUKUI.IoC
{
    public class UkContainerExtension : UnityContainerExtension
    {
        private const SocialNetworks CurrentNetwork = SocialNetworks.UK;

        protected override void Initialize()
        {
            Container.AddNewExtension<UkDbMigrationUnityExtension>();
            Container.AddNewExtension<UkJobProcessUnityExtension>();
            Container.RegisterSingleton<IAccountDatabaseConnection, UkAccountDbConnection>(
                CurrentNetwork.ToString());
            Container.RegisterSingleton<ICampaignDatabaseConnection, UkCampaignDbConnection>(
                CurrentNetwork.ToString());
            Container.RegisterType<ISocialNetworkModule, UkDominatorModule>(CurrentNetwork.ToString());
            Container.RegisterType<INetworkCollectionFactory, UkNetworkCollectionFactory>(
                CurrentNetwork.ToString());
            //Container.RegisterType<IPublisherCollectionFactory, UkPublisherCollectionFactory>(
            //    CurrentNetwork.ToString());
            Container.RegisterType<IUkHttpHelper, UkHttpHelper>(new HierarchicalLifetimeManager());

            Container.RegisterType<IJobProcessFactory, UkJobProcessFactory>(CurrentNetwork.ToString(),
                new HierarchicalLifetimeManager());
            Container.RegisterType<IUkQueryScraperFactory, UkQueryScraperFactory>(
                new HierarchicalLifetimeManager());
            Container.RegisterType<IUkScraperActionTables, UkScraperActionTables>(
                new HierarchicalLifetimeManager());

            Container.RegisterType<IDbAccountService, DbAccountService>();
            Container.RegisterType<IDbAccountServiceScoped, DbAccountServiceScoped>();
            Container.RegisterSingleton<IDbGlobalService, DbGlobalService>();
            //Container.RegisterType<IHttpHelper>(CurrentNetwork.ToString(),
            //    new HierarchicalLifetimeManager(),
            //    new InjectionFactory(container => { return container.Resolve<IUkHttpHelper>(); }));
            Container.RegisterType<IUkFunct, UkFunct>(new HierarchicalLifetimeManager());
            Container.RegisterType<IUkLoginProcess, LoginProcess>(new HierarchicalLifetimeManager());
            Container.RegisterType<IUkAccountUpdateFactory, UkAccountUpdateFactory>(
                new HierarchicalLifetimeManager());
            Container.RegisterType<IBrowserManager, UkBrowserManager>(CurrentNetwork.ToString(),
                new HierarchicalLifetimeManager());
            Container.RegisterType<IUkBrowserManager, UkBrowserManager>(new HierarchicalLifetimeManager());
        }
    } 
}
