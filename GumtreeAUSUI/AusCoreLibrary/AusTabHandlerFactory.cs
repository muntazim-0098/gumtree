using GumtreeAUSUI.TabManager;
using GumtreeDominatorCore;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace GumtreeAUSUI.AusCoreLibrary
{
  
    public class AusTabHandlerFactory : ITabHandlerFactory
    {
        private static AusTabHandlerFactory _instance;
        private AccessorStrategies _strategies;

        private AusTabHandlerFactory(AccessorStrategies strategies)
        {
            _strategies = strategies;
            TabInitializer(strategies);
            NetworkName = $"{SocialNetworks.AUS.ToString()}  Gumtree";
        }

        public string NetworkName { get; set; }


        public List<TabItemTemplates> NetworkTabs { get; set; }


        public void UpdateAccountCustomControl(SocialNetworks networks)
        {
            NetworkTabs[0].Content = new Lazy<UserControl>(() => new AccountTab(_strategies));
        }

        public static AusTabHandlerFactory Instance(AccessorStrategies strategies)
        {
            return _instance ?? (_instance = new AusTabHandlerFactory(strategies));
        }

        private void TabInitializer(AccessorStrategies strategies)
        {
            try
            {
                _strategies = strategies;
                NetworkTabs = new List<TabItemTemplates>
                {
                    new TabItemTemplates
                    {
                        Title = Application.Current.FindResource("LangKeyAccounts") == null
                            ? "Accounts"
                            : Application.Current.FindResource("LangKeyAccounts")?.ToString(),
                        Content = new Lazy<UserControl>(() => new AccountTab(_strategies))
                    },
                    
                    new TabItemTemplates
                    {
                        Title = Application.Current.FindResource("LangKeyScraper") == null
                            ? "Scraper"
                            : Application.Current.FindResource("LangKeyScraper")?.ToString(),
                        Content = new Lazy<UserControl>(ScraperTab.GetSingeltonObjectScraperTab)
                    },
                    new TabItemTemplates
                    {
                        Title = Application.Current.FindResource("LangKeyCampaigns") == null
                            ? "Campaigns"
                            : Application.Current.FindResource("LangKeyCampaigns")?.ToString(),
                        Content = new Lazy<UserControl>(CampaignsTab.GetSingletonObjectCampaignsTab)
                    },
                    new TabItemTemplates
                    {
                        Title = Application.Current.FindResource("LangKeyAdPosts") == null
                            ? "AdPosts"
                            : Application.Current.FindResource("LangKeyAdPosts")?.ToString(),
                        Content = new Lazy<UserControl>(AusAdPostTab.GetSingeltonObjectAdPostsTab)
                    }

                };
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
        }
    }
}
