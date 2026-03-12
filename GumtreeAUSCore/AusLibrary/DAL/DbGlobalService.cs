using GumtreeDominatorCore.DatabaseHandler.Utility;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Diagnostics;

namespace GumtreeAUSCore.AusLibrary.DAL
{
    public interface IDbGlobalService
    {
        void Add<T>(T data) where T : class, new();
        //List<BlackListUser> GetBlackListedUser();
        //List<WhiteListUser> GetWhiteListUser();
    }

    public class DbGlobalService : IDbGlobalService
    {
        private readonly IGlobalDatabaseConnection _dataBaseConnectionGlb;
        private DbOperations _dbOperations;

        public DbGlobalService()
        {
            _dataBaseConnectionGlb = GumtreeInitialize.GetGlobalDatabase();
            _dbOperations = new DbOperations(_dataBaseConnectionGlb.GetSqlConnection());
        }

        public void Add<T>(T data) where T : class, new()
        {
            _dbOperations.Add(data);
        }

        //public List<BlackListUser> GetBlackListedUser()
        //{
        //    _dbOperations =
        //        new DbOperations(
        //            _dataBaseConnectionGlb.GetSqlConnection(SocialNetworks.Pinterest, UserType.BlackListedUser));
        //    return _dbOperations.Get<BlackListUser>();
        //}

        //public List<WhiteListUser> GetWhiteListUser()
        //{
        //    _dbOperations =
        //        new DbOperations(
        //            _dataBaseConnectionGlb.GetSqlConnection(SocialNetworks.Pinterest, UserType.WhiteListedUser));
        //    return _dbOperations.Get<WhiteListUser>();
        //}
    }
}
