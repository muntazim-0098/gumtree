using GumtreeAUSCore.AusLibrary.BrowserManager;
using GumtreeAUSCore.AusLibrary.DAL;
using GumtreeAUSCore.AusResponseHandler;
using GumtreeAUSCore.AusResponseHandler.PaginationResponseHandler;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Utility;
using System.Threading;


namespace GumtreeAUSCore.AusLibrary.Processor.HomeAndGarden
{

    public class HomeAndGardenProcessor : BaseAusHomeAndGardenProcessor, IQueryProcessor
    {
        private IAusBrowserManager _browser;
        private string nextpage = string.Empty;
        private int offset = 15;
        public HomeAndGardenProcessor(IAusBrowserManager browser, IProcessScopeModel processScopeModel,
            IAusJobProcess jobProcess, IDbAccountServiceScoped dbAccountService, IDbGlobalService globalService,
            IDbCampaignService campaignService, IAusFunct ausFunct) : base(processScopeModel, jobProcess,
            dbAccountService, globalService, campaignService, ausFunct)
        {
            _browser = browser;
        }

        /// <summary>
        ///     Extract Users and process them to Follow or Message, from given queryvalue
        /// </summary>
        /// <param name="queryInfo"></param>
        /// <param name="jobProcessResult"></param>
        protected override void Process(QueryInfo queryInfo, ref JobProcessResult jobProcessResult)
        {
            JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
            if (string.IsNullOrEmpty(nextpage))
            {
                nextpage = queryInfo.QueryValue;
            }
            var response = _browser.GetPagination(nextpage);

            var homeandgardenResponseHandler = new HomeAndGardenScraperPaginationResponseHandler(response);

            nextpage = homeandgardenResponseHandler.NextPage;

            if (!homeandgardenResponseHandler.Success || homeandgardenResponseHandler.DataList.Count == 0)
            {
                GlobusLogHelper.log.Info(Log.NoMoreDataToPerform,
                    JobProcess.GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    JobProcess.GumtreeAccountModel.UserName, ((BaseAusProcessor)this).ActivityType);
                jobProcessResult.HasNoResult = true;
                jobProcessResult.maxId = null;
                if (JobProcess.GumtreeAccountModel.IsRunProcessThroughBrowser)
                    return;
            }

            JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
            if (homeandgardenResponseHandler.DataList.Count > 0)
            {
                GlobusLogHelper.log.Info(Log.FoundXResults,
                    JobProcess.GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    JobProcess.GumtreeAccountModel.AccountBaseModel.UserName, homeandgardenResponseHandler.DataList.Count,
                    queryInfo.QueryType, queryInfo.QueryValue, ((BaseAusProcessor)this).ActivityType);
                FilterAndStartFinalProcess(queryInfo, ref jobProcessResult, homeandgardenResponseHandler.DataList);
            }
            if (string.IsNullOrEmpty(nextpage))
            {
                GlobusLogHelper.log.Info(Log.ProcessCompleted,
                    JobProcess.GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    JobProcess.GumtreeAccountModel.UserName, ActivityType);
                jobProcessResult.IsProcessCompleted = true;
            }
            Thread.Sleep(100);
            //GlobusLogHelper.log.Info(Log.FoundXResults, JobProcess.DominatorAccountModel.AccountBaseModel.AccountNetwork, JobProcess.DominatorAccountModel.AccountBaseModel.UserName, lstTumblrUsers.Count, queryInfo.QueryType, queryInfo.QueryValue, ((BaseTumblrProcessor)this).ActivityType);
        }
    }
}
