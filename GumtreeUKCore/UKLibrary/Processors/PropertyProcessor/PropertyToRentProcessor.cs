using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKLibrary.Processors;
using GumtreeUKCore.UKLibrary.BrowserManager;
using GumtreeUKCore.UKLibrary.DAL;
using GumtreeUKCore.UkResponseHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GumtreeUKCore.UKLibrary.Processors.PropertyProcessor
{
   
    public class PropertyToRentProcessor : BaseUkPropertyProcessor, IQueryProcessor
    {
        private IUkBrowserManager _browser;
        private string nextpage = string.Empty;
        private int offset = 15;
        public PropertyToRentProcessor(IUkBrowserManager browser, IProcessScopeModel processScopeModel,
            IUkJobProcess jobProcess, IDbAccountServiceScoped dbAccountService, IDbGlobalService globalService,
            IDbCampaignService campaignService, IUkFunct ukFunct) : base(processScopeModel, jobProcess,
            dbAccountService, globalService, campaignService, ukFunct)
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

            var paginatioResponseHandler = new PaginationResponseHandler(response);

            nextpage = paginatioResponseHandler.NextPage;

            if (!paginatioResponseHandler.Success || paginatioResponseHandler.DataList.Count == 0)
            {
                GlobusLogHelper.log.Info(Log.NoMoreDataToPerform,
                    JobProcess.GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    JobProcess.GumtreeAccountModel.UserName, ((BaseUkProcessor)this).ActivityType);
                jobProcessResult.HasNoResult = true;
                jobProcessResult.maxId = null;
                if (JobProcess.GumtreeAccountModel.IsRunProcessThroughBrowser)
                    return;
            }

            JobProcess.JobCancellationTokenSource.Token.ThrowIfCancellationRequested();
            if (paginatioResponseHandler.DataList.Count > 0)
            {
                GlobusLogHelper.log.Info(Log.FoundXResults,
                    JobProcess.GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    JobProcess.GumtreeAccountModel.AccountBaseModel.UserName, paginatioResponseHandler.DataList.Count,
                    queryInfo.QueryType, queryInfo.QueryValue, ((BaseUkProcessor)this).ActivityType);
                FilterAndStartFinalProcess(queryInfo, ref jobProcessResult, paginatioResponseHandler.DataList);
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
