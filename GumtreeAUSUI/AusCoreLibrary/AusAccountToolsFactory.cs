using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace GumtreeAUSUI.AusCoreLibrary
{
    
    public class AusAccountToolsFactory : IAccountToolsFactory
    {
        private static AusAccountToolsFactory _instance;

        private AusAccountToolsFactory()
        {
        }

        public static AusAccountToolsFactory Instance
            => _instance ?? (_instance = new AusAccountToolsFactory());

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
