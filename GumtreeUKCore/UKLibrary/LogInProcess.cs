using GumtreeDominatorCore;
using GumtreeDominatorCore.BusinessLogic.ActivitiesWorkflow;
using GumtreeDominatorCore.DatabaseHandler.Utility;
using GumtreeDominatorCore.Diagnostics;
using GumtreeDominatorCore.Diagnostics.Exceptions;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Extensions;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKLibrary.BrowserManager;
using GumtreeUKCore.UKModel;
using GumtreeUKCore.UkResponseHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKLibrary
{
    public interface IUkLoginProcess : ILoginProcessAsync
    {
        GumtreeAccountModel GumtreeAccountModel { get; }

        IUkBrowserManager _browser { set; get; }

        /// <summary>
        ///     Account LogIn Process
        /// </summary>
        /// <param name="dominatorAccountModel"></param>
        /// <returns></returns>
        new bool CheckLogin(GumtreeAccountModel dominatorAccountModel, CancellationToken cancellationToken);

        new void LoginWithAlternativeMethod(GumtreeAccountModel dominatorAccountModel,
            CancellationToken cancellationToken);

        /// <summary>
        ///     Logging In account with cookies
        /// </summary>
        /// <param name="dominatorAccountModel"></param>
        /// <param name="isMobileRequired"></param>
        new
            /// <summary>
            /// Logging In account with cookies
            /// </summary>
            /// <param name="dominatorAccountModel"></param>
            /// <param name="isMobileRequired"></param>
            void LoginWithDataBaseCookies(GumtreeAccountModel dominatorAccountModel,
                CancellationToken cancellationToken);

        Task UpdateAccountAsync(GumtreeAccountModel accountModel, CancellationToken cancellationToken);
    }

    public class LoginProcess : IUkLoginProcess
    {
        //private readonly IUkHttpHelper HttpHelper;
        private readonly IUkFunct UKFucntion;

        public LoginProcess()
        {
        }

        public LoginProcess(IUkBrowserManager browser, IUkFunct ukFunct)
        {
            UKFucntion = ukFunct;
            _browser = browser;
        }

        public GumtreeAccountModel GumtreeAccountModel { get; }
        public IUkBrowserManager _browser { get; set; }

        /// <summary>
        ///     Account LogIn Process
        /// </summary>
        /// <param name="gumtreeAccountModel"></param>
        /// <returns></returns>
        public bool CheckLogin(GumtreeAccountModel gumtreeAccountModel, CancellationToken cancellationToken)
        {
            try
            {
                var isBrowser = gumtreeAccountModel.IsRunProcessThroughBrowser;
                cancellationToken.ThrowIfCancellationRequested();
                var isLogin = false;
                LogInResponseHandler logInResponse;
                isLogin = _browser.BrowserLogin(gumtreeAccountModel, cancellationToken);
                if (isLogin)
                    gumtreeAccountModel.AccountBaseModel.Status = AccountStatus.Success;
                else
                    gumtreeAccountModel.AccountBaseModel.Status = AccountStatus.Failed;
                return isLogin;
            }
            catch (OperationCanceledException)
            {
                throw new OperationCanceledException();
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public void LoginWithAlternativeMethod(GumtreeAccountModel gumtreeAccountModel,
            CancellationToken cancellationToken)
        {
            CheckLogin(gumtreeAccountModel, cancellationToken);
        }

        /// <summary>
        ///     Logging In account with cookies
        /// </summary>
        /// <param name="dominatorAccountModel"></param>
        /// <param name="isMobileRequired"></param>
        public void LoginWithDataBaseCookies(GumtreeAccountModel gumtreeAccountModel,
            CancellationToken cancellationToken)
        {
            CheckLogin(gumtreeAccountModel, cancellationToken);
        }

        public async Task UpdateAccountAsync(GumtreeAccountModel accountModel, CancellationToken cancellationToken)
        {
            if (!CheckLogin(accountModel, cancellationToken)) return;
            try
            {
                //await Task.Factory.StartNew(() =>
                //{
                //    MainPageResponseHandler mainpageHandler = null;
                //    if (!accountModel.IsRunProcessThroughBrowser)
                //    {
                //        var url =
                //            "https://www.tumblr.com/api/v2/user/info?fields%5Bblogs%5D=avatar%2Cname%2Ctitle%2Curl%2Ccan_message%2Cdescription%2Cis_adult%2Cuuid%2Cis_private_channel%2Cposts%2Cis_group_channel%2C%3Fprimary%2C%3Fadmin%2C%3Fdrafts%2C%3Ffollowers%2C%3Fqueue%2C%3Fhas_flagged_posts%2C%3Ftweet%2Cmention_key%2C%3Ftimezone_offset%2C%3Fanalytics_url";

                //        var apiResponse = tumblrFucntion.GetApiResponse(accountModel, url, tumblrFucntion.BearerToken);
                //        mainpageHandler = new MainPageResponseHandler(apiResponse.Response);
                //    }
                //    else
                //    {
                //        var response = _browser.LoginResponse(accountModel);
                //        mainpageHandler = new MainPageResponseHandler(response);
                //    }

                //    //AccountManagerViewModel.GetAccountManagerViewModel().UpdateAccountModel(mainpageHandler, accountModel);
                //    UpdateBlogs(mainpageHandler, accountModel, cancellationToken);
                //    //UpdateFollowings(accountModel, cancellationToken);
                //    //UpdateFollowers(accountModel, cancellationToken);
                //    //UpdatePost(accountModel, cancellationToken);
                //});
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }
            finally
            {
                _browser.CloseBrowser(accountModel);
            }
        }

        public void LoginWithBrowserMethod(GumtreeAccountModel gumtreeAccountModel,
            CancellationToken cancellationToken)
        {
            CheckLogin(gumtreeAccountModel, cancellationToken);
        }

        public Task<bool> CheckLoginAsync(GumtreeAccountModel gumtreeAccountModel,
            CancellationToken cancellationToken, bool displayLoginMsg = false)
        {
            throw new NotImplementedException();
        }

        public Task LoginWithDataBaseCookiesAsync(GumtreeAccountModel gumtreeAccountModel,
            CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task LoginWithAlternativeMethodAsync(GumtreeAccountModel gumtreeAccountModel,
            CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        private void UpdateAccountDetailToDatabase(GumtreeAccountModel gumtreeAccountModel,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var globalDbOperation = new DbOperations(GumtreeInitialize.GetGlobalDatabase().GetSqlConnection());
            globalDbOperation.UpdateAccountDetails(gumtreeAccountModel);
        }
    }
}
