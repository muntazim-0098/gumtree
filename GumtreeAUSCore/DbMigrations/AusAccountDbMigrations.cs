using GumtreeDominatorCore.Dal.DbMigrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.DbMigrations
{
   
    public interface IAusAccountDbMigrations : IDbMigration
    {

    }
    public class AusAccountDbMigrations : BaseDbMigrations, IAusAccountDbMigrations
    {
        public AusAccountDbMigrations()
        {
            AddMigrations(2, conn =>
            {               
                conn.CreateTable<GumtreeDominatorCore.DatabaseHandler.Austables.Account.InteractedData>();
                conn.CreateTable<GumtreeDominatorCore.DatabaseHandler.Austables.Account.AusAdPostDataBaseTables>();
                return "Added UserConversation Table";
            });
        }
    }
}
