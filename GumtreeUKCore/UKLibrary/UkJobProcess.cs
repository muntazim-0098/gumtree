using GumtreeDominatorCore;
using GumtreeDominatorCore.BusinessLogic.Scraper;
using GumtreeDominatorCore.Enums;
using GumtreeDominatorCore.Interfaces;
using GumtreeDominatorCore.LogHelper;
using GumtreeDominatorCore.Models;
using GumtreeDominatorCore.Process;
using GumtreeDominatorCore.Process.JobLimits;
using GumtreeDominatorCore.Utility;
using GumtreeUKCore.UKFactories;
using GumtreeUKCore.UKLibrary.BrowserManager;
using GumtreeUKCore.UKLibrary.DAL;
using GumtreeUKCore.UKModel;
using GumtreeUKCore.UkRequest;
using System;

namespace GumtreeUKCore.UKLibrary
{


    public interface IUkJobProcess : IJobProcess
    {
        UKModel.ModuleSetting ModuleSetting { get; }

        JobProcessResult FinalProcess(ScrapeResultNew ScrapedResult);
        bool checkJobCompleted();
    }

    public abstract class UkJobProcessInteracted<T> : UkJobProcess where T : class, new()
    {
        private readonly IExecutionLimitsManager _executionLimitsManager;
        protected IUkBrowserManager _browserManager;

        protected UkJobProcessInteracted(IProcessScopeModel processScopeModel,
            IDbAccountServiceScoped _accountService,
            IDbGlobalService _dbGlobalService, IExecutionLimitsManager executionLimitsManager,
            IUkQueryScraperFactory queryScraperFactory, IUkHttpHelper _httpHelper,
            IUkLoginProcess _ukLoginProcess) : base(processScopeModel, _accountService, _dbGlobalService,
            queryScraperFactory,_ukLoginProcess, _httpHelper)
        {
            _executionLimitsManager = executionLimitsManager;
            _browserManager = _ukLoginProcess._browser;
            _ukLoginProcess._browser.CancellationToken = JobCancellationTokenSource.Token;
        }

        public override ReachedLimitInfo CheckLimit()
        {
            return _executionLimitsManager.CheckIfLimitreached<T>(Id, SocialNetworks.UK,
                ActivityType);
        }
    }

    public class UkJobProcess : JobProcess, IUkJobProcess
    {
        protected readonly DbCampaignService CampaignService;
        protected readonly IDbAccountServiceScoped DbAccountService;
        protected readonly IDbGlobalService DbglobalService;
        protected readonly IHttpHelper _httpHelper;
        private readonly IUkLoginProcess _loginProcess;

        public UkJobProcess(IProcessScopeModel processScopeModel, IDbAccountServiceScoped _accountService,
            IDbGlobalService _dbGlobalService, IQueryScraperFactory queryScraperFactory,
            IUkLoginProcess _ukLoginProcess,IUkHttpHelper httpHelper)
            : base(processScopeModel, queryScraperFactory, httpHelper)
        {
            ModuleSetting = processScopeModel.GetActivitySettingsAs<UKModel.ModuleSetting>();
            CampaignService = new DbCampaignService(processScopeModel.CampaignId);
            DbAccountService = _accountService;
            DbglobalService = _dbGlobalService;
            _loginProcess = _ukLoginProcess;
            _httpHelper = httpHelper;
        }

        public bool AddedToDb { get; set; }
        public AccountModel AccountModel { get; set; }
        public UKModel.ModuleSetting ModuleSetting { get; set; }

        public override ReachedLimitInfo CheckLimit()
        {
            throw new NotImplementedException();
        }

        public bool checkJobCompleted()
        {
            if (CheckJobProcessLimitsReached())
            {
                GlobusLogHelper.log.Info(Log.JobCompleted, GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                    GumtreeAccountModel.UserName, ActivityType);
                return true;
            }

            return false;
        }

       
        protected override bool Login()
        {
            return LoginBase(_loginProcess);
        }

        protected override bool CloseAutomationBrowser()
        {
            try
            {
                if (GumtreeAccountModel.IsRunProcessThroughBrowser)
                    _loginProcess._browser.CloseBrowser(GumtreeAccountModel);
            }
            catch (Exception ex)
            {
                ex.DebugLog();
            }

            return true;
        }

        public override JobProcessResult PostScrapeProcess(ScrapeResultNew scrapeResult)
        {
            var jobProcessResult = PostScrapeProcess(scrapeResult);
            jobProcessResult.IsProcessCompleted = CheckJobProcessLimitsReached();

            try
            {
                JobCancellationTokenSource.Token.ThrowIfCancellationRequested();

                if (jobProcessResult.IsProcessCompleted)
                {
                    StartOtherConfiguration(scrapeResult);
                    GlobusLogHelper.log.Info(Log.JobCompleted, GumtreeAccountModel.AccountBaseModel.AccountNetwork,
                        GumtreeAccountModel.UserName, ActivityType);
                }
            }
            catch (OperationCanceledException)
            {
                throw new OperationCanceledException("Operation Cancelled!");
            }

            return jobProcessResult;
        }
    }
}
