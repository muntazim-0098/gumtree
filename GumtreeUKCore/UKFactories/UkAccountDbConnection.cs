using DominatorHouseCore.Dal;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.DbMigrations;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKFactories
{
    

    public interface IUkAccountDbConnection : IAccountDatabaseConnection
    {
    }

    public class UkAccountDbConnection : VersionedDbConnection, IUkAccountDbConnection
    {
        public UkAccountDbConnection(IUkAccountDbMigrations dbMigration) : base(dbMigration)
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
