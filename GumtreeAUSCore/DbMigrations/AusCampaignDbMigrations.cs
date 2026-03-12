using GumtreeDominatorCore.Dal.DbMigrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.DbMigrations
{
    
    public interface IAusCampaignDbMigrations : IDbMigration
    {

    }
    public class AusCampaignDbMigrations : BaseDbMigrations, IAusCampaignDbMigrations
    {
        public AusCampaignDbMigrations()
        {
            AddMigrations(1, conn =>
            {
                conn.CreateTable<GumtreeDominatorCore.DatabaseHandler.Austables.Campaign.InteractedData>();
                conn.CreateTable<GumtreeDominatorCore.DatabaseHandler.Austables.Campaign.AusAdPostDataBaseTables>();
                return "Initialize";
            });
        }
    }
}
