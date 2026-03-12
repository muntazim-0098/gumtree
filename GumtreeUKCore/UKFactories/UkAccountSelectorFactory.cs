using CommonServiceLocator;
using GumtreeDominatorCore.DatabaseHandler.UKtables;
using GumtreeDominatorCore.DatabaseHandler.Utility;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Extensions;
using GumtreeDominatorCore.FileManagers;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKLibrary.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GumtreeUKCore.UKFactories
{
    
    public class UkAccountSelectorFactory : IDestinationSelectors
    {
        private static UkAccountSelectorFactory _instance;

        private UkAccountSelectorFactory()
        {
        }

        public static UkAccountSelectorFactory Instance
            => _instance ?? (_instance = new UkAccountSelectorFactory());

        public bool IsPagesOrBoardsAvailable { get; set; } = true;

        public async Task<List<AccountDetailsSelectorModel>> GetPagesDetails(string accountId, string accountName,
            List<string> alreadySelectedList)
        {
            var listPagesUrl = new List<AccountDetailsSelectorModel>();
            var accountsFileManager = ServiceLocator.Current.GetInstance<IAccountsFileManager>();
            var account = accountsFileManager.GetAll().FirstOrDefault(x => x.AccountId == accountId);
            var dbAccountService = ServiceLocator.Current.ResolveWithDominatorAccount<IDbAccountService>(account);


            #region OwnPages

            var ownPages = await dbAccountService.GetAsync<OwnBlogs>();

            ownPages.ForEach(x =>
            {
                var accountDetailsSelectorModel = new AccountDetailsSelectorModel
                {
                    AccountId = accountId,
                    AccountName = accountName,
                    DetailName = x.BlogName,
                    DetailUrl = x.BlogUrl,
                    Network = SocialNetworks.UK,
                    IsSelected = alreadySelectedList.Contains(x.BlogUrl)
                };
                listPagesUrl.Add(accountDetailsSelectorModel);
            });

            #endregion

            return listPagesUrl;
        }

        public async Task<List<string>> GetPageOrBoardUrls(string accountId, string accountName)
        {
            var listPageUrl = new List<string>();

            var dataBase = new DbOperations(accountId, SocialNetworks.UK, ConstantVariable.GetAccountDb);

            var pages = await dataBase.GetAsync<OwnBlogs>();

            pages?.ForEach(x => { listPageUrl.Add(x.BlogUrl); });

            return listPageUrl;
        }

        public Task<List<AccountDetailsSelectorModel>> GetGroupsDetails(string accountId, string accountName,
            List<string> alreadySelectedList)
        {
            throw new NotImplementedException();
        }

        public Task<List<string>> GetGroupsUrls(string accountId, string accountName)
        {
            return null;
        }

        public Task<List<string>> GetGroupUrls(string accountId, DateTime addedAfter)
        {
            return null;
        }

        public Task<List<AccountDetailsSelectorModel>> GetFriendsDetails(string accountId, string accountName,
            List<string> alreadySelectedList)
        {
            throw new NotImplementedException();
        }

        public bool IsGroupsAvailables { get; set; } = true;

        public string DisplayAsPageOrBoards { get; set; } = "Page";
    }
}
