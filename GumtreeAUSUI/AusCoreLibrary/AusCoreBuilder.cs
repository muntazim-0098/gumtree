using CommonServiceLocator;
using GumtreeAUSCore.AusFactories;
using GumtreeDominatorCore.Diagnostics;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSUI.AusCoreLibrary
{   
    public class AusCoreBuilder : NetworkCoreLibraryBuilder
    {
        private static AusCoreBuilder _instance;      


        private AusCoreBuilder(INetworkCoreFactory networkCoreFactory, AccessorStrategies strategies)
            : base(networkCoreFactory)
        {
            AusInitialiser.RegisterModules();
            AddNetwork(SocialNetworks.AUS)
                .AddAccountFactory(ServiceLocator.Current.GetInstance<IAusAccountUpdateFactory>())
                .AddTabFactory(AusTabHandlerFactory.Instance(strategies))
                .AddAccountCounts(AusAccountCountFactory.Instance)
                .AddAccountUiTools(AusAccountToolsFactory.Instance)
                //.AddAccountSelectors(AusAccountSelectorFactory.Instance)
                .AddAccountDbConnection(
                    ServiceLocator.Current.GetInstance<IAccountDatabaseConnection>(SocialNetworks.AUS.ToString()))
                .AddCampaignDbConnection(
                    ServiceLocator.Current.GetInstance<ICampaignDatabaseConnection>(SocialNetworks.AUS.ToString()))
                .AddReportFactory(new AusReportFactory())
                .AddViewCampaignFactory(new AusViewCampaignsFactory());
        }

        // ReSharper disable once UnassignedGetOnlyAutoProperty
        public static AccessorStrategies Strategies { get; }

        public static AusCoreBuilder Instance(INetworkCoreFactory networkCoreFactory)
        {
            return _instance ?? (_instance = new AusCoreBuilder(networkCoreFactory, Strategies));
        }

        public INetworkCoreFactory GetAusCoreObjects()
        {
            return NetworkCoreFactory;
        }
    }
}
