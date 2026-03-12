using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeUKUI.TabManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace GumtreeUKUI.UkCoreLibrary
{
    public class UkAccountToolsFactory : IAccountToolsFactory
    {
        private static UkAccountToolsFactory _instance;

        private UkAccountToolsFactory()
        {
        }

        public static UkAccountToolsFactory Instance
            => _instance ?? (_instance = new UkAccountToolsFactory());

        public UserControl GetStartupToolsView()
        {
            return null;//ToolsTab.GetSingletonToolTabs();
        }

        public IEnumerable<ActivityType> GetImportantActivityTypes()
        {
            return new List<ActivityType>
            {
                ActivityType.DataScraper//, ActivityType.Unfollow, ActivityType.Like, ActivityType.Reblog,
                //ActivityType.Comment, ActivityType.BroadcastMessages
            };
        }

        public IEnumerable<ActivityType> GetOtherActivityTypes()
        {
            return new List<ActivityType>();
        }

        public string RecentlySelectedAccount { get; set; }
    }
}
