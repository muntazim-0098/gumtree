using GumtreeDominatorCore.Dal.DbMigrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.DbMigrations
{
   
    public interface IUkAccountDbMigrations : IDbMigration
    {

    }
    public class UkAccountDbMigrations : BaseDbMigrations, IUkAccountDbMigrations
    {
        public UkAccountDbMigrations()
        {
            AddMigrations(1, conn =>
            {
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.FeedInfoes>();
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.Friendships>();
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.DailyStatitics>();
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.InteractedPosts>();
                conn.CreateTable<GumtreeDominatorCore.DatabaseHandler.UKtables.Account.InteractedData>();
                conn.CreateTable<GumtreeDominatorCore.DatabaseHandler.UKtables.Account.AdPostData>();
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.UnfollowedUsers>();
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.HashtagScrape>();
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.PrivateBlacklist>();
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.PrivateWhitelist>();
                //conn.CreateTable<DominatorHouseCore.DatabaseHandler.GdTables.Accounts.UserConversation>();
                return "Added UserConversation Table";
            });
        }
    }
}
