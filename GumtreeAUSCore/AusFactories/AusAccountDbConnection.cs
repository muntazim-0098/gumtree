using DominatorHouseCore.Dal;
using GumtreeAUSCore.DbMigrations;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusFactories
{
   
    public interface IAusAccountDbConnection : IAccountDatabaseConnection
    {
    }

    public class AusAccountDbConnection : VersionedDbConnection, IAusAccountDbConnection
    {
        public AusAccountDbConnection(IAusAccountDbMigrations dbMigration) : base(dbMigration)
        {
        }
        public SQLiteConnection GetSqlConnection(string accountId)
        {
            var directoryName = ConstantVariable.GetIndexAccountDir() + "\\DB";
            DirectoryUtilities.CreateDirectory(directoryName);
            var connectionString = directoryName + $"\\{accountId}.db";
            var dbConnection = GetSqlConnectionAndRunMigration(connectionString);
            return dbConnection;
        }
    }
}
