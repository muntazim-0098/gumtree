using GumtreeDominatorCore.Dal.DbMigrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.DbMigrations
{
    public interface IUkCampaignDbMigrations : IDbMigration
    {

    }
    public class UkCampaignDbMigrations : BaseDbMigrations, IUkCampaignDbMigrations
    {
        public UkCampaignDbMigrations()
        {
            AddMigrations(2, conn =>
            {
                 conn.CreateTable<GumtreeDominatorCore.DatabaseHandler.UKtables.Campaign.InteractedData>();
                conn.CreateTable<GumtreeDominatorCore.DatabaseHandler.UKtables.Campaign.AdPostData>();
                //    conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Campaigns.InteractedUsers>();
                //    conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Campaigns.UnfollowedUsers>();
                //    conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Campaigns.HashtagScrape>();
                return "Initialize";
            });
        }
    }
}
