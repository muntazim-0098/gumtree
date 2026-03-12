using CommonServiceLocator;
using GumtreeDominatorCore.Diagnostics;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using GumtreeUKCore.UKFactories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKUI.UkCoreLibrary
{
  
    public class UkCoreBuilder : NetworkCoreLibraryBuilder
    {
        private static UkCoreBuilder _instance;

        //private TumblrCoreBuilder(INetworkCoreFactory networkCoreFactory) 
        //    : base(networkCoreFactory)
        //{
        //    try
        //    {
        //        TumblrInitialiser.RegisterModules();

        //        AddNetwork(SocialNetworks.Tumblr)
        //            .AddAccountFactory(ServiceLocator.Current.GetInstance<ITumblrAccountUpdateFactory>())
        //            .AddTabFactory(TumblrTabHandlerFactory.Instance(Strategies))
        //            .AddAccountCounts(TumblrAccountCountFactory.Instance)
        //            .AddAccountSelectors(TumblrAccountSelectorFactory.Instance)
        //            .AddAccountUiTools(TumblrAccountToolsFactory.Instance)
        //            .AddAccountDbConnection(ServiceLocator.Current.GetInstance<IAccountDatabaseConnection>(SocialNetworks.Tumblr.ToString()))
        //        .AddCampaignDbConnection(ServiceLocator.Current.GetInstance<ICampaignDatabaseConnection>(SocialNetworks.Tumblr.ToString()))
        //            .AddReportFactory(new TumblrReportFactory())
        //            .AddViewCampaignFactory(new TumblrViewCampaignsFactory());
        //        // .AddGlobalInteractedDetailsFactory(TumblrGlobalInteractionDetails.GetInstance())
        //        // .AddCampaignInteractedDetailsFactory(TumblrCampaignInteractionDetails.GetInstance());
        //    }
        //    catch (Exception ex)
        //    {
        //        // ignored
        //    }
        //}


        private UkCoreBuilder(INetworkCoreFactory networkCoreFactory, AccessorStrategies strategies)
            : base(networkCoreFactory)
        {
            UkInitialiser.RegisterModules();
            AddNetwork(SocialNetworks.UK)
                .AddAccountFactory(ServiceLocator.Current.GetInstance<IUkAccountUpdateFactory>())
                .AddTabFactory(UkTabHandlerFactory.Instance(strategies))
                .AddAccountCounts(UkAccountCountFactory.Instance)
                .AddAccountUiTools(UkAccountToolsFactory.Instance)
                //.AddAccountSelectors(UkAccountSelectorFactory.Instance)
                .AddAccountDbConnection(
                    ServiceLocator.Current.GetInstance<IAccountDatabaseConnection>(SocialNetworks.UK.ToString()))
                .AddCampaignDbConnection(
                    ServiceLocator.Current.GetInstance<ICampaignDatabaseConnection>(SocialNetworks.UK.ToString()))
                .AddReportFactory(new UkReportFactory())
                .AddViewCampaignFactory(new UkViewCampaignsFactory());
        }

        // ReSharper disable once UnassignedGetOnlyAutoProperty
        public static AccessorStrategies Strategies { get; }

        public static UkCoreBuilder Instance(INetworkCoreFactory networkCoreFactory)
        {
            return _instance ?? (_instance = new UkCoreBuilder(networkCoreFactory, Strategies));
        }

        public INetworkCoreFactory GetUkCoreObjects()
        {
            return NetworkCoreFactory;
        }
    }
}
